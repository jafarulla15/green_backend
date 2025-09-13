using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeTypeBLL
    {
        private readonly IRepository<EmployeeType> employeeTypeRepository;
        public EmployeeTypeBLL(IRepository<EmployeeType> employeeTypeRepository)
        {
            this.employeeTypeRepository = employeeTypeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeType(EmployeeTypeViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeType>
                    (await employeeTypeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeType employeeType = new EmployeeType();
                employeeType.Id = codeAndId.Id + 1;
                employeeType.InstituteId = token.InstituteID;
                employeeType.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeType.EmployeeTypeNo = codeAndId.No;
                employeeType.Name = model.Name;
                employeeType.Status = (byte)Status.Active;
                (employeeType, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeType>("Create", employeeType, token);
                EmployeeType result = await employeeTypeRepository.AddAsync(employeeType);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Type Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Type! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeType(EmployeeTypeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeType employeeType = await employeeTypeRepository.GetAsync((long)model.Id);
                EmployeeType oldEmployeeType = HistoryDetector.CloneObject<EmployeeType>(employeeType);
                if (employeeType != null && employeeType.InstituteId > 0)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        employeeType.Status = (byte)model.Status;
                    }
                    else
                    {
                        employeeType.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        employeeType.Name = model.Name;
                        employeeType = HistoryDetector.ObjectChangeDetector<EmployeeType>(oldEmployeeType, employeeType, token, out isChanges);
                        if (isChanges)
                        {
                            await employeeTypeRepository.UpdateAsync(employeeType);
                        }
                    }
                    if (model.Status == (byte)Status.Active && model.IsRowAction)
                    {
                        response.Message = "Employee Type Activated Successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else if (model.Status == (byte)Status.InActive && model.IsRowAction)
                    {
                        response.Message = "Employee Type Deactivated Successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Employee Type Updated Successfully";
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
                response.Message = "Failed To Update Employee Type Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeType employeeType = await employeeTypeRepository.GetAsync(id);

                    if (employeeType != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeType>(employeeType))
                        {
                            await employeeTypeRepository.DeleteAsync(employeeType);
                            response.Message = "Employee Type Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeType;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any employee type";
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
        public async Task<ResponseMessage> SearchEmployeeType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeType employeeType = await employeeTypeRepository.GetAsync(id);
                    if (employeeType != null && DataController.IsReturnable(employeeType, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeType;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeType> employeeTypes = await DataController.GetDataList<EmployeeType>(token);
                    if (employeeTypes.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeTypes;
                    }
                    else
                    {
                        response.Message = "Not found any employee type";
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
        public async Task<ResponseMessage> searchEmployeeTypeForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeType> employeeTypes, long count) = await TableDataProvider.GetTableData2<EmployeeType>(request.Content, token);
                List<EmployeeTypeDetailsViewModel> employeeTypeDetailsViewModels = new List<EmployeeTypeDetailsViewModel>();
                if (employeeTypes.Count > 0)
                {
                    foreach (EmployeeType employeeType in employeeTypes)
                    {
                        EmployeeTypeDetailsViewModel employeeTypeDetailsViewModel = new EmployeeTypeDetailsViewModel
                        {
                            Id = employeeType.Id,
                            Name = employeeType.Name,
                            EmployeeTypeNo = employeeType.EmployeeTypeNo,
                            InstituteId = employeeType.InstituteId,
                            CampusId = employeeType.CampusId,
                            Status = employeeType.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeType.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeType)
                        };
                        employeeTypeDetailsViewModels.Add(employeeTypeDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeTypeDetailsViewModels,
                    numberOfRow = employeeTypes.Count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeType>(request.Content, "Status", token)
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
                    EmployeeType employeeType = await employeeTypeRepository.GetAsync(id);

                    if (employeeType != null)
                    {
                        EmployeeTypeDetailsViewModel employeeTypeDetailsViewModel = new EmployeeTypeDetailsViewModel
                        {
                            Id = employeeType.Id,
                            Name = employeeType.Name,
                            EmployeeTypeNo = employeeType.EmployeeTypeNo,
                            InstituteId = employeeType.InstituteId,
                            CampusId = employeeType.CampusId,
                            ActionHistory = await HistoryDetector.GetHistory(employeeType.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeType.Status)
                        };
                        response.ResponseObj = employeeTypeDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any employee Type";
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
