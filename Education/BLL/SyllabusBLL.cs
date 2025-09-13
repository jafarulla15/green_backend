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
    public class SyllabusBLL
    {
        private readonly IRepository<Syllabus> syllabusRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<Subject> subjectRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        public SyllabusBLL(IRepository<Syllabus> syllabusRepository, IRepository<ClassSetting> classSettingRepository,
            IRepository<ClassName> classNameRepository, IRepository<ClassSubject> classSubjectRepository, IRepository<Subject> subjectRepository)
        {
            this.syllabusRepository = syllabusRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.subjectRepository = subjectRepository;
            this.classSubjectRepository = classSubjectRepository;
            this.subjectRepository = subjectRepository;

        }
        public async Task<ResponseMessage> CreateSyllabus(SyllabusViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Syllabus>(await syllabusRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID, accessToken);
                long i = 1;
                foreach (var item in model.SyllabusDescriptions)
                {
                    item.ContentNo = i;
                    i++;
                }
                Syllabus syllabus = new Syllabus();
                syllabus.Id = codeAndId.Id + 1;
                syllabus.InstituteId = token.InstituteID;
                syllabus.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                syllabus.SyllabusNo = codeAndId.No;
                syllabus.ClassSubjectId = model.ClassSubjectId;
                syllabus.SyllabusDescriptions = model.SyllabusDescriptions;
                syllabus.BookRecommandations = model.BookRecommandations;
                syllabus.ValidFromAcademicYearId = model.ValidFromAcademicYearId;
                syllabus.ValidToAcademicYearId = model.ValidToAcademicYearId;
                syllabus.CourseDuration = model.CourseDuration;
                syllabus.ClassSettingId = model.ClassSettingId;
                syllabus.Status = (byte)SyllabusStatus.Drafted;
                (syllabus, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Syllabus>("Create", syllabus, token);
                Syllabus result = await syllabusRepository.AddAsync(syllabus);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Syllabus Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Syllabus! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSyllabus(SyllabusViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                Syllabus syllabus = await syllabusRepository.GetAsync(model.Id);
                Syllabus oldsyllabus = HistoryDetector.CloneObject<Syllabus>(syllabus);
                if (syllabus != null)
                {
                    syllabus.Status = model.Status > 0 ? (byte)model.Status : syllabus.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (syllabus, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Syllabus>(model.ActionName,
                            syllabus, token);
                    }
                    else
                    {
                        syllabus.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        syllabus.SyllabusDescriptions = model.SyllabusDescriptions;
                        syllabus.BookRecommandations = model.BookRecommandations;
                        syllabus.ValidFromAcademicYearId = model.ValidFromAcademicYearId;
                        syllabus.ValidToAcademicYearId = model.ValidToAcademicYearId;
                        syllabus.CourseDuration = model.CourseDuration;
                        syllabus = HistoryDetector.ObjectChangeDetector<Syllabus>
                            (oldsyllabus, syllabus, token, out bool isChanges);
                    }
                    Syllabus result = await syllabusRepository.UpdateAsync(syllabus);
                    response.ResponseObj = await GetTableData(result, accessToken);
                    response.Message = AppHelper.GetResponseMessage<Syllabus>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Syllabus Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSyllabus(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Syllabus syllabus = await syllabusRepository.GetAsync(id);
                    if (syllabus != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Syllabus>(syllabus))
                        {
                            await syllabusRepository.DeleteAsync(syllabus);
                            response.Message = "Syllabus Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = syllabus;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Syllabus";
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
        public async Task<ResponseMessage> SearchSyllabus(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Syllabus syllabus = await syllabusRepository.GetAsync(id);
                    if (syllabus != null && DataController.IsReturnable(syllabus, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syllabus;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Syllabus> syllabuss = await DataController.GetDataList<Syllabus>(token);
                    if (syllabuss.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syllabuss;
                    }
                    else
                    {
                        response.Message = "Not found any Syllabus";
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

        public async Task<ResponseMessage> searchSyllabusForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<Syllabus> syllabuss, long count) = await TableDataProvider.GetTableData2<Syllabus>(request.Content, token);
                List<SyllabusDetailsViewModel> syllabusDetailsViewModels = new List<SyllabusDetailsViewModel>();
                if (syllabuss.Count > 0)
                {
                    foreach (Syllabus syllabus in syllabuss)
                    {
                        syllabusDetailsViewModels.Add(await GetTableData(syllabus, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = syllabusDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<SyllabusStatus, Syllabus>
                        (request.Content, "Status", token),
                    subjectNameOptions = TableDataProvider.GetNestedReferenceTableValueAndId<ClassSubject, Syllabus, Subject>(
                        request.Content, "ClassSubjectId", new string[] { "SubjectId" }, token, new string[] { "SubjectName" }),
                    validFromOptions = await TableDataProvider.GetReferenceTableValueAndIdForOthersApi<AcademicYear, Syllabus>
                        (request.Content, "ValidFromAcademicYearId", "YearName", token, accessToken, "AcademicYear"),
                    validToOptions = await TableDataProvider.GetReferenceTableValueAndIdForOthersApi<AcademicYear, Syllabus>
                        (request.Content, "ValidToAcademicYearId", "YearName", token, accessToken, "AcademicYear")
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<SyllabusDetailsViewModel> GetTableData(Syllabus syllabus, string accessToken)
        {
            ClassSubject classSubject = await classSubjectRepository.GetAsync(syllabus.ClassSubjectId);
            List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);

            SyllabusDetailsViewModel syllabusDetailsViewModel = new SyllabusDetailsViewModel
            {
                Id = syllabus.Id,
                SyllabusNo = syllabus.SyllabusNo,
                ClassSubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName,
                CourseDuration = syllabus.CourseDuration,
                ValidFromAcademicYearId = syllabus.ValidFromAcademicYearId,
                ValidToAcademicYearId = syllabus.ValidToAcademicYearId,
                ValidFromString = academicYears.Find(x => x.Id == syllabus.ValidFromAcademicYearId).YearName,
                ValidToString = academicYears.Find(x => x.Id == syllabus.ValidToAcademicYearId).YearName,
                Status = syllabus.Status,
                StatusName = Formater.GetEnumValueDescription<SyllabusStatus>(syllabus.Status),
                CreatedBy = syllabus.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(syllabus.ActionHistory)
            };
            return syllabusDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    Syllabus syllabus = await syllabusRepository.GetAsync(id);

                    if (syllabus != null)
                    {
                        ClassSubject classSubject = await classSubjectRepository.GetAsync(syllabus.ClassSubjectId);
                        List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);

                        SyllabusDetailsViewModel syllabusDetailsViewModel = new SyllabusDetailsViewModel
                        {
                            Id = syllabus.Id,
                            SyllabusNo = syllabus.SyllabusNo,
                            ClassName = classNameRepository.Get(classSettingRepository.Get(classSubject.ClassSettingId).ClassNameId).Name,
                            ClassSubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName,
                            CourseDuration = syllabus.CourseDuration,
                            ValidFromString = academicYears.Find(x => x.Id == syllabus.ValidFromAcademicYearId).YearName,
                            ValidToString = academicYears.Find(x => x.Id == syllabus.ValidToAcademicYearId).YearName,
                            BookRecommandations = syllabus.BookRecommandations,
                            SyllabusDescriptions = syllabus.SyllabusDescriptions
                        };
                        response.ResponseObj = syllabusDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syllabus";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchSyllabusAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Syllabus syllabus = null;
                long.TryParse(requestMessage.Content, out long result);
                if (result > 0)
                    syllabus = await syllabusRepository.GetAsync(result);

                List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);

                List<ExamApplicable> examApplicables = await ApiHelper.ApiPostAsync<List<ExamApplicable>>("0", "ExamApplicable/search", accessToken);

                List<ClassSubject> classSubjects = await DataController.GetActiveDataListAsync<ClassSubject>(token);
                List<ClassSetting> classSettings = await DataController.GetActiveDataListAsync<ClassSetting>(token);
                List<ExamApplicableDetailsViewModel> examApplicableDetailsViewModels = new List<ExamApplicableDetailsViewModel>();
                List<ClassSettingAddDataModel> classSettingAddDataModels = new List<ClassSettingAddDataModel>();
                foreach (ClassSetting classSetting in classSettings)
                {
                    ClassSettingAddDataModel classSettingAddDataModel = new ClassSettingAddDataModel
                    {
                        Id = classSetting.Id,
                        ClassSettingName = classNameRepository.Get(classSetting.ClassNameId).Name + '-' + classSetting.ClassKey,
                    };
                    classSettingAddDataModels.Add(classSettingAddDataModel);
                }
                List<ExamSetting> examSettings = await ApiHelper.ApiPostAsync<List<ExamSetting>>("0", "ExamSetting/search", accessToken);

                List<ExamName> examNames = await ApiHelper.ApiPostAsync<List<ExamName>>("0", "ExamName/search", accessToken);
                foreach (ExamApplicable examApplicable in examApplicables)
                {
                    ExamSetting examSetting = examSettings.Find(x => x.Id == examApplicable.ExamSettingId);
                    ExamName examName = examNames.Find(x => x.Id == examSetting.ExamNameId);
                    ClassSetting classSetting = await classSettingRepository.GetAsync(examSetting.ClassSettingId);
                    ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                    {
                        Id = examApplicable.Id,
                        ClassSettingId = examSetting.ClassSettingId,
                        ExamName = classNameRepository.Get(classSetting.ClassNameId).Name + " - " + examName.Name +
                                   "(" + academicYears.Find(x => x.Id == examApplicable.AcademicYearId).YearName + ")"
                    };
                    examApplicableDetailsViewModels.Add(examApplicableDetailsViewModel);
                }
                List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                foreach (ClassSubject classSubject in classSubjects)
                {
                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                    {
                        Id = classSubject.Id,
                        SubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName + "(" + classSubject.SubjectCode + ")",
                        ClassSettingId = classSubject.ClassSettingId
                    };
                    classSubjectViewModels.Add(classSubjectViewModel);
                }

                response.ResponseObj = new
                {
                    syllabus,
                    examApplicables = examApplicableDetailsViewModels,
                    classSubjects = classSubjectViewModels,
                    academicYears,
                    classSettings = classSettingAddDataModels
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
