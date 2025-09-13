using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Expense.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Expense.BLL
{
    public class PurchaseGoodsBLL
    {
        private readonly IRepository<PurchaseGood> purchaseGoodRepository;
        private readonly IRepository<PurchasedGoodsDetails> purchaseGoodDetailsRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<StockProduct> stockProductRepository;
        AuditLog auditLog = new AuditLog();        
        public PurchaseGoodsBLL(IRepository<PurchaseGood> purchaseGoodRepository, IRepository<ExpenseHead> expenseHeadRepository,
            IRepository<PurchasedGoodsDetails> purchaseGoodDetailsRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<StockProduct> stockProductRepository)
        {
            this.purchaseGoodRepository = purchaseGoodRepository;
            this.purchaseGoodDetailsRepository = purchaseGoodDetailsRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.stockProductRepository = stockProductRepository;
        }
        public async Task<ResponseMessage> CreatePurchaseGoods(RequestMessage requestObject,
           UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<PurchasedGoodsDetails>
                    (await purchaseGoodDetailsRepository.GetAsync()));
                PurchaseGoodsViewModel model = JsonConvert.DeserializeObject<PurchaseGoodsViewModel>
                    (requestObject.Content);
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<PurchaseGood>
                    (await purchaseGoodRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                PurchaseGood purchaseGoods = new PurchaseGood();
                purchaseGoods.Id = codeAndId.Id + 1;
                purchaseGoods.InstituteId = token.InstituteID;
                purchaseGoods.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                purchaseGoods.PurchaseGoodNo = codeAndId.No;
                purchaseGoods.ItemQty = model.Qty;
                purchaseGoods.Unit = model.Unit;
                purchaseGoods.Note = model.Note;
                purchaseGoods.Amount = model.Amount;
                purchaseGoods.ExpenseHeadId = model.ExpenseHeadId;
                purchaseGoods.PurchaseDate = AppHelper.GetDateWithTimeSpan(model.PurchaseDate);
                purchaseGoods.Status = (byte)ExpenseVoucherStatus.Created;

                List<PurchasedGoodsDetails> lstPurchasedGoodsDetails = new List<PurchasedGoodsDetails>();
                foreach (ProductInfo productInfo in model.ProductInfo)
                {
                    PurchasedGoodsDetails purchasedGoodsDetails = new PurchasedGoodsDetails()
                    {
                        Id = detailsId + 1,
                        PurchasedGoodsId = purchaseGoods.Id,
                        SerialNo = productInfo.SerialNo,
                        Sku = productInfo.Sku,
                        Status = 1,
                        ProductRate = model.ProductRate,
                        ProductId = model.ProductId,
                        StabilityFromDate = model.StabilityFromDate,
                        StabilityToDate = model.StabilityToDate
                    };
                    detailsId++;
                    lstPurchasedGoodsDetails.Add(purchasedGoodsDetails);
                }
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    HistoryDetector.DetectChangesOnRowAction<PurchaseGood>("Create", purchaseGoods, token);
                    PurchaseGood result = await purchaseGoodRepository.AddAsync(purchaseGoods);
                    var detailsResult = await purchaseGoodDetailsRepository.AddRangeAsync(lstPurchasedGoodsDetails);
                    if (result != null && detailsResult.Count > 0)
                    {
                        transaction.Complete();
                        response.ResponseObj = result;
                        auditLog.Action = "Purchase Goods:Create record with id " + result.Id;
                        auditLog.Result = "Success";
                        response.Message = "Purchase Goods Created Successfully With ID: " +
                            result.PurchaseGoodNo;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Purchase Goods! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeletePurchaseGoods(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    PurchaseGood purchaseGoods = await purchaseGoodRepository.GetAsync(id);
                    if (purchaseGoods != null && purchaseGoods.VoucherId == null)
                    {
                        PurchaseGood result = await purchaseGoodRepository.DeleteAsync(purchaseGoods);
                        List<PurchasedGoodsDetails> lstPurchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterListAsync(x => x.PurchasedGoodsId == result.Id);
                        if (lstPurchasedGoodsDetails.Count > 0)
                        {
                            await purchaseGoodDetailsRepository.DeleteRangeAsync(lstPurchasedGoodsDetails);
                        }
                        response.Message = "Purchase Goods Deleted Successfully";
                        auditLog.Action = "Purchase Goods:Delete record with id " + purchaseGoods.Id;
                        auditLog.Result = "Success";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = purchaseGoods;
                    }
                    else
                    {
                        response.Message = "Not found any purshase goods";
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
        public async Task<ResponseMessage> SearchPurchaseGoodsForTable(ResponseMessage response, RequestMessage requestMessage,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<PurchaseGood> purchaseGoodsList, MonthYearSelector monthYearSelector) = (new List<PurchaseGood>(), new MonthYearSelector());
                var setting = new { searchKey = new { data = new Object(), obj = new Object() }, isVoucherId = false };
                dynamic searchKey = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                bool isForVoucher = searchKey.isVoucherId;
                var s = searchKey.searchKey;
                if (isForVoucher)
                {
                    //purchaseGoodsList = await DataController.GetDataListWithExpression<PurchaseGood>(x => x.ObjActionHistory.CreatedBy == token.UserID, token);
                    purchaseGoodsList = await DataController.GetDataList<PurchaseGood>(token);
                    purchaseGoodsList = purchaseGoodsList.FindAll(x => x.ObjActionHistory.CreatedBy == token.UserID);
                }
                else
                {
                    string data = JsonConvert.SerializeObject(searchKey.searchKey);
                    (purchaseGoodsList, monthYearSelector) = await DataController.GetFilteredDataWithMonthAndYears<PurchaseGood>("PurchaseDate", data, token);
                }
                List<PurchaseGoodsDetailsViewModel> purchaseGoodsDetailsViewModels = new List<PurchaseGoodsDetailsViewModel>();
                List<ExpenseHead> expenseHeads = await expenseHeadRepository.FilterListAsync(x =>
                    x.ExpenseTypeId == (byte)ExpenseType.PurchaseGoods && x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID);

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                
                foreach (PurchaseGood purchaseGoods in purchaseGoodsList)
                {
                    PurchasedGoodsDetails purchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterOneAsync(x => x.PurchasedGoodsId == purchaseGoods.Id);
                    StockProduct product = await stockProductRepository.GetAsync(purchasedGoodsDetails.ProductId);
                    PurchaseGoodsDetailsViewModel purchaseGoodsDetailsViewModel = new PurchaseGoodsDetailsViewModel
                    {
                        Id = purchaseGoods.Id,
                        PurchaseGoodsId = purchaseGoods.Id,
                        InstituteId = purchaseGoods.InstituteId,
                        CampusId = purchaseGoods.CampusId,
                        PurchaseGoodsNo = purchaseGoods.PurchaseGoodNo,
                        PurchaseDateString = Formater.FormatDateddMMyyyy(purchaseGoods.PurchaseDate),
                        Amount = purchaseGoods.Amount,
                        Unit = purchaseGoods.Unit,
                        Qty = purchaseGoods.ItemQty,
                        VoucherNo = purchaseGoods.VoucherId != null ? expenseVoucherRepository.Get(purchaseGoods.VoucherId).ExpenseVoucherNo : null,
                        CapturedByName = users.Find(x => x.Id == purchaseGoods.ObjActionHistory.CreatedBy).FullName,
                        CapturedDateString = Formater.FormatDateddMMyyyy(purchaseGoods.ObjActionHistory.CreatedDate),
                        Status = purchaseGoods.Status,
                        PurchasedProductName = product != null ? product.ProductName : null,
                        StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(purchaseGoods.Status),
                        ExpenseDate = purchaseGoods.ObjActionHistory.CreatedDate,
                        ExpenseNo = purchaseGoods.PurchaseGoodNo,
                        VoucherId = purchaseGoods.VoucherId,
                        ExpenseHeadId = purchaseGoods.ExpenseHeadId,
                        PurchaseDate = purchaseGoods.PurchaseDate,
                        CapturedDate = purchaseGoods.ObjActionHistory.CreatedDate,
                        ItemName = product != null ? product.ProductName : null,
                        ExpenseHeadName = Formater.GetFormatedExpenseHeadName(expenseHeads, purchaseGoods.ExpenseHeadId),
                        ExpenseDateString = Formater.FormatDateddMMyyyy(purchaseGoods.PurchaseDate),
                        Responsible = purchaseGoods.ResponsibleId > 0 ? users.Find(x => x.Id == purchaseGoods.ResponsibleId).FullName :
                            users.Find(x => x.Id == purchaseGoods.ObjActionHistory.CreatedBy).FullName,
                        //IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(purchaseGoods)
                    };
                    purchaseGoodsDetailsViewModels.Add(purchaseGoodsDetailsViewModel);
                }
                if (purchaseGoodsDetailsViewModels != null)
                {
                    response.ResponseObj = new { data = purchaseGoodsDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any purshase goods";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchPurchaseGood(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    PurchaseGood purchaseGoods = await purchaseGoodRepository.GetAsync(id);
                    if (purchaseGoods != null && DataController.IsReturnable(purchaseGoods, token))
                    {
                        PurchasedGoodsDetails purchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterOneAsync(x => x.PurchasedGoodsId == purchaseGoods.Id);
                        PurchaseGoodsDetailsViewModel purchaseGoodsDetailsViewModel = new PurchaseGoodsDetailsViewModel
                        {
                            Amount = Convert.ToDecimal(purchaseGoods.Amount),
                            CampusId = purchaseGoods.CampusId,
                            CapturedDate = purchaseGoods.ObjActionHistory.CreatedDate,
                            PurchaseGoodsId = purchaseGoods.Id,
                            PurchaseGoodsNo = purchaseGoods.PurchaseGoodNo,
                            PurchaseDate = purchaseGoods.PurchaseDate,
                            InstituteId = purchaseGoods.InstituteId,
                            Note = purchaseGoods.Note,
                            Status = purchaseGoods.Status,
                            ExpenseHeadId = purchaseGoods.ExpenseHeadId,
                            Qty = purchaseGoods.ItemQty,
                            ProductId = purchasedGoodsDetails.ProductId,
                            ProductRate = purchasedGoodsDetails.ProductRate,
                            PurchasedProductName = stockProductRepository.Get(purchasedGoodsDetails.ProductId).ProductName,
                            StabilityFromDate = purchasedGoodsDetails.StabilityFromDate,
                            StabilityToDate = purchasedGoodsDetails.StabilityToDate,
                            Unit = purchaseGoods.Unit
                        };
                        List<PurchasedGoodsDetails> lstPurchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterListAsync(x => x.PurchasedGoodsId == purchaseGoods.Id);
                        foreach (PurchasedGoodsDetails goodsDetails in lstPurchasedGoodsDetails)
                        {
                            ProductInfo productInfo = new ProductInfo
                            {
                                Id = goodsDetails.Id,
                                ProductName = purchaseGoodsDetailsViewModel.PurchasedProductName,
                                SerialNo = goodsDetails.SerialNo,
                                Sku = goodsDetails.Sku
                            };
                            purchaseGoodsDetailsViewModel.ProductInfo.Add(productInfo);
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = purchaseGoodsDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<PurchaseGood> purchaseGoodsList = await DataController.GetDataList<PurchaseGood>(token);
                    if (purchaseGoodsList.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = purchaseGoodsList;
                    }
                    else
                    {
                        response.Message = "Not found any Purchase Goods";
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
        public async Task<ResponseMessage> UpdatepurchaseGoods(PurchaseGoodsViewModel model, UserAuthorization token,
            HttpRequest httpRequest)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                PurchaseGood purchaseGoods = await purchaseGoodRepository.GetAsync((long)model.PurchaseGoodsId);
                var oldPurchaseGood = HistoryDetector.CloneObject<PurchaseGood>(purchaseGoods);
                if (purchaseGoods != null)
                {
                    bool isChanges = false;
                    purchaseGoods.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    purchaseGoods.ItemQty = model.Qty;
                    purchaseGoods.Note = model.Note;
                    purchaseGoods.Unit = model.Unit;
                    purchaseGoods.ExpenseHeadId = model.ExpenseHeadId;
                    purchaseGoods.Amount = model.Amount;
                    purchaseGoods.PurchaseDate = Convert.ToDateTime(model.PurchaseDate);

                    HistoryDetector.ObjectChangeDetector<PurchaseGood>(oldPurchaseGood, purchaseGoods, token, out isChanges, auditLog);

                    List<PurchasedGoodsDetails> purchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterListAsync(x =>
                        x.PurchasedGoodsId == purchaseGoods.Id);
                    List<PurchasedGoodsDetails> updateData = new List<PurchasedGoodsDetails>();
                    List<PurchasedGoodsDetails> addData = new List<PurchasedGoodsDetails>();
                    long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<PurchasedGoodsDetails>
                        (await purchaseGoodDetailsRepository.GetAsync()));
                    foreach (ProductInfo productInfo in model.ProductInfo)
                    {
                        if (productInfo.Id > 0)
                        {
                            var data = purchasedGoodsDetails.Where(x => x.Id == productInfo.Id).FirstOrDefault();
                            data.SerialNo = productInfo.SerialNo;
                            data.Sku = productInfo.Sku;
                            data.ProductId = model.ProductId;
                            data.ProductRate = model.ProductRate;
                            data.StabilityFromDate = model.StabilityFromDate;
                            data.StabilityToDate = model.StabilityToDate;
                            updateData.Add(data);
                        }
                        else
                        {
                            PurchasedGoodsDetails addPurchased = new PurchasedGoodsDetails()
                            {
                                Id = detailsId + 1,
                                PurchasedGoodsId = purchaseGoods.Id,
                                SerialNo = productInfo.SerialNo,
                                Sku = productInfo.Sku,
                                Status = 1,
                                ProductRate = model.ProductRate,
                                ProductId = model.ProductId,
                                StabilityFromDate = model.StabilityFromDate,
                                StabilityToDate = model.StabilityToDate
                            };
                            detailsId++;
                            addData.Add(addPurchased);
                        }
                    }
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        PurchaseGood result = null;
                        if (isChanges)
                            result = await purchaseGoodRepository.UpdateAsync(purchaseGoods);
                        if (updateData.Count > 0)
                        {
                            await purchaseGoodDetailsRepository.UpdateRangeAsync(updateData);
                        }
                        if (addData.Count > 0)
                        {
                            await purchaseGoodDetailsRepository.AddRangeAsync(addData);
                        }
                        transaction.Complete();
                        response.ResponseObj = result;
                        response.Message = "Purchase Goods Updated Successfully With ID: " + result.PurchaseGoodNo;
                        auditLog.Result = "Success";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Purchase Goods";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Purchase Goods";
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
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
                    PurchaseGood purchaseGoods = await purchaseGoodRepository.GetAsync(id);
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    
                    if (purchaseGoods != null && DataController.IsReturnable(purchaseGoods, token))
                    {
                        PurchaseGoodsDetailsViewModel purchaseGoodsViewModel = new PurchaseGoodsDetailsViewModel
                        {
                            PurchaseGoodsNo = purchaseGoods.PurchaseGoodNo,
                            PurchaseDateString = Formater.FormatDateddMMyyyy(purchaseGoods.PurchaseDate),
                            ExpenseHeadName = expenseHeadRepository.Get(purchaseGoods.ExpenseHeadId).Name,
                            VoucherNo = purchaseGoods.VoucherId.ToString(),
                            Note = purchaseGoods.Note,
                            Amount = purchaseGoods.Amount,
                            Qty = purchaseGoods.ItemQty,
                            ActionHistory = await HistoryDetector.GetHistory(purchaseGoods.ActionHistory, accessToken),
                            Status = purchaseGoods.Status,
                            ItemName = "N/A",
                            Responsible = purchaseGoods.ResponsibleId > 0 ? users.Find(x => x.Id == purchaseGoods.ResponsibleId).FullName :
                                users.Find(x => x.Id == purchaseGoods.ObjActionHistory.CreatedBy).FullName,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(purchaseGoods.Status)
                        };
                        List<PurchasedGoodsDetails> purchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterListAsync(x => x.PurchasedGoodsId == purchaseGoods.Id);
                        foreach (PurchasedGoodsDetails goodsDetails in purchasedGoodsDetails)
                        {
                            ProductInfo productInfo = new ProductInfo
                            {
                                Id = goodsDetails.Id,
                                SerialNo = goodsDetails.SerialNo,
                                Sku = goodsDetails.Sku,
                                ProductRate = goodsDetails.ProductRate,
                                ProductName = stockProductRepository.Get(goodsDetails.ProductId).ProductName,
                                StabilityFromDateString = Formater.FormatDateddMMyyyy(goodsDetails.StabilityFromDate),
                                StabilityToDateString = Formater.FormatDateddMMyyyy(goodsDetails.StabilityToDate)
                            };
                            purchaseGoodsViewModel.ProductInfo.Add(productInfo);
                        }
                        response.ResponseObj = purchaseGoodsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any purchase goods";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Purchased Goods:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchPurchaseGoodsAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<PurchaseGood> purchaseGoods = await DataController.GetDataList<PurchaseGood>(token);
                string[] units = purchaseGoods.Where(x => x.Unit != null && x.Status == (byte)Status.Active).Select(x => x.Unit).Distinct().ToArray();
                List<ExpenseHead> heads = await DataController.GetActiveDataListAsync<ExpenseHead>(token);
                List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.PurchaseGoods);
                List<StockProduct> products = await DataController.GetActiveDataListAsync<StockProduct>(token);
                List<StockProduct> purchasedProducts = products.FindAll(x => x.StockProductType == (byte)StockProductType.PurchasedProduct);
                if (expenseHeads.Count > 0)
                {
                    foreach (ExpenseHead expenseHead in expenseHeads)
                    {
                        while (expenseHead.ParentId > 0)
                        {
                            expenseHead.Name = expenseHeads
                                .Where(x => x.Id == expenseHead.ParentId).FirstOrDefault().Name + " > " + expenseHead.Name;
                            expenseHead.ParentId = expenseHeads
                                .Where(x => x.Id == expenseHead.ParentId).FirstOrDefault().ParentId;
                        }
                    }
                    response.ResponseObj = new { expenseHeads = expenseHeads, purchasedProducts = purchasedProducts, units = units };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchPurchaseGoodsSkuIfExists(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(requestMessage.Content);
                var goodsDetsil = await purchaseGoodDetailsRepository.FilterOneAsync(x => x.Sku.ToLower() == key.ToLower());
                if (goodsDetsil != null)
                {
                    var goods = await purchaseGoodRepository.FilterOneAsync(x => x.Id == goodsDetsil.PurchasedGoodsId
                        && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);
                    if (goods != null)
                    {
                        response.ResponseObj = true;
                    }
                    else
                    {
                        response.ResponseObj = false;
                    }
                }
                else
                {
                    response.ResponseObj = false;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
