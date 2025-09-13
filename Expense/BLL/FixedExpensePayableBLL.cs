using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Expense.BLL
{
    public class FixedExpensePayableBLL
    {
        private readonly IRepository<FixedExpensePayable> fixedExpensePayableRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<FixedExpenseSetting> fixedExpenseSettingRepository;
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;
        List<FixedExpensePayable> fixedExpensePayables = new List<FixedExpensePayable>();
        public FixedExpensePayableBLL(IRepository<FixedExpensePayable> fixedExpensePayableRepository,
            IRepository<ExpenseHead> expenseHeadRepository, IRepository<FixedExpenseSetting>
            fixedExpenseSettingRepository, IRepository<FixedExpense> fixedExpenseRepository,
            IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.fixedExpensePayableRepository = fixedExpensePayableRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.fixedExpenseSettingRepository = fixedExpenseSettingRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.serviceProviderRepository = serviceProviderRepository;
        }
        public async Task<ResponseMessage> SearchFixedExpensePayableForTable(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FixedExpensePayable> fixedExpensePayables, MonthYearSelector monthYearSelector) = await DataController
                   .GetFilteredDataWithMonthAndYears<FixedExpensePayable>("AppliedDate", request.Content, token);

                List<FixedExpensePayableViewModel> fixedExpensePayableViewModels = new List<FixedExpensePayableViewModel>();

                if (fixedExpensePayables.Count > 0)
                {
                    foreach (FixedExpensePayable fixedExpensePayable in fixedExpensePayables)
                    {
                        FixedExpensePayableViewModel fixedExpensePayableViewModel = new FixedExpensePayableViewModel
                        {
                            Id = fixedExpensePayable.Id,
                            FixedExpensePayableNo = fixedExpensePayable.FixedExpensePayableNo,
                            ServiceProviderName = serviceProviderRepository.Get(fixedExpensePayable.ServiceProviderId).ServiceProviderName,
                            ExpenseHeadName = expenseHeadRepository.Get(fixedExpensePayable.ExpenseHeadId).Name,
                            ExpenseAmount = fixedExpensePayable.ExpenseAmount,
                            ApplicableDate = fixedExpensePayable.ApplicableFor,
                            ApplicableDateString = Formater.FormatDateddMMyyyy(fixedExpensePayable.ApplicableFor),
                            PayableTypeName = Enum.GetName(typeof(ApplicableType), fixedExpensePayable.PayableTypeId),
                            InstituteId = fixedExpensePayable.InstituteId,
                            CampusId = fixedExpensePayable.CampusId,
                            Status = fixedExpensePayable.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(fixedExpensePayable.Status),
                        };
                        fixedExpensePayableViewModels.Add(fixedExpensePayableViewModel);
                    }
                    if (fixedExpensePayables != null)
                    {
                        response.ResponseObj = new { data = fixedExpensePayableViewModels, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Fixed Expense Payble";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchFixedExpensePayable(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                FixedExpense fixedExpense = JsonConvert.DeserializeObject<FixedExpense>(request.Content);
                if (fixedExpense != null)
                {
                    List<FixedExpensePayable> payables = await DataController.GetDataList<FixedExpensePayable>(token);
                    List<FixedExpensePayable> fixedExpensePayable = payables.FindAll(x => x.ServiceProviderId == fixedExpense.ServiceProviderId && x.ExpenseHeadId == fixedExpense.ExpenseHeadId);
                    if (fixedExpensePayable.Count > 0)
                    {
                        List<FixedExpense> fixedExpenses = await fixedExpenseRepository.FilterListAsync(x =>
                            x.ServiceProviderId == fixedExpense.ServiceProviderId && x.ExpenseHeadId == fixedExpense.ExpenseHeadId
                            && x.Status == (byte)ExpenseVoucherStatus.Approved);
                        decimal totalPayable = fixedExpensePayable.Sum(x => x.ExpenseAmount);
                        decimal totalPaid = fixedExpenses.Count > 0 ? fixedExpenses.Sum(x => x.Amount) : 0;
                        decimal nowPayable = totalPayable - totalPaid;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = new { payable = nowPayable };
                    }
                    else
                    {
                        response.Message = "No found any Payable with Provider Name: " + serviceProviderRepository.Get(fixedExpense.ServiceProviderId).ServiceProviderName +
                            " And Expense Head: " + expenseHeadRepository.Get(fixedExpense.ExpenseHeadId).Name;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<FixedExpensePayable> fixedExpensePayables = await fixedExpensePayableRepository.FilterListAsync
                        (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    if (fixedExpensePayables != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpensePayables;
                    }
                    else
                    {
                        response.Message = "No Data in Fixed Expense Setting";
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
        public async Task<bool> CreateFeePayable(ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                IEnumerable<FixedExpenseSetting> validFixedExpenseSettings = await fixedExpenseSettingRepository.FilterListAsync(x =>
                x.ValidFrom < DateTime.Now && x.ValidTo > DateTime.Now && x.Status == (byte)Status.Active);
                foreach (FixedExpenseSetting validFixedExpenseSetting in validFixedExpenseSettings)
                {
                    byte feeType = (byte)validFixedExpenseSetting.PayableType;
                    if (feeType == (byte)ApplicableType.Once)
                    {
                        await CreateOnceFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Yearly)
                    {
                        await CreateYearlyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Halfyearly)
                    {
                        await CreateHalfYearlyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Quarterly)
                    {
                        await CreateQuarterlyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Monthly)
                    {
                        await CreateMonthlyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Weekly)
                    {
                        await CreateWeeklyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                    else if (feeType == (byte)ApplicableType.Daily)
                    {
                        await CreateDailyFeePayable(token, validFixedExpenseSetting, accessToken);
                    }
                }
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    if (fixedExpensePayables.Count > 0)
                    {
                        List<FixedExpensePayable> result = await fixedExpensePayableRepository.AddRangeAsync(fixedExpensePayables);
                        if (result.Count > 0)
                        {
                            transaction.Complete();
                            return true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return false;
        }
        private async Task CreateOnceFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Once);
            if (fixedExpenseFeePayables.Count() == 0)
            {
                await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
            }
        }
        private async Task CreateYearlyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
             x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
             ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Yearly);

            double yearCount = Math.Ceiling((DateTime.Now - Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays / 365);
            if (fixedExpenseFeePayables.Count() < yearCount)
            {
                await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
            }
        }
        private async Task CreateHalfYearlyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Halfyearly);

            double monthCount = Math.Ceiling(((DateTime.Now - Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays / 30) / 6);
            if (fixedExpenseFeePayables.Count() < monthCount)
            {
                for (int i = fixedExpenseFeePayables.Count(); i < monthCount; i++)
                {
                    await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
                }
            }
        }
        private async Task CreateQuarterlyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Quarterly);

            int count = fixedExpenseFeePayables.Count();
            double monthCount = Math.Ceiling(((DateTime.Now - Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays / 30) / 3);
            if (count < monthCount)
            {
                for (int i = count; count < monthCount; count++)
                {
                    await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
                }
            }
        }
        private async Task CreateMonthlyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (byte)ApplicableType.Monthly && x.ApplicableFor.Year == DateTime.Now.Year);
            int count = fixedExpenseFeePayables.Count();
            var monthCount = Math.Round(Convert.ToDouble((DateTime.Now -
                    Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays / 30), 0, MidpointRounding.AwayFromZero);
            if (count < monthCount)
            {
                for (int i = count; i < monthCount; i++)
                {
                    await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
                }
            }
        }
        private async Task CreateWeeklyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Weekly);
            double weekCount = Math.Ceiling(Convert.ToDouble((DateTime.Now - Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays / 7));
            if (fixedExpenseFeePayables.Count() < weekCount)
            {
                for (int i = fixedExpenseFeePayables.Count(); i < weekCount; i++)
                {
                    await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
                }
            }
        }
        private async Task CreateDailyFeePayable(UserAuthorization token, FixedExpenseSetting fixedExpenseSetting, string accessToken)
        {
            IEnumerable<FixedExpensePayable> fixedExpenseFeePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ServiceProviderId == fixedExpenseSetting.
            ServiceProviderId && x.PayableTypeId == (int)ApplicableType.Daily &&
            Convert.ToDateTime(x.ApplicableFor).Year == Convert.ToDateTime(DateTime.Now).Year);
            double daysCount = Math.Ceiling(Convert.ToDouble((DateTime.Now - Convert.ToDateTime(fixedExpenseSetting.ValidFrom)).TotalDays));
            if (fixedExpenseFeePayables.Count() < daysCount)
            {
                for (int i = fixedExpenseFeePayables.Count(); i < daysCount; i++)
                {
                    await InsertIntoFixedFeePayable(fixedExpenseSetting, token, accessToken);
                }
            }
        }
        private async Task InsertIntoFixedFeePayable(FixedExpenseSetting fixedExpenseSetting, UserAuthorization token,
            string accessToken)
        {
            try
            {
                CodeAndId codeAndId = new CodeAndId();
                if (fixedExpensePayables.Count > 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FixedExpensePayable>(fixedExpensePayables,
                        fixedExpenseSetting.CampusId, fixedExpenseSetting.InstituteId, accessToken);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FixedExpensePayable>(await fixedExpensePayableRepository.GetAsync(),
                        fixedExpenseSetting.CampusId, fixedExpenseSetting.InstituteId, accessToken);
                }
                FixedExpensePayable fixedExpensePayable = new FixedExpensePayable
                {
                    Id = codeAndId.Id + 1,
                    ApplicableFor = DateTime.Now,
                    AppliedDate = DateTime.UtcNow,
                    CampusId = fixedExpenseSetting.CampusId,
                    ExpenseAmount = fixedExpenseSetting.Amount,
                    ExpenseHeadId = fixedExpenseSetting.ExpenseHeadId,
                    FixedExpensePayableNo = codeAndId.No,
                    InstituteId = fixedExpenseSetting.InstituteId,
                    PayableTypeId = fixedExpenseSetting.PayableType,
                    ServiceProviderId = fixedExpenseSetting.ServiceProviderId,
                    FixedExpenseSettingId = fixedExpenseSetting.Id,
                    Status = (byte)Status.Active
                };
                fixedExpensePayables.Add(fixedExpensePayable);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
