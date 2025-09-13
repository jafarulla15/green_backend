using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeProvidentFundNameBLL
    {
        private readonly IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository;
        public EmployeeProvidentFundNameBLL(IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository)
        {
            this.empProvidentFundNameRepository = empProvidentFundNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeProvidentFundName(EmployeeProvidentFundNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFundName>
                    (await empProvidentFundNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeProvidentFundName empProvidentFundName = new EmployeeProvidentFundName();
                empProvidentFundName.Id = codeAndId.Id + 1;
                empProvidentFundName.InstituteId = token.InstituteID;
                empProvidentFundName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                empProvidentFundName.EmployeeProvidentFundNameNo = codeAndId.No;
                empProvidentFundName.ProvidentFundName = model.ProvidentFundName;
                empProvidentFundName.Status = (byte)Status.Active;
                HistoryDetector.DetectChangesOnRowAction<EmployeeProvidentFundName>("Create", empProvidentFundName, token);
                EmployeeProvidentFundName result = await empProvidentFundNameRepository.AddAsync(empProvidentFundName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Provident Fund Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Provident Fund Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeProvidentFundName(EmployeeProvidentFundNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeProvidentFundName empProvidentFundName = await empProvidentFundNameRepository.GetAsync((long)model.Id);

                EmployeeProvidentFundName oldEmployeeProvidentFundName = HistoryDetector.CloneObject<EmployeeProvidentFundName>(empProvidentFundName);
                if (empProvidentFundName != null)
                {
                    empProvidentFundName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    empProvidentFundName.ProvidentFundName = model.ProvidentFundName;

                    HistoryDetector.ObjectChangeDetector<EmployeeProvidentFundName>
                        (oldEmployeeProvidentFundName, empProvidentFundName, token, out bool isChanges);
                    if (isChanges)
                    {
                        EmployeeProvidentFundName result = await empProvidentFundNameRepository.UpdateAsync(empProvidentFundName);
                        response.ResponseObj = result;
                        response.Message = "Employee Provident Fund Name Updated Successfully";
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
                response.Message = "Failed To Update Employee Provident Fund Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeProvidentFundName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundName empProvidentFundName = await empProvidentFundNameRepository.GetAsync(id);
                    if (empProvidentFundName != null && DataController.IsReturnable(empProvidentFundName, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeProvidentFundName>(empProvidentFundName, "ProvidentFundNameId"))
                        {
                            await empProvidentFundNameRepository.DeleteAsync(empProvidentFundName);
                            response.Message = "Employee Provident Fund Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = empProvidentFundName;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Provident Fund Name";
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
        public async Task<ResponseMessage> SearchEmployeeProvidentFundName(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundName empProvidentFundName = await empProvidentFundNameRepository.GetAsync(id);
                    if (empProvidentFundName != null && DataController.IsReturnable(empProvidentFundName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empProvidentFundName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeProvidentFundName> empProvidentFundNames = await DataController.GetDataList<EmployeeProvidentFundName>(token);
                    if (empProvidentFundNames != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empProvidentFundNames;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Provident Fund Name";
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
        public async Task<ResponseMessage> searchEmployeeProvidentFundNameForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeProvidentFundName> empProvidentFundNames, long count) = await TableDataProvider.GetTableData2<EmployeeProvidentFundName>(request.Content, token);
                List<EmployeeProvidentFundNameDetailsViewModel> empProvidentFundNameDetailsViewModels = new List<EmployeeProvidentFundNameDetailsViewModel>();

                if (empProvidentFundNames.Count > 0)
                {
                    foreach (EmployeeProvidentFundName empProvidentFundName in empProvidentFundNames)
                    {
                        EmployeeProvidentFundNameDetailsViewModel empProvidentFundNameDetailsViewModel = new EmployeeProvidentFundNameDetailsViewModel
                        {
                            Id = empProvidentFundName.Id,
                            ProvidentFundNameNo = empProvidentFundName.EmployeeProvidentFundNameNo,
                            ProvidentFundName = empProvidentFundName.ProvidentFundName,
                            InstituteId = empProvidentFundName.InstituteId,
                            CampusId = empProvidentFundName.CampusId,
                            Status = empProvidentFundName.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(empProvidentFundName.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(empProvidentFundName, "ProvidentFundNameId")
                        };
                        empProvidentFundNameDetailsViewModels.Add(empProvidentFundNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = empProvidentFundNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeProvidentFundName>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundName empProvidentFundName = await empProvidentFundNameRepository.GetAsync(id);

                    if (empProvidentFundName != null)
                    {
                        EmployeeProvidentFundNameDetailsViewModel empProvidentFundNameViewModel = new EmployeeProvidentFundNameDetailsViewModel
                        {
                            ProvidentFundNameNo = empProvidentFundName.EmployeeProvidentFundNameNo,
                            ProvidentFundName = empProvidentFundName.ProvidentFundName,
                            StatusName = Formater.GetEnumValueDescription<Status>(empProvidentFundName.Status),
                            ActionHistory = await HistoryDetector.GetHistory(empProvidentFundName.ActionHistory, accessToken)
                        };
                        response.ResponseObj = empProvidentFundNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee Provident Fund Name";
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
