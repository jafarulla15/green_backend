using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using Visitor.Common;

namespace Visitor.BLL
{
    public class VisitorAppointmentBLL
    {
        private readonly IRepository<VisitorAppointment> visitorAppointmentRepository;
        private readonly IRepository<Visitors> visitorRepository;
        public VisitorAppointmentBLL(IRepository<VisitorAppointment> visitorAppointmentRepository,
            IRepository<Visitors> visitorRepository)
        {
            this.visitorAppointmentRepository = visitorAppointmentRepository;
            this.visitorRepository = visitorRepository;
        }
        public async Task<ResponseMessage> CreateVisitorAppointment(VisitorAppointmentViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<VisitorAppointment>
                    (await visitorAppointmentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                VisitorAppointment visitorAppointment = new VisitorAppointment();
                visitorAppointment.Id = codeAndId.Id + 1;
                visitorAppointment.InstituteId = token.InstituteID;
                visitorAppointment.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                visitorAppointment.VisitorAppointmentNo = codeAndId.No;
                visitorAppointment.VisitorId = model.VisitorId;
                visitorAppointment.AppointedDate = model.AppointedDate;
                visitorAppointment.AppointedTime = model.AppointedTime;
                visitorAppointment.VisitTo = model.VisitTo;
                visitorAppointment.CardNumber = DateTime.Now.ToString("ddMMyyhhmmssmmm");
                visitorAppointment.Status = (byte)VisitorAppointmentStatus.Saved;
                (visitorAppointment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<VisitorAppointment>("Create", visitorAppointment, token);
                VisitorAppointment result = await visitorAppointmentRepository.AddAsync(visitorAppointment);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Visitor Appointment Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Visitor Appointment! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateVisitorAppointment(VisitorAppointmentViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                VisitorAppointment visitorAppointment = await visitorAppointmentRepository.GetAsync((long)model.Id);
                VisitorAppointment oldVisitorAppointment = HistoryDetector.CloneObject<VisitorAppointment>(visitorAppointment);
                if (visitorAppointment != null)
                {
                    bool isChanges = false;
                    visitorAppointment.Status = model.Status > 0 ? (byte)model.Status : visitorAppointment.Status;
                    if (!String.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        if (model.ActionName == "visit")
                        {
                            visitorAppointment.InTime = AppHelper.GetDateWithTimeSpan(DateTime.UtcNow);
                            HistoryDetector.ObjectChangeDetector<VisitorAppointment>(oldVisitorAppointment, visitorAppointment, token, out isChanges);
                        }
                        if (model.ActionName == "exit")
                        {
                            visitorAppointment.OutTime = AppHelper.GetDateWithTimeSpan(DateTime.UtcNow);
                            HistoryDetector.ObjectChangeDetector<VisitorAppointment>(oldVisitorAppointment, visitorAppointment, token, out isChanges);
                        }
                    }
                    else if (model.IsCardNumber)
                    {
                        visitorAppointment.CardNumber = model.CardNumber;
                        HistoryDetector.ObjectChangeDetector<VisitorAppointment>(oldVisitorAppointment, visitorAppointment, token, out isChanges);
                    }
                    else
                    {
                        visitorAppointment.VisitorId = model.VisitorId;
                        visitorAppointment.AppointedDate = model.AppointedDate;
                        visitorAppointment.AppointedTime = model.AppointedTime;
                        visitorAppointment.VisitTo = model.VisitTo;
                        visitorAppointment.CardNumber = model.CardNumber;
                        HistoryDetector.ObjectChangeDetector<VisitorAppointment>(oldVisitorAppointment, visitorAppointment, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        VisitorAppointment result = await visitorAppointmentRepository.UpdateAsync(visitorAppointment);
                        response.ResponseObj = await AssaingVisitorAppointmentToViewModel(result);
                        response.Message = "Visitor Appointment Updated Successfully";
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
                response.Message = "Failed To Update Visitor Appointment Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchVisitorAppointment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    VisitorAppointment visitorAppointment = await visitorAppointmentRepository.GetAsync(id);
                    if (visitorAppointment != null && DataController.IsReturnable(visitorAppointment, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        VisitorAppointmentDetailsViewModel visitorAppointmentDetailsViewModel = new VisitorAppointmentDetailsViewModel
                        {
                            Id = visitorAppointment.Id,
                            InstituteId = visitorAppointment.InstituteId,
                            CampusId = visitorAppointment.CampusId,
                            VisitorAppointmentNo = visitorAppointment.VisitorAppointmentNo,
                            VisitorId = visitorAppointment.VisitorId,
                            AppointedDate = visitorAppointment.AppointedDate,
                            AppointedTime = visitorAppointment.AppointedTime,
                            InTime = visitorAppointment.InTime,
                            OutTime = visitorAppointment.OutTime,
                            CardNumber = visitorAppointment.CardNumber,
                            VisitTo = visitorAppointment.VisitTo,
                            Status = visitorAppointment.Status
                        };
                        response.ResponseObj = visitorAppointmentDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<AcademicYear> academicYears = await DataController.GetDataList<AcademicYear>(token);
                    if (academicYears.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicYears;
                    }
                    else
                    {
                        response.Message = "Not found any Visitor Appointment";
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
        public async Task<ResponseMessage> DeleteVisitorAppointment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    VisitorAppointment visitorAppointment = await visitorAppointmentRepository.GetAsync(id);
                    if (visitorAppointment != null)
                    {
                        await visitorAppointmentRepository.DeleteAsync(visitorAppointment);
                        response.Message = "Visitor Appointment Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = visitorAppointment;
                    }
                    else
                    {
                        response.Message = "Not found any visitor Appointment";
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
        public async Task<ResponseMessage> SearchVisitorAppointmentForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<VisitorAppointment> visitors, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithDateMonthAndYears<VisitorAppointment>("AppointedDate", request.Content, token);
                List<VisitorAppointmentDetailsViewModel> visitorAppointmentDetailsViewModels = new List<VisitorAppointmentDetailsViewModel>();
                if (visitors.Count > 0)
                {
                    foreach (VisitorAppointment visitorAppointment in visitors)
                    {
                        Visitors visitor = await visitorRepository.GetAsync(visitorAppointment.VisitorId);
                        VisitorAppointmentDetailsViewModel visitorAppointmentDetailsViewModel = new VisitorAppointmentDetailsViewModel
                        {
                            Id = visitorAppointment.Id,
                            VisitorAppointmentNo = visitorAppointment.VisitorAppointmentNo,
                            VisitorId = visitorAppointment.VisitorId,
                            InTime = visitorAppointment.InTime,
                            OutTime = visitorAppointment.OutTime,
                            VisitTo = visitorAppointment.VisitTo,
                            VisitorName = visitor.Name,
                            MobileNo = visitor.MobileNo,
                            CardNumber = visitorAppointment.CardNumber,
                            AppointedTime = visitorAppointment.AppointedTime,
                            AppointedTimeString = Formater.FormatTime12Hour(visitorAppointment.AppointedTime),
                            InTimeString = visitorAppointment.InTime != null ? ((DateTime)visitorAppointment.InTime).ToString("hh:mm tt") : "-",
                            OutTimeString = visitorAppointment.OutTime != null ? ((DateTime)visitorAppointment.OutTime).ToString("hh:mm tt") : "-",
                            Status = visitorAppointment.Status,
                            StatusName = Formater.GetEnumValueDescription<VisitorAppointmentStatus>(visitorAppointment.Status),
                            Actions = HistoryDetector.GetActionPerformer(visitorAppointment.ActionHistory),
                            CreatedBy = visitorAppointment.ObjActionHistory.CreatedBy
                        };
                        visitorAppointmentDetailsViewModels.Add(visitorAppointmentDetailsViewModel);
                    }
                    response.ResponseObj = new { data = visitorAppointmentDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Visitor Appointment";
                }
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
                    VisitorAppointment visitorAppointment = await visitorAppointmentRepository.GetAsync(id);

                    if (visitorAppointment != null && DataController.IsReturnable(visitorAppointment, token))
                    {
                        Visitors visitor = await visitorRepository.GetAsync(visitorAppointment.VisitorId);
                        VisitorAppointmentDetailsViewModel visitorAppointmentDetailsViewModel = new VisitorAppointmentDetailsViewModel
                        {
                            Id = visitorAppointment.Id,
                            InstituteId = visitorAppointment.InstituteId,
                            CampusId = visitorAppointment.CampusId,
                            VisitorId = visitorAppointment.VisitorId,
                            CardNumber = visitorAppointment.CardNumber,
                            AppointedDate = visitorAppointment.AppointedDate,
                            VisitorAppointmentNo = visitorAppointment.VisitorAppointmentNo,
                            InTime = visitorAppointment.InTime,
                            OutTime = visitorAppointment.OutTime,
                            VisitTo = visitorAppointment.VisitTo,
                            AppointedTime = visitorAppointment.AppointedTime,
                            VisitorName = visitor.Name,
                            MobileNo = visitor.MobileNo,
                            AppointedDateString = Formater.FormatDateddMMyyyy(visitorAppointment.AppointedDate),
                            AppointedTimeString = Formater.FormatTime12Hour(visitorAppointment.AppointedTime),
                            InTimeString = visitorAppointment.InTime != null ? ((DateTime)visitorAppointment.InTime).ToString("hh:mm tt") : "-",
                            OutTimeString = visitorAppointment.OutTime != null ? ((DateTime)visitorAppointment.OutTime).ToString("hh:mm tt") : "-",
                            Status = visitorAppointment.Status,
                            StatusName = Formater.GetEnumValueDescription<VisitorAppointmentStatus>(visitorAppointment.Status),
                            ActionHistory = await HistoryDetector.GetHistory(visitorAppointment.ActionHistory, accessToken)
                        };
                        response.ResponseObj = visitorAppointmentDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Visitor Appointment";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<VisitorAppointmentDetailsViewModel> AssaingVisitorAppointmentToViewModel(VisitorAppointment visitorAppointment)
        {
            Visitors visitor = await visitorRepository.GetAsync(visitorAppointment.VisitorId);
            VisitorAppointmentDetailsViewModel visitorDetailsViewModel = new VisitorAppointmentDetailsViewModel
            {
                Id = visitorAppointment.Id,
                InstituteId = visitorAppointment.InstituteId,
                CampusId = visitorAppointment.CampusId,
                VisitorId = visitorAppointment.VisitorId,
                CardNumber = visitorAppointment.CardNumber,
                AppointedDate = visitorAppointment.AppointedDate,
                VisitorAppointmentNo = visitorAppointment.VisitorAppointmentNo,
                InTime = visitorAppointment.InTime,
                OutTime = visitorAppointment.OutTime,
                VisitTo = visitorAppointment.VisitTo,
                VisitorName = visitor.Name,
                MobileNo = visitor.MobileNo,
                AppointedTime = visitorAppointment.AppointedTime,
                AppointedDateString = Formater.FormatDateddMMyyyy(visitorAppointment.AppointedDate),
                AppointedTimeString = Formater.FormatTime12Hour(visitorAppointment.AppointedTime),
                InTimeString = visitorAppointment.InTime != null ? ((DateTime)visitorAppointment.InTime).ToString("hh:mm tt") : "-",
                OutTimeString = visitorAppointment.OutTime != null ? ((DateTime)visitorAppointment.OutTime).ToString("hh:mm tt") : "-",
                Status = visitorAppointment.Status,
                StatusName = Formater.GetEnumValueDescription<VisitorAppointmentStatus>(visitorAppointment.Status),
                Actions = HistoryDetector.GetActionPerformer(visitorAppointment.ActionHistory),
                CreatedBy = visitorAppointment.ObjActionHistory.CreatedBy
            };
            return visitorDetailsViewModel;
        }
    }
}
