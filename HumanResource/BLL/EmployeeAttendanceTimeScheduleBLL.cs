using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAttendanceTimeScheduleBLL
    {
        private readonly IRepository<EmployeeAttendanceTimeSchedule> empAttendanceTimeScheduleRepository;
        public EmployeeAttendanceTimeScheduleBLL(IRepository<EmployeeAttendanceTimeSchedule> empAttendanceTimeScheduleRepository)
        {
            this.empAttendanceTimeScheduleRepository = empAttendanceTimeScheduleRepository;
        }
        public async Task<ResponseMessage> CreateAttendanceTimeSchedule(EmployeeAttendanceTimeScheduleViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAttendanceTimeSchedule>
                    (await empAttendanceTimeScheduleRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule = new EmployeeAttendanceTimeSchedule()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    EmployeeAttendanceTimeScheduleNo = codeAndId.No,
                    EntryTimeStart = model.EntryTimeStart,
                    OfficeTimeStart = model.OfficeTimeStart,
                    OutTimeStart = model.OutTimeStart,
                    LateCountStart = model.LateCountStart,
                    LateCountEnd = model.LateCountEnd,
                    OfficeTimeEnd = model.OfficeTimeEnd,
                    OutTimeEnd = model.OutTimeEnd,
                    Status = (byte)Status.Active
                };
                (empAttendanceTimeSchedule, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAttendanceTimeSchedule>("Create", empAttendanceTimeSchedule, token);
                EmployeeAttendanceTimeSchedule result = await empAttendanceTimeScheduleRepository.AddAsync(empAttendanceTimeSchedule);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Attendance Time Schedule Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Attendance Time Schedule! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateAttendanceTimeSchedule(EmployeeAttendanceTimeScheduleViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule = await empAttendanceTimeScheduleRepository.GetAsync((long)model.Id);
                EmployeeAttendanceTimeSchedule oldAttendanceTimeSchedule = HistoryDetector.CloneObject<EmployeeAttendanceTimeSchedule>(empAttendanceTimeSchedule);
                if (empAttendanceTimeSchedule != null)
                {
                    bool isChanges = false;
                    empAttendanceTimeSchedule.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    empAttendanceTimeSchedule.EntryTimeStart = model.EntryTimeStart;
                    empAttendanceTimeSchedule.EntryTimeStart = model.EntryTimeStart;
                    empAttendanceTimeSchedule.OfficeTimeStart = model.OfficeTimeStart;
                    empAttendanceTimeSchedule.OutTimeStart = model.OutTimeStart;
                    empAttendanceTimeSchedule.LateCountStart = model.LateCountStart;
                    empAttendanceTimeSchedule.LateCountEnd = model.LateCountEnd;
                    empAttendanceTimeSchedule.OfficeTimeEnd = model.OfficeTimeEnd;
                    empAttendanceTimeSchedule.OutTimeEnd = model.OutTimeEnd;

                    empAttendanceTimeSchedule = HistoryDetector.ObjectChangeDetector<EmployeeAttendanceTimeSchedule>
                        (oldAttendanceTimeSchedule, empAttendanceTimeSchedule, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeAttendanceTimeSchedule result = await empAttendanceTimeScheduleRepository.UpdateAsync(empAttendanceTimeSchedule);
                        response.ResponseObj = result;
                        response.Message = "Attendance Time Schedule Updated Successfully";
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
                response.Message = "Failed To Update Attendance Time Schedule Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteAttendanceTimeSchedule(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule = await empAttendanceTimeScheduleRepository.GetAsync(id);
                    if (empAttendanceTimeSchedule != null && DataController.IsReturnable(empAttendanceTimeSchedule, token))
                    {
                        await empAttendanceTimeScheduleRepository.DeleteAsync(empAttendanceTimeSchedule);
                        response.Message = "Attendance Time Schedule Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empAttendanceTimeSchedule;
                    }
                    else
                    {
                        response.Message = "Not found any Attendance Time Schedule";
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
        public async Task<ResponseMessage> SearchAttendanceTimeSchedule(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule = await empAttendanceTimeScheduleRepository.GetAsync(id);
                    if (empAttendanceTimeSchedule != null && DataController.IsReturnable(empAttendanceTimeSchedule, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empAttendanceTimeSchedule;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAttendanceTimeSchedule> empAttendanceTimeSchedules = await DataController.GetDataList<EmployeeAttendanceTimeSchedule>(token);
                    if (empAttendanceTimeSchedules.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empAttendanceTimeSchedules;
                    }
                    else
                    {
                        response.Message = "Not found any Attendance Time Schedule";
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

        public async Task<ResponseMessage> searchAttendanceTimeScheduleForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<EmployeeAttendanceTimeScheduleDetailsViewModel> empAttTimeScheduleDetailsViewModels = new List<EmployeeAttendanceTimeScheduleDetailsViewModel>();
                (List<EmployeeAttendanceTimeSchedule> empAttendanceTimeSchedules, long count) = await TableDataProvider.GetTableData2<EmployeeAttendanceTimeSchedule>(request.Content, token);
                if (empAttendanceTimeSchedules.Count > 0)
                {
                    foreach (EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule in empAttendanceTimeSchedules)
                    {
                        EmployeeAttendanceTimeScheduleDetailsViewModel empAttTimeScheduleDetailsViewModel = new EmployeeAttendanceTimeScheduleDetailsViewModel
                        {
                            Id = empAttendanceTimeSchedule.Id,
                            EmployeeAttendanceTimeScheduleNo = empAttendanceTimeSchedule.EmployeeAttendanceTimeScheduleNo,
                            EntryTimeStart = empAttendanceTimeSchedule.EntryTimeStart,
                            OfficeTimeStart = empAttendanceTimeSchedule.OfficeTimeStart,
                            LateCountStart = empAttendanceTimeSchedule.LateCountStart,
                            LateCountEnd = empAttendanceTimeSchedule.LateCountEnd,
                            OutTimeStart = empAttendanceTimeSchedule.OutTimeStart,
                            OfficeTimeEnd = empAttendanceTimeSchedule.OfficeTimeEnd,
                            EntryTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.EntryTimeStart),
                            OfficeTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OfficeTimeStart),
                            LateCountStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.LateCountStart),
                            LateCountEndString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.LateCountEnd),
                            OutTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OutTimeStart),
                            OfficeTimeEndString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OfficeTimeEnd),
                            Actions = HistoryDetector.GetActionPerformer(empAttendanceTimeSchedule.ActionHistory),
                            Status = empAttendanceTimeSchedule.Status,
                            InstituteId = empAttendanceTimeSchedule.InstituteId,
                            CampusId = empAttendanceTimeSchedule.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(empAttendanceTimeSchedule.Status)
                        };
                        empAttTimeScheduleDetailsViewModels.Add(empAttTimeScheduleDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = empAttTimeScheduleDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAttendanceTimeSchedule>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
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
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    EmployeeAttendanceTimeSchedule empAttendanceTimeSchedule = await empAttendanceTimeScheduleRepository.GetAsync(id);

                    if (empAttendanceTimeSchedule != null)
                    {
                        EmployeeAttendanceTimeScheduleDetailsViewModel classNameViewModel = new EmployeeAttendanceTimeScheduleDetailsViewModel
                        {
                            Id = empAttendanceTimeSchedule.Id,
                            EmployeeAttendanceTimeScheduleNo = empAttendanceTimeSchedule.EmployeeAttendanceTimeScheduleNo,
                            EntryTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.EntryTimeStart),
                            OfficeTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OfficeTimeStart),
                            LateCountStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.LateCountStart),
                            LateCountEndString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.LateCountEnd),
                            OutTimeStartString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OutTimeStart),
                            OfficeTimeEndString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OfficeTimeEnd),
                            OutTimeEndString = Formater.FormatTime12Hour(empAttendanceTimeSchedule.OutTimeEnd),
                            Actions = HistoryDetector.GetActionPerformer(empAttendanceTimeSchedule.ActionHistory),
                            Status = empAttendanceTimeSchedule.Status,
                            InstituteId = empAttendanceTimeSchedule.InstituteId,
                            CampusId = empAttendanceTimeSchedule.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(empAttendanceTimeSchedule.Status),
                            ActionHistory = await HistoryDetector.GetHistory(empAttendanceTimeSchedule.ActionHistory, accessToken),
                        };
                        response.ResponseObj = classNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Attendance Time Schedule";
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
