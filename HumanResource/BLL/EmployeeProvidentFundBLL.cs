using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeProvidentFundBLL
    {
        List<EmployeeProvidentFund> employeeProvidentFunds = new List<EmployeeProvidentFund>();
        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
        private readonly IRepository<EmployeeProvidentFundSetting> empProvidentFundSettingRepository;
        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
        private readonly IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository;
        private readonly IRepository<EmployeeProvidentFund> employeeProvidentFundRepository;
        private readonly IRepository<EmployeeProvidentFundName> employeeProvidentFundNameDAL;
        private readonly EmployeeProvidentFundSettingBLL employeeProvidentFundSettingBLL;
        private readonly IRepository<Employee> employeeRepository;

        public EmployeeProvidentFundBLL(IRepository<EmployeeSalarySetting> employeeSalarySettingRepository,
            IRepository<EmployeeProvidentFundSetting> employeeProvidentFundSettingRepository,
            IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository, IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository,
            IRepository<EmployeeProvidentFund> employeeProvidentFundRepository, IRepository<EmployeeProvidentFundName> employeeProvidentFundNameDAL,
            EmployeeProvidentFundSettingBLL employeeProvidentFundSettingBLL, IRepository<Employee> employeeRepository)
        {
            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
            this.empProvidentFundSettingRepository = employeeProvidentFundSettingRepository;
            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
            this.employeeAllowanceSettingDetailsRepository = employeeAllowanceSettingDetailsRepository;
            this.employeeProvidentFundRepository = employeeProvidentFundRepository;
            this.employeeProvidentFundNameDAL = employeeProvidentFundNameDAL;
            this.employeeProvidentFundSettingBLL = employeeProvidentFundSettingBLL;
            this.employeeRepository = employeeRepository;
        }
        public async Task<bool> CreateEmployeeProvidentFund(UserAuthorization token, string accessToken)
        {
            try
            {
                List<EmployeeProvidentFundSetting> employeeProvidentFundSettings = await empProvidentFundSettingRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)Status.Active).ConfigureAwait(false);
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    List<Employee> lstEmployees = await DataController.GetDataList<Employee>(token);
                    List<Employee> employees = lstEmployees.Where(x => x.JoiningDate.Date <= DateTime.UtcNow.Date &&
                        (x.TerminationDate != null ? ((DateTime)x.TerminationDate).Date >= DateTime.UtcNow.Date :
                        x.ObjActionHistory.SuspendedDate != null ? ((DateTime)x.ObjActionHistory.SuspendedDate).Date >= DateTime.UtcNow.Date :
                        x.Status == (byte)EmployeeStatus.Approved)).ToList();
                    foreach (EmployeeProvidentFundSetting employeeProvidentFundSetting in employeeProvidentFundSettings)
                    {
                        foreach (Employee employee in employees)
                        {
                            List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
                                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                                && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id && x.EmployeeId == employee.Id).ConfigureAwait(false);
                            DateTime dateTime = new DateTime();
                            if (employee.JoiningDate > employeeProvidentFundSetting.ValidFrom)
                                dateTime = employee.JoiningDate;
                            else
                                dateTime = employeeProvidentFundSetting.ValidFrom;

                            List<DateTime> dateTimes = await GetProvidentFundCount(dateTime, employeeProvidentFundSetting,
                                employee.Id).ConfigureAwait(false);
                            if (employeeProvidentFund.Count < dateTimes.Count)
                            {
                                for (int i = employeeProvidentFund.Count; i < dateTimes.Count; i++)
                                {
                                    await InsertIntoEmployeeProvudentFund(employeeProvidentFundSetting, employee,
                                        token, dateTimes[i], accessToken).ConfigureAwait(false);
                                }
                            }
                        }
                    }
                    if (employeeProvidentFunds.Count > 0)
                    {
                        await employeeProvidentFundRepository.AddRangeAsync(employeeProvidentFunds).ConfigureAwait(false);
                    }
                    transaction.Complete();
                    return true;
                }
            }
            catch (Exception e)
            {
                await ExceptionLogger.LogExceptionAsync(e, token, new ResponseMessage()).ConfigureAwait(false);
                return false;
            }
        }
        //private async Task CreateOnceEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);
        //        if (employeeProvidentFund.Count() == 0)
        //        {
        //            await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, employeeProvidentFundSetting.ValidFrom);
        //        }
        //    }
        //}
        //private async Task CreateYearlyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        double yearCount = Math.Ceiling((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays / 365);
        //        if (employeeProvidentFund.Count() < yearCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < yearCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddYears(i);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        //private async Task CreateHalfYearlyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        double halfYearCount = Math.Ceiling(((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays / 30) / 6);
        //        if (employeeProvidentFund.Count() < halfYearCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < halfYearCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddMonths(i * 6);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        //private async Task CreateQuarterlyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        double monthCount = Math.Ceiling(((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays / 30) / 3);
        //        if (employeeProvidentFund.Count() < monthCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < monthCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddMonths(i * 4);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        //private async Task CreateMonthlyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        var monthCount = Math.Ceiling((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays / 30);
        //        if (employeeProvidentFund.Count() < monthCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < monthCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddMonths(i);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        //private async Task CreateWeeklyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //     List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        double weekCount = Math.Ceiling(Convert.ToDouble((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays / 7));
        //        if (employeeProvidentFund.Count() < weekCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < weekCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddDays(i * 7);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        //private async Task CreateDailyEmployeeProvidentFund(UserAuthorization token, EmployeeProvidentFundSetting employeeProvidentFundSetting,
        //    List<Employee> employees)
        //{
        //    foreach (Employee employee in employees)
        //    {
        //        List<EmployeeProvidentFund> employeeProvidentFund = await employeeProvidentFundRepository.FilterListAsync
        //            (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id &&
        //                        x.EmployeeId == employee.Id);

        //        double daysCount = Math.Ceiling(Convert.ToDouble((DateTime.UtcNow - Convert.ToDateTime(employeeProvidentFundSetting.ValidFrom)).TotalDays));
        //        if (employeeProvidentFund.Count() < daysCount)
        //        {
        //            for (int i = employeeProvidentFund.Count(); i < daysCount; i++)
        //            {
        //                DateTime applicableDate = employeeProvidentFundSetting.ValidFrom.AddDays(i);
        //                await InsertIntoEmployeeSalaryPayable(employeeProvidentFundSetting, employee, token, applicableDate);
        //            }
        //        }
        //    }
        //}
        private async Task<bool> InsertIntoEmployeeProvudentFund(EmployeeProvidentFundSetting employeeProvidentFundSetting, Employee employee,
            UserAuthorization token, DateTime applicableDate, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = null;
                if (employeeProvidentFunds.Count > 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFund>(employeeProvidentFunds,
                        employeeProvidentFundSetting.CampusId, employeeProvidentFundSetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFund>
                        (await employeeProvidentFundRepository.GetAsync().ConfigureAwait(false), employeeProvidentFundSetting.CampusId,
                        employeeProvidentFundSetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                EmployeeProvidentFund employeeProvidentFund = new EmployeeProvidentFund
                {
                    Id = codeAndId.Id + 1,
                    EmployeeProvidentFundNo = codeAndId.No,
                    EmployeeId = employee.Id,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    ApplicableDate = applicableDate,
                    ProvidentFundSettingId = employeeProvidentFundSetting.Id,
                    Status = (byte)Status.Active
                };
                EmployeeSalarySetting employeeBasicSalary = await employeeSalarySettingRepository.FilterOneAsync
                        (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ValidFrom.Date <= applicableDate.Date
                        && x.ValidTo != null ? (Convert.ToDateTime(x.ValidTo).Date >= applicableDate.Date) : true
                        && x.Amount >= employeeProvidentFundSetting.SalaryRangeFrom
                        && x.Amount <= employeeProvidentFundSetting.SalaryRangeTo
                        && x.ObjEmployeesId.Contains(employee.Id)).ConfigureAwait(false);

                decimal basicSalary = employeeBasicSalary != null ? employeeBasicSalary.Amount : 0;
                if (employeeProvidentFundSetting.IsBasicSalary)
                {
                    if (employeeProvidentFundSetting.SalaryRangeFrom <= basicSalary
                        && employeeProvidentFundSetting.SalaryRangeTo >= basicSalary)
                    {

                        employeeProvidentFund.EmployeeAmount = employeeProvidentFundSetting.IsPercentage ?
                            (basicSalary * employeeProvidentFundSetting.EmployeeAmount) / 100 : employeeProvidentFundSetting.EmployeeAmount;
                        employeeProvidentFund.InstituteAmount = employeeProvidentFundSetting.IsPercentage ?
                            (basicSalary * employeeProvidentFundSetting.InstituteAmount) / 100 : employeeProvidentFundSetting.InstituteAmount;
                        employeeProvidentFunds.Add(employeeProvidentFund);
                    }
                }
                else
                {
                    List<EmployeeAllowanceSetting> allowanceSettings = await employeeAllowanceSettingRepository.FilterListAsync
                        (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ValidFrom.Date <= applicableDate.Date
                        && x.ValidTo != null ? (Convert.ToDateTime(x.ValidTo).Date >= applicableDate.Date) : true).ConfigureAwait(false);
                    List<EmployeeAllowanceSetting> employeeAllowance = new List<EmployeeAllowanceSetting>();
                    foreach (var allowanceSetting in allowanceSettings)
                    {
                        EmployeeAllowanceSettingDetails employeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository
                            .FilterOneAsync(x => x.EmployeeId == employee.Id && x.AllowanceSettingId == allowanceSetting.Id).ConfigureAwait(false);
                        if (employeeAllowanceSettingDetails != null)
                        {
                            employeeAllowance.Add(allowanceSetting);
                        }
                    }
                    decimal allowanceAmount = employeeAllowance.Sum(x => x.Amount);
                    decimal totalSalary = basicSalary + allowanceAmount;
                    if (employeeProvidentFundSetting.SalaryRangeFrom <= totalSalary
                        && employeeProvidentFundSetting.SalaryRangeTo >= totalSalary)
                    {
                        employeeProvidentFund.EmployeeAmount = employeeProvidentFundSetting.IsPercentage ?
                            (totalSalary * employeeProvidentFundSetting.EmployeeAmount) / 100 : employeeProvidentFundSetting.EmployeeAmount;
                        employeeProvidentFund.InstituteAmount = employeeProvidentFundSetting.IsPercentage ?
                            (basicSalary * employeeProvidentFundSetting.InstituteAmount) / 100 : employeeProvidentFundSetting.InstituteAmount;
                        employeeProvidentFunds.Add(employeeProvidentFund);
                    }
                }
            }
            catch (Exception ex)
            {
                await ExceptionLogger.LogExceptionAsync(ex, token, new ResponseMessage()).ConfigureAwait(false);
            }
            return true;
        }
        public async Task<List<DateTime>> GetProvidentFundCount(DateTime countFormDate, EmployeeProvidentFundSetting employeeProvidentFundSetting
            , long EmployeeId)
        {
            List<DateTime> salaryCounts = new List<DateTime>();

            if (employeeProvidentFundSetting.ApplicableTypeId != (byte)ApplicableType.Once)
            {
                DateTime todaysDate = employeeProvidentFundSetting.ValidTo != null && employeeProvidentFundSetting.ValidTo < DateTime.UtcNow
                    ? ((DateTime)employeeProvidentFundSetting.ValidTo).AddDays(1) : DateTime.UtcNow;
                DateTime countingDate = countFormDate;
                while (countingDate < todaysDate)
                {
                    (DateTime firstDay, DateTime lastDay) = ApplicableDateCounter
                        .GetStartToEndDate(employeeProvidentFundSetting.ApplicableTypeId, countingDate);
                    if (lastDay.Date < todaysDate.Date)
                    {
                        salaryCounts.Add(lastDay.AddDays(1));
                    }
                    countingDate = lastDay.AddDays(1);
                }
            }
            else
            {
                var salaryPayable = await employeeProvidentFundRepository.FilterOneAsync(x => x.EmployeeId == EmployeeId
                    && x.ProvidentFundSettingId == employeeProvidentFundSetting.Id).ConfigureAwait(false);
                if (salaryPayable == null)
                {
                    salaryCounts.Add(countFormDate);
                }
            }
            return salaryCounts;
        }
        public async Task<ResponseMessage> SearchEmployeeProvidentFundForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeProvidentFund> providentFunds, long count) = await TableDataProvider.GetTableData2<EmployeeProvidentFund>(request.Content, token);
                if (providentFunds.Count > 0)
                {
                    List<EmployeeProvidentFundTableData> employeeProvidentFundTableDatas = new List<EmployeeProvidentFundTableData>();
                    var providentFundsGroupData = providentFunds.GroupBy(x => new { x.ApplicableDate.Date, x.ProvidentFundSettingId }).ToList();
                    foreach (var data in providentFundsGroupData)
                    {
                        EmployeeProvidentFundSetting employeeProvidentFundSetting = await empProvidentFundSettingRepository
                            .GetAsync(data.FirstOrDefault().ProvidentFundSettingId);
                        EmployeeProvidentFundTableData employeeProvidentFundTableData = new EmployeeProvidentFundTableData
                        {
                            Id = employeeProvidentFundSetting.Id,
                            ProvidentFundSettingId = employeeProvidentFundSetting.Id,
                            EmployeeProvidentFundNo = employeeProvidentFundSetting.EmployeeProvidentFundSettingNo,
                            ApplicableName = Formater.FormatDateddMMyyyy(data.FirstOrDefault().ApplicableDate) + " - "
                            + Formater.GetShortMonthName(data.FirstOrDefault().ApplicableDate),
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeProvidentFundSetting.ApplicableTypeId),
                            AppliedDate = data.FirstOrDefault().ApplicableDate,
                            AppliedDateString = Formater.FormatDateddMMyyyy(data.FirstOrDefault().ApplicableDate),
                            EmployeeAmount = data.Sum(x => x.EmployeeAmount),
                            InstituteAmount = data.Sum(x => x.InstituteAmount),
                            NumberOfEmployee = data.Count(),
                            ProvidentFundName = employeeProvidentFundNameDAL.Get(employeeProvidentFundSetting.ProvidentFundNameId).ProvidentFundName,
                            InstituteId = employeeProvidentFundSetting.InstituteId,
                            CampusId = employeeProvidentFundSetting.CampusId,
                        };
                        employeeProvidentFundTableDatas.Add(employeeProvidentFundTableData);
                    }
                    employeeProvidentFundTableDatas = employeeProvidentFundTableDatas.OrderBy(x => x.AppliedDate.Date).ToList();
                    response.ResponseObj = new
                    {
                        data = employeeProvidentFundTableDatas,
                        numberOfRow = count,
                        //applicableTypeVal = TableDataProvider.GetAllStatusWithValue<ApplicableType, EmployeeProvidentFund>(request.Content, "ApplicableTypeId", token),
                        fundNameOptions = TableDataProvider.GetNestedReferenceTableValueAndId<EmployeeProvidentFundSetting, EmployeeProvidentFund, EmployeeProvidentFundName>(
                            request.Content, "ProvidentFundSettingId", new string[] { "ProvidentFundNameId" }, token, new string[] { "ProvidentFundName" }),
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Provident Fund";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accesToken)
        {
            try
            {
                var searchKey = new { ApplicableDate = DateTime.Now, ProvidentFundSettingId = 0 };
                dynamic keys = JsonConvert.DeserializeObject(requestObject.Content, searchKey.GetType());
                if (keys != null)
                {
                    List<EmployeeProvidentFund> providentFunds = employeeProvidentFundRepository.GetAsync().Result
                        .Where(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ApplicableDate.Date == keys.ApplicableDate.Date
                        && x.ProvidentFundSettingId == keys.ProvidentFundSettingId).ToList();
                    if (providentFunds.Count > 0)
                    {
                        RequestMessage requestMessage = new RequestMessage();
                        requestMessage.Content = JsonConvert.SerializeObject(keys.ProvidentFundSettingId);
                        await employeeProvidentFundSettingBLL.SearchDetails(requestMessage, response, token, accesToken);
                        var details = (EmployeeProvidentFundSettingDetailsViewModel)response.ResponseObj;
                        List<EmployeeProvidentFundTableData> employeeProvidentFundTableDatas = new List<EmployeeProvidentFundTableData>();
                        foreach (EmployeeProvidentFund providentFund in providentFunds)
                        {
                            EmployeeProvidentFundSetting employeeProvidentFundSetting = await empProvidentFundSettingRepository
                                .GetAsync(providentFund.ProvidentFundSettingId);
                            Employee employee = await employeeRepository.GetAsync(providentFund.EmployeeId);
                            EmployeeProvidentFundTableData employeeProvidentFundTableData = new EmployeeProvidentFundTableData
                            {
                                ApplicableName = Formater.FormatDateddMMyyyy(providentFund.ApplicableDate) + " - "
                                + Formater.GetShortMonthName(providentFund.ApplicableDate),
                                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeProvidentFundSetting.ApplicableTypeId),
                                AppliedDate = providentFund.ApplicableDate,
                                AppliedDateString = Formater.FormatDateddMMyyyy(providentFund.ApplicableDate),
                                EmployeeAmount = providentFund.EmployeeAmount,
                                InstituteAmount = providentFund.InstituteAmount,
                                EmployeeNo = employee.EmployeeNo,
                                EmployeeName = employee.EmployeeName,
                                ProvidentFundName = employeeProvidentFundNameDAL.Get(employeeProvidentFundSetting.ProvidentFundNameId).ProvidentFundName
                            };
                            employeeProvidentFundTableDatas.Add(employeeProvidentFundTableData);
                        }
                        employeeProvidentFundTableDatas = employeeProvidentFundTableDatas.OrderBy(x => x.AppliedDate.Date).ToList();
                        response.ResponseObj = new { providentFunds = employeeProvidentFundTableDatas, details = details };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Salary Setting";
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
