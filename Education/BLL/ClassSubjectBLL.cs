using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassSubjectBLL
    {
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<Subject> subjectRepository;
        public ClassSubjectBLL(IRepository<ClassSubject> classSubjectRepository, IRepository<ClassSetting>
            classSettingRepository, IRepository<ClassName> classNameRepository, IRepository<Subject> subjectRepository)
        {
            this.classSubjectRepository = classSubjectRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.subjectRepository = subjectRepository;
        }
        public async Task<ResponseMessage> CreateClassSubject(ClassSubjectViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassSubject>
                    (await classSubjectRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ClassSubject classSubject = new ClassSubject();
                classSubject.Id = codeAndId.Id + 1;
                classSubject.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                classSubject.InstituteId = token.InstituteID;
                classSubject.ClassSubjectNo = codeAndId.No;
                classSubject.ClassSettingId = model.ClassSettingId;
                classSubject.SubjectId = model.SubjectId;
                classSubject.SubjectCode = model.SubjectCode;
                classSubject.Note = model.Note;
                classSubject.Status = (byte)Status.Active;
                (classSubject, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassSubject>("Create", classSubject, token);
                ClassSubject result = await classSubjectRepository.AddAsync(classSubject);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Subject has been Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Subject! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassSubject(ClassSubjectViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassSubject classSubject = await classSubjectRepository.GetAsync((long)model.Id);
                ClassSubject oldClassSubject = HistoryDetector.CloneObject<ClassSubject>(classSubject);
                if (classSubject != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        classSubject.Status = (byte)model.Status;
                    }
                    else
                    {
                        classSubject.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        classSubject.ClassSettingId = model.ClassSettingId;
                        classSubject.SubjectId = (long)model.SubjectId;
                        classSubject.SubjectCode = model.SubjectCode;
                        classSubject.Note = model.Note;
                    }

                    classSubject = HistoryDetector.ObjectChangeDetector<ClassSubject>
                        (oldClassSubject, classSubject, token, out isChanges);
                    if (isChanges)
                    {
                        ClassSubject result = await classSubjectRepository.UpdateAsync(classSubject);

                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Class Subject Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Class Subject Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Class Subject Update Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                    else
                    {
                        response.Message = "Class Subject Update Failed.";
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
        public async Task<ResponseMessage> DeleteClassSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassSubject classSubject = await classSubjectRepository.GetAsync(id);
                    if (classSubject != null)
                    {
                        await classSubjectRepository.DeleteAsync(classSubject);
                        response.Message = "Subject has been Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classSubject;
                    }
                    else
                    {
                        response.Message = "Not found any Class Subject";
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
        public async Task<ResponseMessage> SearchClassSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassSubject classSubject = await classSubjectRepository.GetAsync(id);
                    if (classSubject != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = await AsignDataToClassSubjectViewModel(classSubject);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassSubject> classSubjects = await DataController.GetDataList<ClassSubject>(token);
                    if (classSubjects.Count > 0)
                    {
                        List<ClassSubjectViewModel> viewModels = new List<ClassSubjectViewModel>();
                        foreach (ClassSubject item in classSubjects)
                        {
                            viewModels.Add(await AsignDataToClassSubjectViewModel(item));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = viewModels;
                    }
                    else
                    {
                        response.Message = "Not found any class subject";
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

        public async Task<ClassSubjectViewModel> AsignDataToClassSubjectViewModel(ClassSubject classSubject)
        {
            ClassSetting classSetting = await classSettingRepository.GetAsync(classSubject.ClassSettingId);
            ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
            ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel
            {
                Id = classSubject.Id,
                ClassSubjectNo = classSubject.ClassSubjectNo,
                SubjectNo = classSubject.ClassSubjectNo,
                SubjectId = classSubject.SubjectId,
                SubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName,
                SubjectCode = classSubject.SubjectCode,
                ClassSettingId = classSubject.ClassSettingId,
                ClassName = className.Name + "-" + classSetting.ClassKey,
                Note = classSubject.Note,
                Status = classSubject.Status
            };
            return classSubjectViewModel;
        }

        public async Task<ResponseMessage> searchClassSubjectForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<ClassSubjectDetailsViewModel> classSubjectDetailsViewModels = new List<ClassSubjectDetailsViewModel>();
                (List<ClassSubject> classSubjects, long count) = await TableDataProvider.GetTableData2<ClassSubject>(request.Content, token);
                if (classSubjects.Count > 0)
                {
                    foreach (ClassSubject classSubject in classSubjects)
                    {
                        ClassSetting classSetting = await classSettingRepository.GetAsync(classSubject.ClassSettingId);
                        ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                        Subject subject = await subjectRepository.GetAsync(classSubject.SubjectId);

                        ClassSubjectDetailsViewModel classSubjectDetailsViewModel = new ClassSubjectDetailsViewModel
                        {
                            Id = classSubject.Id,
                            ClassSubjectNo = classSubject.ClassSubjectNo,
                            SubjectNo = subject.SubjectNo,
                            SubjectName = subject.SubjectName,
                            SubjectCode = classSubject.SubjectCode,
                            ClassName = className.Name + "-" + classSetting.ClassKey,
                            Note = classSubject.Note,
                            InstituteId = classSubject.InstituteId,
                            CampusId = classSubject.CampusId,
                            Status = classSubject.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(classSubject.Status)
                        };
                        classSubjectDetailsViewModels.Add(classSubjectDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = classSubjectDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ClassSubject>(request.Content, "Status", token),
                    classSubjectOptions = TableDataProvider.GetReferenceTableValueAndId<Subject, ClassSubject>
                            (request.Content, "SubjectId", "SubjectName", token),
                    classNameOption = TableDataProvider.GetNestedReferenceTableValueAndId<ClassSetting, ClassSubject, ClassName>(
                            request.Content, "ClassSettingId", new string[] { "ClassNameId" }, token, new string[] { "Name" })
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
                    ClassSubject classSubject = await classSubjectRepository.GetAsync(id);
                    if (classSubject != null)
                    {
                        Subject subject = await subjectRepository.GetAsync(classSubject.SubjectId);
                        ClassSubjectDetailsViewModel examNameViewModel = new ClassSubjectDetailsViewModel
                        {
                            Id = classSubject.Id,
                            ClassSubjectNo = classSubject.ClassSubjectNo,
                            SubjectNo = subject.SubjectNo,
                            SubjectName = subject.SubjectName,
                            SubjectCode = classSubject.SubjectCode,
                            ClassName = classNameRepository.Get(classSubject.ClassSettingId).Name,
                            Note = classSubject.Note,
                            ActionHistory = await HistoryDetector.GetHistory(classSubject.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(classSubject.Status)
                        };
                        response.ResponseObj = examNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Class Subject";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchByClassId(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    var data = await DataController.GetDataList<ClassSubject>(token);
                    List<ClassSubject> classSubjects = data.Where(x => x.ClassSettingId == id).ToList();
                    if (classSubjects.Count > 0)
                    {
                        List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                        foreach (ClassSubject classSubject in classSubjects)
                        {
                            ClassSubjectViewModel classSubjectViewModel = await AsignDataToClassSubjectViewModel(classSubject);
                            classSubjectViewModels.Add(classSubjectViewModel);
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classSubjectViewModels;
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
    }
}
