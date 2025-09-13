using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryCategoryBLL
    {
        private readonly IRepository<InventoryCategory> inventoryCategoryRepository;
        private readonly IRepository<InventoryProduct> inventoryProductRepository;
        private readonly IRepository<InventoryProductItem> inventoryProductItemRepository;
        private readonly IRepository<InventoryManufacturer> inventoryManuRepository;
        private readonly IRepository<Unit> unitRepository;

        public InventoryCategoryBLL(IRepository<InventoryCategory> inventoryCategoryRepository,
            IRepository<InventoryProduct> inventoryProductRepository, IRepository<InventoryProductItem> inventoryProductItemRepository,
            IRepository<InventoryManufacturer> inventoryManuRepository, IRepository<Unit> unitRepository)
        {
            this.inventoryCategoryRepository = inventoryCategoryRepository;
            this.inventoryProductRepository = inventoryProductRepository;
            this.inventoryProductItemRepository = inventoryProductItemRepository;
            this.inventoryManuRepository = inventoryManuRepository;
            this.unitRepository = unitRepository;
        }
        public async Task<ResponseMessage> CreateInventoryCategory(InventoryCategoryViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryCategory>
                    (await inventoryCategoryRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryCategory inventoryCategory = new InventoryCategory();
                inventoryCategory.Id = codeAndId.Id + 1;
                inventoryCategory.InstituteId = token.InstituteID;
                inventoryCategory.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                inventoryCategory.InventoryCategoryNo = codeAndId.No;
                inventoryCategory.Name = model.Name;
                inventoryCategory.ParentId = model.ParentId;
                inventoryCategory.Priority = model.Priority;
                inventoryCategory.IconImage = model.IconImage;
                inventoryCategory.PhotoImage = model.PhotoImage;
                inventoryCategory.Description = model.Description;
                inventoryCategory.Status = (byte)Status.Active;
                (inventoryCategory, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCategory>("Create", inventoryCategory, token);
                InventoryCategory result = await inventoryCategoryRepository.AddAsync(inventoryCategory);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Inventory Category Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create  Inventory Category! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryCategory(InventoryCategoryViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync((long)model.Id);
                InventoryCategory oldInventoryCategory = HistoryDetector.CloneObject<InventoryCategory>(inventoryCategory);
                if (inventoryCategory != null)
                {
                    bool isChanges = false;

                    inventoryCategory.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    inventoryCategory.Name = model.Name;
                    inventoryCategory.ParentId = model.ParentId;
                    inventoryCategory.Priority = model.Priority;
                    inventoryCategory.IconImage = model.IconImage;
                    inventoryCategory.PhotoImage = model.PhotoImage;
                    inventoryCategory.Description = model.Description;

                    HistoryDetector.ObjectChangeDetector<InventoryCategory>
                        (oldInventoryCategory, inventoryCategory, token, out isChanges);
                    if (isChanges)
                    {
                        InventoryCategory result = await inventoryCategoryRepository.UpdateAsync(inventoryCategory);
                        response.ResponseObj = result;
                        response.Message = "Inventory Category Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update  Inventory Category Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteInventoryCategory(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(id);
                    if (inventoryCategory != null && DataController.IsReturnable(inventoryCategory, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<InventoryCategory>
                            (inventoryCategory, "CategoryId"))
                        {
                            await inventoryCategoryRepository.DeleteAsync(inventoryCategory);
                            response.Message = "Inventory Category Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = inventoryCategory;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Category";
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
        public async Task<ResponseMessage> SearchInventoryCategory(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(id);
                    if (inventoryCategory != null && DataController.IsReturnable(inventoryCategory, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = await assaingInventoryCategoryToViewModel(inventoryCategory);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryCategory> inventoryCategorys = await DataController.GetDataList<InventoryCategory>(token);
                    if (inventoryCategorys.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        List<InventoryCategoryDetailsViewModel> models = new List<InventoryCategoryDetailsViewModel>();
                        foreach (InventoryCategory item in inventoryCategorys)
                        {
                            models.Add(await assaingInventoryCategoryToViewModel(item));
                        }
                        response.ResponseObj = models;
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Category";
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
        public async Task<ResponseMessage> SearchInventoryCategoryForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<InventoryCategory> inventoryCategorys, long count) = await TableDataProvider.GetTableData2<InventoryCategory>(request.Content, token);
                List<InventoryCategoryDetailsViewModel> inventoryCategoryDetailsViewModels = new List<InventoryCategoryDetailsViewModel>();
                if (inventoryCategorys.Count > 0)
                {
                    foreach (InventoryCategory inventoryCategory in inventoryCategorys)
                    {
                        InventoryCategoryDetailsViewModel inventoryCategoryDetailsViewModel = new InventoryCategoryDetailsViewModel
                        {
                            Id = inventoryCategory.Id,
                            InstituteId = inventoryCategory.InstituteId,
                            CampusId = inventoryCategory.CampusId,
                            InventoryCategoryNo = inventoryCategory.InventoryCategoryNo,
                            Name = inventoryCategory.Name,
                            DisplayName = await GetInventoryCategoryName(inventoryCategory),
                            ParentId = inventoryCategory.ParentId,
                            Priority = inventoryCategory.Priority,
                            IconImage = inventoryCategory.IconImage,
                            PhotoImage = inventoryCategory.PhotoImage,
                            Description = inventoryCategory.Description,
                            Status = inventoryCategory.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(inventoryCategory.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(inventoryCategory, "CategoryId")
                        };
                        inventoryCategoryDetailsViewModels.Add(inventoryCategoryDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = inventoryCategoryDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryCategory>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(id);

                    if (inventoryCategory != null)
                    {
                        InventoryCategoryDetailsViewModel inventoryCategoryViewModel = new InventoryCategoryDetailsViewModel
                        {
                            InventoryCategoryNo = inventoryCategory.InventoryCategoryNo,
                            Name = inventoryCategory.Name,
                            ParentId = inventoryCategory.ParentId,
                            Priority = inventoryCategory.Priority,
                            DisplayName = await GetInventoryCategoryName(inventoryCategory),
                            IconImage = inventoryCategory.IconImage,
                            PhotoImage = inventoryCategory.PhotoImage,
                            Description = inventoryCategory.Description,
                            PriorityString = inventoryCategory.Priority > 0 && inventoryCategory.Priority < 11 ? Formater.GetEnumValueDescription<PriorityCode>(inventoryCategory.Priority) : "Not Found",
                            ActionHistory = await HistoryDetector.GetHistory(inventoryCategory.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(inventoryCategory.Status)
                        };
                        response.ResponseObj = inventoryCategoryViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any  Inventory Category";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchProductBySearchKey(ResponseMessage response, string searchkey)
        {
            try
            {
                List<InventoryCategory> inventoryCategories = await inventoryCategoryRepository.FilterListAsync(x => x.Name.Contains(searchkey));
                List<InventoryManufacturer> manufacturers = await inventoryManuRepository.FilterListAsync(x => x.Name.Contains(searchkey));
                List<InventoryProduct> products = await inventoryProductRepository.FilterListAsync(x => x.Name.Contains(searchkey));
                List<InventoryProductItem> productItems = await inventoryProductItemRepository.FilterListAsync(x => x.ItemName.Contains(searchkey)
                || x.Sku.Contains(searchkey) || x.Description.Contains(searchkey));
                List<InventoryProductItem> productItemList = new List<InventoryProductItem>();
                productItemList.AddRange(productItems);
                if (inventoryCategories != null)
                {
                    foreach (var cat in inventoryCategories)
                    {
                        List<InventoryProductItem> catProductItem = await inventoryProductItemRepository.FilterListAsync(x => x.CategoryId == cat.Id);
                        productItemList.AddRange(catProductItem);
                    }
                }
                if (manufacturers != null)
                {
                    foreach (var manu in manufacturers)
                    {
                        List<InventoryProductItem> manuProductItem = await inventoryProductItemRepository.FilterListAsync(x => x.ManufacturerId == manu.Id);
                        productItemList.AddRange(manuProductItem);
                    }
                }
                if (products != null)
                {
                    foreach (var prod in products)
                    {
                        List<InventoryProductItem> prodProductItem = await inventoryProductItemRepository.FilterListAsync(x => x.ProductId == prod.Id);
                        productItemList.AddRange(prodProductItem);
                    }
                }
                var allItems = productItemList.GroupBy(x => x.Id).Select(g => g.First()).ToList();
                List<InventoryProductItemDetailsViewModel> inventoryProductItemDetailsViewModels = new List<InventoryProductItemDetailsViewModel>();
                foreach (var item in allItems)
                {
                    InventoryProductItemDetailsViewModel inventoryProductItemDetailsViewModel = new InventoryProductItemDetailsViewModel
                    {
                        Id = item.Id,
                        InventoryProductItemNo = item.InventoryProductItemNo,
                        ProductId = item.ProductId,
                        ManufacturerId = item.ManufacturerId,
                        ProductName = inventoryProductRepository.Get(item.ProductId).Name,
                        ManufacturerName = inventoryManuRepository.Get(item.ManufacturerId).Name,
                        UnitName = unitRepository.Get(item.UnitId).Name,
                        CategoryName = inventoryCategoryRepository.Get(item.CategoryId).Name,
                        ItemName = item.ItemName,
                        //UnitPrice = priceSettingRepository.Get(item.PriceSettingId).UnitPrice,
                        //DiscountRate = discountRate,
                        //DiscountPrice = unitPrice - (unitPrice * discountRate / 100),
                        Sku = item.Sku,
                        CategoryId = item.CategoryId,
                        ProductType = item.ProductType,
                        UnitId = item.UnitId,
                        Status = item.Status,
                        ItemImageView = ImageConverter.ConvertToBase64FormCDrive("ItemImage", item.ProductImage)
                    };
                    inventoryProductItemDetailsViewModels.Add(inventoryProductItemDetailsViewModel);
                }
                response.ResponseObj = inventoryProductItemDetailsViewModels;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<string> GetInventoryCategoryName(InventoryCategory inventoryCategory)
        {
            string name = String.Empty;
            if (inventoryCategory.ParentId > 0)
            {
                InventoryCategory subCat = await inventoryCategoryRepository.GetAsync(inventoryCategory.ParentId);
                if (subCat != null)
                {
                    if (subCat.ParentId > 0)
                    {
                        InventoryCategory cat = await inventoryCategoryRepository.GetAsync(subCat.ParentId);
                        if (cat.ParentId > 0)
                        {
                            InventoryCategory ct = await inventoryCategoryRepository.GetAsync(cat.ParentId);
                            if (ct.ParentId > 0)
                            {
                                InventoryCategory c = await inventoryCategoryRepository.GetAsync(cat.ParentId);
                                name += c.Name + " > ";
                            }
                            name += ct.Name + " > ";
                        }
                        name += cat.Name + " > ";
                    }
                    name += subCat.Name + " > ";
                }
            }
            name += inventoryCategory.Name;
            return name;
        }
        public async Task<InventoryCategoryDetailsViewModel> assaingInventoryCategoryToViewModel(InventoryCategory inventoryCategory)
        {
            InventoryCategoryDetailsViewModel inventoryCategoryViewModel = new InventoryCategoryDetailsViewModel
            {
                Id = inventoryCategory.Id,
                InventoryCategoryNo = inventoryCategory.InventoryCategoryNo,
                Name = inventoryCategory.Name,
                ParentId = inventoryCategory.ParentId,
                Priority = inventoryCategory.Priority,
                DisplayName = await GetInventoryCategoryName(inventoryCategory),
                IconImage = inventoryCategory.IconImage,
                PhotoImage = inventoryCategory.PhotoImage,
                Description = inventoryCategory.Description,
                Status = inventoryCategory.Status,
                PriorityString = inventoryCategory.Priority > 0 && inventoryCategory.Priority < 11 ? Formater.GetEnumValueDescription<PriorityCode>(inventoryCategory.Priority) : "Not Found",
                StatusName = Formater.GetEnumValueDescription<Status>(inventoryCategory.Status)
            };
            return inventoryCategoryViewModel;
        }
    }
}
