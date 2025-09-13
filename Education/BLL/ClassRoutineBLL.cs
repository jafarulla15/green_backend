using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassRoutineBLL
    {
        private readonly IRepository<ClassRoutine> classRoutineRepository;
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        private readonly IRepository<ClassPeriod> classPeriodRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<Subject> subjectRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly IRepository<ClassRoutineDetails> classRoutineDetailsRepository;

        public ClassRoutineBLL(IRepository<ClassRoutine> classRoutineRepository, IRepository<ShiftSection> shiftSectionRepository,
            IRepository<ClassSubject> classSubjectRepository, IRepository<ClassRoutineDetails> classRoutineDetailsRepository,
            IRepository<ClassPeriod> classPeriodRepository, IRepository<ClassName> classNameRepository, IRepository<Subject> subjectRepository)
        {
            this.classRoutineRepository = classRoutineRepository;
            this.shiftSectionRepository = shiftSectionRepository;
            this.classSubjectRepository = classSubjectRepository;
            this.classPeriodRepository = classPeriodRepository;
            this.classNameRepository = classNameRepository;
            this.subjectRepository = subjectRepository;
            this.classRoutineDetailsRepository = classRoutineDetailsRepository;
        }
        public async Task<ResponseMessage> CreateClassRoutine(ClassRoutineViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassRoutine>
                        (await classRoutineRepository.GetAsync(), model.CampusId > 0 ?
                        (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                        (long)model.InstituteId : token.InstituteID, accessToken);
                    ClassRoutine classRoutines = new ClassRoutine();
                    classRoutines.Id = codeAndId.Id + 1;
                    classRoutines.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    classRoutines.InstituteId = token.InstituteID;
                    classRoutines.ClassRoutineNo = codeAndId.No;
                    classRoutines.AcademicYearId = model.AcademicYearId;
                    classRoutines.ShiftId = model.ShiftId;
                    classRoutines.ValidFrom = model.ValidFrom;
                    classRoutines.ValidTo = model.ValidTo;
                    classRoutines.Note = model.Note;
                    classRoutines.Status = (byte)ClassRoutineStatus.Drafted;
                    (classRoutines, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassRoutine>
                        ("Create", classRoutines, token);
                    ClassRoutine result = await classRoutineRepository.AddAsync(classRoutines);

                    if (result != null)
                    {
                        response.Message = "Class Routines Created Successfully With ID: " + result.ClassRoutineNo;
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Class Routines! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassRoutine(ClassRoutineViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync((long)model.Id);
                    ClassRoutine oldClassRoutine = HistoryDetector.CloneObject<ClassRoutine>(classRoutine);
                    if (classRoutine != null)
                    {
                        bool isChanges = false;
                        if (model.IsRowAction)
                        {
                            classRoutine.Status = (byte)model.Status;
                        }
                        else
                        {
                            classRoutine.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                            classRoutine.AcademicYearId = model.AcademicYearId;
                            classRoutine.ShiftId = model.ShiftId;
                            classRoutine.ValidFrom = model.ValidFrom;
                            classRoutine.ValidTo = model.ValidTo;
                            classRoutine.Note = model.Note;
                        }
                        classRoutine = HistoryDetector.ObjectChangeDetector<ClassRoutine>
                            (oldClassRoutine, classRoutine, token, out isChanges);
                        if (isChanges)
                        {
                            ClassRoutine result = await classRoutineRepository.UpdateAsync(classRoutine);
                            if (result != null)
                            {
                                if (result.Status == (byte)Status.Active && model.IsRowAction)
                                {
                                    response.Message = "Class Routine Activated Successfully.";
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                                else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                                {
                                    response.Message = "Class Routine Deactivated Successfully.";
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                                else
                                {
                                    response.Message = "Class Routine Update Successfully.";
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.ResponseObj = result;
                                }
                            }
                        }
                        else
                        {
                            response.Message = "Class Routine Update Failed.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Class Routine! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassRoutine(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);
                    if (classRoutine != null && DataController.IsReturnable(classRoutine, token))
                    {
                        await classRoutineRepository.DeleteAsync(classRoutine);
                        List<ClassRoutineDetails> lstClassRoutineDetails = await classRoutineDetailsRepository.FilterListAsync(x => x.ClassRoutineId == id);
                        if (lstClassRoutineDetails.Count > 0)
                        {
                            await classRoutineDetailsRepository.DeleteRangeAsync(lstClassRoutineDetails);
                        }
                        response.Message = "Class Routine Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classRoutine;
                    }
                    else
                    {
                        response.Message = "Not found any from Class Routine";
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
        public async Task<ResponseMessage> SearchClassRoutine(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);
                    if (classRoutine != null && DataController.IsReturnable(classRoutine, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classRoutine;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassRoutine> classRoutines = await DataController.GetDataList<ClassRoutine>(token);
                    if (classRoutines.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classRoutines;
                    }
                    else
                    {
                        response.Message = "Not found any class routine";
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
        public async Task<ResponseMessage> SearchDetailsForPublish(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);
                    if (classRoutine != null)
                    {
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(classRoutine.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        if (DataController.IsReturnable(classRoutine, token))
                        {
                            ClassRoutineDetailsForPublishViewModel classRoutineDetailsViewModel =
                                new ClassRoutineDetailsForPublishViewModel()
                                {
                                    Id = classRoutine.Id,
                                    ClassRoutineNo = classRoutine.ClassRoutineNo,
                                    AcademicYearName = academicYear.YearName,
                                    ShiftName = shiftSectionRepository.Get((long)classRoutine.ShiftId).ShiftSectionName,
                                    ValidFormString = Formater.FormatDateddMMyyyy(classRoutine.ValidFrom),
                                    ValidToString = classRoutine.ValidTo != null ?
                                    Formater.FormatDateddMMyyyy(classRoutine.ValidTo) : null,
                                    Note = classRoutine.Note,
                                    ActionHistory = await HistoryDetector.GetHistory(classRoutine.ActionHistory, accessToken)
                                };
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = classRoutineDetailsViewModel;
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Class Routine";
                    }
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
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);

                    if (classRoutine != null)
                    {
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(classRoutine.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                        CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(classRoutine.CampusId.ToString(), "Campuses/search", accessToken);

                        ClassRoutineDetailsUpdateViewModel classRoutineDetailsViewModel = new ClassRoutineDetailsUpdateViewModel()
                        {
                            AcademicYearName = academicYear.YearName,
                            InstituteName = campus.InstituteName,
                            CampusName = campus.CampusName,
                            InstituteLogoImage = ImageConverter.ConvertToBase64FormCDrive("InstituteImages", campus.LogoImage)
                        };
                        List<ClassPeriodViewModel> classPeriodViewModels = new List<ClassPeriodViewModel>();
                        foreach (ClassPeriod classPeriod in await classPeriodRepository.GetAsync())
                        {
                            ClassPeriodDetailsViewModel classPeriodDetailsViewModel = new ClassPeriodDetailsViewModel
                            {
                                Id = classPeriod.Id,
                                PeriodName = classPeriod.PeriodName,
                                PeriodSequence = classPeriod.PeriodSequence,
                                ClassPeriodNo = classPeriod.ClassPeriodNo,
                                PeriodEndTimeString = Formater.FormatTime12Hour(classPeriod.PeriodEndTime),
                                PeriodFromTimeString = Formater.FormatTime12Hour(classPeriod.PeriodFromTime)
                            };
                            classPeriodViewModels.Add(classPeriodDetailsViewModel);
                        }
                        classRoutineDetailsViewModel.ClassPeriod = classPeriodViewModels.OrderBy(x => x.PeriodSequence).ToList();
                        List<HolidaySetting> holidaySettings = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);

                        holidaySettings = holidaySettings.FindAll(x =>
                                    x.AcademicYearId == academicYear.Id && x.InstituteId == classRoutine.InstituteId
                                    && x.CampusId == classRoutine.CampusId && x.DayTypeId == (byte)DayType.Weekend);

                        (List<ValueAndId> days, List<string> daysOfWeeks) = ApplicableDateCounter.GetWeekDays(holidaySettings);

                        List<ClassSetting> classSettings = await DataController.GetActiveDataListAsync<ClassSetting>(token);
                        List<ClassNameWithRoutineDetails> classNameWithRoutines = new List<ClassNameWithRoutineDetails>();
                        foreach (ClassSetting classSetting in classSettings)
                        {
                            List<ClassRoutineDetails> classRoutineDetail = await classRoutineDetailsRepository.FilterListAsync(e =>
                            e.ClassRoutineId == classRoutine.Id && e.ClassSettingId == classSetting.Id);
                            ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                            ClassNameWithRoutineDetails classNameWithRoutineDetails = new ClassNameWithRoutineDetails
                            {
                                ClassNames = className.Name + "-" + classSetting.ClassKey
                            };
                            foreach (ValueAndId day in days)
                            {
                                List<ClassRoutineDetails> routineDetailsByDay = classRoutineDetail.FindAll(x => x.ClassDayId == day.Id);
                                ClassRoutineInADay classRoutineInADay = new ClassRoutineInADay()
                                {
                                    DaysName = day.Name
                                };
                                foreach (ClassPeriodViewModel classPeriods in classRoutineDetailsViewModel.ClassPeriod)
                                {
                                    ClassRoutineDetails routineDetailByPeriod = routineDetailsByDay.Find(x =>
                                    x.ClassPeriodId == classPeriods.Id);
                                    EntireClassInClassRoutineDetailsViewModel detailsViewModel = new EntireClassInClassRoutineDetailsViewModel()
                                    {
                                        ClassPeriodId = (long)classPeriods.Id,
                                        PeriodSequence = classPeriods.PeriodSequence,
                                        ClassDayId = (byte)day.Id
                                    };
                                    if (routineDetailByPeriod != null)
                                    {
                                        EmployeeViewModel teacher = await ApiHelper.ApiPostAsync<EmployeeViewModel>(routineDetailByPeriod.SubjectTeacherId.ToString(), "Employee/search", accessToken);
                                        detailsViewModel.SubjectTeacherName = teacher.EmployeeName;
                                        ClassSubject classSubject = await classSubjectRepository.GetAsync(routineDetailByPeriod.ClassSubjectId);

                                        detailsViewModel.ClassSubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName;
                                    }
                                    classRoutineInADay.EntireClassInClassRoutineViewModels.Add(detailsViewModel);
                                }
                                classNameWithRoutineDetails.ClassRoutineInADays.Add(classRoutineInADay);
                            }
                            classNameWithRoutines.Add(classNameWithRoutineDetails);
                        }
                        classRoutineDetailsViewModel.ClassNameWithRoutineDetails = classNameWithRoutines;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classRoutineDetailsViewModel;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Class Routine";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public ClassRoutineViewModel AsignDataToClassRoutineViewModel(ClassRoutine classRoutine)
        {
            ClassRoutineViewModel ClassRoutineViewModel = new ClassRoutineViewModel
            {
                AcademicYearId = classRoutine.AcademicYearId,
                ClassRoutineNo = classRoutine.ClassRoutineNo,
                CampusId = classRoutine.CampusId,
                Id = classRoutine.Id,
                InstituteId = classRoutine.InstituteId,
                Note = classRoutine.Note,
                ShiftId = (long)classRoutine.ShiftId,
                Status = classRoutine.Status,
                ValidFrom = classRoutine.ValidFrom,
                ValidTo = classRoutine.ValidTo,
                ActionHistory = classRoutine.ActionHistory
            };
            return ClassRoutineViewModel;
        }
        public async Task<ResponseMessage> SearchClassesToCreateClassRoutine(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);
                    if (classRoutine != null && DataController.IsReturnable(classRoutine, token))
                    {
                        List<ClassSetting> classSettings = await DataController.GetActiveDataListAsync<ClassSetting>(token);
                        if (classSettings.Count > 0)
                        {
                            List<ClassSettingDetailsViewModel> classNameViewModels = new List<ClassSettingDetailsViewModel>();
                            foreach (ClassSetting classSetting in classSettings)
                            {
                                ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                                ClassSettingDetailsViewModel classNameViewModel = new ClassSettingDetailsViewModel
                                {
                                    CampusId = classSetting.CampusId,
                                    Id = classSetting.Id,
                                    ClassKey = classSetting.ClassKey,
                                    ClassNo = classSetting.Sequence,
                                    HasCompleteClassRoutine = await CheckIfClassHasCompleteClassRoutine(
                                        classSetting.Id, classRoutine.Id, token),
                                    InstituteId = classSetting.InstituteId,
                                    ClassSettingId = classSetting.ClassNameId,
                                    Note = classSetting.Note,
                                    Status = classSetting.Status,
                                    ClassName = className.Name
                                };
                                classNameViewModels.Add(classNameViewModel);
                            }
                            response.ResponseObj = classNameViewModels;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.Message = "Not found any class Routine";
                            response.StatusCode = (byte)StatusCode.NotFound;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<bool> CheckIfClassHasCompleteClassRoutine(long classSettingId, long classRoutineId, UserAuthorization token)
        {
            try
            {
                List<ClassRoutineDetails> classRoutineDetails = await classRoutineDetailsRepository.FilterListAsync(x =>
                x.ClassRoutineId == classRoutineId && x.ClassSettingId == classSettingId);
                ClassRoutineDetails classRoutine = classRoutineDetails.Find(x => x.ClassSettingId == classSettingId);
                return classRoutine != null;
            }
            catch (Exception e)
            {

            }
            return false;
        }
        public async Task<bool> CheckIfRoutineIsComplete(List<ClassSetting> classSettings, long classRoutineId, UserAuthorization token)
        {
            try
            {
                foreach (var setting in classSettings)
                {
                    List<ClassRoutineDetails> classRoutineDetails = await classRoutineDetailsRepository.FilterListAsync(x =>
                    x.ClassRoutineId == classRoutineId && x.ClassSettingId == setting.Id);
                    ClassRoutineDetails classRoutine = classRoutineDetails.Find(x => x.ClassSettingId == setting.Id);
                }
                //return classRoutine != null;
            }
            catch (Exception e)
            {

            }
            return false;
        }
        public async Task<ResponseMessage> searchClassRoutineForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ClassRoutine> classRoutines, List<AcademicYear> academicYears, long selectedAcademicYear) =
                    await DataController.GetFilteredDataWithAcademicYears<ClassRoutine>(request, token, accessToken);

                if (classRoutines.Count > 0)
                {
                    List<ClassRoutineDetailsForPublishViewModel> classRoutineDetailsViewModels =
                        new List<ClassRoutineDetailsForPublishViewModel>();
                    List<AcademicYear> academicYearList = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                    foreach (ClassRoutine classRoutine in classRoutines)
                    {
                        ShiftSection shiftSection = await shiftSectionRepository.GetAsync(classRoutine.ShiftId);
                        ClassRoutineDetailsForPublishViewModel classRoutineViewModel = new ClassRoutineDetailsForPublishViewModel
                        {
                            Id = classRoutine.Id,
                            ClassRoutineNo = classRoutine.ClassRoutineNo,
                            AcademicYearName = academicYearList.Find(x => x.Id == classRoutine.AcademicYearId).YearName,
                            ShiftName = shiftSection.ShiftSectionName,
                            ValidFrom = classRoutine.ValidFrom,
                            ValidTo = classRoutine.ValidTo,
                            ValidFormString = Formater.FormatDateddMMyyyy(classRoutine.ValidFrom),
                            ValidToString = Formater.FormatDateddMMyyyy(classRoutine.ValidTo),
                            InstituteId = classRoutine.InstituteId,
                            CampusId = classRoutine.CampusId,
                            Status = classRoutine.Status,
                            StatusName = Formater.GetEnumValueDescription<ClassRoutineStatus>(classRoutine.Status),
                        };
                        classRoutineDetailsViewModels.Add(classRoutineViewModel);
                    }
                    response.ResponseObj = new { tableData = classRoutineDetailsViewModels, academicYears, selectedAcademicYear };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any class routine";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> PublishClassRoutine(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ClassRoutine classRoutine = await classRoutineRepository.GetAsync(id);
                    if (classRoutine != null && DataController.IsReturnable(classRoutine, token))
                    {
                        List<ClassSetting> classNames = await DataController.GetActiveDataListAsync<ClassSetting>(token);
                        if (classNames != null)
                        {
                            foreach (ClassSetting className in classNames)
                            {
                                bool result = await CheckIfClassHasCompleteClassRoutine(className.Id,
                                    classRoutine.Id, token);
                                if (!result)
                                {
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    response.Message = "Sorry! Please Complete your class routine first.";
                                    return response;
                                }
                            }
                            classRoutine.Status = (byte)ClassRoutineStatus.Published;
                            classRoutine.PublishBy = token.UserID;
                            classRoutine.PublishDate = DateTime.UtcNow;
                            await classRoutineRepository.UpdateAsync(classRoutine);
                            response.Message = "Class Routine Published Successfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.Message = "Not found any class Routine";
                            response.StatusCode = (byte)StatusCode.NotFound;
                        }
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
