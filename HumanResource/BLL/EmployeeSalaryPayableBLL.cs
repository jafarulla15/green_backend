using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeSalaryPayableBLL
    {
        List<EmployeeSalaryPayable> employeeSalaryPayables = new List<EmployeeSalaryPayable>();
        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
        private readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAttendance> employeeAttendanceRepository;
        private readonly IRepository<EmployeeAttendanceDetails> employeeAttendanceDetailsRepository;

        public EmployeeSalaryPayableBLL(IRepository<EmployeeSalarySetting> employeeSalarySettingRepository,
            IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository, IRepository<Employee> employeeRepository,
            IRepository<EmployeeAttendance> employeeAttendanceRepository,
            IRepository<EmployeeAttendanceDetails> employeeAttendanceDetailsRepository)
        {
            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
            this.employeeRepository = employeeRepository;
            this.employeeAttendanceRepository = employeeAttendanceRepository;
            this.employeeAttendanceDetailsRepository = employeeAttendanceDetailsRepository;
        }
        public async Task<ResponseMessage> searchEmployeeSalaryPayableForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeSalaryPayable> employeeSalaryPayables, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<EmployeeSalaryPayable>("ApplicableFor", request.Content, token);
                List<EmployeeSalaryAllowancePayableViewModel> employeeSalaryAllowancePayableViewModels = new List<EmployeeSalaryAllowancePayableViewModel>();
                if (employeeSalaryPayables.Count > 0)
                {
                    foreach (EmployeeSalaryPayable employeeSalaryPayable in employeeSalaryPayables)
                    {
                        DateTime Date = employeeSalaryPayable.ApplicableFor;
                        EmployeeSalaryAllowancePayableViewModel employeeSalaryAllowancePayableViewModel = new EmployeeSalaryAllowancePayableViewModel
                        {
                            Id = employeeSalaryPayable.Id,
                            PaybleNo = employeeSalaryPayable.EmployeeSalaryPayableNo,
                            ApplicableDate = Date,
                            ApplicableDateString = Formater.FormatDateddMMyyyy(Date),
                            AppliedDate = employeeSalaryPayable.AppliedDate,
                            AppliedDateString = Formater.FormatDateddMMyyyy(employeeSalaryPayable.AppliedDate),
                            EmployeeName = employeeRepository.Get(employeeSalaryPayable.EmployeeId).EmployeeName,
                            Description = "Payble as per salary setting of " + Date.ToString("MMMM") + " - "
                            + Date.Year,
                            PaybleAmount = employeeSalaryPayable.PayableAmount,
                        };
                        employeeSalaryAllowancePayableViewModels.Add(employeeSalaryAllowancePayableViewModel);
                    }
                }
                if (employeeSalaryPayables.Count > 0)
                {
                    response.ResponseObj = new { data = employeeSalaryAllowancePayableViewModels, monthYearSelector };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Salary Payable";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CreateEmployeeSalaryPayable(UserAuthorization token, ResponseMessage response, string accessToken)
        {
            try
            {
                List<EmployeeSalarySetting> employeeSalarySettings = await employeeSalarySettingRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                    x.Status == (byte)SalarySettingStatus.Approved).ConfigureAwait(false);
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    foreach (EmployeeSalarySetting employeeSalarySetting in employeeSalarySettings)
                    {
                        foreach (long employeeId in employeeSalarySetting.ObjEmployeesId)
                        {
                            DateTime? startDate = await GetDateToSalaryCount(token, employeeId,
                                employeeSalarySetting).ConfigureAwait(false);
                            if (startDate != null)
                            {
                                List<SalaryCount> salaryCounts = await GetSalaryCount((DateTime)startDate,
                                    employeeSalarySetting, employeeId).ConfigureAwait(false);
                                foreach (SalaryCount salaryCount in salaryCounts)
                                {
                                    await InsertIntoEmployeeSalaryPayable(salaryCount, employeeSalarySetting,
                                        employeeId, token, accessToken).ConfigureAwait(false);
                                }
                            }
                        }
                    }
                    if (employeeSalaryPayables.Count > 0)
                    {
                        await employeeSalaryPayableRepository.AddRangeAsync(employeeSalaryPayables);
                    }
                    response.Message = employeeSalaryPayables.Count + " salary payable generated";
                    transaction.Complete();
                }
            }
            catch (Exception e)
            {
                await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage());
            }
            return response;
        }
        private async Task<bool> InsertIntoEmployeeSalaryPayable(SalaryCount salaryCount, EmployeeSalarySetting employeeSalarySetting,
           long employeeId, UserAuthorization token, string accessToken)
        {
            if (salaryCount.Amount > 0)
            {
                CodeAndId codeAndId;
                if (employeeSalaryPayables.Count == 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await employeeSalaryPayableRepository.GetAsync(),
                        employeeSalarySetting.CampusId, employeeSalarySetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync(employeeSalaryPayables,
                        employeeSalarySetting.CampusId, employeeSalarySetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                EmployeeSalaryPayable employeeSalaryPayable = new EmployeeSalaryPayable
                {
                    Id = codeAndId.Id + 1,
                    EmployeeSalaryPayableNo = codeAndId.No,
                    EmployeeId = employeeId,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    ApplicableTypeId = employeeSalarySetting.ApplicableTypeId,
                    ApplicableFor = salaryCount.ApplicableDate.AddMonths(-1),
                    AppliedDate = DateTime.UtcNow,
                    PayableAmount = salaryCount.Amount,
                    SalarySettingId = employeeSalarySetting.Id,
                    Status = (byte)Status.Active
                };
                employeeSalaryPayables.Add(employeeSalaryPayable);
            }
            return true;
        }
        public async Task<DateTime?> GetDateToSalaryCount(UserAuthorization token,
            long employeeId, EmployeeSalarySetting employeeSalarySetting)
        {
            DateTime? toReturnDate = null;
            Employee employee = await employeeRepository.GetAsync(employeeId).ConfigureAwait(false);

            List<EmployeeSalaryPayable> employeeSalaryPayables = await employeeSalaryPayableRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.SalarySettingId == employeeSalarySetting.Id &&
                                x.EmployeeId == employeeId).ConfigureAwait(false);
            if (employeeSalaryPayables.Count > 0)
                toReturnDate = employeeSalaryPayables.OrderBy(x => x.ApplicableFor).LastOrDefault().ApplicableFor.AddMonths(1);
            else
            {
                if (employee.JoiningDate > employeeSalarySetting.ValidFrom)
                    toReturnDate = employee.JoiningDate;
                else toReturnDate = employeeSalarySetting.ValidFrom;
            }
            if (employee.Status != (byte)EmployeeStatus.Approved && (
                (employee.Status == (byte)EmployeeStatus.Terminated && ((DateTime)employee.TerminationDate).Date < ((DateTime)toReturnDate).Date)
            || (employee.Status == (byte)EmployeeStatus.Suspended && ((DateTime)employee.ObjActionHistory.SuspendedDate).Date < ((DateTime)toReturnDate).Date)))
            {
                toReturnDate = null;
            }
            return toReturnDate;
        }
        public async Task<List<SalaryCount>> GetSalaryCount(DateTime countFormDate, EmployeeSalarySetting employeeSalarySetting,
            long EmployeeId)
        {
            List<SalaryCount> salaryCounts = new List<SalaryCount>();
            if (employeeSalarySetting.ApplicableTypeId != (byte)ApplicableType.Once)
            {
                DateTime todaysDate = employeeSalarySetting.ValidTo != null && employeeSalarySetting.ValidTo < DateTime.UtcNow
                    ? ((DateTime)employeeSalarySetting.ValidTo).AddDays(1) : DateTime.UtcNow;
                DateTime countingDate = countFormDate;
                while (countingDate < todaysDate)
                {
                    (DateTime firstDay, DateTime lastDay) = ApplicableDateCounter.GetStartToEndDate(employeeSalarySetting.ApplicableTypeId, countingDate);
                    if (lastDay.Date < todaysDate.Date)
                    {
                        double totalDaysCount = (lastDay - firstDay).TotalDays + 1;

                        List<EmployeeAttendance> employeeAttendances = await employeeAttendanceRepository.FilterListAsync(x =>
                            x.Date.Date >= firstDay.Date && x.Date.Date <= lastDay.Date && x.CampusId == employeeSalarySetting.CampusId
                            && x.InstituteId == employeeSalarySetting.InstituteId).ConfigureAwait(false);
                        if (employeeAttendances.Count > 0)
                        {
                            DateTime lastDatedAttendance = employeeAttendances.OrderBy(x => x.Date).LastOrDefault().Date;
                            if (lastDatedAttendance.Date.Date == lastDay.Date)
                            {
                                double count = 0;
                                foreach (EmployeeAttendance employeeAttendance in employeeAttendances)
                                {
                                    EmployeeAttendanceDetails employeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterOneAsync(x =>
                                        x.EmployeeAttendenceId == employeeAttendance.Id && x.EmployeeId == EmployeeId &&
                                        (x.StatusId == (byte)AttendanceStatus.Leave || x.StatusId == (byte)AttendanceStatus.Present)).ConfigureAwait(false);
                                    if (employeeAttendanceDetails != null)
                                    {
                                        count++;
                                    }
                                }
                                double salaryPerDay = (double)employeeSalarySetting.Amount / totalDaysCount;
                                double payable = count * salaryPerDay;
                                salaryCounts.Add(new SalaryCount
                                {
                                    ApplicableDate = lastDay.AddDays(1),
                                    Amount = (decimal)payable
                                });
                            }
                        }
                    }
                    countingDate = lastDay.AddDays(1);
                }
            }
            else
            {
                var salaryPayable = await employeeSalaryPayableRepository.FilterOneAsync(x => x.EmployeeId == EmployeeId
                    && x.ApplicableTypeId == (byte)ApplicableType.Once);
                if (salaryPayable == null)
                {
                    salaryCounts.Add(new SalaryCount
                    {
                        ApplicableDate = countFormDate,
                        Amount = (decimal)employeeSalarySetting.Amount
                    });
                }
            }
            return salaryCounts;
        }
        //public async Task<bool> GenerateProvidentFund(long instituteId, long campusId, decimal salaryAmount, long employeeId,
        //    DateTime applicableDate)
        //{
        //    List<EmployeeProvidentFundSetting> employeeProvidentFundSettings = await employeeProvidentFundSettingRepository
        //        .FilterListAsync(x => x.InstituteId == instituteId && x.CampusId == campusId
        //        && x.ValidFrom.Date <= applicableDate.Date 
        //        && (x.ValidTo != null ? (Convert.ToDateTime(x.ValidTo).Date >= applicableDate.Date) : true)
        //        && x.SalaryRangeFrom <= salaryAmount
        //        && x.SalaryRangeTo >= salaryAmount && x.Status == (byte)Status.Active);
        //    foreach (var setting in employeeProvidentFundSettings)
        //    {
        //        CodeAndId codeAndId = null;
        //        if (employeeProvidentFunds.Count > 0)
        //        {
        //            codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFund>(employeeProvidentFunds,
        //                campusId, instituteId);
        //        }
        //        else
        //        {
        //            codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFund>
        //                (await employeeProvidentFundRepository.GetAsync(), campusId, instituteId);
        //        }
        //        EmployeeProvidentFund employeeProvidentFund = new EmployeeProvidentFund
        //        {
        //            Id = codeAndId.Id + 1,
        //            EmployeeProvidentFundNo = codeAndId.No,
        //            EmployeeId = employeeId,
        //            InstituteId = instituteId,
        //            CampusId = campusId,
        //            ApplicableDate = applicableDate,
        //            ProvidentFundSettingId = setting.Id,
        //            Status = (byte)Status.Active
        //        };
        //        if (setting.IsBasicSalary)
        //        {
        //            employeeProvidentFund.EmployeeAmount = setting.IsPercentage ?
        //                (salaryAmount * setting.EmployeeAmount) / 100 : setting.EmployeeAmount;
        //            employeeProvidentFund.InstituteAmount = setting.IsPercentage ?
        //                (salaryAmount * setting.InstituteAmount) / 100 : setting.InstituteAmount;
        //            employeeProvidentFunds.Add(employeeProvidentFund);
        //        }
        //        else
        //        {
        //            List<EmployeeAllowanceSetting> allowanceSettings = await employeeAllowanceSettingRepository.FilterListAsync
        //                (x => x.InstituteId == instituteId && x.CampusId == campusId && x.ValidFrom.Date <= applicableDate.Date
        //               && x.ValidFrom.Date <= applicableDate.Date
        //               && (x.ValidTo != null ? (Convert.ToDateTime(x.ValidTo).Date >= applicableDate.Date) : true));
        //            List <EmployeeAllowanceSetting> employeeAllowance = new List<EmployeeAllowanceSetting>();
        //            foreach (var allowanceSetting in allowanceSettings)
        //            {
        //                EmployeeAllowanceSettingDetails employeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository
        //                    .FilterOneAsync(x => x.EmployeeId == employeeId && x.AllowanceSettingId == allowanceSetting.Id);
        //                if (employeeAllowanceSettingDetails != null)
        //                {
        //                    employeeAllowance.Add(allowanceSetting);
        //                }
        //            }
        //            decimal allowanceAmount = employeeAllowance.Sum(x => x.Amount);
        //            decimal totalSalary = salaryAmount + allowanceAmount;
        //            if (setting.SalaryRangeFrom <= totalSalary
        //                && setting.SalaryRangeTo >= totalSalary)
        //            {
        //                employeeProvidentFund.EmployeeAmount = setting.IsPercentage ?
        //                    (totalSalary * setting.EmployeeAmount) / 100 : setting.EmployeeAmount;
        //                employeeProvidentFund.InstituteAmount = setting.IsPercentage ?
        //                    (salaryAmount * setting.InstituteAmount) / 100 : setting.InstituteAmount;
        //                employeeProvidentFunds.Add(employeeProvidentFund);
        //            }
        //        }
        //    }
        //    return true;
        //}
        public List<DateTime> GetHolidayDate(List<HolidaySetting> holidaySettings)
        {
            List<DateTime> holidayDates = new List<DateTime>();
            foreach (HolidaySetting holidaySetting in holidaySettings)
            {
                do
                {
                    holidayDates.Add(holidaySetting.LeaveFromDate);
                    holidaySetting.LeaveFromDate = holidaySetting.LeaveFromDate.AddDays(1);
                } while (holidaySetting.LeaveFromDate == holidaySetting.LeaveToDate);
            }
            return holidayDates;

        }
        public List<InTimeOutTimeViewModel> GetDateWiseInTimeOutTime(List<IGrouping<DateTime, BiometricLog>> empLogs)
        {
            List<InTimeOutTimeViewModel> inTimeOutTimeViewModels = new List<InTimeOutTimeViewModel>();
            foreach (var item in empLogs)
            {
                InTimeOutTimeViewModel inTimeOutTimeViewModel = new InTimeOutTimeViewModel
                {
                    AttendanceDate = item.FirstOrDefault().LogDateTime,
                    InTime = item.FirstOrDefault().LogDateTime.TimeOfDay,
                    OutTime = item.LastOrDefault().LogDateTime.TimeOfDay,
                    EmployeeId = item.LastOrDefault().AttendentId
                };
                inTimeOutTimeViewModels.Add(inTimeOutTimeViewModel);
            }

            return inTimeOutTimeViewModels;
        }
    }
    public class SalaryCount
    {
        public decimal Amount { get; set; }
        public DateTime ApplicableDate { get; set; }
    }
}
