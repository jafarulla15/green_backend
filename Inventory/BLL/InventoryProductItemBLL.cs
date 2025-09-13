using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryProductItemBLL
    {
        private readonly IRepository<InventoryProductItem> inventoryProductItemRepository;
        private readonly IRepository<InventoryManufacturer> inventoryManuRepository;
        private readonly IRepository<InventoryProduct> inventoryProductRepository;
        private readonly IRepository<InventoryCategory> inventoryCategoryRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly InventoryCategoryBLL inventoryCategoryBLL;
        private readonly IRepository<UnitConversion> unitConversionRepository;
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<PurchaseReturnItem> purchaseReturnItemRepository;
        private readonly IRepository<SalesItem> salesItemRepository;
        private readonly IRepository<SalesReturnItem> salesReturnItemRepository;
        public InventoryProductItemBLL(IRepository<InventoryProductItem> inventoryProductItemRepository, IRepository<InventoryManufacturer> inventoryManuRepository,
            IRepository<InventoryProduct> inventoryProductRepository, IRepository<InventoryCategory> inventoryCategoryRepository,
            IRepository<Unit> unitRepository, InventoryCategoryBLL inventoryCategoryBLL, IRepository<UnitConversion>
            unitConversionRepository, IRepository<PurchaseItem> purchaseItemRepository, IRepository<PurchaseReturnItem> purchaseReturnItemRepository,
            IRepository<SalesItem> salesItemRepository, IRepository<SalesReturnItem> salesReturnItemRepository)
        {
            this.inventoryProductItemRepository = inventoryProductItemRepository;
            this.inventoryManuRepository = inventoryManuRepository;
            this.inventoryProductRepository = inventoryProductRepository;
            this.inventoryCategoryRepository = inventoryCategoryRepository;
            this.unitRepository = unitRepository;
            this.inventoryCategoryBLL = inventoryCategoryBLL;
            this.unitConversionRepository = unitConversionRepository;
            this.purchaseItemRepository = purchaseItemRepository;
            this.purchaseReturnItemRepository = purchaseReturnItemRepository;
            this.salesItemRepository = salesItemRepository;
            this.salesReturnItemRepository = salesReturnItemRepository;
        }
        public async Task<ResponseMessage> SaveInventoryProductItem(InventoryProductItemViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryProductItem>(await inventoryProductItemRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0
                    ? (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryProductItem inventoryProductItem = new InventoryProductItem
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    InventoryProductItemNo = codeAndId.No,
                    BarCode = model.BarCode,
                    IsSerialProduct = model.IsSerialProduct,
                    SerialNo = model.SerialNo,
                    ManufacturerId = model.ManufacturerId,
                    ProductId = model.ProductId,
                    Measure = model.Measure,
                    Sku = model.Sku,
                    AttributeAndValue = model.Attributes,
                    CategoryId = model.CategoryId,
                    IsDecimel = model.IsDecimel,
                    UnitId = model.UnitId,
                    UnitConversionId = model.UnitConversionId,
                    ProductType = model.ProductType,
                    ItemName = inventoryManuRepository.Get(model.ManufacturerId).Name + ", " +
                        inventoryProductRepository.Get(model.ProductId).Name + ", " + getAttributeString(model.Attributes) + model.Sku + ", " + model.BarCode,
                    ProductImage = model.FileName != null && model.File != null ? FileUploader.UploadFileToCDrive(model.File, "ItemImages", model.FileName) : null,
                    Description = model.Description,
                    Status = (byte)Status.Active
                };
                (inventoryProductItem, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                    <InventoryProductItem>("Create", inventoryProductItem, token);
                InventoryProductItem result = await inventoryProductItemRepository.AddAsync(inventoryProductItem);
                if (result != null)
                {
                    response.Message = "Inventory Product Item created successfully.";
                    response.ResponseObj = assignDataToProductItemViewModel(result);
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Inventory Product Item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryProductItem(InventoryProductItemViewModel model, UserAuthorization token,
            ResponseMessage response)
        {
            try
            {
                InventoryProductItem inventoryProductItem = await inventoryProductItemRepository.GetAsync(model.Id);
                InventoryProductItem oldInventoryProductItem = HistoryDetector.CloneObject<InventoryProductItem>(inventoryProductItem);
                if (inventoryProductItem != null)
                {
                    bool isChanges = false;

                    inventoryProductItem.BarCode = model.BarCode;
                    inventoryProductItem.IsSerialProduct = model.IsSerialProduct;
                    inventoryProductItem.SerialNo = model.IsSerialProduct ? model.SerialNo : "";
                    inventoryProductItem.Measure = model.Measure;
                    inventoryProductItem.AttributeAndValue = model.Attributes;
                    inventoryProductItem.ManufacturerId = model.ManufacturerId;
                    inventoryProductItem.ProductId = model.ProductId;
                    inventoryProductItem.Sku = model.Sku;
                    inventoryProductItem.CategoryId = model.CategoryId;
                    inventoryProductItem.ProductType = model.ProductType;
                    inventoryProductItem.UnitId = model.UnitId;
                    inventoryProductItem.IsDecimel = model.IsDecimel;
                    inventoryProductItem.UnitConversionId = model.UnitConversionId;
                    inventoryProductItem.ItemName = inventoryManuRepository.Get(model.ManufacturerId).Name + ", " +
                        inventoryProductRepository.Get(model.ProductId).Name + ", " + getAttributeString(model.Attributes) + model.Sku + ", " + model.BarCode;
                    inventoryProductItem.Description = model.Description;
                    if (model.FileName != null && model.File != null)
                    {
                        FileDeleter.DeleteFormCDrive(oldInventoryProductItem.ProductImage, "ItemImages");
                        inventoryProductItem.ProductImage = FileUploader.UploadFileToCDrive(model.File, "ItemImages", model.FileName);
                    }
                    HistoryDetector.ObjectChangeDetector<InventoryProductItem>
                        (oldInventoryProductItem, inventoryProductItem, token, out isChanges);
                    if (isChanges)
                    {
                        InventoryProductItem result = await inventoryProductItemRepository.UpdateAsync(inventoryProductItem);
                        if (result != null)
                        {
                            response.Message = "Inventory Product Item updated successfully.";
                            response.ResponseObj = assignDataToProductItemViewModel(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Inventory Product Item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryProductItem(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryProductItem inventoryProductItem = await inventoryProductItemRepository.GetAsync(id);
                    if (inventoryProductItem != null && DataController.IsReturnable(inventoryProductItem, token))
                    {
                        if (inventoryProductItem != null)
                        {
                            InventoryProductItemDetailsViewModel productItemDetailsViewModel = new InventoryProductItemDetailsViewModel
                            {
                                Id = inventoryProductItem.Id,
                                CategoryId = inventoryProductItem.CategoryId,
                                InstituteId = inventoryProductItem.InstituteId,
                                CampusId = inventoryProductItem.CampusId,
                                BarCode = inventoryProductItem.BarCode,
                                IsSerialProduct = inventoryProductItem.IsSerialProduct,
                                ManufacturerId = inventoryProductItem.ManufacturerId,
                                ProductId = inventoryProductItem.ProductId,
                                InventoryProductItemNo = inventoryProductItem.InventoryProductItemNo,
                                ProductType = inventoryProductItem.ProductType,
                                Sku = inventoryProductItem.Sku,
                                UnitId = inventoryProductItem.UnitId,
                                ItemName = inventoryProductItem.ItemName,
                                ProductImage = inventoryProductItem.ProductImage,
                                Description = inventoryProductItem.Description,
                                File = ImageConverter.ConvertToBase64FormCDrive("ItemImages", inventoryProductItem.ProductImage),
                                Status = inventoryProductItem.Status,
                                ProductName = inventoryProductRepository.Get(inventoryProductItem.ProductId).Name,
                                ManufacturerName = inventoryManuRepository.Get(inventoryProductItem.ManufacturerId).Name,
                                Attributes = inventoryProductItem.AttributeAndValue,
                                UnitConversionId = inventoryProductItem.UnitConversionId
                            };
                            if (inventoryProductItem.AttributeAndValue != null)
                            {
                                AttributeTypeViewModel attribute = JsonConvert.DeserializeObject<AttributeTypeViewModel>(inventoryProductItem.AttributeAndValue);
                                if (attribute.Selectable != null)
                                {
                                    productItemDetailsViewModel.AttributeFormatType = (byte)AttributeFormatType.Selectable;
                                    productItemDetailsViewModel.SearchableAttributes = attribute.Selectable;
                                }
                                if (attribute.Formated != null)
                                {
                                    string formatedString = String.Empty;
                                    productItemDetailsViewModel.AttributeFormatType = (byte)AttributeFormatType.Formated;
                                    //List<AttributeViewModel> values = JsonConvert.DeserializeObject<List<AttributeViewModel>>(attribute.Formated);
                                    if (attribute.Formated.Count > 0)
                                    {
                                        foreach (AttributeViewModel item in attribute.Formated)
                                        {
                                            string data = item.Name + ":" + item.Value;
                                            formatedString += data;
                                        }
                                        formatedString.Substring(0, formatedString.Length - 1);
                                    }
                                    productItemDetailsViewModel.AttributeString = formatedString;
                                }
                                if (attribute.Plan != null)
                                {
                                    productItemDetailsViewModel.AttributeFormatType = (byte)AttributeFormatType.Plan;
                                    productItemDetailsViewModel.AttributeString = attribute.Plan;
                                }
                            }
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = productItemDetailsViewModel;
                        }
                        else
                        {
                            response.Message = "Not found any data with id: " + id;
                            response.StatusCode = (byte)StatusCode.NotFound;
                        }
                    }

                }
                else
                {
                    List<InventoryProductItem> inventoryProductItems = await DataController.GetDataList<InventoryProductItem>(token);
                    if (inventoryProductItems.Count > 0)
                    {
                        List<InventoryProductItemDetailsViewModel> productItemDetailsViewModels = new List<InventoryProductItemDetailsViewModel>();
                        foreach (InventoryProductItem item in inventoryProductItems)
                        {
                            productItemDetailsViewModels.Add(await assignDataToProductItemViewModel(item));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = productItemDetailsViewModels;
                    }
                    else
                    {
                        response.Message = "Not found any Inventory Product Item";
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
        public async Task<ResponseMessage> DeleteInventoryProductItem(RequestMessage request, UserAuthorization token,
            ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                InventoryProductItem inventoryProductItem = await inventoryProductItemRepository.GetAsync(id);
                if (inventoryProductItem != null && DataController.IsReturnable(inventoryProductItem, token))
                {
                    InventoryProductItem result = await inventoryProductItemRepository.DeleteAsync(inventoryProductItem);
                    if (result != null)
                    {
                        response.Message = "Inventory Product Item deleted successfully.";
                        response.ResponseObj = assignDataToProductItemViewModel(result);
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Delete Inventory Product Item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<InventoryProductItem> inventoryProductItems, long count) = await TableDataProvider.GetTableData2<InventoryProductItem>(request.Content, token);
                List<InventoryProductItemDetailsViewModel> productItemDetailsViewModels = new List<InventoryProductItemDetailsViewModel>();
                foreach (InventoryProductItem productItem in inventoryProductItems)
                {
                    InventoryProduct inventoryProduct = await inventoryProductRepository.GetAsync(productItem.ProductId);
                    InventoryProductItemDetailsViewModel productItemDetailsViewModel = new InventoryProductItemDetailsViewModel
                    {
                        Id = productItem.Id,
                        InventoryProductItemNo = productItem.InventoryProductItemNo,
                        ProductId = productItem.ProductId,
                        ManufacturerId = productItem.ManufacturerId,
                        ProductName = inventoryProductRepository.Get(productItem.ProductId).Name,
                        ManufacturerName = inventoryManuRepository.Get(productItem.ManufacturerId).Name,
                        UnitName = inventoryProduct.Unit,
                        Measure = productItem.Measure,
                        Sku = productItem.Sku,
                        CategoryName = inventoryCategoryRepository.Get(inventoryProduct.CategoryId).Name,
                        Status = productItem.Status,
                        //MeasureWithUnit = (inventoryProduct.IsIntegerUnit ? ((int)productItem.Measure) : productItem.Measure) + inventoryProduct.Unit,
                        MeasureWithUnit = unitRepository.Get(productItem.UnitId).Name,
                        CampusId = productItem.CampusId,
                        IsIntegerUnit = inventoryProduct.IsIntegerUnit,
                        IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(productItem),
                        CategoryId = productItem.CategoryId,
                        ProductType = productItem.ProductType,
                        UnitId = productItem.UnitId,
                        ProductTypeName = Formater.GetEnumValueDescription<ProductType>(productItem.ProductType),
                        StatusName = Formater.GetEnumValueDescription<Status>(productItem.Status)
                    };
                    productItemDetailsViewModels.Add(productItemDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    data = productItemDetailsViewModels,
                    numberOfRow = count,
                    prodTypeVal = TableDataProvider.GetAllStatusWithValue<ProductType, InventoryProductItem>(request.Content, "ProductType", token),
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryProductItem>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                InventoryProductItem inventoryProductItem = await inventoryProductItemRepository.GetAsync(id);
                if (inventoryProductItem != null)
                {
                    InventoryProduct product = await inventoryProductRepository.GetAsync(inventoryProductItem.ProductId);
                    InventoryCategory inventoryCategory = await inventoryCategoryRepository.GetAsync(inventoryProductItem.CategoryId);
                    InventoryProductItemDetailsViewModel inventoryProductItemDetailsViewModel = new InventoryProductItemDetailsViewModel
                    {
                        Id = inventoryProductItem.Id,
                        IsSerialProduct = inventoryProductItem.IsSerialProduct,
                        ProductName = inventoryProductRepository.GetAsync(inventoryProductItem.ProductId).Result.Name,
                        ManufacturerName = inventoryManuRepository.GetAsync(inventoryProductItem.ManufacturerId).Result.Name,
                        UnitName = unitRepository.Get(inventoryProductItem.UnitId).Name,
                        CategoryName = await inventoryCategoryBLL.GetInventoryCategoryName(inventoryCategory),
                        ManufacturerId = inventoryProductItem.ManufacturerId,
                        ProductId = inventoryProductItem.ProductId,
                        BarCode = inventoryProductItem.BarCode,
                        InventoryProductItemNo = inventoryProductItem.InventoryProductItemNo,
                        Sku = inventoryProductItem.Sku,
                        Status = inventoryProductItem.Status,
                        MeasureWithUnit = unitRepository.Get(inventoryProductItem.UnitId).Name,
                        //MeasureWithUnit = (product.IsIntegerUnit ? ((int)inventoryProductItem.Measure) : inventoryProductItem.Measure) + product.Unit,
                        SerialNo = inventoryProductItem.SerialNo,
                        StatusName = Formater.GetEnumValueDescription<Status>(inventoryProductItem.Status),
                        Attributes = inventoryProductItem.AttributeAndValue,
                        ActionHistory = await HistoryDetector.GetHistory(inventoryProductItem.ActionHistory, accessToken),
                        IsSerialProductString = inventoryProductItem.IsSerialProduct ? "Yes" : "No",
                        Description = inventoryProductItem.Description,
                        //UnitPrice = productItem.PriceSettingId > 0 ? priceSettingRepository.Get(productItem.PriceSettingId).UnitPrice : 0,
                        ProductTypeName = Formater.GetEnumValueDescription<ProductType>(inventoryProductItem.ProductType),
                    };
                    //List<ProductAttributeMapping> productAttributeMappings = await proAttriRepository.FilterListAsync(x => x.ProductItemId == id);
                    //List<AttributeViewModel> productAttributeMappingViewModels = new List<AttributeViewModel>();
                    //if (productAttributeMappings.Count > 0)
                    //{
                    //foreach (ProductAttributeMapping productAttribute in productAttributeMappings)
                    //{
                    //    AttributeViewModel productAttributeMappingViewModel = new AttributeViewModel
                    //    {
                    //        SpecificationAttrName = specificationAttrrepository.Get(productAttribute.SpecificationAttrId).Name,
                    //        SpecificationAttrValue = specificationAttrValuerepository.Get(productAttribute.SpecificationAttrValueId).AttrValue,
                    //        PriceAdjustment = productAttribute.PriceAdjustment,
                    //        SequenceNo = productAttribute.SequenceNo,
                    //        WeightAdjustment = productAttribute.WeightAdjustment
                    //    };
                    //    productAttributeMappingViewModels.Add(productAttributeMappingViewModel);
                    //}
                    //    productItemDetails.ProdAttributeDetails = productAttributeMappingViewModels;
                    //}
                    response.ResponseObj = inventoryProductItemDetailsViewModel;
                }
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                InventoryProductItem inventoryProductItem = null;
                if (id > 0)
                {
                    inventoryProductItem = await inventoryProductItemRepository.GetAsync(id);
                }
                List<InventoryCategory> inventoryCategories = await DataController.GetDataList<InventoryCategory>(token);
                List<InventoryManufacturer> inventoryManufacturers = await DataController.GetDataList<InventoryManufacturer>(token);
                List<InventoryProduct> inventoryProducts = await inventoryProductRepository.FilterListAsync(x => (x.InstituteId == token.InstituteID || x.InstituteId == 0)
                && (token.CampusID > 0 ? x.CampusId == token.CampusID : true) && x.Status == (byte)Status.Active);
                List<string> attributes = new List<string>();
                List<InventoryProductItem> productItems = await inventoryProductItemRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                foreach (InventoryProductItem item in productItems)
                {
                    if (item.AttributeAndValue != null)
                    {
                        AttributeTypeViewModel attribute = JsonConvert.DeserializeObject<AttributeTypeViewModel>(item.AttributeAndValue);
                        if (attribute.Selectable != null)
                        {
                            List<string> att = attribute.Selectable.Where(x => x.Name != null).Select(x => x.Name).Distinct().ToArray().ToList();
                            attributes.AddRange(att);
                        }
                    }
                }
                List<UnitConversionDetailsViewModel> unitConversionDetailsViewModels = new List<UnitConversionDetailsViewModel>();
                List<UnitConversion> unitConversions = await unitConversionRepository.GetAsync();
                foreach (UnitConversion item in unitConversions)
                {
                    UnitConversionDetailsViewModel unitConversionDetailsViewModel = new UnitConversionDetailsViewModel()
                    {
                        Id = item.Id,
                        UnitName = item.LeftAmount + unitRepository.Get(item.LeftUnitId).Name + " = " + item.RightAmount +
                        unitRepository.Get(item.RightUnitId).Name,
                        LeftUnitId = item.LeftUnitId
                    };
                    unitConversionDetailsViewModels.Add(unitConversionDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    products = inventoryProducts,
                    manufacturers = inventoryManufacturers,
                    updateData = inventoryProductItem,
                    categories = inventoryCategories,
                    lstUnitConversion = unitConversionDetailsViewModels,
                    attributes = attributes.Distinct().ToList(),
                    units = await unitRepository.GetAsync()
                };
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<InventoryProductItemDetailsViewModel> assignDataToProductItemViewModel(InventoryProductItem productItem)
        {
            InventoryProduct inventoryProduct = await inventoryProductRepository.GetAsync(productItem.ProductId);
            InventoryProductItemDetailsViewModel inventoryProductItemDetailsViewModel = new InventoryProductItemDetailsViewModel
            {
                Id = productItem.Id,
                CategoryId = productItem.CategoryId,
                InstituteId = productItem.InstituteId,
                CampusId = productItem.CampusId,
                BarCode = productItem.BarCode,
                IsSerialProduct = productItem.IsSerialProduct,
                ManufacturerId = productItem.ManufacturerId,
                ProductId = productItem.ProductId,
                InventoryProductItemNo = productItem.InventoryProductItemNo,
                ProductType = productItem.ProductType,
                Sku = productItem.Sku,
                UnitId = productItem.UnitId,
                UnitConversionId = productItem.UnitConversionId,
                IsDecimel = productItem.IsDecimel,
                ItemName = productItem.ItemName,
                ProductImage = productItem.ProductImage,
                Description = productItem.Description,
                Status = productItem.Status,
                ProductName = inventoryProductRepository.Get(productItem.ProductId).Name,
                ManufacturerName = inventoryManuRepository.Get(productItem.ManufacturerId).Name,
                Attributes = productItem.AttributeAndValue,
                UnitName = inventoryProduct.Unit,
                Measure = productItem.Measure,
                CategoryName = inventoryCategoryRepository.Get(inventoryProduct.CategoryId).Name,
                StatusName = Formater.GetEnumValueDescription<Status>(productItem.Status),
                MeasureWithUnit = unitRepository.Get(productItem.UnitId).Name,
                //MeasureWithUnit = (inventoryProduct.IsIntegerUnit ? ((int)productItem.Measure) : productItem.Measure) + inventoryProduct.Unit,
                IsIntegerUnit = inventoryProduct.IsIntegerUnit
            };
            return inventoryProductItemDetailsViewModel;
        }
        public string getAttributeString(string attribute)
        {
            string attr = String.Empty;
            if (attribute != null)
            {
                AttributeTypeViewModel attributeTypeView = JsonConvert.DeserializeObject<AttributeTypeViewModel>(attribute);
                if (attributeTypeView.Plan != null)
                {
                    attr += attributeTypeView.Plan;
                }
                else if (attributeTypeView.Selectable != null)
                {
                    foreach (AttributeViewModel item in attributeTypeView.Selectable)
                    {
                        attr += item.Name + " " + item.Value + ", ";
                    }
                }
                else
                {
                    foreach (AttributeViewModel item in attributeTypeView.Formated)
                    {
                        attr += item.Name + ", " + item.Value + ", ";
                    }
                }
            }
            return attr;
        }
        public async Task<ResponseMessage> SearchProductBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                List<InventoryProductItem> productItems = await inventoryProductItemRepository.GetAsync();
                productItems = productItems.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.ItemName != null && x.ItemName.ToLower().Contains(key));
                List<AddSelesItemViewModel> addSelesItemViewModels = new List<AddSelesItemViewModel>();
                foreach (InventoryProductItem item in productItems)
                {
                    AddSelesItemViewModel addSelesItemViewModel = new AddSelesItemViewModel()
                    {
                        Id = item.Id,
                        ItemName = item.ItemName,
                        UnitName = unitRepository.Get(item.UnitId).Name,
                        UnitId = item.UnitId,
                        Qty = 1,
                        Stock = await GetProductItemStockBlanace(token, item.Id),
                        ProductId = item.ProductId
                    };
                    List<UnitViewModel> unitViewModels = new List<UnitViewModel>();
                    List<UnitConversion> unitConversions = await unitConversionRepository.FilterListAsync(x => x.LeftUnitId == item.UnitId);
                    foreach (UnitConversion con in unitConversions)
                    {
                        UnitViewModel unitVM = new UnitViewModel()
                        {
                            Id = con.RightUnitId,
                            Name = unitRepository.Get(con.RightUnitId).Name
                        };
                        unitViewModels.Add(unitVM);
                    }
                    addSelesItemViewModel.Units = unitViewModels;
                    addSelesItemViewModels.Add(addSelesItemViewModel);
                }
                response.ResponseObj = new { productItems = addSelesItemViewModels };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<decimal> GetProductItemStockBlanace(UserAuthorization token, long itemId)
        {
            decimal stock = 0;
            if (itemId > 0)
            {
                List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.ProductItemId == itemId);

                List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.ProductItemId == itemId);

                List<SalesItem> salesItems = await salesItemRepository.FilterListAsync(x => x.ProductItemId == itemId);

                List<SalesReturnItem> salesReturnItems = await salesReturnItemRepository.FilterListAsync(x => x.ProductItemId == itemId);

                stock = purchaseItems.Sum(x => x.Qty) + salesReturnItems.Sum(x => x.Qty) - purchaseReturnItems.Sum(x => x.Qty) - salesItems.Sum(x => x.Qty);
            }
            return stock;
        }
    }
}
