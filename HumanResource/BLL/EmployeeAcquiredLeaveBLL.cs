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
    public class EmployeeAcquiredLeaveBLL
    {
        private readonly IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository;
        private readonly IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository;
        private readonly IRepository<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettingRepository;
        private readonly IRepository<Employee> employeeRepository;
        List<EmployeeAcquiredLeave> employeeAcquiredLeaves = new List<EmployeeAcquiredLeave>();
        public EmployeeAcquiredLeaveBLL(IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository,
            IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository,
            IRepository<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettingRepository,
            IRepository<Employee> employeeRepository)
        {
            this.employeeAcquiredLeaveRepository = employeeAcquiredLeaveRepository;
            this.employeeAcquiredLeaveNameRepository = employeeAcquiredLeaveNameRepository;
            this.employeeAcquiredLeaveSettingRepository = employeeAcquiredLeaveSettingRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAcquiredLeave(UserAuthorization token, ResponseMessage response, string accessToken)
        {
            try
            {
                IEnumerable<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettings = await employeeAcquiredLeaveSettingRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                    ((x.ValidFrom <= DateTime.UtcNow && x.ValidTo >= DateTime.UtcNow)
                    || (x.ValidFrom <= DateTime.UtcNow && x.ValidTo == null))
                    && x.Status == (byte)Status.Active);

                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    IEnumerable<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);
                    foreach (EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting in employeeAcquiredLeaveSettings)
                    {
                        byte applicableTypeId = employeeAcquiredLeaveSetting.ApplicableTypeId;
                        foreach (Employee employee in employees)
                        {
                            IEnumerable<EmployeeAcquiredLeave> employeeAcquiredLeave = await employeeAcquiredLeaveRepository.FilterListAsync
                                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.LeaveSettingId == employeeAcquiredLeaveSetting.Id &&
                                            x.EmployeeId == employee.Id && x.ApplicableTypeId == applicableTypeId);
                            DateTime dateTime = new DateTime();
                            if (employee.JoiningDate > employeeAcquiredLeaveSetting.ValidFrom)
                                dateTime = employee.JoiningDate;
                            else
                                dateTime = employeeAcquiredLeaveSetting.ValidFrom;
                            List<DateTime> dateTimes = ApplicableDateCounter.GetDateTimes(employeeAcquiredLeaveSetting.ApplicableTypeId, dateTime);
                            decimal allocatedLeave = (dateTimes.Count() * employeeAcquiredLeaveSetting.AllocatedLeave) - employeeAcquiredLeave.Sum(x => x.AcquiredLeave);
                            if (employeeAcquiredLeave.Count() < dateTimes.Count)
                            {
                                for (int i = employeeAcquiredLeave.Count(); i < dateTimes.Count; i++)
                                {
                                    await InsertIntoEmployeeAcquiredLeave(employee, employeeAcquiredLeaveSetting,
                                        token, dateTimes[i], employeeAcquiredLeaveSetting.AllocatedLeave, accessToken);
                                }
                            }
                            else if (allocatedLeave != 0)
                            {
                                await InsertIntoEmployeeAcquiredLeave(employee, employeeAcquiredLeaveSetting,
                                        token, DateTime.UtcNow, allocatedLeave, accessToken);
                            }
                        }
                    }
                    if (employeeAcquiredLeaves.Count > 0)
                    {
                        await employeeAcquiredLeaveRepository.AddRangeAsync(employeeAcquiredLeaves);
                        response.Message = employeeAcquiredLeaves.Count + " new acuired leaves created";
                    }
                    else
                        response.Message = "Already acuired leaves is created";
                    transaction.Complete();
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        private async Task InsertIntoEmployeeAcquiredLeave(Employee employee, EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting,
            UserAuthorization token, DateTime ApplicableDate, decimal allocatedLeave, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = null;
                if (employeeAcquiredLeaves.Count > 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAcquiredLeave>(employeeAcquiredLeaves, employee.CampusId, employee.InstituteId, accessToken);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAcquiredLeave>(await employeeAcquiredLeaveRepository.GetAsync(), employee.CampusId, employee.InstituteId, accessToken);
                }
                EmployeeAcquiredLeave employeeAcquiredLeave = new EmployeeAcquiredLeave
                {
                    Id = codeAndId.Id + 1,
                    EmployeeAcquiredLeaveNo = codeAndId.No,
                    EmployeeId = employee.Id,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    LeaveNameId = employeeAcquiredLeaveSetting.LeaveNameId,
                    LeaveSettingId = employeeAcquiredLeaveSetting.Id,
                    ApplicableTypeId = employeeAcquiredLeaveSetting.ApplicableTypeId,
                    AppliedDate = ApplicableDate,
                    AcquiredLeave = allocatedLeave,
                    Status = (byte)Status.Active
                };
                string ac = "";
                (employeeAcquiredLeave, ac) = HistoryDetector.DetectChangesOnRowAction<EmployeeAcquiredLeave>("Create", employeeAcquiredLeave, token);
                employeeAcquiredLeaves.Add(employeeAcquiredLeave);
            }
            catch (Exception ex)
            {
                await ExceptionLogger.LogExceptionAsync(ex, token, new ResponseMessage());
            }
        }
        public async Task<ResponseMessage> UpdateEmployeeAcquiredLeave(EmployeeAcquiredLeaveViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAcquiredLeave employeeAcquiredLeave = await employeeAcquiredLeaveRepository.GetAsync((long)model.Id);
                if (employeeAcquiredLeave != null)
                {
                    EmployeeAcquiredLeave result = await employeeAcquiredLeaveRepository.UpdateAsync(employeeAcquiredLeave);
                    response.ResponseObj = result;
                    response.Message = "Employee Acquired Leave Updated Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Employee Acquired Leave Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAcquiredLeave(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeave employeeAcquiredLeave = await employeeAcquiredLeaveRepository.GetAsync(id);
                    if (employeeAcquiredLeave != null)
                    {
                        await employeeAcquiredLeaveRepository.DeleteAsync(employeeAcquiredLeave);
                        response.Message = "Employee Acquired Leave Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeave;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave";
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
        public async Task<ResponseMessage> SearchEmployeeAcquiredLeave(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeave employeeAcquiredLeave = await employeeAcquiredLeaveRepository.GetAsync(id);
                    if (employeeAcquiredLeave != null && DataController.IsReturnable(employeeAcquiredLeave, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeave;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAcquiredLeave> employeeAcquiredLeaves = await DataController.GetDataList<EmployeeAcquiredLeave>(token);
                    if (employeeAcquiredLeaves.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeaves;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave";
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

        public async Task<ResponseMessage> searchEmployeeAcquiredLeaveForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<EmployeeAcquiredLeave> employeeAcquiredLeaves, long count) = await TableDataProvider.GetTableData2<EmployeeAcquiredLeave>(request.Content, token);
                List<EmployeeAcquiredLeaveDetailsViewModel> employeeAcquiredLeaveViewModels = new List<EmployeeAcquiredLeaveDetailsViewModel>();

                if (employeeAcquiredLeaves.Count > 0)
                {
                    foreach (EmployeeAcquiredLeave employeeAcquiredLeave in employeeAcquiredLeaves)
                    {
                        EmployeeAcquiredLeaveDetailsViewModel employeeAcquiredLeaveViewModel = new EmployeeAcquiredLeaveDetailsViewModel
                        {
                            Id = employeeAcquiredLeave.Id,
                            EmployeeAcquiredLeaveNo = employeeAcquiredLeave.EmployeeAcquiredLeaveNo,
                            AcquiredLeave = employeeAcquiredLeave.AcquiredLeave,
                            AppliedDate = employeeAcquiredLeave.AppliedDate,
                            AppliedDateSting = Formater.FormatDateddMMyyyy(employeeAcquiredLeave.AppliedDate),
                            LeaveName = employeeAcquiredLeaveNameRepository.Get(employeeAcquiredLeave.LeaveNameId).Name,
                            EmployeeName = employeeRepository.Get(employeeAcquiredLeave.EmployeeId).EmployeeName,
                            InstituteId = employeeAcquiredLeave.InstituteId,
                            CampusId = employeeAcquiredLeave.CampusId,
                            Status = employeeAcquiredLeave.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeave.Status)
                        };
                        employeeAcquiredLeaveViewModels.Add(employeeAcquiredLeaveViewModel);
                    }
                    response.ResponseObj = new
                    {
                        data = employeeAcquiredLeaveViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAcquiredLeave>(request.Content, "Status", token),
                        leaveNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeAcquiredLeaveName,
                        EmployeeAcquiredLeave>(request.Content, "LeaveNameId", "Name", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Acquired Leave";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeave employeeAcquiredLeave = await employeeAcquiredLeaveRepository.GetAsync(id);

                    if (employeeAcquiredLeave != null && DataController.IsReturnable(employeeAcquiredLeave, token))
                    {
                        EmployeeAcquiredLeaveDetailsViewModel employeeAcquiredLeaveDetailsViewModel = new EmployeeAcquiredLeaveDetailsViewModel
                        {
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeAcquiredLeave.ApplicableTypeId),
                            AppliedDateSting = Formater.FormatDateddMMyyyy(employeeAcquiredLeave.AppliedDate),
                            AcquiredLeave = employeeAcquiredLeave.AcquiredLeave,
                            LeaveName = employeeAcquiredLeaveNameRepository.Get(employeeAcquiredLeave.LeaveNameId).Name,
                            EmployeeName = employeeRepository.Get(employeeAcquiredLeave.EmployeeId).EmployeeName,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeave.Status)
                        };
                        response.ResponseObj = employeeAcquiredLeaveDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Acquired Leave";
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
