using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class DesignationBLL
    {
        private readonly IRepository<Designation> designationRepository;
        private readonly IRepository<EmployeeType> employeeTypeRepository;

        public DesignationBLL(IRepository<Designation> designationRepository, IRepository<EmployeeType> employeeTypeRepository)
        {
            this.designationRepository = designationRepository;
            this.employeeTypeRepository = employeeTypeRepository;
        }
        public async Task<ResponseMessage> CreateDesignation(DesignationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Designation>
                        (await designationRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);

                    Designation designation = new Designation();
                    designation.Id = codeAndId.Id + 1;
                    designation.InstituteId = token.InstituteID;
                    designation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    designation.DesignationNo = codeAndId.No;
                    designation.DesignationName = model.DesignationName;
                    designation.EmployeeTypeId = model.EmployeeTypeId;
                    designation.PayScaleGrade = model.PayScaleGrade;
                    designation.Status = (byte)Status.Active;
                    (designation, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Designation>("Create", designation, token);
                    Designation result = await designationRepository.AddAsync(designation);
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.Message = "Designation Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To designation! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDesignation(DesignationViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Designation designation = await designationRepository.GetAsync((long)model.Id);
                Designation oldDesignation = HistoryDetector.CloneObject<Designation>(designation);
                if (designation != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        designation.Status = (byte)model.Status;
                    }
                    else
                    {
                        designation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        designation.DesignationName = model.DesignationName;
                        designation.EmployeeTypeId = model.EmployeeTypeId;
                        designation.PayScaleGrade = model.PayScaleGrade;
                    }
                    designation = HistoryDetector.ObjectChangeDetector<Designation>
                        (oldDesignation, designation, token, out isChanges);
                    if (isChanges)
                    {
                        Designation result = await designationRepository.UpdateAsync(designation);
                        if (result != null)
                        {
                            if (model.Status == (byte)Status.Active)
                            {
                                response.Message = "Designation Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (model.Status == (byte)Status.InActive)
                            {
                                response.Message = "Designation Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "Designation Updated Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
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
                response.Message = "Failed To Update Designation Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDesignation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Designation designation = await designationRepository.GetAsync(id);
                    if (designation != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Designation>(designation))
                        {
                            await designationRepository.DeleteAsync(designation);
                            response.Message = "Designation Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = designation;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any designation";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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
                    Designation designation = await designationRepository.GetAsync(id);

                    if (designation != null)
                    {
                        DesignationDetailsViewModel designationDetailsViewModel = new DesignationDetailsViewModel
                        {
                            Id = designation.Id,
                            DesignationName = designation.DesignationName,
                            EmployeeTypeName = employeeTypeRepository.Get(designation.EmployeeTypeId).Name,
                            PayScaleGradeName = Enum.GetName(typeof(PayScaleGrade), designation.PayScaleGrade),
                            ActionHistory = await HistoryDetector.GetHistory(designation.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(designation.Status)
                        };
                        response.ResponseObj = designationDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Designation";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDesignation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Designation designation = await designationRepository.GetAsync(id);
                    if (designation != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = designation;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Designation> designations = await DataController.GetDataList<Designation>(token);
                    if (designations.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = designations;
                    }
                    else
                    {
                        response.Message = "Not found any Designation";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDesignationForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<DesignationDetailsViewModel> designationDetailsViewModels = new List<DesignationDetailsViewModel>();
                (List<Designation> designations, long count) = await TableDataProvider.GetTableData2<Designation>(request.Content, token);
                if (designations.Count > 0)
                {
                    foreach (Designation designation in designations)
                    {
                        DesignationDetailsViewModel designationDetailsViewModel = new DesignationDetailsViewModel
                        {
                            Id = designation.Id,
                            DesignationNo = designation.DesignationNo,
                            DesignationName = designation.DesignationName,
                            EmployeeTypeName = designation.EmployeeTypeId > 0 ? employeeTypeRepository.Get(designation.EmployeeTypeId).Name : null,
                            PayScaleGradeName = Enum.GetName(typeof(PayScaleGrade), designation.PayScaleGrade),
                            Status = designation.Status,
                            InstituteId = designation.InstituteId,
                            CampusId = designation.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(designation.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(designation)
                        };
                        designationDetailsViewModels.Add(designationDetailsViewModel);
                    }
                    response.StatusCode = (byte)StatusCode.Success;
                }
                response.ResponseObj = new
                {
                    data = designationDetailsViewModels,
                    numberOfRow = designations.Count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Designation>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public DesignationViewModel AssignDataToDesignationViewModel(Designation designation)
        {
            DesignationViewModel designationViewModel = new DesignationViewModel()
            {
                Id = designation.Id,
                InstituteId = designation.InstituteId,
                CampusId = designation.CampusId,
                DesignationName = designation.DesignationName,
                Status = designation.Status
            };
            return designationViewModel;
        }
        public async Task<ResponseMessage> searchDesignationAddData(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<EmployeeType> employeeTypes = await DataController.GetActiveDataListAsync<EmployeeType>(token);
                List<Designation> designations = await DataController.GetDataList<Designation>(token);

                response.ResponseObj = new { lstEmployeeType = employeeTypes, lstDesignation = designations };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
