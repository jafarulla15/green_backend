using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAvailedLeaveBLL
    {
        private readonly IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAcquiredLeaveName> acquiredLeaveNameRepository;
        public EmployeeAvailedLeaveBLL(IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository,
            IRepository<Employee> employeeRepository, IRepository<EmployeeAcquiredLeaveName> acquiredLeaveNameRepository)
        {
            this.employeeAvailedLeaveRepository = employeeAvailedLeaveRepository;
            this.employeeRepository = employeeRepository;
            this.acquiredLeaveNameRepository = acquiredLeaveNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAvailedLeave(EmployeeAvailedLeaveViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAvailedLeave>
                    (await employeeAvailedLeaveRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeAvailedLeave employeeAvailedLeave = new EmployeeAvailedLeave();
                employeeAvailedLeave.Id = codeAndId.Id + 1;
                employeeAvailedLeave.InstituteId = token.InstituteID;
                employeeAvailedLeave.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeAvailedLeave.EmployeeAvailedLeaveNo = codeAndId.No;
                employeeAvailedLeave.EmployeeId = model.EmployeeId;
                employeeAvailedLeave.LeaveNameId = model.AcquiredLeaveNameId;
                employeeAvailedLeave.AvailedFrom = model.AvailedFrom;
                employeeAvailedLeave.AvailedTo = model.AvailedTo;
                employeeAvailedLeave.Status = (byte)LeaveApplicationStatus.Applied;
                (employeeAvailedLeave, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                    <EmployeeAvailedLeave>("Create", employeeAvailedLeave, token);
                EmployeeAvailedLeave result = await employeeAvailedLeaveRepository.AddAsync(employeeAvailedLeave);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Availed Leave Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Availed Leave! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAvailedLeave(EmployeeAvailedLeaveViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAvailedLeave employeeAvailedLeave = await employeeAvailedLeaveRepository.GetAsync((long)model.Id);
                var oldEmployeeAvailedLeave = HistoryDetector.CloneObject<EmployeeAvailedLeave>(employeeAvailedLeave);
                if (employeeAvailedLeave != null)
                {
                    bool isChanges = false;
                    employeeAvailedLeave.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    employeeAvailedLeave.EmployeeId = model.EmployeeId;
                    employeeAvailedLeave.LeaveNameId = model.AcquiredLeaveNameId;
                    employeeAvailedLeave.AvailedFrom = model.AvailedFrom;
                    employeeAvailedLeave.AvailedTo = model.AvailedTo;
                    HistoryDetector.ObjectChangeDetector<EmployeeAvailedLeave>
                        (oldEmployeeAvailedLeave, employeeAvailedLeave, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeAvailedLeave result = await employeeAvailedLeaveRepository.UpdateAsync(employeeAvailedLeave);
                        response.ResponseObj = result;
                        response.Message = "Employee Availed Leave Updated Successfully";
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
                response.Message = "Failed To Update Employee Availed Leave Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAvailedLeave(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAvailedLeave employeeAvailedLeave = await employeeAvailedLeaveRepository.GetAsync(id);
                    if (employeeAvailedLeave != null && DataController.IsReturnable(employeeAvailedLeave, token))
                    {
                        await employeeAvailedLeaveRepository.DeleteAsync(employeeAvailedLeave);
                        response.Message = "Employee Availed Leave Succesfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAvailedLeave;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Availed Leave";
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
        public async Task<ResponseMessage> SearchEmployeeAvailedLeave(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAvailedLeave employeeAvailedLeave = await employeeAvailedLeaveRepository.GetAsync(id);
                    if (employeeAvailedLeave != null && DataController.IsReturnable(employeeAvailedLeave, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAvailedLeave;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAvailedLeave> employeeAvailedLeaves =
                        await employeeAvailedLeaveRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    if (employeeAvailedLeaves != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAvailedLeaves;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Availed Leave";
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
        public async Task<ResponseMessage> searchEmployeeAvailedLeaveForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<EmployeeAvailedLeave> employeeAvailedLeaves, long count) = await TableDataProvider.GetTableData2<EmployeeAvailedLeave>(request.Content, token);
                List<EmployeeAvailedLeaveDetailsViewModel> employeeAvailedLeaveDetailsViewModels = new List<EmployeeAvailedLeaveDetailsViewModel>();

                if (employeeAvailedLeaves.Count > 0)
                {
                    foreach (EmployeeAvailedLeave employeeAvailedLeave in employeeAvailedLeaves)
                    {
                        EmployeeAvailedLeaveDetailsViewModel employeeAvailedLeaveDetailsViewModel = new EmployeeAvailedLeaveDetailsViewModel
                        {
                            Id = employeeAvailedLeave.Id,
                            EmployeeAvailedLeaveNo = employeeAvailedLeave.EmployeeAvailedLeaveNo,
                            EmployeeName = employeeRepository.Get(employeeAvailedLeave.EmployeeId).EmployeeName,
                            AcquiredLeaveName = acquiredLeaveNameRepository.Get(employeeAvailedLeave.LeaveNameId).Name,
                            AvailedFromString = Formater.FormatDateddMMyyyy(employeeAvailedLeave.AvailedFrom),
                            AvailedToString = Formater.FormatDateddMMyyyy(employeeAvailedLeave.AvailedTo),
                            InstituteId = employeeAvailedLeave.InstituteId,
                            CampusId = employeeAvailedLeave.CampusId,
                            Status = employeeAvailedLeave.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAvailedLeave.Status),
                            AvailedFrom = employeeAvailedLeave.AvailedFrom,
                            AvailedTo = employeeAvailedLeave.AvailedTo
                        };
                        employeeAvailedLeaveDetailsViewModels.Add(employeeAvailedLeaveDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeAvailedLeaveDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAvailedLeave>(request.Content, "Status", token),
                    leaveNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeAcquiredLeaveName,
                        EmployeeAvailedLeave>(request.Content, "LeaveNameId", "Name", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeAvailedLeave employeeAvailedLeave = await employeeAvailedLeaveRepository.GetAsync(id);

                    if (employeeAvailedLeave != null)
                    {
                        EmployeeAvailedLeaveDetailsViewModel employeeAvailedLeaveViewModel = new EmployeeAvailedLeaveDetailsViewModel
                        {
                            Id = employeeAvailedLeave.Id,
                            EmployeeName = employeeRepository.Get(employeeAvailedLeave.EmployeeId).EmployeeName,
                            AcquiredLeaveName = acquiredLeaveNameRepository.Get(employeeAvailedLeave.LeaveNameId).Name,
                            AvailedFromString = Formater.FormatDateddMMyyyy(employeeAvailedLeave.AvailedFrom),
                            AvailedToString = Formater.FormatDateddMMyyyy(employeeAvailedLeave.AvailedTo),
                            Status = employeeAvailedLeave.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAvailedLeave.Status)
                        };
                        response.ResponseObj = employeeAvailedLeaveViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Availed Leave";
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
