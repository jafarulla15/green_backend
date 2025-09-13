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
    public class ClassWorkAndHomeWorkBLL
    {
        private readonly IRepository<ClassWorkAndHomeWork> classWorkAndHomeWorkRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly IRepository<ClassRoutineDetails> classRoutineDetailsRepository;
        private readonly IRepository<ClassPeriod> classPeriodRepository;
        private readonly IRepository<ClassRoutine> classRoutineRepository;
        private readonly IRepository<Subject> subjectRepository;
        public ClassWorkAndHomeWorkBLL(IRepository<ClassWorkAndHomeWork> classWorkAndHomeWorkRepository, IRepository<ClassName> classNameRepository,
            IRepository<ClassSetting> classSettingRepository, IRepository<ClassSubject> classSubjectRepository,
            IRepository<ClassRoutineDetails> classRoutineDetailsRepository, IRepository<ClassPeriod> classPeriodRepository,
            IRepository<ClassRoutine> classRoutineRepository, IRepository<Subject> subjectRepository)
        {
            this.classWorkAndHomeWorkRepository = classWorkAndHomeWorkRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.classSubjectRepository = classSubjectRepository;
            this.classRoutineDetailsRepository = classRoutineDetailsRepository;
            this.classPeriodRepository = classPeriodRepository;
            this.classRoutineRepository = classRoutineRepository;
            this.subjectRepository = subjectRepository;
        }
        public async Task<ResponseMessage> CreateClassWorkAndHomeWork(ClassWorkAndHomeWorkViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassWorkAndHomeWork>(await classWorkAndHomeWorkRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID, accessToken);
                ClassWorkAndHomeWork classWorkAndHomeWork = new ClassWorkAndHomeWork();
                classWorkAndHomeWork.Id = codeAndId.Id + 1;
                classWorkAndHomeWork.InstituteId = token.InstituteID;
                classWorkAndHomeWork.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                classWorkAndHomeWork.ClassWorkAndHomeWorkNo = codeAndId.No;
                classWorkAndHomeWork.ClassRoutineDetailsId = model.ClassRoutineDetailsId;
                classWorkAndHomeWork.ClassDate = model.ClassDate;
                classWorkAndHomeWork.ClassWorkTopics = model.ClassWorkTopics;
                classWorkAndHomeWork.HomeWorkTopics = model.HomeWorkTopics;
                classWorkAndHomeWork.Note = model.Note;
                classWorkAndHomeWork.Status = (byte)Status.Active;
                (classWorkAndHomeWork, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassWorkAndHomeWork>("Create", classWorkAndHomeWork, token);
                ClassWorkAndHomeWork result = await classWorkAndHomeWorkRepository.AddAsync(classWorkAndHomeWork);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Class Work And Home Work Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Class Work And Home Work! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassWorkAndHomeWork(ClassWorkAndHomeWorkViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassWorkAndHomeWork classWorkAndHomeWork = await classWorkAndHomeWorkRepository.GetAsync(model.Id);
                ClassWorkAndHomeWork oldclassWorkAndHomeWork = HistoryDetector.CloneObject<ClassWorkAndHomeWork>(classWorkAndHomeWork);
                if (classWorkAndHomeWork != null)
                {
                    bool isChanges = false;
                    classWorkAndHomeWork.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    classWorkAndHomeWork.ClassRoutineDetailsId = model.ClassRoutineDetailsId;
                    classWorkAndHomeWork.ClassDate = model.ClassDate;
                    classWorkAndHomeWork.ClassWorkTopics = model.ClassWorkTopics;
                    classWorkAndHomeWork.HomeWorkTopics = model.HomeWorkTopics;
                    classWorkAndHomeWork.Note = model.Note;

                    classWorkAndHomeWork = HistoryDetector.ObjectChangeDetector<ClassWorkAndHomeWork>
                        (oldclassWorkAndHomeWork, classWorkAndHomeWork, token, out isChanges);
                    if (isChanges)
                    {
                        ClassWorkAndHomeWork result = await classWorkAndHomeWorkRepository.UpdateAsync(classWorkAndHomeWork);
                        response.ResponseObj = result;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Class Work And Home Work Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassWorkAndHomeWork(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassWorkAndHomeWork classWorkAndHomeWork = await classWorkAndHomeWorkRepository.GetAsync(id);
                    if (classWorkAndHomeWork != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ClassWorkAndHomeWork>(classWorkAndHomeWork))
                        {
                            await classWorkAndHomeWorkRepository.DeleteAsync(classWorkAndHomeWork);
                            response.Message = "Class Work And Home Work Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = classWorkAndHomeWork;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Class Work And Home Work";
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
        public async Task<ResponseMessage> SearchClassWorkAndHomeWork(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassWorkAndHomeWork classWorkAndHomeWork = await classWorkAndHomeWorkRepository.GetAsync(id);
                    if (classWorkAndHomeWork != null && DataController.IsReturnable(classWorkAndHomeWork, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classWorkAndHomeWork;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassWorkAndHomeWork> classWorkAndHomeWorks = await DataController.GetDataList<ClassWorkAndHomeWork>(token);
                    if (classWorkAndHomeWorks.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classWorkAndHomeWorks;
                    }
                    else
                    {
                        response.Message = "Not found any Class Work And Home Work";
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

        public async Task<ResponseMessage> searchClassWorkAndHomeWorkForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<ClassWorkAndHomeWork> classWorkAndHomeWorks, long count) = await TableDataProvider.GetTableData2<ClassWorkAndHomeWork>(request.Content, token);
                List<ClassWorkAndHomeWorkDetailsViewModel> classWorkAndHomeWorkDetailsViewModels = new List<ClassWorkAndHomeWorkDetailsViewModel>();
                if (classWorkAndHomeWorks.Count > 0)
                {
                    foreach (ClassWorkAndHomeWork classWorkAndHomeWork in classWorkAndHomeWorks)
                    {
                        ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository.GetAsync(classWorkAndHomeWork.ClassRoutineDetailsId);
                        ClassSubject classSubject = await classSubjectRepository.GetAsync(classRoutineDetails.ClassSubjectId);
                        ClassSetting classSetting = await classSettingRepository.GetAsync(classRoutineDetails.ClassSettingId);

                        ClassWorkAndHomeWorkDetailsViewModel classWorkAndHomeWorkDetailsViewModel = new ClassWorkAndHomeWorkDetailsViewModel
                        {
                            Id = classWorkAndHomeWork.Id,
                            ClassWorkAndHomeWorkNo = classWorkAndHomeWork.ClassWorkAndHomeWorkNo,
                            ClassSubjectName = classSubject != null ? subjectRepository.Get(classSubject.SubjectId).SubjectName : null,
                            ClassDateString = Formater.FormatDateddMMyyyy(classWorkAndHomeWork.ClassDate) + " - " + classWorkAndHomeWork.ClassDate.ToString("ddd"),
                            ClassDate = classWorkAndHomeWork.ClassDate,
                            ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                            ClassPeriodName = classPeriodRepository.Get(classRoutineDetails.ClassPeriodId).PeriodName,
                            InstituteId = classWorkAndHomeWork.InstituteId,
                            CampusId = classWorkAndHomeWork.CampusId,
                            Status = classWorkAndHomeWork.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(classWorkAndHomeWork.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(classWorkAndHomeWork),
                            Actions = HistoryDetector.GetActionPerformer(classWorkAndHomeWork.ActionHistory)
                        };
                        classWorkAndHomeWorkDetailsViewModels.Add(classWorkAndHomeWorkDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = classWorkAndHomeWorkDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<Status, ClassWorkAndHomeWork>(request.Content, "Status", token),
                    classNameOptions = TableDataProvider.GetNestedReferenceTableValueAndIdFor3Table<ClassRoutineDetails, ClassWorkAndHomeWork, ClassSetting, ClassName>(
                            request.Content, "ClassRoutineDetailsId", new string[] { "ClassSettingId" }, new string[] { "ClassNameId" }, token, new string[] { "Name" }),
                    subjectNameOptions = TableDataProvider.GetNestedReferenceTableValueAndIdFor3Table<ClassRoutineDetails, ClassWorkAndHomeWork, ClassSubject, Subject>(
                            request.Content, "ClassRoutineDetailsId", new string[] { "ClassSubjectId" }, new string[] { "SubjectId" }, token, new string[] { "SubjectName" }),
                    classPeriodOptions = TableDataProvider.GetNestedReferenceTableValueAndIdFor2Table<ClassRoutineDetails, ClassWorkAndHomeWork, ClassPeriod>(
                            request.Content, "ClassRoutineDetailsId", new string[] { "ClassPeriodId" }, token, new string[] { "PeriodName" }),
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
                    ClassWorkAndHomeWork classWorkAndHomeWork = await classWorkAndHomeWorkRepository.GetAsync(id);

                    if (classWorkAndHomeWork != null)
                    {
                        ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository.GetAsync(classWorkAndHomeWork.ClassRoutineDetailsId);
                        ClassSubject classSubject = await classSubjectRepository.GetAsync(classRoutineDetails.ClassSubjectId);
                        ClassSetting classSetting = await classSettingRepository.GetAsync(classRoutineDetails.ClassSettingId);

                        Employee employee = await ApiHelper.ApiPostAsync<Employee>(classRoutineDetails.SubjectTeacherId.ToString(), "Employee/search", accessToken);

                        ClassWorkAndHomeWorkDetailsViewModel classWorkAndHomeWorkDetailsViewModel = new ClassWorkAndHomeWorkDetailsViewModel
                        {
                            Id = classWorkAndHomeWork.Id,
                            ClassWorkAndHomeWorkNo = classWorkAndHomeWork.ClassWorkAndHomeWorkNo,
                            ClassSubjectName = classSubject != null ? subjectRepository.Get(classSubject.SubjectId).SubjectName : null,
                            ClassDateString = Formater.FormatDateddMMyyyy(classWorkAndHomeWork.ClassDate),
                            ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                            ClassPeriodName = classPeriodRepository.Get(classRoutineDetails.ClassPeriodId).PeriodName,
                            DayName = Formater.GetEnumValueDescription<DaysOfWeek>(classRoutineDetails.ClassDayId),
                            TeacherName = employee.EmployeeName,
                            ClassWorkTopics = classWorkAndHomeWork.ClassWorkTopics,
                            HomeWorkTopics = classWorkAndHomeWork.HomeWorkTopics,
                            Note = classWorkAndHomeWork.Note,
                            Status = classWorkAndHomeWork.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(classWorkAndHomeWork.Status),
                            Actions = HistoryDetector.GetActionPerformer(classWorkAndHomeWork.ActionHistory)
                        };
                        response.ResponseObj = classWorkAndHomeWorkDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Class Work And Home Work";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchClassWorkAndHomeWorkAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ClassWorkAndHomeWork> classWorkAndHomeWorkes = await DataController.GetActiveDataListAsync<ClassWorkAndHomeWork>(token);
                List<ClassRoutine> classRoutines = await classRoutineRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                List<ClassWorkAndHomeWorkAddDataModel> classWorkAndHomeWorkAddDataModels = new List<ClassWorkAndHomeWorkAddDataModel>();
                List<Subject> subjects = await subjectRepository.GetAsync();
                foreach (ClassRoutine classRoutine in classRoutines)
                {
                    List<ClassRoutineDetails> classRoutineDetails = await classRoutineDetailsRepository.FilterListAsync(x => x.ClassRoutineId == classRoutine.Id);
                    foreach (ClassRoutineDetails item in classRoutineDetails)
                    {
                        ClassSetting classSetting = await classSettingRepository.GetAsync(item.ClassSettingId);
                        ClassSubject classSubject = await classSubjectRepository.FilterOneAsync(x => x.ClassSettingId == classSetting.Id);

                        ClassWorkAndHomeWorkAddDataModel classWorkAndHomeWorkAddDataModel = new ClassWorkAndHomeWorkAddDataModel
                        {
                            Id = item.Id,
                            Name = classNameRepository.Get(classSetting.ClassNameId).Name + " - " + subjects.Find(x => x.Id == classSubject.SubjectId).SubjectName
                                   + "(" + classSubject.SubjectCode + ")",
                            DayName = Formater.GetEnumValueDescription<DaysOfWeek>(item.ClassDayId)
                        };
                        classWorkAndHomeWorkAddDataModels.Add(classWorkAndHomeWorkAddDataModel);
                    }
                }
                response.ResponseObj = new { lstClassWorkAndHomeWorkes = classWorkAndHomeWorkes, lstClassSubjectWork = classWorkAndHomeWorkAddDataModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
