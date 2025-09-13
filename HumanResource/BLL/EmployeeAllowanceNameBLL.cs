using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAllowanceNameBLL
    {
        private readonly IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository;

        public EmployeeAllowanceNameBLL(IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository)
        {
            this.employeeAllowanceNameRepository = employeeAllowanceNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAllowanceName(EmployeeAllowanceNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAllowanceName>
                    (await employeeAllowanceNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeAllowanceName employeeAllowanceName = new EmployeeAllowanceName();
                employeeAllowanceName.Id = codeAndId.Id + 1;
                employeeAllowanceName.InstituteId = token.InstituteID;
                employeeAllowanceName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeAllowanceName.EmployeeAllowanceNameNo = codeAndId.No;
                employeeAllowanceName.Name = model.Name;
                employeeAllowanceName.Sequence = model.Sequence;
                employeeAllowanceName.Status = (byte)Status.Active;
                (employeeAllowanceName, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAllowanceName>("Create", employeeAllowanceName, token);
                EmployeeAllowanceName result = await employeeAllowanceNameRepository.AddAsync(employeeAllowanceName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Allowance Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Allowance Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAllowanceName(EmployeeAllowanceNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAllowanceName employeeAllowanceName = await employeeAllowanceNameRepository.GetAsync((long)model.Id);
                EmployeeAllowanceName oldEmployeeAllowanceName = HistoryDetector.CloneObject<EmployeeAllowanceName>(employeeAllowanceName);
                if (employeeAllowanceName != null)
                {
                    bool isChanges = false;
                    employeeAllowanceName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    employeeAllowanceName.Name = model.Name;
                    employeeAllowanceName.Sequence = model.Sequence;
                    HistoryDetector.ObjectChangeDetector<EmployeeAllowanceName>
                        (oldEmployeeAllowanceName, employeeAllowanceName, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeAllowanceName result = await employeeAllowanceNameRepository.UpdateAsync(employeeAllowanceName);
                        response.ResponseObj = result;
                        response.Message = "Employee Allowance Name Updated Successfully";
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
                response.Message = "Failed To Update Employee Allowance Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAllowanceName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAllowanceName employeeAllowanceName = await employeeAllowanceNameRepository.GetAsync(id);
                    if (employeeAllowanceName != null && DataController.IsReturnable(employeeAllowanceName, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeAllowanceName>(employeeAllowanceName, "AllowanceNameId"))
                        {
                            await employeeAllowanceNameRepository.DeleteAsync(employeeAllowanceName);
                            response.Message = "Employee Allowance Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeAllowanceName;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }

                    }
                    else
                    {
                        response.Message = "Not found any Employee Allowance Name";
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
        public async Task<ResponseMessage> SearchEmployeeAllowanceName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAllowanceName employeeAllowanceName = await employeeAllowanceNameRepository.GetAsync(id);
                    if (employeeAllowanceName != null && DataController.IsReturnable(employeeAllowanceName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAllowanceName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAllowanceName> employeeAllowanceNames = await DataController.GetDataList<EmployeeAllowanceName>(token);
                    if (employeeAllowanceNames.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAllowanceNames;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Allowance Name";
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

        public async Task<ResponseMessage> searchEmployeeAllowanceNameForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeAllowanceName> employeeAllowanceNames, long count) = await TableDataProvider.GetTableData2<EmployeeAllowanceName>(request.Content, token);
                List<EmployeeAllowanceNameDetailsViewModel> employeeAllowanceNameDetailsViewModels = new List<EmployeeAllowanceNameDetailsViewModel>();

                if (employeeAllowanceNames.Count > 0)
                {
                    foreach (EmployeeAllowanceName employeeAllowanceName in employeeAllowanceNames)
                    {
                        EmployeeAllowanceNameDetailsViewModel employeeAllowanceNameDetailsViewModel = new EmployeeAllowanceNameDetailsViewModel
                        {
                            Id = employeeAllowanceName.Id,
                            EmployeeAllowanceNameNo = employeeAllowanceName.EmployeeAllowanceNameNo,
                            Name = employeeAllowanceName.Name,
                            Sequence = employeeAllowanceName.Sequence,
                            InstituteId = employeeAllowanceName.InstituteId,
                            CampusId = employeeAllowanceName.CampusId,
                            Status = employeeAllowanceName.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAllowanceName.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeAllowanceName, "AllowanceNameId")
                        };
                        employeeAllowanceNameDetailsViewModels.Add(employeeAllowanceNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeAllowanceNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAllowanceName>(request.Content, "Status", token)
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
                    EmployeeAllowanceName employeeAllowanceName = await employeeAllowanceNameRepository.GetAsync(id);

                    if (employeeAllowanceName != null && DataController.IsReturnable(employeeAllowanceName, token))
                    {
                        EmployeeAllowanceNameDetailsViewModel employeeAllowanceNameDetailsViewModel = new EmployeeAllowanceNameDetailsViewModel
                        {
                            Name = employeeAllowanceName.Name,
                            Sequence = employeeAllowanceName.Sequence,
                            ActionHistory = await HistoryDetector.GetHistory(employeeAllowanceName.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAllowanceName.Status)
                        };
                        response.ResponseObj = employeeAllowanceNameDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Allowance Name";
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
