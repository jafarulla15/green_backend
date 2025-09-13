using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Expense.Common;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class GeneralExpenseBLL
    {
        private readonly IRepository<GeneralExpense> generalExpenseRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<StockProduct> stockProductRepository;
        AuditLog auditLog = new AuditLog();        
        public GeneralExpenseBLL(IRepository<GeneralExpense> generalRepository, IRepository<ExpenseHead> expenseHeadRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<StockProduct> stockProductRepository)
        {
            this.generalExpenseRepository = generalRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.stockProductRepository = stockProductRepository;
        }
        public async Task<ResponseMessage> CreateGeneralExpense(GeneralExpenseViewModel model, UserAuthorization token,
            ResponseMessage response, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<GeneralExpense>
                    (await generalExpenseRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                GeneralExpense generalExpense = new GeneralExpense
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    GeneralExpenseNo = codeAndId.No,
                    Amount = model.Amount,
                    ExpenseDate = AppHelper.GetDateWithTimeSpan(model.ExpenseDate),
                    ExpenseHeadId = model.ExpenseHeadId,
                    IsStockItem = model.IsStockItem,
                    ItemName = model.ItemName,
                    Note = model.Note,
                    Qty = model.Qty,
                    Rate = model.Rate,
                    Unit = model.Unit,
                    ResponsibleId = token.UserID,
                    Status = (byte)ExpenseVoucherStatus.Created
                };
                (generalExpense, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<GeneralExpense>
                    ("Create", generalExpense, token);
                GeneralExpense result = await generalExpenseRepository.AddAsync(generalExpense);
                if (result != null)
                {
                    auditLog.Action = "General Expense:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.ResponseObj = result;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> EditGeneralExpense(GeneralExpenseViewModel data, UserAuthorization token,
            ResponseMessage response, HttpRequest httpRequest)
        {
            try
            {
                bool isChanges = false;
                GeneralExpense generalExpense = await generalExpenseRepository.GetAsync(data.Id);
                GeneralExpense oldGeneralExpense = HistoryDetector.CloneObject<GeneralExpense>(generalExpense);
                generalExpense.CampusId = data.CampusId > 0 ? (long)data.CampusId : token.CampusID;
                generalExpense.Amount = data.Amount;
                generalExpense.Rate = data.Rate;
                generalExpense.Qty = data.Qty;
                generalExpense.Unit = data.Unit;
                generalExpense.ItemName = data.ItemName;
                generalExpense.IsStockItem = data.IsStockItem;
                generalExpense.ExpenseHeadId = data.ExpenseHeadId;
                generalExpense.ExpenseDate = data.ExpenseDate;
                generalExpense.Note = data.Note;

                HistoryDetector.ObjectChangeDetector<GeneralExpense>(oldGeneralExpense, generalExpense, token, out isChanges, auditLog);
                if (isChanges)
                {
                    GeneralExpense result = await generalExpenseRepository.UpdateAsync(generalExpense);
                    response.ResponseObj = result;
                    auditLog.Result = "Success";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }

        public async Task<ResponseMessage> SearchGeneralExpense(long id,
            ResponseMessage response, UserAuthorization token)
        {
            if (id == 0)
            {
                List<GeneralExpense> generalExpenses = await DataController.GetDataList<GeneralExpense>(token);
                response.ResponseObj = generalExpenses;
            }
            else
            {
                GeneralExpense generalExpense = await generalExpenseRepository.GetAsync(id);
                if (DataController.IsReturnable(generalExpense, token))
                {
                    response.ResponseObj = generalExpense;
                }
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteGeneralExpense(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    GeneralExpense generalExpense = await generalExpenseRepository.GetAsync(id);
                    if (generalExpense != null && generalExpense.VoucherId == null)
                    {
                        await generalExpenseRepository.DeleteAsync(generalExpense);
                        auditLog.Action = "General Expense:Delete record with id " + generalExpense.Id;
                        auditLog.Result = "Success";
                        response.Message = "General Expense Deleted Successfully with id: " + generalExpense.GeneralExpenseNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = generalExpense;
                    }
                    else
                    {
                        response.Message = "Not found any General Expense!";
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
        public async Task<ResponseMessage> SearchGeneralExpenseForTable(ResponseMessage response, RequestMessage requestMessage,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<GeneralExpense> generalExpenses, MonthYearSelector monthYearSelector) = (new List<GeneralExpense>(), new MonthYearSelector());
                var setting = new { searchKey = new { data = new Object(), obj = new Object() }, isVoucherId = false };
                dynamic searchKey = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                bool isForVoucher = searchKey.isVoucherId;
                var s = searchKey.searchKey;
                if (isForVoucher)
                {
                    //generalExpenses = await DataController.GetDataListWithExpression<GeneralExpense>(x => x.ObjActionHistory.CreatedBy == token.UserID, token);
                    generalExpenses = await DataController.GetDataList<GeneralExpense>(token);
                    generalExpenses = generalExpenses.FindAll(x => x.ObjActionHistory.CreatedBy == token.UserID);
                }
                else
                {
                    string data = JsonConvert.SerializeObject(searchKey.searchKey);
                    (generalExpenses, monthYearSelector) = await DataController.GetFilteredDataWithMonthAndYears<GeneralExpense>("ExpenseDate", data, token);
                }
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                
                List<GeneralExpenseDetailsViewModel> generalExpenseDetailsViewModels = new List<GeneralExpenseDetailsViewModel>();
                foreach (GeneralExpense generalExpense in generalExpenses)
                {
                    var voucher = await expenseVoucherRepository.GetAsync(generalExpense.VoucherId);
                    GeneralExpenseDetailsViewModel generalExpenseDetailsViewModel = new GeneralExpenseDetailsViewModel
                    {
                        Id = generalExpense.Id,
                        InstituteId = generalExpense.InstituteId,
                        CampusId = generalExpense.CampusId,
                        GeneralExpenseNo = generalExpense.GeneralExpenseNo,
                        ExpenseDateString = Formater.FormatDateddMMyyyy(generalExpense.ExpenseDate),
                        VoucherNo = voucher == null ? null : voucher.ExpenseVoucherNo,
                        VoucherId = generalExpense.VoucherId,
                        ItemName = generalExpense.IsStockItem ?
                            stockProductRepository.Get(Convert.ToInt64(generalExpense.ItemName)).ProductName : generalExpense.ItemName,
                        IsStockItem = generalExpense.IsStockItem,
                        Amount = generalExpense.Amount,
                        Qty = generalExpense.Qty,
                        Rate = generalExpense.Rate,
                        Unit = generalExpense.Unit,
                        Note = generalExpense.Note,
                        Status = generalExpense.Status,
                        ExpenseNo = generalExpense.GeneralExpenseNo,
                        ExpenseDate = generalExpense.ExpenseDate,
                        StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(generalExpense.Status),
                        ResponsiblePerson = generalExpense.ResponsibleId > 0 ? users.Find(x => x.Id == generalExpense.ResponsibleId).FullName :
                            users.Find(x => x.Id == generalExpense.ObjActionHistory.CreatedBy).FullName
                    };
                    var parentExpenseHeads = await expenseHeadRepository.GetAsync();
                    ExpenseHead expenseHead = parentExpenseHeads.Where(e => e.Id == generalExpense.ExpenseHeadId).FirstOrDefault();
                    if (expenseHead != null)
                    {
                        while (0 < expenseHead.ParentId)
                        {
                            ExpenseHead parentExpenseHead = parentExpenseHeads.Where(e => e.Id == expenseHead.ParentId).FirstOrDefault();
                            if (parentExpenseHead != null)
                            {
                                expenseHead.Name = parentExpenseHead.Name + " > " + expenseHead.Name;
                                expenseHead.ParentId = parentExpenseHead.ParentId;
                            }
                        }
                        generalExpenseDetailsViewModel.ExpenseHeadName = expenseHead.Name;
                    }
                    generalExpenseDetailsViewModels.Add(generalExpenseDetailsViewModel);
                }
                response.ResponseObj = new { data = generalExpenseDetailsViewModels, monthYearSelector };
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
                    GeneralExpense generalExpense = await generalExpenseRepository.GetAsync(id);

                    if (generalExpense != null && DataController.IsReturnable(generalExpense, token))
                    {
                        long itemId;
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                        
                        GeneralExpenseDetailsViewModel generalExpenseDetailsViewModel = new GeneralExpenseDetailsViewModel
                        {
                            GeneralExpenseNo = generalExpense.GeneralExpenseNo,
                            VoucherId = generalExpense.VoucherId,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(generalExpense.ExpenseDate),
                            VoucherNo = generalExpense.VoucherId > 0 ? expenseVoucherRepository.Get(generalExpense.VoucherId).ExpenseVoucherNo : null,
                            ItemName = long.TryParse(generalExpense.ItemName, out itemId) == true ? stockProductRepository.Get(itemId).ProductName : generalExpense.ItemName,
                            IsStockProductString = generalExpense.IsStockItem == true ? "Stock Product" : "Non-Stock Product",
                            Amount = generalExpense.Amount,
                            Note = generalExpense.Note,
                            Unit = generalExpense.Unit,
                            ExpenseHeadName = expenseHeadRepository.Get(generalExpense.ExpenseHeadId).Name,
                            ActionHistory = await HistoryDetector.GetHistory(generalExpense.ActionHistory, accessToken),
                            Status = generalExpense.Status,
                            Qty = generalExpense.Qty,
                            Rate = generalExpense.Rate,
                            ResponsiblePerson = generalExpense.ResponsibleId > 0 ? users.Find(x => x.Id == generalExpense.ResponsibleId).FullName :
                                users.Find(x => x.Id == generalExpense.ObjActionHistory.CreatedBy).FullName,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(generalExpense.Status)
                        };
                        response.ResponseObj = generalExpenseDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any General Expense";
                }
                auditLog.Result = "Success";
                auditLog.Action = "General Expense:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ExpenseHead> heads = await DataController.GetActiveDataListAsync<ExpenseHead>(token);
                List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.GeneralExpense);
                List<GeneralExpense> generalExpenses = await DataController.GetDataList<GeneralExpense>(token);
                string[] units = generalExpenses.Where(x => x.Unit != null).Select(x => x.Unit).Distinct().ToArray();
                List<StockProduct> products = await DataController.GetActiveDataListAsync<StockProduct>(token);
                List<StockProduct> stockProducts = products.FindAll(x => x.StockProductType == (byte)StockProductType.GeneralStockProduct);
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
                    response.ResponseObj = new { expenseHeads = expenseHeads, units = units, stockProducts = stockProducts };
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
