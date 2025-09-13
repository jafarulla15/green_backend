using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassPeriodBLL
    {
        private readonly IRepository<ClassPeriod> classPeriodRepository;
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        public ClassPeriodBLL(IRepository<ClassPeriod> classPeriodRepository, IRepository<ShiftSection>
            shiftSectionRepository)
        {
            this.classPeriodRepository = classPeriodRepository;
            this.shiftSectionRepository = shiftSectionRepository;
        }
        public async Task<ResponseMessage> CreateClassPeriods(ClassPeriodViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassPeriod>
                    (await classPeriodRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ClassPeriod classPeriods = new ClassPeriod();
                classPeriods.Id = codeAndId.Id + 1;
                classPeriods.InstituteId = token.InstituteID;
                classPeriods.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                classPeriods.ShiftId = model.ShiftId;
                classPeriods.ClassPeriodNo = codeAndId.No;
                classPeriods.PeriodName = model.PeriodName;
                classPeriods.PeriodKey = model.PeriodKey;
                classPeriods.PeriodSequence = model.PeriodSequence;
                classPeriods.PeriodEndTime = model.PeriodEndTime;
                classPeriods.PeriodFromTime = model.PeriodFromTime;
                classPeriods.Status = (byte)Status.Active;
                (classPeriods, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassPeriod>("Create", classPeriods, token);
                ClassPeriod result = await classPeriodRepository.AddAsync(classPeriods);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Class Period Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Class Period! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassPeriods(ClassPeriodViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassPeriod classPeriods = await classPeriodRepository.GetAsync((long)model.Id);
                ClassPeriod oldClassPeriods = HistoryDetector.CloneObject<ClassPeriod>(classPeriods);
                if (classPeriods != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        classPeriods.Status = (byte)model.Status;
                    }
                    else
                    {
                        classPeriods.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        classPeriods.PeriodName = model.PeriodName;
                        classPeriods.PeriodKey = model.PeriodKey;
                        classPeriods.PeriodSequence = model.PeriodSequence;
                        classPeriods.PeriodEndTime = model.PeriodEndTime;
                        classPeriods.PeriodFromTime = model.PeriodFromTime;
                        classPeriods.ShiftId = model.ShiftId;
                    }
                    classPeriods = HistoryDetector.ObjectChangeDetector<ClassPeriod>(oldClassPeriods, classPeriods, token, out isChanges);
                    if (isChanges)
                    {
                        ClassPeriod result = await classPeriodRepository.UpdateAsync(classPeriods);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Class Periods Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Class Periods Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Class Periods Update Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                    else
                    {
                        response.Message = "Class Periods Update Failed.";
                        response.StatusCode = (byte)StatusCode.Failed;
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
                response.Message = "Failed To Update Class Periods Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassPeriods(RequestMessage request, UserAuthorization token,
            ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassPeriod classPeriods = await classPeriodRepository.GetAsync(id);
                    if (classPeriods != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ClassPeriod>
                            (classPeriods, "ClassPeriodId", "PeriodId"))
                        {
                            await classPeriodRepository.DeleteAsync(classPeriods);
                            response.Message = "Class Periods Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = classPeriods;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Class Period";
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
        public async Task<ResponseMessage> SearchClassPeriods(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassPeriod classPeriod = await classPeriodRepository.GetAsync(id);
                    if (classPeriod != null && DataController.IsReturnable(classPeriod, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classPeriod;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassPeriod> classPeriods = await DataController.GetDataList<ClassPeriod>(token);
                    if (classPeriods.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classPeriods;
                    }
                    else
                    {
                        response.Message = "Not found any class Period!";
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
        public async Task<ResponseMessage> searchClassPeriodForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<ClassPeriodDetailsViewModel> classPeriodDetailsViewModels = new List<ClassPeriodDetailsViewModel>();
                (List<ClassPeriod> classPeriods, long count) = await TableDataProvider.GetTableData2<ClassPeriod>(request.Content, token);
                if (classPeriods.Count > 0)
                {
                    foreach (ClassPeriod classPeriod in classPeriods)
                    {
                        ShiftSection shiftSection = await shiftSectionRepository.GetAsync(classPeriod.ShiftId);
                        ClassPeriodDetailsViewModel classPeriodDetailsViewModel = new ClassPeriodDetailsViewModel
                        {
                            Id = classPeriod.Id,
                            ShiftId = classPeriod.ShiftId,
                            PeriodName = classPeriod.PeriodName,
                            ClassPeriodNo = classPeriod.ClassPeriodNo,
                            ShiftName = shiftSection.ShiftSectionName,
                            PeriodFromTime = classPeriod.PeriodFromTime,
                            PeriodEndTime = classPeriod.PeriodEndTime,
                            PeriodFromTimeString = Formater.FormatTime12Hour(classPeriod.PeriodFromTime),
                            PeriodEndTimeString = Formater.FormatTime12Hour(classPeriod.PeriodEndTime),
                            InstituteId = classPeriod.InstituteId,
                            CampusId = classPeriod.CampusId,
                            Status = classPeriod.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(classPeriod.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(classPeriod, "ClassPeriodId", "PeriodId")
                        };
                        classPeriodDetailsViewModels.Add(classPeriodDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = classPeriodDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<Status, ClassPeriod>(request.Content, "Status", token),
                    shiftNameOptions = TableDataProvider.GetReferenceTableValueAndId<ShiftSection, ClassPeriod>
                            (request.Content, "ShiftId", "ShiftSectionName", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> ClassPeriodsDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    ClassPeriod classPeriod = await classPeriodRepository.GetAsync(id);
                    if (classPeriod != null && DataController.IsReturnable(classPeriod, token))
                    {
                        ClassPeriodDetailsViewModel classPeriodDetailsViewModel = new ClassPeriodDetailsViewModel
                        {
                            Id = classPeriod.Id,
                            PeriodName = classPeriod.PeriodName,
                            ClassPeriodNo = classPeriod.ClassPeriodNo,
                            PeriodKey = classPeriod.PeriodKey,
                            PeriodSequence = classPeriod.PeriodSequence,
                            ShiftName = shiftSectionRepository.Get(classPeriod.ShiftId).ShiftSectionName,
                            PeriodFromTimeString = Formater.FormatTime12Hour(classPeriod.PeriodFromTime),
                            PeriodEndTimeString = Formater.FormatTime12Hour(classPeriod.PeriodEndTime),
                            ActionHistory = await HistoryDetector.GetHistory(classPeriod.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(classPeriod.Status)
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classPeriodDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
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
        public ClassPeriodViewModel AsignDataToClassPeriodViewModel(ClassPeriod classPeriod)
        {
            ClassPeriodViewModel classPeriodViewModel = new ClassPeriodViewModel
            {
                Id = classPeriod.Id,
                PeriodName = classPeriod.PeriodName,
                PeriodKey = classPeriod.PeriodKey,
                ClassPeriodNo = classPeriod.ClassPeriodNo,
                ShiftId = classPeriod.ShiftId,
                PeriodFromTime = classPeriod.PeriodFromTime,
                PeriodEndTime = classPeriod.PeriodEndTime,
                ActionHistory = classPeriod.ActionHistory,
                Status = classPeriod.Status,
                PeriodSequence = classPeriod.PeriodSequence
            };
            return classPeriodViewModel;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                IEnumerable<ClassPeriod> classPeriod = await DataController.GetActiveDataListAsync<ClassPeriod>(token);
                IEnumerable<ShiftSection> shiftSection = await DataController.GetActiveDataListAsync<ShiftSection>(token);
                response.ResponseObj = new { lstClassPeriod = classPeriod, lstShiftSection = shiftSection };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
