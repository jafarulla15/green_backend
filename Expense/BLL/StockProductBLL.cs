using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.Common;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class StockProductBLL
    {
        private readonly IRepository<StockProduct> diningStockProductRepository;
        AuditLog auditLog = new AuditLog();
        public StockProductBLL(IRepository<StockProduct> diningStockProductRepository)
        {
            this.diningStockProductRepository = diningStockProductRepository;
        }
        public async Task<ResponseMessage> CreateStockProduct(DiningStockProductViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StockProduct>
                    (await diningStockProductRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                StockProduct stockProduct = new StockProduct();
                stockProduct.Id = codeAndId.Id + 1;
                stockProduct.InstituteId = token.InstituteID;
                stockProduct.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                stockProduct.StockProductNo = codeAndId.No;
                stockProduct.ProductName = model.ProductName;
                stockProduct.Brand = model.Brand;
                stockProduct.AttributeAndValue = model.AttributeAndValue;
                stockProduct.Unit = model.Unit;
                stockProduct.StockProductType = model.StockProductType;
                stockProduct.Status = (byte)Status.Active;
                HistoryDetector.DetectChangesOnRowAction<StockProduct>("Create", stockProduct, token);
                StockProduct result = await diningStockProductRepository.AddAsync(stockProduct);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Stock Product:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Product Created Successfully With ID: " + result.StockProductNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Product! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateStockProduct(DiningStockProductViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                StockProduct stockProduct = await diningStockProductRepository.GetAsync((long)model.Id);
                StockProduct oldStockProduct = HistoryDetector.CloneObject<StockProduct>(stockProduct);
                if (stockProduct != null)
                {
                    bool isChanges = false;
                    stockProduct.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    stockProduct.ProductName = model.ProductName;
                    stockProduct.Brand = model.Brand;
                    stockProduct.AttributeAndValue = model.AttributeAndValue;
                    stockProduct.Unit = model.Unit;

                    HistoryDetector.ObjectChangeDetector<StockProduct>(oldStockProduct, stockProduct, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        StockProduct result = await diningStockProductRepository.UpdateAsync(stockProduct);
                        auditLog.Result = "Success";
                        response.ResponseObj = result;
                        response.Message = AppHelper.GetResponseMessage<StockProduct>(model.ActionName) + " With ID: " + result.StockProductNo;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.ProductNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteStockProduct(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    StockProduct stockProduct = await diningStockProductRepository.GetAsync(id);
                    if (stockProduct != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<StockProduct>
                            (stockProduct, "ItemName", "ProductId", "ProductName"))
                        {
                            await diningStockProductRepository.DeleteAsync(stockProduct);
                            response.Message = "Stock Product Deleted Successfully with id: " + stockProduct.StockProductNo;
                            auditLog.Action = "Stock Product:Delete record with id " + stockProduct.Id;
                            auditLog.Result = "Success";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = stockProduct;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Product";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> searchStockProductForTable(ResponseMessage response, UserAuthorization token, RequestMessage request)
        {
            try
            {
                var setting = new { productTypeId = 0, tableDataOptions = new TableDataOptions() };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                byte productTypeId = (byte)searchKey.productTypeId;
                string data = JsonConvert.SerializeObject(searchKey.tableDataOptions);
                if (productTypeId <= 0)
                {
                    throw new InvalidOperationException();
                }
                (List<StockProduct> stockProducts, long count) = await TableDataProvider.GetTableData2<StockProduct>(data, token,
                    x => x.StockProductType == productTypeId);
                List<DiningStockProductDetailsViewModel> diningStockProductDetailsViewModels =
                    new List<DiningStockProductDetailsViewModel>();

                if (stockProducts.Count > 0)
                {
                    foreach (StockProduct stockProduct in stockProducts)
                    {
                        DiningStockProductDetailsViewModel diningStockProductDetailsViewModel = new DiningStockProductDetailsViewModel
                        {
                            Id = stockProduct.Id,
                            ProductNo = stockProduct.StockProductNo,
                            ProductName = stockProduct.ProductName,
                            Brand = stockProduct.Brand,
                            Unit = stockProduct.Unit,
                            InstituteId = stockProduct.InstituteId,
                            CampusId = stockProduct.CampusId,
                            StockProductType = stockProduct.StockProductType,
                            Status = stockProduct.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(stockProduct.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(stockProduct, "ItemName", "ProductId",
                                "ProductName")
                        };
                        diningStockProductDetailsViewModels.Add(diningStockProductDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = diningStockProductDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValueForSpecificEnum<Status, StockProduct>
                        (request.Content, "Status", token, productTypeId, "StockProductType"),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStockProduct(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { id = 0, type = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long id = searchKey.id;
                if (id > 0)
                {
                    StockProduct stockProduct = await diningStockProductRepository.GetAsync(id);
                    if (stockProduct != null && DataController.IsReturnable(stockProduct, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockProduct;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StockProduct> stockProducts = await DataController.GetDataList<StockProduct>(token);
                    stockProducts = stockProducts.Where(x => x.StockProductType == searchKey.type).ToList();
                    if (stockProducts != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = stockProducts;
                    }
                    else
                    {
                        response.Message = "Not found any Product";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    StockProduct stockProduct = await diningStockProductRepository.GetAsync(id);

                    if (stockProduct != null && DataController.IsReturnable(stockProduct, token))
                    {
                        DiningStockProductDetailsViewModel diningStockProductDetailsViewModel = new DiningStockProductDetailsViewModel
                        {
                            Id = stockProduct.Id,
                            InstituteId = stockProduct.InstituteId,
                            CampusId = stockProduct.CampusId,
                            ProductNo = stockProduct.StockProductNo,
                            ProductName = stockProduct.ProductName,
                            Brand = stockProduct.Brand,
                            AttributeAndValue = stockProduct.AttributeAndValue,
                            Unit = stockProduct.Unit,
                            ActionHistory = await HistoryDetector.GetHistory(stockProduct.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(stockProduct.Status)
                        };
                        response.ResponseObj = diningStockProductDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Stock Product";
                }
                auditLog.Result = "Success";
                auditLog.Action = "StockProduct:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
    }
}
