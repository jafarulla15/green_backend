using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Warehouses.BLL
{
    public class StocksBLL
    {
        public async Task<ResponseMessage> GetProductItemStock(ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<StockViewModel> stockViewModels = new List<StockViewModel>();
                StockGenerateDataViewModel modelData = await ApiHelper.ApiPostAsync<StockGenerateDataViewModel>("", "InventoryCommonOperation/getWarehouseData", accessToken);
                if (modelData.ProductItems.Count > 0)
                {
                    foreach (InventoryProductItem productItem in modelData.ProductItems)
                    {
                        StockViewModel stockViewModel = new StockViewModel()
                        {
                            ProductItemId = productItem.Id,
                            StockNo = productItem.InventoryProductItemNo,
                            ItemName = modelData.Manufacturers.Find(x => x.Id == productItem.ManufacturerId).Name + ", "
                            + modelData.Categories.Find(x => x.Id == productItem.CategoryId).Name + ", " +
                            modelData.Products.Find(x => x.Id == productItem.ProductId).Name,
                            UnitName = modelData.Units.Find(x => x.Id == productItem.UnitId).Name,
                            Status = productItem.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(productItem.Status)
                        };
                        //List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        //List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        //List<SalesItem> salesItems = await salesItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        //List<SalesReturnItem> salesReturnItems = await salesReturnItemRepository.FilterListAsync(x => x.ProductItemId == productItem.Id);

                        stockViewModel.Stock = modelData.PurchaseItems.Sum(x => x.Qty) + modelData.SalesReturnItems.Sum(x => x.Qty)
                            - modelData.PurchaseReturnItems.Sum(x => x.Qty) - modelData.SalesItems.Sum(x => x.Qty);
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
                StockGenerateDataViewModel modelData = await ApiHelper.ApiPostAsync<StockGenerateDataViewModel>("", "InventoryCommonOperation/getWarehouseData", accessToken);
                InventoryProductItem productItem = modelData.ProductItems.Find(x => x.Id == personId);
                if (productItem != null)
                {
                    List<StockStatementViewModel> stockStatementViewModels = new List<StockStatementViewModel>();

                    List<PurchaseItem> purchaseItems = modelData.PurchaseItems.FindAll(x => x.ProductItemId == productItem.Id);

                    List<PurchaseReturnItem> purchaseReturnItems = modelData.PurchaseReturnItems.FindAll(x => x.ProductItemId == productItem.Id);

                    List<SalesItem> salesItems = modelData.SalesItems.FindAll(x => x.ProductItemId == productItem.Id);

                    List<SalesReturnItem> salesReturnItems = modelData.SalesReturnItems.FindAll(x => x.ProductItemId == productItem.Id);

                    foreach (PurchaseItem purchaseItem in purchaseItems)
                    {
                        InventoryPurchase WarehousePurchase = modelData.Purchases.Find(x => x.Id == purchaseItem.PurchaseId);
                        StockStatementViewModel statement = new StockStatementViewModel
                        {
                            Id = WarehousePurchase.Id,
                            StockNo = WarehousePurchase.InventoryPurchaseNo,
                            Date = WarehousePurchase.PurchaseDate,
                            DateString = Formater.FormatDateddMMyyyy(WarehousePurchase.PurchaseDate),
                            StockIn = purchaseItem.Qty,
                            Description = "Purchase with Id ",
                            Status = Formater.GetEnumValueDescription<PurchaseStatus>(WarehousePurchase.Status),
                            Type = (byte)StockStatementDataType.PurchaseItem
                        };
                        stockStatementViewModels.Add(statement);
                    }
                    foreach (PurchaseReturnItem purchaseReturnItem in purchaseReturnItems)
                    {
                        PurchaseReturn purchaseReturn = modelData.PurchaseReturns.Find(x => x.Id == purchaseReturnItem.PurchaseReturnId);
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
                    foreach (SalesItem salesItem in salesItems)
                    {

                        InventorySales inventorySales = modelData.Sales.Find(x => x.Id == salesItem.SalesId);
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
                    foreach (SalesReturnItem salesReturnItem in salesReturnItems)
                    {
                        SalesReturn salesReturn = modelData.SalesReturns.Find(x => x.Id == salesReturnItem.SalesReturnId);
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
                        ProductName = modelData.Products.Find(x => x.Id == productItem.ProductId).Name,
                        CategoryName = modelData.Categories.Find(x => x.Id == productItem.CategoryId).Name,
                        ManufacturerName = modelData.Manufacturers.Find(x => x.Id == productItem.ManufacturerId).Name,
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
                    StockGenerateDataViewModel modelData = await ApiHelper.ApiPostAsync<StockGenerateDataViewModel>("", "InventoryCommonOperation/getWarehouseData", accessToken);
                    List<PurchaseItem> purchaseItems = modelData.PurchaseItems.FindAll(x => x.ProductItemId == itemId);

                    List<PurchaseReturnItem> purchaseReturnItems = modelData.PurchaseReturnItems.FindAll(x => x.ProductItemId == itemId);

                    List<SalesItem> salesItems = modelData.SalesItems.FindAll(x => x.ProductItemId == itemId);

                    List<SalesReturnItem> salesReturnItems = modelData.SalesReturnItems.FindAll(x => x.ProductItemId == itemId);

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
