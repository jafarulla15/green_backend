using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryProductBLL
    {
        private readonly IRepository<InventoryProduct> inventoryProductRepository;
        private readonly IRepository<InventoryCategory> inventoryCategoryRepository;
        private readonly InventoryCategoryBLL inventoryCategoryBLL;
        public InventoryProductBLL(IRepository<InventoryProduct> inventoryProductRepository,
            IRepository<InventoryCategory> inventoryCategoryRepository, InventoryCategoryBLL inventoryCategoryBLL)
        {
            this.inventoryProductRepository = inventoryProductRepository;
            this.inventoryCategoryRepository = inventoryCategoryRepository;
            this.inventoryCategoryBLL = inventoryCategoryBLL;
        }
        public async Task<ResponseMessage> SaveInventoryProduct(InventoryProductViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryProduct>(await inventoryProductRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);

                InventoryProduct inventoryProduct = new InventoryProduct
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    Name = model.Name,
                    InventoryProductNo = codeAndId.No,
                    Description = model.Description,
                    CategoryId = model.CategoryId,
                    IsIntegerUnit = model.IsIntegerUnit,
                    Unit = model.Unit,
                    Status = (byte)Status.Active
                };
                (inventoryProduct, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryProduct>("Create", inventoryProduct, token);
                InventoryProduct result = await inventoryProductRepository.AddAsync(inventoryProduct);
                model.Id = result.Id;
                if (result != null)
                {
                    response.Message = "Product created successfully.";
                    response.ResponseObj = await assignInventoryProductDataToViewModel(result);
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Product! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryProduct(InventoryProductViewModel model, UserAuthorization token,
            ResponseMessage response)
        {
            try
            {
                InventoryProduct inventoryProduct = await inventoryProductRepository.GetAsync(model.Id);
                InventoryProduct oldInventoryProduct = HistoryDetector.CloneObject<InventoryProduct>(inventoryProduct);
                if (inventoryProduct != null)
                {
                    bool isChanges = false;
                    inventoryProduct.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    inventoryProduct.Name = model.Name;
                    inventoryProduct.Description = model.Description;
                    inventoryProduct.CategoryId = model.CategoryId;
                    inventoryProduct.IsIntegerUnit = model.IsIntegerUnit;
                    inventoryProduct.Unit = model.Unit;
                    HistoryDetector.ObjectChangeDetector<InventoryProduct>(oldInventoryProduct, inventoryProduct, token, out isChanges);
                    if (isChanges)
                    {
                        InventoryProduct result = await inventoryProductRepository.UpdateAsync(inventoryProduct);
                        response.ResponseObj = await assignInventoryProductDataToViewModel(result);
                        response.Message = "Inventory Product updated successfull.";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Inventory Product! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryProduct(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryProduct inventoryProduct = await inventoryProductRepository.GetAsync(id);
                    if (inventoryProduct != null && DataController.IsReturnable(inventoryProduct, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryProduct;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryProduct> inventoryProducts = await DataController.GetDataList<InventoryProduct>(token);
                    if (inventoryProducts.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryProducts;
                    }
                    else
                    {
                        response.Message = "Not found any Inventory Product";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteProduct(RequestMessage requestMessage,
            UserAuthorization token, ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                InventoryProduct product = await inventoryProductRepository.GetAsync(id);
                if (product != null && DataController.IsReturnable(product, token))
                {
                    InventoryProduct result = await inventoryProductRepository.DeleteAsync(product);
                    if (result != null)
                    {
                        response.ResponseObj = assignInventoryProductDataToViewModel(result);
                        response.Message = "Inventory Product deleted successfull.";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Delete Inventory Product! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, UserAuthorization token, ResponseMessage response)
        {
            try
            {
                (List<InventoryProduct> inventoryProducts, long count) = await TableDataProvider.GetTableData2<InventoryProduct>(request.Content, token);
                List<InventoryProductDetailsViewModel> inventoryProductDetailsViewModels = new List<InventoryProductDetailsViewModel>();
                if (inventoryProducts.Count > 0)
                {
                    foreach (InventoryProduct inventoryProduct in inventoryProducts)
                    {
                        InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(inventoryProduct.CategoryId);
                        InventoryProductDetailsViewModel inventoryProductDetailsViewModel = new InventoryProductDetailsViewModel
                        {
                            Id = inventoryProduct.Id,
                            InstituteId = inventoryProduct.InstituteId,
                            CampusId = inventoryProduct.CampusId,
                            InventoryProductNo = inventoryProduct.InventoryProductNo,
                            CategoryId = inventoryProduct.CategoryId,
                            Description = inventoryProduct.Description,
                            Name = inventoryProduct.Name,
                            Status = inventoryProduct.Status,
                            Unit = inventoryProduct.Unit,
                            CategoryName = await inventoryCategoryBLL.GetInventoryCategoryName(inventoryCategory),
                            StatusName = Formater.GetEnumValueDescription<Status>(inventoryProduct.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(inventoryProduct, "ProductId")
                        };
                        inventoryProductDetailsViewModels.Add(inventoryProductDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = inventoryProductDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryProduct>(request.Content, "Status", token),
                    categoryOptions = TableDataProvider.GetReferenceTableValueAndId<InventoryCategory, InventoryProduct>(
                            request.Content, "CategoryId", "Name", token),
                };
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestMessage, ResponseMessage response,
           UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                InventoryProduct inventoryProduct = await inventoryProductRepository.GetAsync(id);
                if (inventoryProduct != null && DataController.IsReturnable(inventoryProduct, token))
                {
                    InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(inventoryProduct.CategoryId);
                    InventoryProductDetailsViewModel inventoryProductDetailsViewModel = new InventoryProductDetailsViewModel
                    {
                        Id = inventoryProduct.Id,
                        InventoryProductNo = inventoryProduct.InventoryProductNo,
                        Description = inventoryProduct.Description,
                        Name = inventoryProduct.Name,
                        CategoryId = inventoryProduct.CategoryId,
                        InstituteId = inventoryProduct.InstituteId,
                        CampusId = inventoryProduct.CampusId,
                        Status = inventoryProduct.Status,
                        CategoryName = await inventoryCategoryBLL.GetInventoryCategoryName(inventoryCategory),
                        Unit = inventoryProduct.Unit,
                        IsIntegerUnit = inventoryProduct.IsIntegerUnit,
                        ActionHistory = await HistoryDetector.GetHistory(inventoryProduct.ActionHistory, accessToken),
                        StatusName = Formater.GetEnumValueDescription<Status>(inventoryProduct.Status)
                    };
                    response.ResponseObj = inventoryProductDetailsViewModel;
                }
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<ProductDetailsViewModel> assignInventoryProductDataToViewModel(InventoryProduct inventoryProduct)
        {
            InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(inventoryProduct.CategoryId);
            ProductDetailsViewModel productDetailsViewModel = new ProductDetailsViewModel
            {
                Id = inventoryProduct.Id,
                InstituteId = inventoryProduct.InstituteId,
                CampusId = inventoryProduct.CampusId,
                InventoryProductNo = inventoryProduct.InventoryProductNo,
                CategoryId = inventoryProduct.CategoryId,
                Description = inventoryProduct.Description,
                Name = inventoryProduct.Name,
                IsIntegerUnit = inventoryProduct.IsIntegerUnit,
                Unit = inventoryProduct.Unit,
                Status = inventoryProduct.Status,
                CategoryName = await inventoryCategoryBLL.GetInventoryCategoryName(inventoryCategory),
                StatusName = Formater.GetEnumValueDescription<Status>(inventoryProduct.Status)
            };
            return productDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                InventoryProduct inventoryProduct = null;
                if (id > 0)
                {
                    inventoryProduct = await inventoryProductRepository.GetAsync(id);
                }
                List<InventoryCategory> categories = await DataController.GetDataList<InventoryCategory>(token);
                List<InventoryProduct> inventoryProducts = await DataController.GetDataList<InventoryProduct>(token);
                string[] units = inventoryProducts.Where(x => x.Unit != null).Select(x => x.Unit).Distinct().ToArray();
                response.ResponseObj = new
                {
                    categories = categories,
                    units = units,
                    updateData = inventoryProduct
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}