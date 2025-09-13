using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class StocksBLL
    {
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<PurchaseReturnItem> purchaseReturnItemRepository;
        private readonly IRepository<SalesItem> salesItemRepository;
        private readonly IRepository<SalesReturnItem> salesReturnItemRepository;
        private readonly IRepository<InventoryManufacturer> inventoryManufacturerRepository;
        private readonly IRepository<InventoryProductItem> inventoryProductItemRepository;
        private readonly IRepository<InventoryPurchase> inventoryPurchaseRepository;
        private readonly IRepository<PurchaseReturn> purchaseReturnRepository;
        private readonly IRepository<InventoryCategory> inventoryCategoryRepository;
        private readonly IRepository<InventoryProduct> inventoryProductRepository;
        private readonly IRepository<SalesReturn> salesReturnRepository;
        private readonly IRepository<InventorySales> inventorySalesRepository;
        private readonly IRepository<Unit> unitRepository;

        public StocksBLL(IRepository<PurchaseItem> purchaseItemRepository, IRepository<PurchaseReturnItem> purchaseReturnItemRepository,
            IRepository<SalesItem> salesItemRepository, IRepository<SalesReturnItem> salesReturnItemRepository, IRepository<InventoryManufacturer>
            inventoryManufacturerRepository, IRepository<InventoryProductItem> inventoryProductItemRepository, IRepository<InventoryPurchase>
            inventoryPurchaseRepository, IRepository<PurchaseReturn> purchaseReturnRepository, IRepository<InventoryCategory> inventoryCategoryRepository,
            IRepository<InventoryProduct> inventoryProductRepository, IRepository<SalesReturn> salesReturnRepository, IRepository<InventorySales> inventorySalesRepository,
            IRepository<Unit> unitRepository)
        {
            this.purchaseItemRepository = purchaseItemRepository;
            this.purchaseReturnItemRepository = purchaseReturnItemRepository;
            this.salesItemRepository = salesItemRepository;
            this.salesReturnItemRepository = salesReturnItemRepository;
            this.inventoryManufacturerRepository = inventoryManufacturerRepository;
            this.inventoryProductItemRepository = inventoryProductItemRepository;
            this.inventoryPurchaseRepository = inventoryPurchaseRepository;
            this.purchaseReturnRepository = purchaseReturnRepository;
            this.inventoryCategoryRepository = inventoryCategoryRepository;
            this.inventoryProductRepository = inventoryProductRepository;
            this.salesReturnRepository = salesReturnRepository;
            this.inventorySalesRepository = inventorySalesRepository;
            this.unitRepository = unitRepository;
        }
        public async Task<ResponseMessage> GetProductItemStock(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<StockViewModel> stockViewModels = new List<StockViewModel>();
                List<InventoryProductItem> inventoryProductItems = await inventoryProductItemRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                if (inventoryProductItems.Count > 0)
                {
                    foreach (InventoryProductItem productItem in inventoryProductItems)
                    {
                        StockViewModel stockViewModel = new StockViewModel()
                        {
                            ProductItemId = productItem.Id,
                            StockNo = productItem.InventoryProductItemNo,
                            ItemName = inventoryManufacturerRepository.Get(productItem.ManufacturerId).Name + ", "
                            + inventoryCategoryRepository.Get(productItem.CategoryId).Name + ", " +
                            inventoryProductRepository.Get(productItem.ProductId).Name,
                            UnitName = unitRepository.Get(productItem.UnitId).Name,
                            Status = productItem.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(productItem.Status)
                        };
                        List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        List<SalesItem> salesItems = await salesItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        List<SalesReturnItem> salesReturnItems = await salesReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        stockViewModel.Stock = purchaseItems.Sum(x => x.Qty) + salesReturnItems.Sum(x => x.Qty)
                            - purchaseReturnItems.Sum(x => x.Qty) - salesItems.Sum(x => x.Qty);
                        stockViewModels.Add(stockViewModel);
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! There is no product item...";
                }
                response.ResponseObj = stockViewModels;
            }
            catch (Exception e)
            {
                response.Message = "Failed to get product item stock! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetProductItemStockStatement(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var setting = new { personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime searchKeyFromDate = searchKey.formDate.Date;
                DateTime searchKeyToDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;
                InventoryProductItem productItem = await inventoryProductItemRepository.GetAsync(personId);
                if (productItem != null)
                {
                    List<StockStatementViewModel> stockStatementViewModels = new List<StockStatementViewModel>();

                    List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                    List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                    List<SalesItem> salesItems = await salesItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                    List<SalesReturnItem> salesReturnItems = await salesReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                    foreach (PurchaseItem purchaseItem in purchaseItems)
                    {
                        InventoryPurchase inventoryPurchase = await inventoryPurchaseRepository.GetAsync(purchaseItem.PurchaseId);
                        if (inventoryPurchase != null)
                        {
                            StockStatementViewModel statement = new StockStatementViewModel
                            {
                                Id = inventoryPurchase.Id,
                                StockNo = inventoryPurchase.InventoryPurchaseNo,
                                Date = inventoryPurchase.PurchaseDate,
                                DateString = Formater.FormatDateddMMyyyy(inventoryPurchase.PurchaseDate),
                                StockIn = purchaseItem.Qty,
                                Description = "Purchase with Id ",
                                Status = Formater.GetEnumValueDescription<PurchaseStatus>(inventoryPurchase.Status),
                                Type = (byte)StockStatementDataType.PurchaseItem
                            };
                            stockStatementViewModels.Add(statement);
                        }                        
                    }
                    foreach (PurchaseReturnItem purchaseReturnItem in purchaseReturnItems)
                    {
                        PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(purchaseReturnItem.PurchaseReturnId);
                        if(purchaseReturn != null)
                        {
                            StockStatementViewModel statement = new StockStatementViewModel
                            {
                                Id = purchaseReturn.Id,
                                StockNo = purchaseReturn.PurchaseReturnNo,
                                Date = purchaseReturn.ReturnDate,
                                DateString = Formater.FormatDateddMMyyyy(purchaseReturn.ReturnDate),
                                StockOut = purchaseReturnItem.Qty,
                                Description = "Purchae return with Id ",
                                Status = Formater.GetEnumValueDescription<Status>(purchaseReturn.Status),
                                Type = (byte)StockStatementDataType.PurchaeReturnItem
                            };
                            stockStatementViewModels.Add(statement);
                        }                        
                    }
                    foreach (SalesItem salesItem in salesItems)
                    {

                        InventorySales inventorySales = await inventorySalesRepository.GetAsync(salesItem.SalesId);
                        if(inventorySales != null)
                        {
                            StockStatementViewModel statement = new StockStatementViewModel
                            {
                                Id = inventorySales.Id,
                                StockNo = inventorySales.InventorySalesNo,
                                Date = inventorySales.SalesDate,
                                DateString = Formater.FormatDateddMMyyyy(inventorySales.SalesDate),
                                StockOut = salesItem.Qty,
                                Description = "Sales with Id ",
                                Status = Formater.GetEnumValueDescription<SalesStatus>(inventorySales.Status),
                                Type = (byte)StockStatementDataType.SalesItem
                            };
                            stockStatementViewModels.Add(statement);
                        }                        
                    }
                    foreach (SalesReturnItem salesReturnItem in salesReturnItems)
                    {
                        SalesReturn salesReturn = await salesReturnRepository.GetAsync(salesReturnItem.SalesReturnId);
                        if(salesReturn != null)
                        {
                            StockStatementViewModel statement = new StockStatementViewModel
                            {
                                Id = salesReturn.Id,
                                StockNo = salesReturn.SalesReturnNo,
                                Date = salesReturn.ReturnDate,
                                DateString = Formater.FormatDateddMMyyyy(salesReturn.ReturnDate),
                                StockOut = salesReturnItem.Qty,
                                Description = "Sales return with Id ",
                                Status = Formater.GetEnumValueDescription<Status>(salesReturn.Status),
                                Type = (byte)StockStatementDataType.SalesReturnItem
                            };
                            stockStatementViewModels.Add(statement);
                        }                        
                    }
                    var returnableData = stockStatementViewModels.Where(x => x.Date.Date.AddDays(1) > searchKeyFromDate
                    && x.Date.Date <= searchKey.toDate).ToList();
                    var previousData = stockStatementViewModels.Where(x => x.Date.Date < searchKeyFromDate)
                        .OrderBy(x => x.Date).ToList();
                    if (previousData.Count > 0)
                    {
                        decimal previousQtyInTotal = previousData.Sum(x => x.StockIn);
                        decimal previousQtyOutTotal = previousData.Sum(x => x.StockOut);
                        StockStatementViewModel previousRecord = new StockStatementViewModel();
                        previousRecord.Description = "B/F";
                        previousRecord.DateString = Formater.FormatDateddMMyyyy(searchKeyFromDate.AddDays(-1));
                        previousRecord.HasPreviousRecord = true;
                        previousRecord.Date = previousData.LastOrDefault().Date.AddDays(-1);
                        if (previousQtyInTotal > previousQtyOutTotal)
                        {
                            previousRecord.StockIn = previousQtyInTotal - previousQtyOutTotal;
                            previousRecord.Balance = 0;
                        }
                        else
                        {
                            previousRecord.StockOut = previousQtyOutTotal - previousQtyInTotal;
                            previousRecord.Balance = previousQtyOutTotal - previousQtyInTotal;
                        }
                        returnableData.Add(previousRecord);
                    }
                    List<StockStatementViewModel> result = new List<StockStatementViewModel>();
                    returnableData = returnableData.OrderBy(x => x.Date).ToList();
                    if (returnableData.Count > 0)
                    {
                        foreach (var item in RunningTotal(returnableData))
                        {
                            result.Add(item);
                        }
                    }
                    StockStatementViewModel totalRecord = new StockStatementViewModel()
                    {
                        Description = "Total",
                        Balance = result.Sum(x => x.StockIn) - result.Sum(x => x.StockOut),
                        StockIn = result.Sum(x => x.StockIn),
                        StockOut = result.Sum(x => x.StockOut)
                    };
                    result.Add(totalRecord);
                    StockStatementDetailsViewModel stockStatementDetailsViewModel = new StockStatementDetailsViewModel()
                    {
                        ProductName = inventoryProductRepository.Get(productItem.ProductId).Name,
                        CategoryName = inventoryCategoryRepository.Get(productItem.CategoryId).Name,
                        ManufacturerName = inventoryManufacturerRepository.Get(productItem.ManufacturerId).Name,
                        ProductTypeName = Formater.GetEnumValueDescription<ProductType>(productItem.ProductType),
                        BarCode = productItem.BarCode,
                        Sku = productItem.Sku,
                        StockStatements = result
                    };
                    response.ResponseObj = stockStatementDetailsViewModel;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! there is no product item...";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to get product item stock! Please try again...";
            }
            return response;
        }
        public IEnumerable<StockStatementViewModel> RunningTotal(List<StockStatementViewModel>
            stockStatementViewModels)
        {
            decimal runningTotal = 0;
            foreach (var stockStatementViewModel in stockStatementViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((stockStatementViewModel.StockIn - stockStatementViewModel.StockOut));
                stockStatementViewModel.Balance = runningTotal;
                yield return stockStatementViewModel;
            }
        }
        public async Task<decimal> GetProductItemStockBlanace(long itemId, UserAuthorization token, string accessToken)
        {
            try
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
            catch (Exception e)
            {

            }
            return 0;
        }
    }
}
