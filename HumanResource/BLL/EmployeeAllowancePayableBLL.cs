using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeAllowancePayableBLL
    {
        List<EmployeeAllowancePayable> employeeAllowancePayables = new List<EmployeeAllowancePayable>();
        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
        private readonly IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository;
        private readonly IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository;
        private readonly IRepository<Employee> employeeRepository;

        public EmployeeAllowancePayableBLL(IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository,
            IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository,
            IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository,
            IRepository<Employee> employeeRepository)
        {
            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
            this.employeeAllowanceSettingDetailsRepository = employeeAllowanceSettingDetailsRepository;
            this.employeeAllowancePayableRepository = employeeAllowancePayableRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> searchEmployeeAllowancePayableForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeAllowancePayable> employeeAllowancePayables, MonthYearSelector monthYearSelector) = await DataController
                  .GetFilteredDataWithMonthAndYears<EmployeeAllowancePayable>("AppliedDate", request.Content, token);
                List<EmployeeSalaryAllowancePayableViewModel> employeeSalaryAllowancePayableViewModels = new List<EmployeeSalaryAllowancePayableViewModel>();
                if (employeeAllowancePayables.Count > 0)
                {
                    foreach (EmployeeAllowancePayable employeeAllowancePayable in employeeAllowancePayables)
                    {
                        DateTime date = employeeAllowancePayable.ApplicableFor;
                        EmployeeSalaryAllowancePayableViewModel employeeSalaryAllowancePayableViewModel = new EmployeeSalaryAllowancePayableViewModel
                        {
                            Id = employeeAllowancePayable.Id,
                            PaybleNo = employeeAllowancePayable.EmployeeAllowancePayableNo,
                            ApplicableDate = date,
                            ApplicableDateString = Formater.FormatDateddMMyyyy(date),
                            EmployeeName = employeeRepository.Get(employeeAllowancePayable.EmployeeId).EmployeeName,
                            Description = "Allowance payble as per allownce setting of " + date.ToString("MMMM") + " - "
                            + date.Year,
                            PaybleAmount = employeeAllowancePayable.Amount,
                        };
                        employeeSalaryAllowancePayableViewModels.Add(employeeSalaryAllowancePayableViewModel);
                    }
                }
                if (employeeAllowancePayables.Count > 0)
                {
                    response.ResponseObj = new { data = employeeSalaryAllowancePayableViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Allowance Payable";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<bool> CreateEmployeeAllowancePayable(UserAuthorization token, string accessToken)
        {
            try
            {
                IEnumerable<EmployeeAllowanceSetting> employeeAllowanceSettings = await employeeAllowanceSettingRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)Status.Active);
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    foreach (EmployeeAllowanceSetting employeeAllowanceSetting in employeeAllowanceSettings)
                    {
                        IEnumerable<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository
                                .FilterListAsync(x => x.AllowanceSettingId == employeeAllowanceSetting.Id);
                        if (employeeAllowanceSettingDetails.Count() > 0)
                        {
                            foreach (EmployeeAllowanceSettingDetails employeeAllowanceSettingDetail in employeeAllowanceSettingDetails)
                            {
                                DateTime? startDate = await GetDateToSalaryCount(token, employeeAllowanceSettingDetail, employeeAllowanceSetting);
                                if (startDate != null)
                                {
                                    List<AllowanceCount> allowanceCounts = await GetAllowanceCount((DateTime)startDate, employeeAllowanceSetting, employeeAllowanceSettingDetail.EmployeeId);
                                    foreach (AllowanceCount allowanceCount in allowanceCounts)
                                    {
                                        await InsertIntoEmployeeAllowancePayable(allowanceCount, employeeAllowanceSetting, employeeAllowanceSettingDetail, token, accessToken);
                                    }
                                }
                            }
                        }
                    }
                    if (employeeAllowancePayables.Count > 0)
                    {
                        await employeeAllowancePayableRepository.AddRangeAsync(employeeAllowancePayables);
                    }
                    transaction.Complete();
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public async Task<DateTime?> GetDateToSalaryCount(UserAuthorization token,
            EmployeeAllowanceSettingDetails employeeAllowanceSettingDetails, EmployeeAllowanceSetting employeeAllowanceSetting)
        {
            DateTime? toReturnDate = null;
            Employee employee = await employeeRepository.GetAsync(employeeAllowanceSettingDetails.EmployeeId).ConfigureAwait(false);

            List<EmployeeAllowancePayable> employeeAllowancePayables = await employeeAllowancePayableRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AllowanceSettingId == employeeAllowanceSettingDetails.AllowanceSettingId &&
                                x.EmployeeId == employeeAllowanceSettingDetails.EmployeeId);
            if (employeeAllowancePayables.Count > 0)
                toReturnDate = employeeAllowancePayables.OrderBy(x => x.ApplicableFor).LastOrDefault().ApplicableFor;
            else
            {
                if (employee.JoiningDate > employeeAllowanceSetting.ValidFrom)
                    toReturnDate = employee.JoiningDate;
                else toReturnDate = employeeAllowanceSetting.ValidFrom;
            }
            if (employee.Status != (byte)EmployeeStatus.Approved && (
                (employee.Status == (byte)EmployeeStatus.Terminated && ((DateTime)employee.TerminationDate).Date < ((DateTime)toReturnDate).Date)
            || (employee.Status == (byte)EmployeeStatus.Suspended && ((DateTime)employee.ObjActionHistory.SuspendedDate).Date < ((DateTime)toReturnDate).Date)))
            {
                toReturnDate = null;
            }
            return toReturnDate;
        }
        public async Task<List<AllowanceCount>> GetAllowanceCount(DateTime countFormDate, EmployeeAllowanceSetting employeeAllowanceSetting, long EmployeeId)
        {
            List<AllowanceCount> allowanceCounts = new List<AllowanceCount>();
            if (employeeAllowanceSetting.ApplicableTypeId != (byte)ApplicableType.Once)
            {
                DateTime todaysDate = employeeAllowanceSetting.ValidTo != null && employeeAllowanceSetting.ValidTo < DateTime.UtcNow
                    ? ((DateTime)employeeAllowanceSetting.ValidTo).AddDays(1) : DateTime.UtcNow;
                DateTime countingDate = countFormDate;
                while (countingDate.Date < todaysDate.Date)
                {
                    (DateTime firstDay, DateTime lastDay) = ApplicableDateCounter.GetStartToEndDate(employeeAllowanceSetting.ApplicableTypeId, countingDate);
                    if (lastDay.Date < todaysDate.Date)
                    {
                        allowanceCounts.Add(new AllowanceCount
                        {
                            ApplicableDate = new DateTime(countingDate.Month != 12 ? countingDate.Year
                                : countingDate.Year + 1, countingDate.Month != 12 ? countingDate.Month + 1 : 1, 1),
                            Amount = (decimal)employeeAllowanceSetting.Amount
                        });
                    }
                    countingDate = lastDay.AddDays(1);
                }
            }
            else
            {
                var allowancePayable = await employeeAllowancePayableRepository.FilterOneAsync(x => x.EmployeeId == EmployeeId
                    && x.ApplicableTypeId == (byte)ApplicableType.Once);
                if (allowancePayable == null)
                {
                    allowanceCounts.Add(new AllowanceCount
                    {
                        ApplicableDate = countFormDate,
                        Amount = employeeAllowanceSetting.Amount
                    });
                }
            }
            return allowanceCounts;
        }
        private async Task InsertIntoEmployeeAllowancePayable(AllowanceCount allowanceCount, EmployeeAllowanceSetting employeeAllowanceSetting,
            EmployeeAllowanceSettingDetails employeeAllowanceSettingDetails, UserAuthorization token, string accessToken)
        {
            CodeAndId codeAndId;
            if (employeeAllowancePayables.Count > 0)
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAllowancePayable>(employeeAllowancePayables,
                    employeeAllowanceSetting.CampusId, employeeAllowanceSetting.InstituteId, accessToken).ConfigureAwait(false);
            }
            else
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAllowancePayable>(
                    await employeeAllowancePayableRepository.GetAsync().ConfigureAwait(false), employeeAllowanceSetting.CampusId,
                    employeeAllowanceSetting.InstituteId, accessToken).ConfigureAwait(false);
            }
            EmployeeAllowancePayable employeeAllowancePayable = new EmployeeAllowancePayable
            {
                Id = codeAndId.Id + 1,
                EmployeeAllowancePayableNo = codeAndId.No,
                EmployeeId = employeeAllowanceSettingDetails.EmployeeId,
                InstituteId = token.InstituteID,
                CampusId = token.CampusID,
                ApplicableTypeId = employeeAllowanceSetting.ApplicableTypeId,
                ApplicableFor = allowanceCount.ApplicableDate.AddMonths(-1),
                AppliedDate = DateTime.UtcNow,
                Amount = allowanceCount.Amount,
                AllowanceSettingId = employeeAllowanceSetting.Id,
                Status = (byte)Status.Active
            };
            employeeAllowancePayables.Add(employeeAllowancePayable);
        }
    }
    public class AllowanceCount
    {
        public decimal Amount { get; set; }
        public DateTime ApplicableDate { get; set; }
    }
}
