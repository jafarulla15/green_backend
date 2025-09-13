using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAcquiredLeaveNameBLL
    {
        private readonly IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository;

        public EmployeeAcquiredLeaveNameBLL(IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository)
        {
            this.employeeAcquiredLeaveNameRepository = employeeAcquiredLeaveNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAcquiredLeaveName(EmployeeAcquiredLeaveNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAcquiredLeaveName>
                    (await employeeAcquiredLeaveNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeAcquiredLeaveName employeeAcquiredLeaveName = new EmployeeAcquiredLeaveName();
                employeeAcquiredLeaveName.Id = codeAndId.Id + 1;
                employeeAcquiredLeaveName.InstituteId = token.InstituteID;
                employeeAcquiredLeaveName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeAcquiredLeaveName.EmployeeAcquiredLeaveNameNo = codeAndId.No;
                employeeAcquiredLeaveName.Name = model.Name;
                employeeAcquiredLeaveName.Sequence = model.Sequence; ;
                employeeAcquiredLeaveName.Status = (byte)Status.Active;
                (employeeAcquiredLeaveName, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAcquiredLeaveName>("Create", employeeAcquiredLeaveName, token);
                EmployeeAcquiredLeaveName result = await employeeAcquiredLeaveNameRepository.AddAsync
                    (employeeAcquiredLeaveName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Acquired Leave Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Acquired Leave Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAcquiredLeaveName(EmployeeAcquiredLeaveNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAcquiredLeaveName employeeAcquiredLeaveName =
                    await employeeAcquiredLeaveNameRepository.GetAsync((long)model.Id);
                EmployeeAcquiredLeaveName oldEmployeeAcquiredLeaveName = HistoryDetector.CloneObject<EmployeeAcquiredLeaveName>(employeeAcquiredLeaveName);
                if (employeeAcquiredLeaveName != null)
                {
                    bool isChanges = false;
                    employeeAcquiredLeaveName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    employeeAcquiredLeaveName.Name = model.Name;
                    employeeAcquiredLeaveName.Sequence = model.Sequence;

                    HistoryDetector.ObjectChangeDetector<EmployeeAcquiredLeaveName>
                        (oldEmployeeAcquiredLeaveName, employeeAcquiredLeaveName, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeAcquiredLeaveName result = await employeeAcquiredLeaveNameRepository.UpdateAsync(employeeAcquiredLeaveName);
                        response.ResponseObj = result;
                        response.Message = "Employee Acquired Leave Name Updated Successfully";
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
                response.Message = "Failed To Update Employee Acquired Leave Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAcquiredLeaveName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeaveName employeeAcquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(id);
                    if (employeeAcquiredLeaveName != null && DataController.IsReturnable(employeeAcquiredLeaveName, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeAcquiredLeaveName>(employeeAcquiredLeaveName, "LeaveNameId"))
                        {
                            await employeeAcquiredLeaveNameRepository.DeleteAsync(employeeAcquiredLeaveName);
                            response.Message = "Employee Acquired Leave Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeAcquiredLeaveName;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }

                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave Name";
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
        public async Task<ResponseMessage> SearchEmployeeAcquiredLeaveName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeaveName employeeAcquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(id);
                    if (employeeAcquiredLeaveName != null && DataController.IsReturnable(employeeAcquiredLeaveName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeaveName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNames = await DataController.GetDataList<EmployeeAcquiredLeaveName>(token);
                    if (employeeAcquiredLeaveNames != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeaveNames;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave Name";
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
        public async Task<ResponseMessage> searchEmployeeAcquiredLeaveNameForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNames, long count) = await TableDataProvider.GetTableData2<EmployeeAcquiredLeaveName>(request.Content, token);
                List<EmployeeAcquiredLeaveNameDetailsViewModel> empAcquiredLeaveNameDetailsViewModels = new List<EmployeeAcquiredLeaveNameDetailsViewModel>();

                if (employeeAcquiredLeaveNames.Count > 0)
                {
                    foreach (EmployeeAcquiredLeaveName employeeAcquiredLeaveName in employeeAcquiredLeaveNames)
                    {
                        EmployeeAcquiredLeaveNameDetailsViewModel empAcquiredLeaveNameDetailsViewModel = new EmployeeAcquiredLeaveNameDetailsViewModel
                        {
                            Id = employeeAcquiredLeaveName.Id,
                            AcquiredLeaveNameNo = employeeAcquiredLeaveName.EmployeeAcquiredLeaveNameNo,
                            Name = employeeAcquiredLeaveName.Name,
                            InstituteId = employeeAcquiredLeaveName.InstituteId,
                            CampusId = employeeAcquiredLeaveName.CampusId,
                            Status = employeeAcquiredLeaveName.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeaveName.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeAcquiredLeaveName, "LeaveNameId")
                        };
                        empAcquiredLeaveNameDetailsViewModels.Add(empAcquiredLeaveNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = empAcquiredLeaveNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAcquiredLeaveName>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeaveName employeeAcquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(id);

                    if (employeeAcquiredLeaveName != null)
                    {
                        EmployeeAcquiredLeaveNameDetailsViewModel employeeAcquiredLeaveNameDetailsViewModel = new EmployeeAcquiredLeaveNameDetailsViewModel
                        {

                            AcquiredLeaveNameNo = employeeAcquiredLeaveName.EmployeeAcquiredLeaveNameNo,
                            Name = employeeAcquiredLeaveName.Name,
                            Sequence = employeeAcquiredLeaveName.Sequence,
                            ActionHistory = await HistoryDetector.GetHistory(employeeAcquiredLeaveName.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeaveName.Status)
                        };
                        response.ResponseObj = employeeAcquiredLeaveNameDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee Acquired Leave Name";
                    }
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
