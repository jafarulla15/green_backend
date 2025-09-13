using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModel;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using CommonService.ViewModels;
using Expense.Common;
using Expense.Models;
using Expense.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Transactions;

namespace Expense.BLL
{
    public class ExpenseVoucherBLL
    {
        private readonly IRepository<GeneralExpense> generalExpenseRepository;
        private readonly IRepository<PurchaseGood> purchaseGoodRepository;
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<PurchasedGoodsDetails> purchaseGoodDetailsRepository;
        private readonly IRepository<StockProduct> purchasedProductsRepository;
        private readonly FixedExpenseBLL fixedExpenseBLL;
        private readonly PurchaseGoodsBLL purchaseGoodsBLL;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;
        private readonly GeneralExpenseBLL generalExpenseBLL;
        AuditLog auditLog = new AuditLog();
        public ExpenseVoucherBLL(IRepository<GeneralExpense> generalExpenseRepository,
            IRepository<PurchaseGood> purchaseGoodRepository, IRepository<FixedExpense> fixedExpenseRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<ExpenseHead> expenseHeadRepository,
            IRepository<PurchasedGoodsDetails> purchaseGoodDetailsRepository, FixedExpenseBLL fixedExpenseBLL,
            IRepository<StockProduct> purchasedProductsRepository, GeneralExpenseBLL generalExpenseBLL,
            PurchaseGoodsBLL purchaseGoodsBLL, IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.generalExpenseRepository = generalExpenseRepository;
            this.purchaseGoodRepository = purchaseGoodRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.purchaseGoodDetailsRepository = purchaseGoodDetailsRepository;
            this.purchasedProductsRepository = purchasedProductsRepository;
            this.fixedExpenseBLL = fixedExpenseBLL;
            this.purchaseGoodsBLL = purchaseGoodsBLL;
            this.serviceProviderRepository = serviceProviderRepository;
            this.generalExpenseBLL = generalExpenseBLL;
        }
        public async Task<ResponseMessage> CreateExpenseVoucher(ExpenseVoucherViewModel model,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExpenseVoucher>
                (await expenseVoucherRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
            ResponseMessage response = new ResponseMessage();
            try
            {
                ExpenseVoucher expenseVoucher = new ExpenseVoucher()
                {
                    Note = model.Note,
                    VoucherName = model.VoucherName,
                    VoucherNoUser = model.VoucherNoUser,
                    ExpenseTypeId = model.ExpenseTypeId
                };
                expenseVoucher.Id = codeAndId.Id + 1;
                expenseVoucher.InstituteId = token.InstituteID;
                expenseVoucher.CampusId = token.CampusID;
                expenseVoucher.ExpenseVoucherNo = codeAndId.No;
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Created;
                HistoryDetector.DetectChangesOnRowAction<ExpenseVoucher>("Create", expenseVoucher, token);
                ExpenseVoucher result = await expenseVoucherRepository.AddAsync(expenseVoucher);
                response.ResponseObj = result;
                auditLog.Action = "Expense Voucher:Create record with id " + result.Id;
                auditLog.Result = "Success";
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Expense Voucher! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchExpenseVoucher(long id,
            ResponseMessage response, UserAuthorization token)
        {
            if (id == 0)
            {
                IEnumerable<ExpenseVoucher> expenseVouchers = await DataController
                    .GetDataList<ExpenseVoucher>(token);
                response.ResponseObj = expenseVouchers;
            }
            else
            {
                ExpenseVoucher expenseVoucher = await expenseVoucherRepository.GetAsync(id);
                if (expenseVoucher != null && DataController.IsReturnable(expenseVoucher, token))
                {
                    response.ResponseObj = expenseVoucher;
                }
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExpenseVoucherForView(long id, RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                ExpenseVoucher expenseVoucher = await expenseVoucherRepository.GetAsync(id);
                if (expenseVoucher != null && DataController.IsReturnable(expenseVoucher, token))
                {
                    if (expenseVoucher.Status <= (byte)ExpenseVoucherStatus.Saved)
                    {
                        UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(expenseVoucher.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);

                        InstruementViewModel instruement = expenseVoucher.Instrument != null ? JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument) : null;
                        ExpenseVoucherDetailsViewModel expenseVoucherViewModel = new ExpenseVoucherDetailsViewModel()
                        {
                            Amount = expenseVoucher.Amount,
                            CampusId = expenseVoucher.CampusId,
                            CaptureBy = expenseVoucher.ObjActionHistory.CreatedBy,
                            CaptureDate = expenseVoucher.ObjActionHistory.CreatedDate,
                            CapturedDateString = Formater.FormatDateddMMyyyy(expenseVoucher.ObjActionHistory.CreatedDate),
                            InstituteId = expenseVoucher.InstituteId,
                            Note = expenseVoucher.Note,
                            Status = expenseVoucher.Status,
                            SubmitedDate = expenseVoucher.ObjActionHistory.SuspendedDate,
                            Id = expenseVoucher.Id,
                            VoucherName = expenseVoucher.VoucherName,
                            ExpenseVoucherNo = expenseVoucher.ExpenseVoucherNo,
                            VoucherNoUser = expenseVoucher.VoucherNoUser,
                            ExpenseTypeId = expenseVoucher.ExpenseTypeId,
                            CaptureByName = user.FullName,
                            Instrument = expenseVoucher.Instrument,
                            PaymentModeId = expenseVoucher.PaymentModeId,
                            ExpenseDocument = expenseVoucher.ExpenseDocument,
                            PaymentDocument = instruement != null ? instruement.PaymentDocument : "",
                            ExpenseDocView = expenseVoucher.ExpenseDocument != null ? ImageConverter.ConvertToBase64FormCDrive("ExpenseDocument", expenseVoucher.ExpenseDocument) : null,
                            //PaymentDocView = instruement.PaymentDocument != null ? ImageConverter.ConvertToBase64FormCDrive("PaymentDocument", instruement.PaymentDocument) : null
                        };
                        List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);

                        List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);

                        List<SupplierCompany> supplierCompanies = await ApiHelper.ApiPostAsync<List<SupplierCompany>>("0", "SupplierCompany/search", accessToken);

                        List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();

                        if (mobileBankingAccounts.Count > 0)
                        {
                            foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                            {
                                MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                                {
                                    Id = mobileBankingAccount.Id,
                                    MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                                    MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                                    MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo
                                };
                                mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
                            }
                        }
                        var setting = new
                        {
                            searchKey = new
                            {
                                data = new InstituteInfoViewModel
                                {
                                    CampusId = expenseVoucher.CampusId,
                                    InstituteId = expenseVoucher.InstituteId
                                },
                                obj = new Object()
                            },
                            isVoucherId = true
                        };

                        requestMessage = new RequestMessage { Content = JsonConvert.SerializeObject(setting) };
                        if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.DiningExpense)
                        {
                            DiningExpenseResponseViewModel data = await ApiHelper.ApiPostAsync<DiningExpenseResponseViewModel>(JsonConvert.SerializeObject(setting), "DiningExpense/searchTableData", accessToken);
                            response.ResponseObj = new { data = data.Data };
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.FixedExpense)
                        {
                            response = await fixedExpenseBLL.SearchFixedExpenseForTable(response, requestMessage, token, accessToken);
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.GeneralExpense)
                        {
                            response = await generalExpenseBLL.SearchGeneralExpenseForTable(response, requestMessage, token, accessToken);
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.ProjectExpense)
                        {
                            //response = await generalExpenseBLL.SearchGeneralExpenseForTable(response, requestMessage, token);
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.PurchaseGoods)
                        {
                            response = await purchaseGoodsBLL.SearchPurchaseGoodsForTable(response, requestMessage, token, accessToken);
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.SalaryPayment)
                        {
                            response.ResponseObj = await GetEmployeeSalaryAllowancePaymentForTable(token, accessToken);
                        }
                        else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.DonationDistribution)
                        {
                            //response.ResponseObj = await ApiHelper.ApiPostAsyn<DonationDistribution>("0", "DonationDistribution/search", accessToken);
                        }
                        response.ResponseObj = new
                        {
                            bankAccounts = bankAccounts,
                            mobileBankingAccounts = mobileBankingAccountDetailsViewModels,
                            supplierCompany = supplierCompanies,
                            expenseVoucher = expenseVoucherViewModel,
                            expensesItems = response.ResponseObj
                        };
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        string operation = expenseVoucher.Status == (byte)ExpenseVoucherStatus.Approved ? "approved"
                            : expenseVoucher.Status == (byte)ExpenseVoucherStatus.Audited ? "audited"
                            : expenseVoucher.Status == (byte)ExpenseVoucherStatus.Cancelled ? "cancelled"
                            : expenseVoucher.Status == (byte)ExpenseVoucherStatus.Rejected ? "rejected"
                            : "sumitted";
                        response.Message = "This voucher has already been " + operation;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Expense Voucher";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed retrive data! Please contact with administrator...";
            }
            return response;
        }
        //public async Task<string> getPaymentDocument(ExpenseVoucher expenseVoucher, UserAuthorization token)
        //{
        //    if (expenseVoucher.PaymentModeId == (byte)PaymentMode.Due)
        //    {
        //        var data = await externalTransferRepositoy.FilterOneAsync(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
        //            && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.TransferFrom == (byte)TransferFromForm.ExpenseVoucher);
        //        if (data != null)
        //        {
        //            return data.PaymentDocument;
        //        }
        //    }
        //    else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque || expenseVoucher.PaymentModeId == (byte)PaymentMode.CashCheque
        //        || expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank)
        //    {
        //        if (expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank)
        //        {
        //            var externalTransfer = await externalTransferRepositoy.FilterOneAsync(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3)
        //                    == expenseVoucher.ExpenseVoucherNo && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID
        //                    && x.TransferFrom == (byte)TransferFromForm.ExpenseVoucher);
        //            if (externalTransfer != null)
        //            {
        //                return externalTransfer.PaymentDocument;
        //            }
        //        }
        //        var data = await bankTransferRepositoy.FilterOneAsync(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
        //           && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.TransferFromForm == (byte)TransferFromForm.ExpenseVoucher);
        //        if (data != null)
        //        {
        //            return data.PaymentDocument;
        //        }
        //    }
        //    return "";
        //}
        public async Task<ResponseMessage> UpdateExpenses(ExpenseVoucherViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    ExpenseVoucher expenseVoucher = await expenseVoucherRepository.GetAsync((long)model.Id);
                    ExpenseVoucher oldExpenseVoucher = HistoryDetector.CloneObject<ExpenseVoucher>(expenseVoucher);

                    List<DiningStockAdjustment> stockAdjustMents = await ApiHelper.ApiPostAsync<List<DiningStockAdjustment>>("0", "DiningStockAdjustment/search", accessToken);

                    //List<DiningStockAdjustment> stockAdjustMents = await diningStockAdjustmentRepository.GetAsync();
                    DateTime? lastAdjustMentdate = null;
                    if (stockAdjustMents.Count > 0)
                        lastAdjustMentdate = stockAdjustMents.Max(x => x.AdjustmentForMonth);
                    DateTime? expenseDate = await GetExpenseDateAsync(expenseVoucher, accessToken);
                    if (expenseVoucher.ExpenseTypeId != (byte)ExpenseType.DiningExpense ||
                        model.Status <= (byte)ExpenseVoucherStatus.Saved || expenseDate == null
                        || lastAdjustMentdate == null || (((DateTime)expenseDate).Date.Month > ((DateTime)lastAdjustMentdate).Date.Month
                        && ((DateTime)expenseDate).Date.Year >= ((DateTime)lastAdjustMentdate).Date.Year)
                        || ((DateTime)expenseDate).Date.Year > ((DateTime)lastAdjustMentdate).Date.Year)
                    {
                        if (expenseVoucher != null && DataController.IsReturnable(expenseVoucher, token))
                        {
                            decimal availableBalanceAmount = 0;
                            string message = "";
                            if (!string.IsNullOrEmpty(model.ActionName))
                            {
                                if (model.Status == (byte)ExpenseVoucherStatus.Submitted)
                                {
                                    if (expenseVoucher.PaymentModeId == (byte)PaymentMode.MobileBanking)
                                    {
                                        InstruementViewModel instruementViewModel = JsonConvert.DeserializeObject<InstruementViewModel>
                                            (expenseVoucher.Instrument);

                                        string content = "{\"paymentModeId\": " + (byte)expenseVoucher.PaymentModeId + ",\"checkerId\": " + instruementViewModel.MobileBankingAccId + "}";

                                        BalanceAmountModel amountModel = await ApiHelper.ApiPostAsync<BalanceAmountModel>(content, "BalanceChecker/check", accessToken);
                                        if (amountModel != null)
                                            availableBalanceAmount = amountModel.Amount;
                                        //availableBalanceAmount = await balanceChecker.CheckBalance((byte)expenseVoucher.PaymentModeId,
                                        //    (long)instruementViewModel.MobileBankingAccId, token);
                                        message = "This mobile bank account don't has ";
                                    }
                                    else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank ||
                                    expenseVoucher.PaymentModeId == (byte)PaymentMode.CashCheque ||
                                    expenseVoucher.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque)
                                    {
                                        InstruementViewModel instruementViewModel = JsonConvert.DeserializeObject<InstruementViewModel>
                                            (expenseVoucher.Instrument);

                                        string content = "{\"paymentModeId\": " + (byte)expenseVoucher.PaymentModeId + ",\"checkerId\": " + instruementViewModel.BankAccountId + "}";

                                        BalanceAmountModel amountModel = await ApiHelper.ApiPostAsync<BalanceAmountModel>(content, "BalanceChecker/check", accessToken);
                                        if (amountModel != null)
                                            availableBalanceAmount = amountModel.Amount;

                                        //availableBalanceAmount = await balanceChecker.CheckBalance((byte)expenseVoucher.PaymentModeId,
                                        //    (long)instruementViewModel.BankAccountId, token);
                                        message = "This bank account don't has ";
                                    }
                                    else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.Cash)
                                    {
                                        string content = "{\"paymentModeId\": " + (byte)expenseVoucher.PaymentModeId + ",\"checkerId\": " + token.UserID + "}";

                                        BalanceAmountModel amountModel = await ApiHelper.ApiPostAsync<BalanceAmountModel>(content, "BalanceChecker/check", accessToken);
                                        if (amountModel != null)
                                            availableBalanceAmount = amountModel.Amount;
                                        //availableBalanceAmount = await balanceChecker.CheckBalance((byte)expenseVoucher.PaymentModeId,
                                        //    token.UserID, token);
                                        message = "You don't have ";
                                    }
                                }
                                expenseVoucher.Status = (byte)model.Status;
                                (expenseVoucher, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExpenseVoucher>(model.ActionName, expenseVoucher, token);
                            }
                            else
                            {
                                expenseVoucher.Note = model.Note;
                                expenseVoucher.VoucherName = model.VoucherName;
                                expenseVoucher.VoucherNoUser = model.VoucherNoUser;
                                expenseVoucher.ExpenseTypeId = model.ExpenseTypeId;

                                HistoryDetector.ObjectChangeDetector<ExpenseVoucher>
                                    (oldExpenseVoucher, expenseVoucher, token, out bool isChanges, auditLog);
                            }
                            ExpenseVoucher result = null;
                            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                            {
                                if (model.Status != (byte)ExpenseVoucherStatus.Submitted || availableBalanceAmount - expenseVoucher.Amount > 0
                                    || expenseVoucher.PaymentModeId == (byte)PaymentMode.Due)
                                {
                                    if (await UpdateRelatedTable(expenseVoucher, (byte)model.Status, token, model.ActionName, accessToken))
                                    {
                                        result = await expenseVoucherRepository.UpdateAsync(expenseVoucher);
                                        if (result != null)
                                        {
                                            List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                                            ExpenseHead expenseHead = await expenseHeadRepository.FilterOneAsync(e => e.Id == result.ExpenseTypeId);
                                            ExpenseVoucherDetailsViewModel expenseVoucherDetailsViewModel = new ExpenseVoucherDetailsViewModel()
                                            {
                                                Id = result.Id,
                                                ExpenseVoucherNo = result.ExpenseVoucherNo,
                                                VoucherName = result.VoucherName,
                                                ExpenseTypeName = Formater.GetEnumValueDescription<ExpenseType>(result.ExpenseTypeId),
                                                VoucherNoUser = result.VoucherNoUser,
                                                Amount = result.Amount,
                                                PaymentModeName = result.PaymentModeId != null ?
                                                    Formater.GetEnumValueDescription<PaymentMode>((byte)result.PaymentModeId) : "N/A",
                                                ItemOfQty = result.ItemOfQty,
                                                SubmitedDateString = Formater.FormatDateddMMyyyy(result.ObjActionHistory.SubmittedDate),
                                                CaptureByName = users.Find(x => x.Id == result.ObjActionHistory.CreatedBy).FullName,
                                                CapturedDateString = Formater.FormatDateddMMyyyy(result.ObjActionHistory.CreatedDate),
                                                Status = result.Status,
                                                StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(result.Status),
                                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(result, "VoucherId"),
                                                CaptureBy = result.ObjActionHistory.CreatedBy,
                                                Responsible = result.ResponsibleId > 0 ? users.Find(x => x.Id == result.ResponsibleId).FullName :
                                                    users.Find(x => x.Id == result.ObjActionHistory.CreatedBy).FullName,
                                                Actions = HistoryDetector.GetActionPerformer(result.ActionHistory),
                                                ExpenseDate = result.ExpenseDate,
                                                ExpenseDateString = Formater.FormatDateddMMyyyy(result.ExpenseDate)
                                            };
                                            response.ResponseObj = expenseVoucherDetailsViewModel;
                                        }
                                    };
                                    if (model.Status == (byte)ExpenseVoucherStatus.Submitted)
                                    {
                                        InstruementViewModel instruementViewModel = JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument);
                                        await InsertDataToTransferTable(token, expenseVoucher, httpRequest, accessToken);
                                    }
                                    transaction.Complete();
                                }
                                else
                                {
                                    result = null;
                                    response.Message = message + " enough blance to submit this voucher";
                                    response.StatusCode = (byte)StatusCode.Failed;
                                }
                            };
                            if (result != null)
                            {
                                auditLog.Result = "Success";
                                response.Message = AppHelper.GetResponseMessage<ExpenseVoucher>(model.ActionName);
                            }
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.NotFound;
                            response.Message = "Not found any Expense Voucher";
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "The accountant of " + Formater.GetMonthName((DateTime)expenseDate).ToLower()
                            + " has already been colsed. You can't submit expense for this month.";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Expense Voucher! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateExpensesWhenAddItem(RequestMessage requestMessage, UserAuthorization token, string accessToken)
        {
            ResponseMessage response = new ResponseMessage();
            response.StatusCode = 0;
            try
            {
                var setting = new { MessageType = 0, Content = "", paymentMode = 0, instruement = "" };
                dynamic obj = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                InstruementViewModel instruementViewModel = string.IsNullOrEmpty(obj.instruement) ? null : JsonConvert.DeserializeObject<InstruementViewModel>(obj.instruement);
                long? voucherId = 0;
                bool isChecked = false;
                bool isLocked = false;
                bool isSubmitted = false;
                bool isSaved = false;
                decimal amount = 0;
                int count = 0;
                DateTime? expenseDate = null;
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    if (obj.MessageType == (byte)ExpenseType.GeneralExpense)
                    {
                        List<GeneralExpenseViewModel> generalExpenses = JsonConvert
                            .DeserializeObject<List<GeneralExpenseViewModel>>(obj.Content);
                        foreach (var voucher in generalExpenses)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(Convert.ToInt64(voucherId));
                        isChecked = generalExpenses.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = generalExpenses.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = generalExpenses.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = generalExpenses.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;
                        foreach (var generalExpense in generalExpenses)
                        {
                            GeneralExpense generalExpenseUpdate = await generalExpenseRepository
                                .GetAsync(generalExpense.Id);
                            generalExpenseUpdate.VoucherId = generalExpense.VoucherId;
                            if (generalExpense.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = generalExpense.ExpenseDate;
                                if (generalExpense.IsChecked && generalExpense.IsSaved)
                                {
                                    generalExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (generalExpense.IsChecked && generalExpense.IsSubmitted)
                                {
                                    generalExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (generalExpense.IsChecked && !generalExpense.IsLocked)
                                {
                                    generalExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (generalExpense.IsChecked && generalExpense.IsLocked
                                    && !generalExpense.IsSubmitted)
                                {
                                    generalExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += generalExpense.Amount;
                                count++;
                            }
                            else
                            {
                                generalExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Created;
                                generalExpenseUpdate.VoucherId = null;
                            }
                            await generalExpenseRepository.UpdateAsync(generalExpenseUpdate);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted, oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                        //if (obj.paymentMode > 0)
                        //    await InsertDataToTransferTable(amount, token, obj.paymentMode, instruementViewModel, (byte)ExpenseType.GeneralExpense,
                        //        oldExpenseVoucher, isSubmitted);
                        // return response.ResponseObj = JsonConvert.SerializeObject<string>(generalExpenses);
                    }
                    else if (obj.MessageType == (byte)ExpenseType.FixedExpense)
                    {
                        List<FixedExpenseDetailsViewModel> fixedExpenses = JsonConvert
                            .DeserializeObject<List<FixedExpenseDetailsViewModel>>(obj.Content);
                        foreach (var voucher in fixedExpenses)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(Convert.ToInt64(voucherId));
                        isChecked = fixedExpenses.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = fixedExpenses.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = fixedExpenses.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = fixedExpenses.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;
                        foreach (var fixedExpense in fixedExpenses)
                        {
                            FixedExpense fixedExpenseUpdate = await fixedExpenseRepository.GetAsync(fixedExpense.Id);
                            fixedExpenseUpdate.VoucherId = fixedExpense.VoucherId;
                            if (fixedExpense.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = fixedExpenseUpdate.FixedExpenseDate;
                                if (fixedExpense.IsChecked && fixedExpense.IsSaved)
                                {
                                    fixedExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (fixedExpense.IsChecked && fixedExpense.IsSubmitted)
                                {
                                    fixedExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (fixedExpense.IsChecked && !fixedExpense.IsLocked)
                                {
                                    fixedExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (fixedExpense.IsChecked && fixedExpense.IsLocked && !fixedExpense.IsSubmitted)
                                {
                                    fixedExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += fixedExpense.Amount;
                                count++;
                            }
                            else
                            {
                                fixedExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Created;
                                fixedExpenseUpdate.VoucherId = null;
                            }
                            await fixedExpenseRepository.UpdateAsync(fixedExpenseUpdate);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted, oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                        //if (obj.paymentMode > 0)
                        //    await InsertDataToTransferTable(amount, token, obj.paymentMode, instruementViewModel, (byte)ExpenseType.FixedExpense,
                        //        oldExpenseVoucher, isSubmitted);
                    }
                    else if (obj.MessageType == (byte)ExpenseType.PurchaseGoods)
                    {
                        List<PurchaseGoodsViewModel> purchaseGoods = JsonConvert.DeserializeObject<List<PurchaseGoodsViewModel>>(obj.Content);
                        foreach (var voucher in purchaseGoods)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(Convert.ToInt64(voucherId));
                        isChecked = purchaseGoods.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = purchaseGoods.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = purchaseGoods.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = purchaseGoods.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;
                        foreach (var purchaseItem in purchaseGoods)
                        {
                            PurchaseGood purchaseGoodsUpdate = await purchaseGoodRepository.GetAsync((long)purchaseItem.PurchaseGoodsId);
                            purchaseGoodsUpdate.VoucherId = purchaseItem.VoucherId;
                            if (purchaseItem.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = purchaseItem.PurchaseDate;
                                if (purchaseItem.IsChecked && purchaseItem.IsSaved)
                                {
                                    purchaseGoodsUpdate.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (purchaseItem.IsChecked && purchaseItem.IsSubmitted)
                                {
                                    purchaseGoodsUpdate.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (purchaseItem.IsChecked && !purchaseItem.IsLocked)
                                {
                                    purchaseGoodsUpdate.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (purchaseItem.IsChecked && purchaseItem.IsLocked
                                    && !purchaseItem.IsSubmitted)
                                {
                                    purchaseGoodsUpdate.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += purchaseItem.Amount;
                                count++;
                            }
                            else
                            {
                                purchaseGoodsUpdate.Status = (byte)ExpenseVoucherStatus.Created;
                                purchaseGoodsUpdate.VoucherId = null;
                            }
                            await purchaseGoodRepository.UpdateAsync(purchaseGoodsUpdate);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted, oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                        //if (obj.paymentMode > 0)
                        //    await InsertDataToTransferTable(amount, token, obj.paymentMode, instruementViewModel, (byte)ExpenseType.PurchaseGoods,
                        //        oldExpenseVoucher, isSubmitted);
                    }
                    else if (obj.MessageType == (byte)ExpenseType.ProjectExpense)
                    {
                        //Project Expense code gose here
                    }
                    else if (obj.MessageType == (byte)ExpenseType.SalaryPayment)
                    {
                        List<EmployeeSalaryAllowancePaymentForVoucher> employeeSalaries =
                            JsonConvert.DeserializeObject<List<EmployeeSalaryAllowancePaymentForVoucher>>(obj.Content);
                        foreach (var voucher in employeeSalaries)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(Convert.ToInt64(voucherId));
                        isChecked = employeeSalaries.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = employeeSalaries.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = employeeSalaries.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = employeeSalaries.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;

                        List<EmployeeSalaryAllowancePayment> payments = await ApiHelper.ApiPostAsync<List<EmployeeSalaryAllowancePayment>>("0", "EmployeeSalaryAllowancePayment/search", accessToken);

                        foreach (var salaryItem in employeeSalaries)
                        {
                            EmployeeSalaryAllowancePayment payment = payments.Find(x => x.Id == (long)salaryItem.Id);
                            //EmployeeSalaryAllowancePayment payment = await employeeSalaryAllowancePaymentRepository.GetAsync((long)salaryItem.Id);
                            payment.VoucherId = salaryItem.VoucherId;
                            if (salaryItem.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = salaryItem.ExpenseDate;
                                if (salaryItem.IsChecked && salaryItem.IsSaved)
                                {
                                    payment.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (salaryItem.IsChecked && salaryItem.IsSubmitted)
                                {
                                    payment.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (salaryItem.IsChecked && !salaryItem.IsLocked)
                                {
                                    payment.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (salaryItem.IsChecked && salaryItem.IsLocked
                                    && !salaryItem.IsSubmitted)
                                {
                                    payment.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += salaryItem.Amount;
                                count++;
                            }
                            else
                            {
                                payment.Status = (byte)ExpenseVoucherStatus.Created;
                                payment.VoucherId = null;
                            }
                            await ApiHelper.ApiPostAsync<EmployeeSalaryAllowancePayment>(JsonConvert.SerializeObject(payment), "EmployeeSalaryAllowancePayment/update", accessToken);
                            //await employeeSalaryAllowancePaymentRepository.UpdateAsync(payment);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted, oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                    }
                    else if (obj.MessageType == (byte)ExpenseType.DiningExpense)
                    {
                        List<DiningExpenseViewModel> diningExpenseViewModel =
                            JsonConvert.DeserializeObject<List<DiningExpenseViewModel>>(obj.Content);
                        foreach (var voucher in diningExpenseViewModel)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(voucherId);
                        isChecked = diningExpenseViewModel.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = diningExpenseViewModel.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = diningExpenseViewModel.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = diningExpenseViewModel.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;

                        List<DiningExpense> diningExpenses = await ApiHelper.ApiPostAsync<List<DiningExpense>>("0", "DiningExpense/search", accessToken);
                        foreach (var expenseItem in diningExpenseViewModel)
                        {
                            DiningExpense diningExpenseUpdate = diningExpenses.Find(x => x.Id == (long)expenseItem.Id);
                            //DiningExpense diningExpenseUpdate = await diningExpenseRepository.GetAsync((long)expenseItem.Id);
                            diningExpenseUpdate.VoucherId = expenseItem.VoucherId;
                            if (expenseItem.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = expenseItem.ExpenseDate;
                                if (expenseItem.IsChecked && expenseItem.IsSaved)
                                {
                                    diningExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (expenseItem.IsChecked && expenseItem.IsSubmitted)
                                {
                                    diningExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (expenseItem.IsChecked && !expenseItem.IsLocked)
                                {
                                    diningExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (expenseItem.IsChecked && expenseItem.IsLocked && !expenseItem.IsSubmitted)
                                {
                                    diningExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += expenseItem.Amount;
                                count++;
                            }
                            else
                            {
                                diningExpenseUpdate.Status = (byte)ExpenseVoucherStatus.Created;
                                diningExpenseUpdate.VoucherId = null;
                            }
                            await ApiHelper.ApiPostAsync<DiningExpense>(JsonConvert.SerializeObject(diningExpenseUpdate), "DiningExpense/update", accessToken);
                            //await diningExpenseRepository.UpdateAsync(diningExpenseUpdate);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted,
                            oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                        //if (obj.paymentMode > 0 && (isSaved || isSubmitted))
                        //    await InsertDataToTransferTable(amount, token, obj.paymentMode, instruementViewModel, (byte)ExpenseType.DiningExpense,
                        //        oldExpenseVoucher, isSubmitted);
                    }
                    else if (obj.MessageType == (byte)ExpenseType.DonationDistribution)
                    {
                        List<DonationDistributionForVoucher> donationDistributions = JsonConvert
                            .DeserializeObject<List<DonationDistributionForVoucher>>(obj.Content);
                        foreach (var voucher in donationDistributions)
                        {
                            voucherId = voucher.VoucherId;
                            if (voucherId != 0 && voucherId != null)
                            {
                                break;
                            }
                        }
                        ExpenseVoucher oldExpenseVoucher = await expenseVoucherRepository.GetAsync(Convert.ToInt64(voucherId));
                        isChecked = donationDistributions.Where(e => e.IsChecked == true).FirstOrDefault() == null ? false : true;
                        isLocked = donationDistributions.Where(e => e.IsLocked == true).FirstOrDefault() == null ? false : true;
                        isSubmitted = donationDistributions.Where(e => e.IsSubmitted == true).FirstOrDefault() == null ? false : true;
                        isSaved = donationDistributions.Where(e => e.IsSaved == true).FirstOrDefault() == null ? false : true;

                        List<DonationDistribution> donations = await ApiHelper.ApiPostAsync<List<DonationDistribution>>("0", "DonationDistribution/search", accessToken);

                        foreach (var item in donationDistributions)
                        {
                            //DonationDistribution donationDistribution = await donationDistributionRepository.GetAsync((long)item.Id);
                            DonationDistribution donationDistribution = donations.Find(x => x.Id == item.Id);
                            donationDistribution.VoucherId = item.VoucherId;
                            if (item.IsChecked)
                            {
                                if (expenseDate == null)
                                    expenseDate = item.ExpenseDate;
                                if (item.IsChecked && item.IsSaved)
                                {
                                    donationDistribution.Status = (byte)ExpenseVoucherStatus.Saved;
                                }
                                else if (item.IsChecked && item.IsSubmitted)
                                {
                                    donationDistribution.Status = (byte)ExpenseVoucherStatus.Submitted;
                                }
                                else if (item.IsChecked && !item.IsLocked)
                                {
                                    donationDistribution.Status = (byte)ExpenseVoucherStatus.Initialized;
                                }
                                else if (item.IsChecked && item.IsLocked
                                    && !item.IsSubmitted)
                                {
                                    donationDistribution.Status = (byte)ExpenseVoucherStatus.Locked;
                                }
                                amount += item.Amount;
                                count++;
                            }
                            else
                            {
                                donationDistribution.Status = (byte)ExpenseVoucherStatus.Created;
                                donationDistribution.VoucherId = null;
                            }
                            await ApiHelper.ApiPostAsync<DonationDistribution>(JsonConvert.SerializeObject(donationDistribution), "DonationDistribution/update", accessToken);
                            //await donationDistributionRepository.UpdateAsync(donationDistribution);
                        }
                        await UpdateExpenseStatus(isChecked, isLocked, isSaved, isSubmitted, oldExpenseVoucher, count, amount, token, obj.paymentMode, obj.instruement, expenseDate);
                    }
                    transaction.Complete();
                    response.StatusCode = (byte)StatusCode.Success;
                    response.Message = $"Voucher {(isSubmitted ? "\"submitted\"" : "\"saved\"")} successfull";
                }

            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task UpdateExpenseStatus(bool isChecked, bool isLocked, bool isSaved,
            bool isSubmitted, ExpenseVoucher expenseVoucher,
            int count, decimal amount, UserAuthorization token, int paymentMode, string instruementViewModel, DateTime? ExpenseDate)
        {
            var oldExpenseVoucher = HistoryDetector.CloneObject<ExpenseVoucher>(expenseVoucher);
            expenseVoucher.PaymentModeId = (byte)paymentMode;
            if (instruementViewModel != null)
            {
                InstruementViewModel instruement = JsonConvert.DeserializeObject<InstruementViewModel>(instruementViewModel);
                InstruementViewModel oldInstrument = new InstruementViewModel();
                if (expenseVoucher.Instrument != null)
                {
                    oldInstrument = JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument);
                }
                amount = amount - (instruement.DeductionAmount != null ? (decimal)instruement.DeductionAmount : 0);
                if (expenseVoucher.ExpenseDocument != null && instruement.ExpenseDocument != null && expenseVoucher.ExpenseDocument != instruement.ExpenseDocumentName)
                {
                    FileDeleter.DeleteFormCDrive(expenseVoucher.ExpenseDocument, "ExpenseDocument");
                }
                if (expenseVoucher.ExpenseDocument != instruement.ExpenseDocumentName)
                    expenseVoucher.ExpenseDocument = instruement.ExpenseDocument != null ? FileUploader.UploadFileToCDrive(instruement.ExpenseDocument, "ExpenseDocument",
                        instruement.ExpenseDocumentName) : null;
                if (oldInstrument.PaymentDocument != null && instruement.PaymentDocument != null && oldInstrument.PaymentDocument != instruement.PaymentDocumentName)
                {
                    FileDeleter.DeleteFormCDrive(oldInstrument.PaymentDocument, "PaymentDocument");
                }
                if (oldInstrument.PaymentDocument != instruement.PaymentDocumentName)
                {
                    instruement.PaymentDocument = instruement.PaymentDocument != null ? FileUploader.UploadFileToCDrive(instruement.PaymentDocument, "PaymentDocument",
                        instruement.PaymentDocumentName) : null;
                }
                else
                {
                    instruement.PaymentDocument = oldInstrument.PaymentDocument;
                }
                instruement.PaymentDocumentName = null;
                instruement.ExpenseDocument = expenseVoucher.ExpenseDocument;
                instruement.ExpenseDocumentName = null;
                expenseVoucher.Instrument = JsonConvert.SerializeObject(instruement, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                });
            }
            InitialDataToUpdate(expenseVoucher, count, amount, token);
            expenseVoucher.ExpenseDate = ExpenseDate;
            if (isChecked && isSaved)
            {
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Saved;
            }
            else if (isChecked && isSubmitted)
            {
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Submitted;
            }
            else if (isChecked && !isLocked)
            {
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Initialized;
            }
            else if (isChecked && isLocked && !isSubmitted)
            {
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Locked;
            }
            else
            {
                expenseVoucher.Status = (byte)ExpenseVoucherStatus.Created;
                expenseVoucher.Instrument = null;
                expenseVoucher.ItemOfQty = null;
                expenseVoucher.Amount = null;
                expenseVoucher.ObjActionHistory.SubmittedDate = null;
                expenseVoucher.ObjActionHistory.SubmittedBy = null;
                expenseVoucher.PaymentModeId = null;

                HistoryDetector.ObjectChangeDetector<ExpenseVoucher>(oldExpenseVoucher, expenseVoucher, token, out bool isChanges);
            }
            await expenseVoucherRepository.UpdateAsync(expenseVoucher);
        }
        public async Task<ResponseMessage> SearchExpenseVoucherForTable(RequestMessage request, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            List<ExpenseVoucherDetailsViewModel> expenseVoucherDetailsViewModels = new List<ExpenseVoucherDetailsViewModel>();
            try
            {
                (List<ExpenseVoucher> expenseVouchers, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<ExpenseVoucher>("ExpenseDate", request.Content, token);

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                foreach (ExpenseVoucher expenseVoucher in expenseVouchers)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository
                        .FilterOneAsync(e => e.Id == expenseVoucher.ExpenseTypeId);
                    ExpenseVoucherDetailsViewModel expenseVoucherDetailsViewModel = new ExpenseVoucherDetailsViewModel()
                    {
                        Id = expenseVoucher.Id,
                        ExpenseVoucherNo = expenseVoucher.ExpenseVoucherNo,
                        VoucherName = expenseVoucher.VoucherName,
                        ExpenseTypeName = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId),
                        VoucherNoUser = expenseVoucher.VoucherNoUser,
                        Amount = expenseVoucher.Amount,
                        CampusId = expenseVoucher.CampusId,
                        InstituteId = expenseVoucher.InstituteId,
                        PaymentModeName = expenseVoucher.PaymentModeId != null ?
                            Formater.GetEnumValueDescription<PaymentMode>((byte)expenseVoucher.PaymentModeId) : "N/A",
                        ItemOfQty = expenseVoucher.ItemOfQty,
                        SubmitedDateString = Formater.FormatDateddMMyyyy(expenseVoucher.ObjActionHistory.SubmittedDate),
                        CaptureByName = users.Find(x => x.Id == expenseVoucher.ObjActionHistory.CreatedBy).FullName,
                        CapturedDateString = Formater.FormatDateddMMyyyy(expenseVoucher.ObjActionHistory.CreatedDate),
                        Status = expenseVoucher.Status,
                        StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(expenseVoucher.Status),
                        IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(expenseVoucher, "VoucherId"),
                        CaptureBy = expenseVoucher.ObjActionHistory.CreatedBy,
                        Responsible = expenseVoucher.ResponsibleId > 0 ? users.Find(x => x.Id == expenseVoucher.ResponsibleId).FullName :
                            users.Find(x => x.Id == expenseVoucher.ObjActionHistory.CreatedBy).FullName,
                        Actions = HistoryDetector.GetActionPerformer(expenseVoucher.ActionHistory),
                        ExpenseDate = expenseVoucher.ExpenseDate,
                        ExpenseDateString = Formater.FormatDateddMMyyyy(expenseVoucher.ExpenseDate)
                    };
                    expenseVoucherDetailsViewModels.Add(expenseVoucherDetailsViewModel);
                }
                response.ResponseObj = new { data = expenseVoucherDetailsViewModels, monthYearSelector };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExpenseVoucher expenseVoucher = await expenseVoucherRepository.GetAsync(id);

                    if (expenseVoucher != null && DataController.IsReturnable(expenseVoucher, token))
                    {
                        ExpenseHead expenseHead = await expenseHeadRepository.FilterOneAsync(e => e.Id == expenseVoucher.ExpenseTypeId);

                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                        ExpenseVoucherDetailsViewModel expenseVoucherDetailsViewModel = new ExpenseVoucherDetailsViewModel()
                        {
                            Id = expenseVoucher.Id,
                            ExpenseVoucherNo = expenseVoucher.ExpenseVoucherNo,
                            VoucherName = expenseVoucher.VoucherName,
                            ExpenseTypeName = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId),
                            VoucherNoUser = expenseVoucher.VoucherNoUser,
                            Amount = expenseVoucher.Amount,
                            CampusId = expenseVoucher.CampusId,
                            InstituteId = expenseVoucher.InstituteId,
                            ItemOfQty = expenseVoucher.ItemOfQty,
                            Note = expenseVoucher.Note,
                            Status = expenseVoucher.Status,
                            PaymentModeId = expenseVoucher.PaymentModeId,
                            ExpenseTypeId = expenseVoucher.ExpenseTypeId,
                            ExpenseDocument = expenseVoucher.ExpenseDocument,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(expenseVoucher.Status),
                            Responsible = expenseVoucher.ResponsibleId > 0 ? users.Find(x => x.Id == expenseVoucher.ResponsibleId).FullName :
                                users.Find(x => x.Id == expenseVoucher.ObjActionHistory.CreatedBy).FullName,
                            ActionHistory = await HistoryDetector.GetHistory(expenseVoucher.ActionHistory, accessToken),
                            ExpenseDocView = expenseVoucher.ExpenseDocument != null ? ImageConverter.ConvertToBase64FormCDrive("ExpenseDocument", expenseVoucher.ExpenseDocument) : null
                        };
                        List<VoucherItemDetailsViewModel> listItem = new List<VoucherItemDetailsViewModel>();
                        switch (expenseVoucher.ExpenseTypeId)
                        {
                            case (byte)ExpenseType.DiningExpense:
                                List<DiningExpense> diningExpenses = await ApiHelper.ApiPostAsync<List<DiningExpense>>("0", "DiningExpense/search", accessToken);
                                List<DiningExpense> value = diningExpenses.FindAll(x => x.VoucherId == expenseVoucher.Id);
                                listItem = await InitialiseItemDetails(value, expenseVoucher.ExpenseTypeId, accessToken);
                                //listItem = await GetVoucherItemDetails<DiningExpense>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                            case (byte)ExpenseType.GeneralExpense:
                                listItem = await GetVoucherItemDetails<GeneralExpense>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                            case (byte)ExpenseType.FixedExpense:
                                listItem = await GetVoucherItemDetails<FixedExpense>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                            case (byte)ExpenseType.PurchaseGoods:
                                listItem = await GetVoucherItemDetails<PurchaseGood>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                            case (byte)ExpenseType.SalaryPayment:
                                listItem = await GetVoucherItemDetails<EmployeeSalaryAllowancePayment>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                            case (byte)ExpenseType.DonationDistribution:
                                listItem = await GetVoucherItemDetails<DonationDistribution>(expenseVoucher.Id, expenseVoucher.ExpenseTypeId, accessToken);
                                break;
                        };
                        if (expenseVoucher.Instrument != null)
                        {
                            InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument);
                            BankAccount bankAccount = null;
                            MobileBankingAccount mobileBankingAccount = null;
                            SupplierCompany supplierCompany = null;
                            if (instrument.BankAccountId > 0)
                                bankAccount = await ApiHelper.ApiPostAsync<BankAccount>(instrument.BankAccountId.ToString(), "BankAccount/search", accessToken);

                            if (instrument.MobileBankingAccId > 0)
                                mobileBankingAccount = await ApiHelper.ApiPostAsync<MobileBankingAccount>(instrument.MobileBankingAccId.ToString(), "MobileBankingAccount/search", accessToken);

                            if (instrument.ExternalId > 0)
                                supplierCompany = await ApiHelper.ApiPostAsync<SupplierCompany>(instrument.ExternalId.ToString(), "SupplierCompany/search", accessToken);
                            //BankAccount bankAccount = await bankAccountRepository.GetAsync(instrument.BankAccountId);
                            //MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(instrument.MobileBankingAccId);
                            InstruementDetailsViewModel instruementDetailsViewModel = new InstruementDetailsViewModel()
                            {
                                PaymentModeName = expenseVoucher.PaymentModeId > 0
                                    ? Formater.GetEnumValueDescription<PaymentMode>((int)expenseVoucher.PaymentModeId) : "N/A",
                                AccountNo = instrument.AccountNo,
                                BankName = instrument.BankName,
                                Branch = instrument.Branch,
                                ChequeDateString = Formater.FormatDateddMMyyyy(instrument.ChequeDate),
                                ChequeNo = instrument.ChequeNo,
                                DeductionAmount = instrument.DeductionAmount,
                                PaymentDocument = instrument.PaymentDocument,
                                DepositDateString = Formater.FormatDateddMMyyyy(instrument.DepositDate),
                                ExternalName = instrument.ExternalId != null ? supplierCompany.CompanyName : null,
                                TransectionNo = instrument.TransectionNo,
                                Note = instrument.Note,
                                TransferDateString = Formater.FormatDateddMMyyyy(instrument.TransferDate),
                                MobileAccountName = instrument.MobileBankingAccId > 0 ? Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - " +
                                    Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + " - " + mobileBankingAccount.MobileBankingMobileNo : null,
                                AccountName = instrument.BankAccountId > 0 ? bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + " - " + bankAccount.BranchName : null,
                                PaymentDocView = instrument.PaymentDocument != null ? ImageConverter.ConvertToBase64FormCDrive("PaymentDocument", instrument.PaymentDocument) : null
                            };
                            expenseVoucherDetailsViewModel.InstrumentDetails = instruementDetailsViewModel;
                        }
                        expenseVoucherDetailsViewModel.ItemDetails = listItem;
                        response.ResponseObj = expenseVoucherDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Expense Voucher!";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Expense Voucher:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public void InitialDataToUpdate(ExpenseVoucher expenseVoucher, int count, decimal amount, UserAuthorization token)
        {
            expenseVoucher.ItemOfQty = count;
            expenseVoucher.Amount = amount;
            //expenseVoucher.SubmitedDate = DateTime.Now;
            //expenseVoucher.SubmittedBy = token.UserID;
        }
        public async Task<bool> UpdateRelatedTable(ExpenseVoucher expenseVoucher, byte status, UserAuthorization token, string actionName, string accessToken)
        {
            try
            {
                if (await UpdateTransferTable(expenseVoucher, token, status, actionName, accessToken))
                {
                    if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.GeneralExpense)
                    {
                        List<GeneralExpense> generalExpenses = await generalExpenseRepository.FilterListAsync(x => x.VoucherId == expenseVoucher.Id);
                        foreach (GeneralExpense generalExpense in generalExpenses)
                        {
                            generalExpense.Status = status;
                        }
                        var result = await generalExpenseRepository.UpdateRangeAsync(generalExpenses);
                        return result == null ? false : true;
                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.FixedExpense)
                    {
                        List<FixedExpense> fixedExpenses = await fixedExpenseRepository.FilterListAsync(x => x.VoucherId == expenseVoucher.Id);
                        foreach (FixedExpense fixedExpense in fixedExpenses)
                        {
                            fixedExpense.Status = status;
                        }
                        var result = await fixedExpenseRepository.UpdateRangeAsync(fixedExpenses);
                        return result == null ? false : true;
                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.DiningExpense)
                    {
                        List<DiningExpense> diningExpenses = await ApiHelper.ApiPostAsync<List<DiningExpense>>("0", "DiningExpense/search", accessToken);

                        diningExpenses = diningExpenses.FindAll(x => x.VoucherId == expenseVoucher.Id);
                        //List<DiningExpense> diningExpenses = await diningExpenseRepository.FilterListAsync(x => x.VoucherId == expenseVoucher.Id);
                        foreach (DiningExpense diningExpense in diningExpenses)
                        {
                            DiningExpenseViewModel model = new DiningExpenseViewModel();
                            model.Id = diningExpense.Id;
                            model.Status = status;
                            model.ActionName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(status);
                            await ApiHelper.ApiPostAsync<DiningExpense>(JsonConvert.SerializeObject(model), "DiningExpense/update", accessToken);
                        }
                        //var result = await diningExpenseRepository.UpdateRangeAsync(diningExpenses);
                        //return result == null ? false : true;
                        return true;
                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.ProjectExpense)
                    {

                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.PurchaseGoods)
                    {
                        List<PurchaseGood> purchaseGoods = await purchaseGoodRepository.FilterListAsync(x => x.VoucherId == expenseVoucher.Id);
                        foreach (PurchaseGood purchaseGood in purchaseGoods)
                        {
                            purchaseGood.Status = status;
                        }
                        var result = await purchaseGoodRepository.UpdateRangeAsync(purchaseGoods);
                        return result == null ? false : true;
                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.SalaryPayment)
                    {
                        List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await ApiHelper.ApiPostAsync<List<EmployeeSalaryAllowancePayment>>("0", "EmployeeSalaryAllowancePayment/search", accessToken);

                        employeeSalaryAllowancePayments = employeeSalaryAllowancePayments.FindAll(x => x.VoucherId == expenseVoucher.Id);
                        //List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                        //    .FilterListAsync(x => x.VoucherId == expenseVoucher.Id);
                        foreach (EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment in employeeSalaryAllowancePayments)
                        {
                            employeeSalaryAllowancePayment.Status = status;
                            await ApiHelper.ApiPostAsync<EmployeeSalaryAllowancePayment>(JsonConvert.SerializeObject(employeeSalaryAllowancePayments), "EmployeeSalaryAllowancePayment/update", accessToken);
                        }
                        //var result = await employeeSalaryAllowancePaymentRepository.UpdateRangeAsync(employeeSalaryAllowancePayments);
                        //return result == null ? false : true;
                        return true;
                    }
                    else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.DonationDistribution)
                    {
                        List<DonationDistribution> donationDistributions = await ApiHelper.ApiPostAsync<List<DonationDistribution>>("0", "DonationDistribution/search", accessToken);

                        donationDistributions = donationDistributions.FindAll(x => x.VoucherId == expenseVoucher.Id);
                        foreach (DonationDistribution donationDistribution in donationDistributions)
                        {
                            donationDistribution.Status = status;
                            await ApiHelper.ApiPostAsync<List<DonationDistribution>>(donationDistributions.ToString(), "DonationDistribution/search", accessToken);
                        }
                        //var result = await donationDistributionRepository.UpdateRangeAsync(donationDistributions);
                        //return result == null ? false : true;
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
            }
            return false;
        }

        public async Task<bool> UpdateTransferTable(ExpenseVoucher expenseVoucher, UserAuthorization token, byte status, string actionName, string accessToken)
        {
            try
            {
                if (expenseVoucher.PaymentModeId == (byte)PaymentMode.Due)
                {
                    List<ExternalTransfer> externalTransfers = await ApiHelper.ApiPostAsync<List<ExternalTransfer>>("0", "ExternalTransfer/search", accessToken);

                    var data = externalTransfers.Find(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
                        && x.CampusId == expenseVoucher.CampusId && x.InstituteId == expenseVoucher.InstituteId && x.TransferFrom == (byte)TransferFromForm.ExpenseVoucher);
                    if (data != null)
                    {
                        data.Status = (status == (byte)ExpenseVoucherStatus.Submitted || status == (byte)ExpenseVoucherStatus.Audited) ? (byte)TransferStatus.Requested :
                            status == (byte)ExpenseVoucherStatus.Approved ? (byte)TransferStatus.Approved :
                            status == (byte)ExpenseVoucherStatus.Cancelled ? (byte)TransferStatus.Cancelled : (byte)TransferStatus.Rejected;
                        if (data.Status != (byte)TransferStatus.Requested)
                            HistoryDetector.DetectChangesOnRowAction<ExternalTransfer>(actionName, data, token);
                        var result = await ApiHelper.ApiPostAsync<ExternalTransfer>(JsonConvert.SerializeObject(data), "ExternalTransfer/update", accessToken);
                        //var result = await externalTransferRepositoy.UpdateAsync(data);
                        return result != null;
                    }
                }
                else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque || expenseVoucher.PaymentModeId == (byte)PaymentMode.CashCheque
                    || expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank)
                {
                    if (expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank)
                    {
                        List<ExternalTransfer> externalTransfers = await ApiHelper.ApiPostAsync<List<ExternalTransfer>>("0", "ExternalTransfer/search", accessToken);

                        InstruementViewModel instruementViewModel = JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument);
                        var externalTransfer = externalTransfers.Find(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3)
                                == expenseVoucher.ExpenseVoucherNo && x.CampusId == expenseVoucher.CampusId && x.InstituteId == expenseVoucher.InstituteId
                                && x.TransferFrom == (byte)TransferFromForm.ExpenseVoucher);
                        ExternalTransfer result = null;
                        if (externalTransfer != null)
                        {
                            externalTransfer.Status = (status == (byte)ExpenseVoucherStatus.Submitted || status == (byte)ExpenseVoucherStatus.Audited) ? (byte)TransferStatus.Requested :
                            status == (byte)ExpenseVoucherStatus.Approved ? (byte)TransferStatus.Approved :
                            status == (byte)ExpenseVoucherStatus.Cancelled ? (byte)TransferStatus.Cancelled : (byte)TransferStatus.Rejected;
                            HistoryDetector.DetectChangesOnRowAction<ExternalTransfer>(actionName, externalTransfer, token);

                            result = await ApiHelper.ApiPostAsync<ExternalTransfer>(JsonConvert.SerializeObject(externalTransfer), "ExternalTransfer/update", accessToken);

                            //result = await externalTransferRepositoy.UpdateAsync(externalTransfer);
                        }
                        if (instruementViewModel.IsCashCheque == "1")
                        {
                            List<BankTransfer> bTransfers = await ApiHelper.ApiPostAsync<List<BankTransfer>>("0", "BankTransfer/search", accessToken);

                            var dataToDelete = bTransfers.Find(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
                                 && x.CampusId == expenseVoucher.CampusId && x.InstituteId == expenseVoucher.InstituteId && x.TransferFromForm == (byte)TransferFromForm.ExpenseVoucher);
                            if (dataToDelete != null)
                            {
                                await ApiHelper.ApiPostAsync<BankTransfer>(dataToDelete.ToString(), "BankTransfer/delete", accessToken);
                            }
                            // await bankTransferRepositoy.DeleteAsync(dataToDelete);
                            return result != null;
                        }
                    }
                    List<BankTransfer> bankTransfers = await ApiHelper.ApiPostAsync<List<BankTransfer>>("0", "BankTransfer/search", accessToken);

                    var data = bankTransfers.Find(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
                       && x.CampusId == expenseVoucher.CampusId && x.InstituteId == expenseVoucher.InstituteId && x.TransferFromForm == (byte)TransferFromForm.ExpenseVoucher);
                    if (data != null)
                    {
                        data.Status = (status == (byte)ExpenseVoucherStatus.Submitted || status == (byte)ExpenseVoucherStatus.Audited) ? (byte)TransferStatus.Requested :
                            status == (byte)ExpenseVoucherStatus.Approved ? (byte)TransferStatus.Approved :
                            status == (byte)ExpenseVoucherStatus.Cancelled ? (byte)TransferStatus.Cancelled : (byte)TransferStatus.Rejected;
                        HistoryDetector.DetectChangesOnRowAction<BankTransfer>(actionName, data, token);
                        var result = await ApiHelper.ApiPostAsync<BankTransfer>(JsonConvert.SerializeObject(data), "BankTransfer/update", accessToken);
                        //var result = await bankTransferRepositoy.UpdateAsync(data);
                        return result != null;
                    }
                }
                else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.MobileBanking)
                {
                    List<MobileBankingTransfer> mBankTransfers = await ApiHelper.ApiPostAsync<List<MobileBankingTransfer>>("0", "MobileBankTransfer/search", accessToken);

                    var data = mBankTransfers.Find(x => x.Note.Substring(x.Note.LastIndexOf("id-") + 3) == expenseVoucher.ExpenseVoucherNo
                        && x.CampusId == expenseVoucher.CampusId && x.InstituteId == expenseVoucher.InstituteId && x.TransferFrom == (byte)TransferFromForm.ExpenseVoucher);
                    if (data != null)
                    {
                        data.Status = (status == (byte)ExpenseVoucherStatus.Submitted || status == (byte)ExpenseVoucherStatus.Audited) ? (byte)TransferStatus.Requested :
                            status == (byte)ExpenseVoucherStatus.Approved ? (byte)TransferStatus.Approved :
                            status == (byte)ExpenseVoucherStatus.Cancelled ? (byte)TransferStatus.Cancelled : (byte)TransferStatus.Rejected;
                        HistoryDetector.DetectChangesOnRowAction<MobileBankingTransfer>(actionName, data, token);
                        var result = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(JsonConvert.SerializeObject(data), "MobileBankTransfer/update", accessToken);
                        return result != null;
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
            }
            return false;
        }
        public async Task<bool> InsertDataToTransferTable(UserAuthorization token, ExpenseVoucher expenseVoucher,
            HttpRequest httpRequest, string accessToken)
        {
            var keys = Enum.GetValues(typeof(ExpenseType));
            ResponseMessage response = new ResponseMessage();
            InstruementViewModel instruementViewModel = JsonConvert.DeserializeObject<InstruementViewModel>(expenseVoucher.Instrument);

            if (expenseVoucher.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque || expenseVoucher.PaymentModeId == (byte)PaymentMode.CashCheque)
            {
                BankTransferViewModel bankTransfer = new BankTransferViewModel();

                bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                bankTransfer.Deposit = expenseVoucher.Amount;
                bankTransfer.PaymentDocumentName = instruementViewModel.PaymentDocument;
                bankTransfer.RequestBy = token.UserID;
                bankTransfer.RequestDate = expenseVoucher.ObjActionHistory.SubmittedDate;
                bankTransfer.TransferFromForm = (byte)TransferFromForm.ExpenseVoucher;
                bankTransfer.TransectionDate = (DateTime)await GetExpenseDateAsync(expenseVoucher, accessToken);
                bankTransfer.Status = (byte)TransferStatus.Requested;
                bankTransfer.IsFormVoucher = true;
                bankTransfer.Note = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId)
                    + " with id-" + expenseVoucher.ExpenseVoucherNo;

                BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/create", accessToken);
                //response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token, httpRequest);
                if (transfer != null)
                {
                    return true;
                }
            }
            else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.DepositeToBank)
            {
                bool result = await InsertIntoExternalTransfer(instruementViewModel, token, expenseVoucher, true, httpRequest, accessToken);
                //2 means cash
                if (result && instruementViewModel.IsCashCheque == "2")
                {
                    BankTransferViewModel bankTransfer = new BankTransferViewModel();

                    bankTransfer.BankAccountId = instruementViewModel.BankAccountId > 0 ? (long)instruementViewModel.BankAccountId : 0;
                    bankTransfer.Deposit = expenseVoucher.Amount;
                    bankTransfer.RequestBy = token.UserID;
                    bankTransfer.RequestDate = expenseVoucher.ObjActionHistory.SubmittedDate;
                    bankTransfer.TransectionDate = (DateTime)await GetExpenseDateAsync(expenseVoucher, accessToken);
                    bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                    bankTransfer.TransferFromForm = (byte)TransferFromForm.ExpenseVoucher;
                    bankTransfer.PaymentDocumentName = instruementViewModel.PaymentDocument;
                    bankTransfer.Status = (byte)TransferStatus.Requested;
                    bankTransfer.IsFormVoucher = true;
                    bankTransfer.Note = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId)
                        + " with id-" + expenseVoucher.ExpenseVoucherNo;

                    BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/create", accessToken);
                    //response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token, httpRequest);
                    if (transfer != null)
                    {
                        return true;
                    }
                }
                else
                    return true;
            }
            else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.MobileBanking)
            {
                MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                mobileBankTransfer.Deposit = expenseVoucher.Amount;
                mobileBankTransfer.RequestBy = token.UserID;
                mobileBankTransfer.TransectionDate = (DateTime)await GetExpenseDateAsync(expenseVoucher, accessToken);
                mobileBankTransfer.RequestDate = expenseVoucher.ObjActionHistory.SubmittedDate;
                mobileBankTransfer.TransferFrom = (byte)TransferFromForm.ExpenseVoucher;
                mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                mobileBankTransfer.Note = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId)
                    + " with id-" + expenseVoucher.ExpenseVoucherNo;

                MobileBankingTransfer transfer = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(mobileBankTransfer.ToString(), "MobileBankTransfer/create", accessToken);
                //response = await mobileBankingTransferBLL.CreateMobileBankingTransfer(mobileBankTransfer, response, token, httpRequest);
                if (transfer != null)
                {
                    return true;
                }
            }
            else if (expenseVoucher.PaymentModeId == (byte)PaymentMode.Due)
            {
                if (await InsertIntoExternalTransfer(instruementViewModel, token, expenseVoucher, false, httpRequest, accessToken))
                    return true;
            }
            return false;
        }
        public async Task<bool> InsertIntoExternalTransfer(InstruementViewModel instruementViewModel, UserAuthorization token,
            ExpenseVoucher expenseVoucher, bool isPaid, HttpRequest httpRequest, string accessToken)
        {
            ExternalTransferViewModel externalTransfer = new ExternalTransferViewModel();

            externalTransfer.ExternalPersonId = (long)instruementViewModel.ExternalId;
            externalTransfer.RequestDate = expenseVoucher.ObjActionHistory.SubmittedDate;
            externalTransfer.TransferDate = (DateTime)await GetExpenseDateAsync(expenseVoucher, accessToken);
            externalTransfer.RequestBy = token.UserID;
            externalTransfer.Paid = isPaid ? expenseVoucher.Amount : null;
            externalTransfer.Received = isPaid ? null : expenseVoucher.Amount;
            externalTransfer.PaymentDocumentName = instruementViewModel.PaymentDocument;
            externalTransfer.TransferFrom = (byte)TransferFromForm.ExpenseVoucher;
            externalTransfer.Status = (byte)TransferStatus.Requested;
            externalTransfer.ExternalTypeId = (byte)ExternalType.SuplierCompany;
            externalTransfer.IsFormVoucher = true;
            externalTransfer.Note = Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId)
                + " with id-" + expenseVoucher.ExpenseVoucherNo;

            ExternalPerson externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(externalTransfer.ToString(), "ExternalTransfer/create", accessToken);
            //ResponseMessage response = await externalTransferBLL.CreateExternalTransfer
            //    (externalTransfer, new ResponseMessage(), token, httpRequest);
            if (externalPerson != null)
            {
                return true;
            }
            return false;
        }
        public async Task<ResponseMessage> SearchExpenseVoucherAddData(ResponseMessage response,
            UserAuthorization token)
        {
            try
            {

            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<List<VoucherItemDetailsViewModel>> GetVoucherItemDetails<T>(long voucherId, byte VoucherType, string accessToken) where T : PrimaryKeyModel, IVoucherBaseClass
        {
            Type genericClass = typeof(Repository<>);
            Type constructedClass = genericClass.MakeGenericType(typeof(T));
            //SQL server connection instance
            ExpenseDbContext dbContext = new ExpenseDbContext();
            //MongoDb connection instance
            //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
            var created = (Repository<T>)Activator.CreateInstance(constructedClass, dbContext);

            List<T> value = await created.FilterListAsync(x => x.VoucherId == voucherId);
            List<VoucherItemDetailsViewModel> data = await InitialiseItemDetails(value, VoucherType, accessToken);
            return data;

        }
        public async Task<List<VoucherItemDetailsViewModel>> InitialiseItemDetails(object obj, byte VoucherType, string accessToken)
        {
            List<VoucherItemDetailsViewModel> voucherItemDetailsViewModels = new List<VoucherItemDetailsViewModel>();
            try
            {

                if (VoucherType == (byte)ExpenseType.GeneralExpense)
                {
                    var data = (List<GeneralExpense>)obj;
                    foreach (var item in data)
                    {
                        VoucherItemDetailsViewModel voucherItemDetailsViewModel = new VoucherItemDetailsViewModel
                        {
                            Name = item.ItemName,
                            ExpenseHeadName = expenseHeadRepository.Get(item.ExpenseHeadId).Name,
                            ExpenseNo = item.GeneralExpenseNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.ExpenseDate),
                            Amount = item.Amount,
                            ItemQty = item.Qty,
                            Unit = item.Unit
                        };
                        voucherItemDetailsViewModels.Add(voucherItemDetailsViewModel);
                    }
                }
                if (VoucherType == (byte)ExpenseType.FixedExpense)
                {
                    var data = (List<FixedExpense>)obj;
                    foreach (var item in data)
                    {
                        VoucherItemDetailsViewModel voucherItemDetailsViewModel = new VoucherItemDetailsViewModel
                        {
                            ExpenseHeadName = expenseHeadRepository.Get(item.ExpenseHeadId).Name,
                            ExpenseNo = item.FixedExpenseNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.FixedExpenseDate),
                            Name = serviceProviderRepository.Get(item.ServiceProviderId).ServiceProviderName,
                            Amount = item.Amount
                        };
                        voucherItemDetailsViewModels.Add(voucherItemDetailsViewModel);
                    }
                }
                if (VoucherType == (byte)ExpenseType.PurchaseGoods)
                {
                    var data = (List<PurchaseGood>)obj;
                    foreach (var item in data)
                    {
                        PurchasedGoodsDetails purchasedGoodsDetails = await purchaseGoodDetailsRepository.FilterOneAsync(x => x.PurchasedGoodsId == item.Id);
                        VoucherItemDetailsViewModel voucherItemDetailsViewModel = new VoucherItemDetailsViewModel
                        {
                            ExpenseHeadName = expenseHeadRepository.Get(item.ExpenseHeadId).Name,
                            ExpenseNo = item.PurchaseGoodNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.PurchaseDate),
                            Amount = item.Amount,
                            Name = purchasedProductsRepository.Get(purchasedGoodsDetails.ProductId).ProductName,
                            ItemQty = item.ItemQty,
                            Unit = item.Unit
                        };
                        voucherItemDetailsViewModels.Add(voucherItemDetailsViewModel);
                    }
                }
                if (VoucherType == (byte)ExpenseType.DiningExpense)
                {
                    var data = (List<DiningExpense>)obj;
                    foreach (var item in data)
                    {
                        long productId = 0;
                        Int64.TryParse(item.ProductName, out productId);
                        StockProduct stockProduct = null;
                        if (productId > 0)
                        {
                            stockProduct = await purchasedProductsRepository.GetAsync(productId);
                        }
                        VoucherItemDetailsViewModel voucherItemDetailsViewModel = new VoucherItemDetailsViewModel
                        {
                            ExpenseHeadName = expenseHeadRepository.Get(item.ExpenseHeadId).Name,
                            ExpenseNo = item.DiningExpenseNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.ExpenseDate),
                            Name = stockProduct == null ? item.ProductName : null,
                            StockProduct = stockProduct,
                            Amount = item.Amount,
                            ItemQty = item.Qty,
                            Unit = item.Unit
                        };
                        voucherItemDetailsViewModels.Add(voucherItemDetailsViewModel);
                    }
                }
                if (VoucherType == (byte)ExpenseType.SalaryPayment)
                {
                    var data = (List<EmployeeSalaryAllowancePayment>)obj;
                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                    foreach (var item in data)
                    {
                        VoucherItemDetailsViewModel voucherItemDetailsViewModel = new VoucherItemDetailsViewModel
                        {
                            ExpenseHeadName = expenseHeadRepository.Get(item.ExpenseHeadId).Name,
                            ExpenseNo = item.EmployeeSalaryAllowancePaymentNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.PaymentDate),
                            Name = employees.Find(x => x.Id == item.EmployeeId).EmployeeName,
                            Amount = item.Amount,
                        };
                        voucherItemDetailsViewModels.Add(voucherItemDetailsViewModel);
                    }
                }
            }
            catch (Exception e)
            {

            }
            return voucherItemDetailsViewModels;
        }
        public async Task<Object> GetEmployeeSalaryAllowancePaymentForTable(UserAuthorization token, string accessToken)
        {
            List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await ApiHelper.ApiPostAsync<List<EmployeeSalaryAllowancePayment>>("0", "EmployeeSalaryAllowancePayment/search", accessToken);
            employeeSalaryAllowancePayments = employeeSalaryAllowancePayments.Where(x => x.ObjActionHistory.CreatedBy == token.UserID).ToList();
            List<EmployeeSalaryAllowancePaymentForVoucher> tableDataVMs =
                new List<EmployeeSalaryAllowancePaymentForVoucher>();

            try
            {
                List<ExpenseHead> heads = await DataController.GetDataList<ExpenseHead>(token);
                List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.SalaryPayment);
                if (employeeSalaryAllowancePayments.Count > 0)
                {
                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    foreach (EmployeeSalaryAllowancePayment payment in employeeSalaryAllowancePayments)
                    {
                        EmployeeSalaryAllowancePaymentForVoucher tableDataVM = new EmployeeSalaryAllowancePaymentForVoucher
                        {
                            Id = payment.Id,
                            Amount = payment.Amount,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
                            ExpenseDate = payment.PaymentDate,
                            ExpenseNo = payment.EmployeeSalaryAllowancePaymentNo,
                            ExpenseHeadName = Formater.GetFormatedExpenseHeadName(expenseHeads, payment.ExpenseHeadId) + "(" +
                                employees.Find(x => x.Id == payment.EmployeeId).EmployeeName + ")",
                            EmployeeId = payment.EmployeeId,
                            CollectionDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
                            InstituteId = payment.InstituteId,
                            CampusId = payment.CampusId,
                            Status = payment.Status,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(payment.Status),
                            ResponsibleName = users.Find(x => x.Id == payment.ObjActionHistory.CreatedBy).FullName,
                            VoucherId = payment.VoucherId,
                            IsSalary = true
                        };
                        //EmployeeAllowancePayable employeeAllowancePayable = null;
                        if (payment.IsSalary)
                        {
                            tableDataVM.ItemName = "Payable as salary of " + (payment.PaymentDate.AddMonths(-1)).ToString("MMMM") + " - " + payment.PaymentDate.ToString("yyyy");
                        }
                        else
                        {
                            //employeeAllowancePayable = await employeeAllowancePayableRepository.GetAsync(
                            //    payment.AllowanceSettingId);
                            EmployeeAllowanceSettingTableViewModel employeeAlowanceSetting = await ApiHelper.ApiPostAsync<EmployeeAllowanceSettingTableViewModel>(payment.AllowanceSettingId.ToString(), "EmployeeAllowanceSetting/searchDetails", accessToken);

                            //EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(payment.AllowanceSettingId);
                            tableDataVM.ItemName = "Payable as allowance for " + (payment.PaymentDate.AddMonths(-1)).ToString("MMMM") + " - " +
                                payment.PaymentDate.ToString("yyyy") + employeeAlowanceSetting.AllowanceName;
                        }
                        tableDataVMs.Add(tableDataVM);
                    }
                }
            }
            catch (Exception e)
            {

            }
            return new { data = tableDataVMs };
        }
        public async Task<ResponseMessage> DeleteExpenseVoucher(RequestMessage request,
           ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExpenseVoucher expenseVoucher = await expenseVoucherRepository.GetAsync(id);
                    if (expenseVoucher != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExpenseVoucher>(expenseVoucher, "VoucherId"))
                        {
                            await expenseVoucherRepository.DeleteAsync(expenseVoucher);
                            response.Message = "Expense voucher delete successfully";
                            auditLog.Action = "Expense Voucher:Delete record with id " + expenseVoucher.Id;
                            auditLog.Result = "Success";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = expenseVoucher;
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
                        response.Message = "Not found any expense voucher";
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
        public async Task<DateTime?> GetExpenseDateAsync(ExpenseVoucher expenseVoucher, string accessToken)
        {
            DateTime? dateTime = null;
            if (expenseVoucher.ItemOfQty > 0)
            {
                if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.DiningExpense)
                {
                    List<DiningExpense> diningExpenses = await ApiHelper.ApiPostAsync<List<DiningExpense>>("0", "DiningExpense/search", accessToken);

                    DiningExpense diningExpense = diningExpenses.Find(x => x.VoucherId == expenseVoucher.Id);
                    if (diningExpense != null)
                    {
                        dateTime = diningExpense.ExpenseDate;
                    }
                }
                else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.FixedExpense)
                {
                    FixedExpense fixedExpense = await fixedExpenseRepository.FilterOneAsync(x => x.VoucherId == expenseVoucher.Id);
                    if (fixedExpense != null)
                    {
                        dateTime = fixedExpense.FixedExpenseDate;
                    }
                }
                else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.GeneralExpense)
                {
                    GeneralExpense generalExpense = await generalExpenseRepository.FilterOneAsync(x => x.VoucherId == expenseVoucher.Id);
                    if (generalExpense != null)
                    {
                        dateTime = generalExpense.ExpenseDate;
                    }
                }
                else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.PurchaseGoods)
                {
                    PurchaseGood purchaseGood = await purchaseGoodRepository.FilterOneAsync(x => x.VoucherId == expenseVoucher.Id);
                    if (purchaseGood != null)
                    {
                        dateTime = purchaseGood.PurchaseDate;
                    }
                }
                else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.SalaryPayment)
                {
                    List<EmployeeSalaryAllowancePayment> allowancePayments = await ApiHelper.ApiPostAsync<List<EmployeeSalaryAllowancePayment>>("0", "DiningExpense/search", accessToken);

                    EmployeeSalaryAllowancePayment payment = allowancePayments.Find(x => x.VoucherId == expenseVoucher.Id);
                    if (payment != null)
                    {
                        dateTime = payment.PaymentDate;
                    }
                }
                else if (expenseVoucher.ExpenseTypeId == (byte)ExpenseType.ProjectExpense)
                {

                }
            }
            return dateTime;
        }
    }
}
