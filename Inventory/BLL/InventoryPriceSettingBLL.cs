using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryPriceSettingBLL
    {
        private readonly IRepository<InventoryPriceSetting> inventoryPriceSettingRepository;
        private readonly IRepository<InventoryProductItem> proItemrepository;
        private readonly IRepository<InventoryProduct> inventoryProductRepository;
        private readonly IRepository<InventoryCategory> catRepository;
        private readonly IRepository<InventoryManufacturer> manuRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<PriceType> priceTypeRepository;
        private readonly InventoryProductItemBLL inventoryProductItemBLL;

        public InventoryPriceSettingBLL(IRepository<InventoryPriceSetting> inventoryPriceSettingRepository, IRepository<InventoryProductItem> proItemrepository,
            IRepository<InventoryProduct> inventoryProductRepository, IRepository<InventoryCategory> catRepository, IRepository<InventoryManufacturer> manuRepository,
            IRepository<Unit> unitRepository, IRepository<PurchaseItem> purchaseItemRepository,
            IRepository<PriceType> priceTypeRepository, InventoryProductItemBLL inventoryProductItemBLL)
        {
            this.inventoryPriceSettingRepository = inventoryPriceSettingRepository;
            this.proItemrepository = proItemrepository;
            this.inventoryProductRepository = inventoryProductRepository;
            this.catRepository = catRepository;
            this.manuRepository = manuRepository;
            this.unitRepository = unitRepository;
            this.purchaseItemRepository = purchaseItemRepository;
            this.priceTypeRepository = priceTypeRepository;
            this.inventoryProductItemBLL = inventoryProductItemBLL;
        }
        public async Task<ResponseMessage> AddPriceSetting(PriceSettingViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryPriceSetting>(await inventoryPriceSettingRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryPriceSetting inventoryPriceSetting = new InventoryPriceSetting
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    InventoryPriceSettingNo = codeAndId.No,
                    ProductItemId = model.ProductItemId,
                    PriceDetails = JsonConvert.SerializeObject(model.PriceDetails),
                    Status = (byte)Status.Active
                };
                (inventoryPriceSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPriceSetting>("Create", inventoryPriceSetting, token);
                InventoryPriceSetting result = await inventoryPriceSettingRepository.AddAsync(inventoryPriceSetting);
                if (result != null)
                {
                    response.ResponseObj = assignDataToPriceSettingViewModel(result);
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdatePriceSetting(PriceSettingViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryPriceSetting inventoryPriceSetting = await inventoryPriceSettingRepository.GetAsync(model.Id);
                InventoryPriceSetting oldPriceSetting = HistoryDetector.CloneObject<InventoryPriceSetting>(inventoryPriceSetting);
                if (inventoryPriceSetting != null)
                {
                    bool isChanges = false;

                    inventoryPriceSetting.PriceDetails = JsonConvert.SerializeObject(model.PriceDetails);

                    HistoryDetector.ObjectChangeDetector<InventoryPriceSetting>(oldPriceSetting, inventoryPriceSetting, token, out isChanges);
                    if (isChanges == true)
                    {
                        InventoryPriceSetting result = await inventoryPriceSettingRepository.UpdateAsync(inventoryPriceSetting);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToPriceSettingViewModel(result);
                        }
                    }

                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryPriceSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryPriceSetting inventoryPriceSetting = await inventoryPriceSettingRepository.GetAsync(id);
                    if (inventoryPriceSetting != null && DataController.IsReturnable(inventoryPriceSetting, token))
                    {
                        PriceSettingDetailsViewModel priceSettingViewModel = new PriceSettingDetailsViewModel
                        {
                            Id = inventoryPriceSetting.Id,
                            InstituteId = inventoryPriceSetting.InstituteId,
                            CampusId = inventoryPriceSetting.CampusId,
                            InventoryPriceSettingNo = inventoryPriceSetting.InventoryPriceSettingNo,
                            ProductItemId = inventoryPriceSetting.ProductItemId,
                            Status = inventoryPriceSetting.Status,
                            PriceDetails = JsonConvert.DeserializeObject<List<PriceDetailsViewModel>>(inventoryPriceSetting.PriceDetails),
                        };
                        InventoryProductItem productItem = await proItemrepository.GetAsync(inventoryPriceSetting.ProductItemId);
                        PriceSettingAddDataViewModel priceSettingAddDataViewModel = new PriceSettingAddDataViewModel()
                        {
                            Id = productItem.Id,
                            ItemName = productItem.ItemName,
                            PriceTypes = await priceTypeRepository.GetAsync()
                        };
                        priceSettingViewModel.PriceTypes = priceSettingAddDataViewModel;
                        response.ResponseObj = priceSettingViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryPriceSetting> inventoryPriceSettings = await DataController.GetDataList<InventoryPriceSetting>(token);
                    if (inventoryPriceSettings.Count > 0)
                    {
                        List<PriceSettingViewModel> priceSettingViewModels = new List<PriceSettingViewModel>();
                        if (inventoryPriceSettings != null)
                        {
                            foreach (InventoryPriceSetting inventoryPriceSetting in inventoryPriceSettings)
                            {
                                priceSettingViewModels.Add(assignDataToPriceSettingViewModel(inventoryPriceSetting));
                            }
                            response.ResponseObj = priceSettingViewModels;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Inventory Sales";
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
        public async Task<ResponseMessage> DeletePriceSetting(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryPriceSetting inventoryPriceSetting = await inventoryPriceSettingRepository.GetAsync(id);
                    if (inventoryPriceSetting != null)
                    {
                        InventoryPriceSetting result = await inventoryPriceSettingRepository.DeleteAsync(inventoryPriceSetting);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToPriceSettingViewModel(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                InventoryPriceSetting inventoryPriceSetting = await inventoryPriceSettingRepository.GetAsync(id);
                if (inventoryPriceSetting != null)
                {
                    PriceSettingDetailsViewModel priceSettingDetailsViewModel = new PriceSettingDetailsViewModel()
                    {
                        Id = inventoryPriceSetting.Id,
                        InstituteId = inventoryPriceSetting.InstituteId,
                        CampusId = inventoryPriceSetting.CampusId,
                        InventoryPriceSettingNo = inventoryPriceSetting.InventoryPriceSettingNo,
                        ProductItemName = GetProductItemName(inventoryPriceSetting.ProductItemId),
                        Status = inventoryPriceSetting.Status,
                        StatusName = Formater.GetEnumValueDescription<Status>(inventoryPriceSetting.Status),
                        ActionHistory = await HistoryDetector.GetHistory(inventoryPriceSetting.ActionHistory, accessToken)
                    };
                    List<PriceWithPriceTypeViewModel> priceWithPriceTypeViewModels = new List<PriceWithPriceTypeViewModel>();
                    List<PriceDetailsViewModel> priceDetailsViewModels = JsonConvert.DeserializeObject<List<PriceDetailsViewModel>>(inventoryPriceSetting.PriceDetails);
                    List<PriceType> priceTypes = await priceTypeRepository.GetAsync();
                    foreach (PriceType type in priceTypes)
                    {
                        PriceWithPriceTypeViewModel priceWithPriceTypeViewModel = new PriceWithPriceTypeViewModel()
                        {
                            Id = type.Id,
                            Name = type.Name
                        };
                        PriceDetailsViewModel detailsViewModel = priceDetailsViewModels.Where(x => x.PriceTypeId == type.Id).FirstOrDefault();
                        if (detailsViewModel.IsPercentage == true)
                        {
                            priceWithPriceTypeViewModel.Price = detailsViewModel.PurchasePrice + (detailsViewModel.PurchasePrice * detailsViewModel.SalesPrice / 100);
                        }
                        else
                        {
                            priceWithPriceTypeViewModel.Price = detailsViewModel.SalesPrice;
                        }
                        priceWithPriceTypeViewModels.Add(priceWithPriceTypeViewModel);
                    }
                    priceSettingDetailsViewModel.PriceWithPriceType = priceWithPriceTypeViewModels;
                    response.ResponseObj = priceSettingDetailsViewModel;
                }

            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<InventoryPriceSetting> inventoryPriceSettings, long count) = await TableDataProvider.GetTableData2<InventoryPriceSetting>(request.Content, token);
                List<PriceSettingDetailsViewModel> priceSettingDetailsViewModels = new List<PriceSettingDetailsViewModel>();
                List<PriceType> priceTypes = await priceTypeRepository.GetAsync();

                foreach (InventoryPriceSetting inventoryPriceSetting in inventoryPriceSettings)
                {
                    List<PriceDetailsViewModel> priceDetailsViewModel = JsonConvert.DeserializeObject<List<PriceDetailsViewModel>>(inventoryPriceSetting.PriceDetails);
                    List<PriceWithPriceTypeViewModel> priceWithPriceTypeViewModels = new List<PriceWithPriceTypeViewModel>();
                    PriceSettingDetailsViewModel priceSettingViewModel = new PriceSettingDetailsViewModel
                    {
                        Id = inventoryPriceSetting.Id,
                        InventoryPriceSettingNo = inventoryPriceSetting.InventoryPriceSettingNo,
                        Status = inventoryPriceSetting.Status,
                        ProductItemName = GetProductItemName(inventoryPriceSetting.ProductItemId),
                        StatusName = Formater.GetEnumValueDescription<Status>(inventoryPriceSetting.Status),
                        DefaultTypeId = 1,
                    };
                    foreach (PriceType type in priceTypes)
                    {
                        PriceDetailsViewModel model = priceDetailsViewModel.Find(x => x.PriceTypeId == type.Id);
                        PriceWithPriceTypeViewModel priceWithPriceTypeViewModel = new PriceWithPriceTypeViewModel
                        {
                            Id = type.Id,
                            Name = type.Name,
                            Price = model.IsPercentage == false ? model.SalesPrice : model.PurchasePrice + (model.PurchasePrice * model.SalesPrice) / 100,
                        };
                        priceWithPriceTypeViewModels.Add(priceWithPriceTypeViewModel);
                    }
                    priceSettingViewModel.PriceWithPriceType = priceWithPriceTypeViewModels;
                    priceSettingDetailsViewModels.Add(priceSettingViewModel);
                }
                response.ResponseObj = new
                {
                    data = priceSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryPriceSetting>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public PriceSettingDetailsViewModel assignDataToPriceSettingViewModel(InventoryPriceSetting inventoryPriceSetting)
        {
            PriceSettingDetailsViewModel priceSettingViewModel = new PriceSettingDetailsViewModel
            {
                Id = inventoryPriceSetting.Id,
                InstituteId = inventoryPriceSetting.InstituteId,
                CampusId = inventoryPriceSetting.CampusId,
                InventoryPriceSettingNo = inventoryPriceSetting.InventoryPriceSettingNo,
                ProductItemId = inventoryPriceSetting.ProductItemId,
                Status = inventoryPriceSetting.Status,
                ProductItemName = GetProductItemName(inventoryPriceSetting.ProductItemId),
                StatusName = Formater.GetEnumValueDescription<Status>(inventoryPriceSetting.Status)
            };
            return priceSettingViewModel;
        }
        public string GetProductItemName(object itemId)
        {
            var productId = proItemrepository.Get(itemId).ProductId;
            var productName = inventoryProductRepository.Get(productId).Name;

            //var categoryId = proItemrepository.Get(itemId).CategoryId;
            //var categoryName = catRepository.Get(categoryId).Name;

            var unitId = proItemrepository.Get(itemId).UnitId;
            var unitName = unitRepository.Get(unitId).Name;

            var manufacturerId = proItemrepository.Get(itemId).ManufacturerId;
            var manufacturerName = manuRepository.Get(manufacturerId).Name;

            return manufacturerName + ", " + productName + ", " + unitName;
        }
        public async Task<ResponseMessage> SearchProductItemBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                List<InventoryProductItem> productItems = await proItemrepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.ItemName != null);
                productItems = productItems.FindAll(x => x.ItemName.ToLower().Contains(key));
                List<PriceSettingAddDataViewModel> priceSettingAddDataViewModels = new List<PriceSettingAddDataViewModel>();
                foreach (InventoryProductItem item in productItems)
                {
                    InventoryPriceSetting inventoryPriceSetting = await inventoryPriceSettingRepository.FilterOneAsync(x => x.ProductItemId == item.Id);
                    PriceSettingAddDataViewModel priceSettingAddDataViewModel = new PriceSettingAddDataViewModel()
                    {
                        Id = item.Id,
                        ItemName = item.ItemName,
                        PriceTypes = await priceTypeRepository.GetAsync(),
                        HasPriceSetting = inventoryPriceSetting == null ? false : true
                    };
                    priceSettingAddDataViewModels.Add(priceSettingAddDataViewModel);
                }
                response.ResponseObj = new { productItems = priceSettingAddDataViewModels };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GeneratePurchasePrice(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                var setting = new { productItemId = 0, isAvgOfLastLot = false };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long itemId = searchKey.productItemId;
                decimal purchasePrice = 0;
                if (searchKey.isAvgOfLastLot == true)
                {
                    PurchaseItem selectedItem = await purchaseItemRepository.FilterOneAsync(x => x.ProductItemId == itemId);
                    purchasePrice = selectedItem.TotalPrice / selectedItem.Qty;

                }
                else
                {
                    List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.ProductItemId == itemId);

                    decimal stock = await inventoryProductItemBLL.GetProductItemStockBlanace(token, itemId);
                    decimal itemQty = 0;
                    List<PurchaseItem> remainingPurchseItems = new List<PurchaseItem>();
                    foreach (PurchaseItem item in purchaseItems)
                    {
                        itemQty += item.Qty;
                        if (itemQty > stock)
                        {
                            remainingPurchseItems.Add(item);
                        }
                        else if (itemQty <= stock)
                        {
                            remainingPurchseItems.Add(item);
                        }
                    }
                    if (itemQty == stock)
                    {
                        purchasePrice = remainingPurchseItems.Sum(x => x.TotalPrice) / remainingPurchseItems.Sum(x => x.Qty);
                    }
                    else
                    {
                        PurchaseItem lastLot = remainingPurchseItems.LastOrDefault();
                        decimal lastLotRate = lastLot.TotalPrice / lastLot.Qty;
                        decimal extraQty = stock - lastLot.Qty;
                        purchasePrice = (remainingPurchseItems.Sum(x => x.TotalPrice) - lastLotRate * extraQty) / (remainingPurchseItems.Sum(x => x.Qty) - extraQty);
                    }
                }
                response.ResponseObj = Math.Round(purchasePrice, 2);
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
