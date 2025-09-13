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
    public class FixedExpenseBLL
    {
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;
        AuditLog auditLog = new AuditLog();

        public FixedExpenseBLL(IRepository<FixedExpense> fixedExpenseRepository, IRepository<ExpenseHead> expenseHeadRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.serviceProviderRepository = serviceProviderRepository;
        }
        public async Task<ResponseMessage> CreateFixedExpense(RequestMessage request, UserAuthorization token,
            HttpRequest httpRequest, string accessToken)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                FixedExpenseViewModel model = JsonConvert.DeserializeObject<FixedExpenseViewModel>(request.Content);
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FixedExpense>(await fixedExpenseRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                FixedExpense fixedExpense = new FixedExpense()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    FixedExpenseNo = codeAndId.No,
                    ExpenseHeadId = model.ExpenseHeadId,
                    FixedExpenseDate = AppHelper.GetDateWithTimeSpan(model.FixedExpenseDate),
                    ServiceProviderId = model.ServiceProviderId,
                    Amount = model.Amount,
                    Note = model.Note,
                    ResponsibleId = token.UserID,
                    Status = (byte)ExpenseVoucherStatus.Created
                };
                (fixedExpense, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FixedExpense>("Create", fixedExpense, token);
                FixedExpense result = await fixedExpenseRepository.AddAsync(fixedExpense);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Fixed Expense:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Fixed Expense Created Successfully With ID: " + result.FixedExpenseNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Fixed Expense";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateFixedExpense(FixedExpenseViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                FixedExpense fixedExpense = await fixedExpenseRepository.GetAsync((long)model.Id);
                FixedExpense oldFixedExpense = HistoryDetector.CloneObject<FixedExpense>(fixedExpense);
                if (fixedExpense != null)
                {
                    bool isChanges = false;
                    fixedExpense.Id = (long)model.Id;
                    fixedExpense.InstituteId = (long)model.InstituteId;
                    fixedExpense.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    fixedExpense.ExpenseHeadId = model.ExpenseHeadId;
                    fixedExpense.Amount = model.Amount;
                    fixedExpense.FixedExpenseDate = model.FixedExpenseDate;
                    fixedExpense.Note = model.Note;
                    fixedExpense.ServiceProviderId = model.ServiceProviderId;
                    fixedExpense.VoucherId = model.VoucherId;

                    HistoryDetector.ObjectChangeDetector<FixedExpense>(oldFixedExpense, fixedExpense, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        FixedExpense result = await fixedExpenseRepository.UpdateAsync(fixedExpense);
                        response.ResponseObj = result;
                        auditLog.Result = "Success";
                        response.Message = "Fixed Expense Updated Successfully";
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Fixed Expense Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteFixedExpense(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FixedExpense fixedExpense = await fixedExpenseRepository.GetAsync(id);
                    if (fixedExpense != null && fixedExpense.VoucherId == null)
                    {
                        await fixedExpenseRepository.DeleteAsync(fixedExpense);
                        auditLog.Action = "Fixed Expense:Delete record with id " + fixedExpense.Id;
                        auditLog.Result = "Success";
                        response.Message = "Fixed Expense Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpense;
                    }
                    else
                    {
                        response.Message = "Not found any Fixed Expense";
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
        public async Task<ResponseMessage> SearchFixedExpense(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FixedExpense fixedExpense = await fixedExpenseRepository.GetAsync(id);
                    if (fixedExpense != null && DataController.IsReturnable(fixedExpense, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpense;
                    }
                    else
                    {
                        response.Message = "No found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<FixedExpense> fixedExpenses = await DataController.GetDataList<FixedExpense>(token);
                    if (fixedExpenses.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpenses;
                    }
                    else
                    {
                        response.Message = "No Data in Fixed Expense";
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
        public async Task<ResponseMessage> SearchFixedExpenseForTable(ResponseMessage response, RequestMessage requestMessage,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FixedExpense> fixedExpenses, MonthYearSelector monthYearSelector) = (new List<FixedExpense>(), new MonthYearSelector());
                var setting = new { searchKey = new { data = new Object(), obj = new Object() }, isVoucherId = false };
                dynamic searchKey = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                bool isForVoucher = searchKey.isVoucherId;
                var s = searchKey.searchKey;
                if (isForVoucher)
                {
                    //fixedExpenses = await DataController.GetDataListWithExpression<FixedExpense>(x => x.ObjActionHistory.CreatedBy == token.UserID, token);
                    fixedExpenses = await DataController.GetDataList<FixedExpense>(token);
                    fixedExpenses = fixedExpenses.FindAll(x => x.ObjActionHistory.CreatedBy == token.UserID);
                }
                else
                {
                    string data = JsonConvert.SerializeObject(searchKey.searchKey);
                    (fixedExpenses, monthYearSelector) = await DataController.GetFilteredDataWithMonthAndYears<FixedExpense>("FixedExpenseDate", data, token);
                }
                List<FixedExpenseDetailsViewModel> fixedExpenseDetailsViewModels = new List<FixedExpenseDetailsViewModel>();

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                foreach (FixedExpense fixedExpense in fixedExpenses)
                {
                    string name = serviceProviderRepository.Get(fixedExpense.ServiceProviderId).ServiceProviderName;
                    FixedExpenseDetailsViewModel fixedExpenseDetailsViewModel = new FixedExpenseDetailsViewModel
                    {
                        Id = fixedExpense.Id,
                        FixedExpenseNo = fixedExpense.FixedExpenseNo,
                        Amount = fixedExpense.Amount,
                        ServiceProviderName = name,
                        FixedExpenseDateString = Formater.FormatDateddMMyyyy(fixedExpense.FixedExpenseDate),
                        CampusId = fixedExpense.CampusId,
                        Status = fixedExpense.Status,
                        StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(fixedExpense.Status),
                        FixedExpenseDate = fixedExpense.FixedExpenseDate,
                        ExpenseNo = fixedExpense.FixedExpenseNo,
                        ExpenseDate = fixedExpense.FixedExpenseDate,
                        ItemName = name,
                        VoucherId = fixedExpense.VoucherId,
                        ResponsibleName = fixedExpense.ResponsibleId > 0 ? users.Find(x => x.Id == fixedExpense.ResponsibleId).FullName :
                            users.Find(x => x.Id == fixedExpense.ObjActionHistory.CreatedBy).FullName,
                        ExpenseDateString = Formater.FormatDateddMMyyyy(fixedExpense.FixedExpenseDate),
                        VoucherIdString = fixedExpense.VoucherId > 0 ?
                                expenseVoucherRepository.Get(fixedExpense.VoucherId).ExpenseVoucherNo : null,
                    };
                    var parentExpenseHeads = await expenseHeadRepository.GetAsync();
                    ExpenseHead expenseHead = parentExpenseHeads.Where(e => e.Id == fixedExpense.ExpenseHeadId).FirstOrDefault();
                    if (expenseHead != null)
                    {
                        if (0 < expenseHead.ParentId)
                        {
                            ExpenseHead parentExpenseHead = parentExpenseHeads.Where(e => e.Id == expenseHead.ParentId).FirstOrDefault();
                            if (parentExpenseHead != null)
                            {
                                expenseHead.Name = parentExpenseHead.Name + " > " + expenseHead.Name;
                                expenseHead.ParentId = parentExpenseHead.ParentId;
                            }
                        }
                        fixedExpenseDetailsViewModel.ExpenseHeadName = expenseHead.Name;
                    }
                    else
                    {
                        fixedExpenseDetailsViewModel.ExpenseHeadName = null;
                    }
                    fixedExpenseDetailsViewModels.Add(fixedExpenseDetailsViewModel);
                }
                if (fixedExpenseDetailsViewModels.Count > 0)
                {
                    response.ResponseObj = new { data = fixedExpenseDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "No Fixed Expense Setting Data is Found";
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
                    FixedExpense fixedExpense = await fixedExpenseRepository.GetAsync(id);

                    if (fixedExpense != null && DataController.IsReturnable(fixedExpense, token))
                    {
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                        FixedExpenseDetailsViewModel fixedExpenseDetailsViewModel = new FixedExpenseDetailsViewModel
                        {
                            FixedExpenseNo = fixedExpense.FixedExpenseNo,
                            ServiceProviderName = serviceProviderRepository.Get(fixedExpense.ServiceProviderId).ServiceProviderName,
                            ExpenseHeadName = expenseHeadRepository.Get(fixedExpense.ExpenseHeadId).Name,
                            VoucherNo = fixedExpense.VoucherId != null ? expenseVoucherRepository.Get(fixedExpense.VoucherId).ExpenseVoucherNo : null,
                            Amount = fixedExpense.Amount,
                            Note = fixedExpense.Note,
                            FixedExpenseDateString = Formater.FormatDateddMMyyyy(fixedExpense.FixedExpenseDate),
                            ActionHistory = await HistoryDetector.GetHistory(fixedExpense.ActionHistory, accessToken),
                            Status = fixedExpense.Status,
                            ResponsibleName = fixedExpense.ResponsibleId > 0 ? users.Find(x => x.Id == fixedExpense.ResponsibleId).FullName :
                            users.Find(x => x.Id == fixedExpense.ObjActionHistory.CreatedBy).FullName,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(fixedExpense.Status)
                        };
                        response.ResponseObj = fixedExpenseDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fixed Expense";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Fixed Expense:Search Details for id " + id;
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
