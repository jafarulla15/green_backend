using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeLeaveApplicationBLL
    {
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAcquiredLeaveName> acquiredLeaveNameDAL;
        private readonly IRepository<EmployeeLeaveApplication> employeeLeaveApplicationRepository;
        private readonly EmployeeBLL employeeBLL;
        private readonly EmployeeAcquiredLeaveNameBLL employeeAcquiredLeaveNameBLL;
        private readonly IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository;
        private readonly IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository;
        private readonly IRepository<Designation> designationRepository;
        private readonly IRepository<EmployeeAcquiredLeaveSetting> employeeAccquiredLeaveSettingRepositoy;
        private readonly IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepositoy;
        private readonly IRepository<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettingRepository;

        public EmployeeLeaveApplicationBLL(IRepository<Employee> employeeRepository,
            IRepository<EmployeeAcquiredLeaveName> acquiredLeaveNameDAL, EmployeeAcquiredLeaveNameBLL employeeAcquiredLeaveNameBLL,
            IRepository<EmployeeLeaveApplication> employeeLeaveApplicationRepository, EmployeeBLL employeeBLL,
            IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository, IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository,
            IRepository<EmployeeAcquiredLeaveSetting> employeeAccquiredLeaveSettingRepositoy,
            IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepositoy, IRepository<Designation> designationRepository,
            IRepository<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettingRepository)
        {
            this.employeeRepository = employeeRepository;
            this.acquiredLeaveNameDAL = acquiredLeaveNameDAL;
            this.employeeLeaveApplicationRepository = employeeLeaveApplicationRepository;
            this.employeeBLL = employeeBLL;
            this.employeeAcquiredLeaveNameBLL = employeeAcquiredLeaveNameBLL;
            this.employeeAcquiredLeaveRepository = employeeAcquiredLeaveRepository;
            this.employeeAvailedLeaveRepository = employeeAvailedLeaveRepository;
            this.designationRepository = designationRepository;
            this.employeeAccquiredLeaveSettingRepositoy = employeeAccquiredLeaveSettingRepositoy;
            this.employeeAcquiredLeaveRepositoy = employeeAcquiredLeaveRepositoy;
            this.employeeLeaveApplicationSettingRepository = employeeLeaveApplicationSettingRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeLeaveApplication(EmployeeLeaveApplicationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeLeaveApplication>
                    (await employeeLeaveApplicationRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeLeaveApplication employeeLeaveApplication = new EmployeeLeaveApplication()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    EmployeeLeaveApplicationNo = codeAndId.No,
                    ApplicationDate = model.ApplicationDate,
                    AppliedFromDate = model.AppliedFromDate,
                    AppliedToDate = model.AppliedToDate,
                    AppliedTo = model.AppliedTo,
                    EmployeeId = model.EmployeeId,
                    LeaveNameId = model.LeaveNameId,
                    Note = model.Note,
                    Status = (byte)LeaveApplicationStatus.Drafted
                };
                if (model.ApplicationDate != null && ((DateTime)model.ApplicationDate).Date >= DateTime.UtcNow.Date)
                {
                    employeeLeaveApplication.ApplicationDate = model.ApplicationDate;
                    employeeLeaveApplication.Status = (byte)LeaveApplicationStatus.Applied;
                }
                HistoryDetector.DetectChangesOnRowAction<EmployeeLeaveApplication>("Create", employeeLeaveApplication, token);
                var result = await employeeLeaveApplicationRepository.AddAsync(employeeLeaveApplication);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Leave Application Submitted Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To submit application. Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeLeaveApplication(EmployeeLeaveApplicationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.GetAsync((long)model.Id);
                var oldEmployeeLeaveApplication = HistoryDetector.CloneObject<EmployeeLeaveApplication>(employeeLeaveApplication);
                if (employeeLeaveApplication != null)
                {
                    bool isChanges = false;
                    employeeLeaveApplication.Status = model.Status > 0 ? (byte)model.Status : employeeLeaveApplication.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (employeeLeaveApplication, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeLeaveApplication>(model.ActionName, employeeLeaveApplication, token);
                        if (employeeLeaveApplication.Status == (byte)LeaveApplicationStatus.Approved)
                        {
                            employeeLeaveApplication.ApprovedForm = model.ApprovedForm;
                            employeeLeaveApplication.ApprovedTo = model.ApprovedTo;
                        }
                        if (employeeLeaveApplication.Status == (byte)LeaveApplicationStatus.Forwarded)
                        {
                            employeeLeaveApplication.RecommandFrom = model.RecommandFrom;
                            employeeLeaveApplication.RecommandTo = model.RecommandTo;
                        }
                        if (employeeLeaveApplication.Status == (byte)LeaveApplicationStatus.Applied)
                        {
                            employeeLeaveApplication.ApplicationDate = DateTime.UtcNow;
                        }
                    }
                    else
                    {
                        employeeLeaveApplication.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        employeeLeaveApplication.AppliedToDate = model.AppliedToDate;
                        employeeLeaveApplication.AppliedFromDate = model.AppliedFromDate;
                        employeeLeaveApplication.AppliedTo = model.AppliedTo;
                        employeeLeaveApplication.LeaveNameId = model.LeaveNameId;
                        employeeLeaveApplication.Note = model.Note;
                        HistoryDetector.ObjectChangeDetector<EmployeeLeaveApplication>
                            (oldEmployeeLeaveApplication, employeeLeaveApplication, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        EmployeeLeaveApplication result = await employeeLeaveApplicationRepository.UpdateAsync(employeeLeaveApplication);

                        response.ResponseObj = await GetTableRowData(result, token, accessToken);
                        response.Message = AppHelper.GetResponseMessage<EmployeeLeaveApplication>(model.ActionName);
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
                response.Message = "Failed To Update Leave Application. Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeLeaveApplication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.GetAsync(id);
                    if (employeeLeaveApplication != null && DataController.IsReturnable(employeeLeaveApplication, token))
                    {
                        await employeeLeaveApplicationRepository.DeleteAsync(employeeLeaveApplication);
                        response.Message = "Employee Leave Application Deleted Succesfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeLeaveApplication;
                    }
                    else
                    {
                        response.Message = "Not Found Any Employee Leave Application";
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
        public async Task<ResponseMessage> SearchEmployeeLeaveApplication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.GetAsync(id);
                    if (employeeLeaveApplication != null && DataController.IsReturnable(employeeLeaveApplication, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeLeaveApplication;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeLeaveApplication> employeeLeaveApplications = await DataController.GetDataList<EmployeeLeaveApplication>(token);
                    if (employeeLeaveApplications.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeLeaveApplications;
                    }
                    else
                    {
                        response.Message = "Not Found Any Employee Leave Application";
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
        public async Task<ResponseMessage> SearchEmployeeLeaveApplicationForTable(RequestMessage request, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                (List<EmployeeLeaveApplication> employeeLeaveApplications, long count) = await TableDataProvider.GetTableData2<EmployeeLeaveApplication>(request.Content, token);
                List<EmployeeLeaveApplicationDetailsViewModel> employeeLeaveApplicationDetails = new List<EmployeeLeaveApplicationDetailsViewModel>();

                if (employeeLeaveApplications.Count > 0)
                {
                    foreach (EmployeeLeaveApplication employeeLeaveApplication in employeeLeaveApplications)
                    {
                        employeeLeaveApplicationDetails.Add(await GetTableRowData(employeeLeaveApplication, token, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeLeaveApplicationDetails,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<LeaveApplicationStatus, EmployeeLeaveApplication>
                        (request.Content, "Status", token),
                    leaveNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeAcquiredLeaveName,
                    EmployeeLeaveApplication>(request.Content, "LeaveNameId", "Name", token)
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
                    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.GetAsync(id);

                    if (employeeLeaveApplication != null)
                    {
                        EmployeeLeaveApplicationDetailsViewModel details = new EmployeeLeaveApplicationDetailsViewModel
                        {
                            Id = employeeLeaveApplication.Id,
                            ApplicationDate = employeeLeaveApplication.ApplicationDate,
                            ApplicationDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApplicationDate),
                            AppliedFromDate = employeeLeaveApplication.AppliedFromDate,
                            AppliedToDate = employeeLeaveApplication.AppliedToDate,
                            AppliedFromDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedFromDate),
                            AppliedToDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedToDate),
                            EmployeeId = employeeLeaveApplication.EmployeeId,
                            LeaveNameId = employeeLeaveApplication.LeaveNameId,
                            LeaveName = acquiredLeaveNameDAL.Get(employeeLeaveApplication.LeaveNameId).Name,
                            EmployeeName = employeeRepository.Get(employeeLeaveApplication.EmployeeId).EmployeeName,
                            Note = employeeLeaveApplication.Note,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeLeaveApplication.Status),
                            ActionHistory = await HistoryDetector.GetHistory(employeeLeaveApplication.ActionHistory, accessToken)
                        };
                        response.ResponseObj = details;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Leave Application";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeLeaveApplicationAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ResponseMessage employeeDetails = await employeeBLL.SearchAddData(requestMessage, response, token);
                object employees = employeeDetails.ResponseObj;
                //response = await employeeAcquiredLeaveNameBLL.searchEmployeeAcquiredLeaveNameForTable(requestMessage, response, token);
                //if (response.StatusCode == (byte)StatusCode.NotFound)
                //{
                //    response.ResponseObj = null;
                //    return response;
                //}
                var employeeAcquiredLeaveNames = await DataController.GetActiveDataListAsync<EmployeeAcquiredLeaveName>(token);

                requestMessage.Content = JsonConvert.SerializeObject(token.InstituteID);

                //response = await instituteBLL.SearchInstituteDetails(requestMessage, response, token);
                //InstituteDetailsViewModel instituteDetailsViewModel = (InstituteDetailsViewModel)response.ResponseObj;
                List<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettings = await employeeLeaveApplicationSettingRepository
                    .FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)LeaveApplicationStatus.Approved);

                if (employeeDetails != null)
                {
                    response.ResponseObj = new
                    {
                        employees = employees,
                        leaveNames = employeeAcquiredLeaveNames,
                        //institute = instituteDetailsViewModel,
                        lstLeaveSetting = employeeLeaveApplicationSettings
                    };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAquiredLeaveCount(RequestMessage requestMessage, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var data = new { employeeId = 0, leaveNameId = 0 };
                dynamic dynamicData = JsonConvert.DeserializeObject(requestMessage.Content, data.GetType());

                long empId = dynamicData.employeeId;
                long leaveNameId = dynamicData.leaveNameId;

                List<EmployeeAcquiredLeave> employeeAcquiredLeave = await employeeAcquiredLeaveRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.EmployeeId ==
                     empId && x.LeaveNameId == leaveNameId);

                List<EmployeeAvailedLeave> employeeAvailedLeaves = await employeeAvailedLeaveRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.EmployeeId ==
                    empId && x.LeaveNameId == leaveNameId);
                decimal totalAvailedLeave = 0;

                foreach (EmployeeAvailedLeave employeeAvailedLeave in employeeAvailedLeaves)
                {
                    decimal daysCount = (decimal)(employeeAvailedLeave.AvailedTo - employeeAvailedLeave.AvailedFrom.AddDays(-1)).TotalDays;
                    totalAvailedLeave += daysCount;
                }
                decimal totalAvailabelDay = Math.Round(employeeAcquiredLeave.Sum(x => x.AcquiredLeave) - totalAvailedLeave);
                response.ResponseObj = new { availalbeLeave = totalAvailabelDay };

                //response = instituteBLL.SearchInstituteDetails(requestMessage, response, token);
                //InstituteDetailsViewModel instituteDetailsViewModel = (InstituteDetailsViewModel)response.ResponseObj;

                //if (employeeDetails.Count > 0)
                //{
                //    response.ResponseObj = new { employees = employeeDetails, leaveNames = employeeAcquiredLeaveNames, institute = instituteDetailsViewModel };
                //}
                //else
                //{
                //    response.StatusCode = (byte)StatusCode.Failed;
                //}
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAppliedDayCount(EmployeeLeaveApplicationViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                int daysCount = 0;
                while (model.AppliedFromDate <= model.AppliedToDate)
                {
                    List<HolidaySetting> lstHolidaySettings = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);
                    HolidaySetting holidaySetting = lstHolidaySettings.Find(x => x.CampusId == token.CampusID && x.InstituteId == token.InstituteID
                     && x.LeaveFromDate <= model.AppliedFromDate && x.LeaveToDate >= model.AppliedFromDate);
                    if (holidaySetting == null)
                        daysCount++;
                    model.AppliedFromDate = model.AppliedFromDate.AddDays(1);
                }
                response.ResponseObj = daysCount;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<EmployeeLeaveApplicationDetailsViewModel> GetTableRowData(EmployeeLeaveApplication employeeLeaveApplication, UserAuthorization token,
            string accessToken)
        {
            Employee employee = await employeeRepository.GetAsync(employeeLeaveApplication.EmployeeId);
            Employee appliedToEmployee = await employeeRepository.GetAsync(employeeLeaveApplication.AppliedTo);
            EmployeeAddDataViewModel userInfo = await ApiHelper.ApiPostAsync<EmployeeAddDataViewModel>("0", "Campuses/logInfoSearch", accessToken);
            double totalAppliedDay = employeeLeaveApplication.AppliedFromDate != null ?
                    (employeeLeaveApplication.AppliedToDate.AddDays(1) - employeeLeaveApplication.AppliedFromDate).TotalDays : 0;
            double totalApprovedDay = employeeLeaveApplication.ApprovedTo != null ?
                    ((DateTime)employeeLeaveApplication.ApprovedTo - ((DateTime)employeeLeaveApplication.ApprovedForm).AddDays(-1)).TotalDays : 0;
            double totalRecommandDay = employeeLeaveApplication.RecommandFrom != null ?
                    ((DateTime)employeeLeaveApplication.RecommandTo - ((DateTime)employeeLeaveApplication.RecommandFrom).AddDays(-1)).TotalDays : 0;
            EmployeeLeaveApplicationDetailsViewModel details = new EmployeeLeaveApplicationDetailsViewModel
            {
                Id = employeeLeaveApplication.Id,
                ApplicationNo = employeeLeaveApplication.EmployeeLeaveApplicationNo,
                AppliedFromToDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedFromDate) + " - " +
                    Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedToDate) + "(" + totalAppliedDay + ")",
                ApplicationDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApplicationDate),
                AppliedFromDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedFromDate),
                AppliedToDateString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.AppliedToDate),
                ApprovedFormString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApprovedForm),
                ApprovedToString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApprovedTo),
                ApprovedFormToString = Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApprovedForm) + " - " +
                    Formater.FormatDateddMMyyyy(employeeLeaveApplication.ApprovedTo) + "(" + totalApprovedDay + ")",
                TotalAppliedDay = totalAppliedDay,
                TotalApprovedDay = totalApprovedDay,
                TotalRecommandDay = totalRecommandDay,
                TotalAvailableDay = employeeAcquiredLeaveRepository.Get(employeeLeaveApplication.EmployeeId).AcquiredLeave,
                LeaveName = acquiredLeaveNameDAL.Get(employeeLeaveApplication.LeaveNameId).Name,
                EmployeeName = employee.EmployeeName,
                InstituteId = employeeLeaveApplication.InstituteId,
                InstituteName = userInfo.Institute.InstituteName,
                CampusName = userInfo.Campus.CampusName,
                CampusId = employeeLeaveApplication.CampusId,
                Status = employeeLeaveApplication.Status,
                StatusName = Formater.GetEnumValueDescription<LeaveApplicationStatus>(employeeLeaveApplication.Status),
                AppliedFromDate = employeeLeaveApplication.AppliedFromDate,
                AppliedToDate = employeeLeaveApplication.AppliedToDate,
                ApprovedForm = employeeLeaveApplication.ApprovedForm,
                ApprovedTo = employeeLeaveApplication.ApprovedTo,
                ApplicationDate = employeeLeaveApplication.ApplicationDate,
                AppliedToName = appliedToEmployee.EmployeeName,
                AppliedToDesignation = designationRepository.Get(appliedToEmployee.DesignationId).DesignationName,
                Designation = designationRepository.Get(employee.DesignationId).DesignationName,
                PhoneNumber = employee.MobileNo,
                CampusAddress = userInfo.CampusAddress,
                Note = employeeLeaveApplication.Note,
                CapturedBy = employeeLeaveApplication.ObjActionHistory.CreatedBy,
                AppliedTo = employeeLeaveApplication.AppliedTo,
                IsApprovalPower = token.PersonTypeId == (byte)PersonType.Employee && token.PersonId == employeeLeaveApplication.AppliedTo ? true : false,
                Actions = HistoryDetector.GetActionPerformer(employeeLeaveApplication.ActionHistory)
            };
            return details;
        }
    }
}
