using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Examination.Common;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamSettingBLL
    {
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<ExamSettingDetails> examSettingDetailsRepository;

        public ExamSettingBLL(IRepository<ExamSetting> examSettingRepository,
            IRepository<ExamName> examNameRepository, IRepository<ExamSettingDetails> examSettingDetailsRepository)
        {
            this.examSettingRepository = examSettingRepository;
            this.examNameRepository = examNameRepository;
            this.examSettingDetailsRepository = examSettingDetailsRepository;
        }
        public async Task<ResponseMessage> CreateExamSetting(ExamSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamSetting>
                    (await examSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamSetting examSetting = new ExamSetting();
                examSetting.Id = codeAndId.Id + 1;
                examSetting.InstituteId = token.InstituteID;
                examSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                examSetting.ExamSettingNo = codeAndId.No;
                examSetting.ExamNameId = model.ExamNameId;
                examSetting.ClassSettingId = model.ClassNameId;
                examSetting.ApplicableTypeId = model.ApplicableTypeId;
                examSetting.ValidFromAcademicYear = AppHelper.GetDateWithTimeSpan(model.ValidFromDate);
                examSetting.ValidToAcademicYear = AppHelper.GetDateWithTimeSpan(model.ValidToDate);
                examSetting.ApplicableMonthId = model.ApplicableMonthId;
                examSetting.Status = (byte)ExamSettingStatus.Saved;
                (examSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamSetting>("Create", examSetting, token);
                ExamSetting result = await examSettingRepository.AddAsync(examSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Exam Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamSetting(ExamSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                ExamSetting examSetting = await examSettingRepository.GetAsync((long)model.Id);
                ExamSetting oldExamSetting = HistoryDetector.CloneObject<ExamSetting>(examSetting);
                if (examSetting != null)
                {
                    bool isChanges = false;
                    examSetting.Status = model.Status > 0 ? (byte)model.Status : examSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (examSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamSetting>
                            (model.ActionName, examSetting, token);
                    }
                    else if (model.Status == (byte)ExamSettingStatus.Saved || model.Status == 0)
                    {
                        examSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        examSetting.ExamNameId = model.ExamNameId;
                        examSetting.ClassSettingId = model.ClassNameId;
                        examSetting.ApplicableTypeId = model.ApplicableTypeId;
                        examSetting.ApplicableMonthId = model.ApplicableMonthId;
                        examSetting.ValidFromAcademicYear = model.ValidFromDate;
                        examSetting.ValidToAcademicYear = model.ValidToDate;
                        examSetting = HistoryDetector.ObjectChangeDetector<ExamSetting>
                            (oldExamSetting, examSetting, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        ExamSetting result = await examSettingRepository.UpdateAsync(examSetting);
                        response.ResponseObj = await GetTableData(result, accessToken);
                        response.Message = "Exam Setting " + model.ActionName + " Successfully With ID: " + result.ExamSettingNo;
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
                response.Message = "Failed To Update Exam Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(id);
                    if (examSetting != null && DataController.IsReturnable(examSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExamSetting>(examSetting))
                        {
                            await examSettingRepository.DeleteAsync(examSetting);
                            List<ExamSettingDetails> lstExamineSettingDetails = await examSettingDetailsRepository.FilterListAsync(x => x.ExamSettingId == id);
                            await examSettingDetailsRepository.DeleteRangeAsync(lstExamineSettingDetails);
                            response.Message = "Exam Setting Delete Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = examSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Exam Setting";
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
        public async Task<ResponseMessage> SearchExamSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(id);
                    if (examSetting != null && DataController.IsReturnable(examSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamSetting> examSettings = await DataController.GetDataList<ExamSetting>(token);
                    if (examSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Setting";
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

        public async Task<ResponseMessage> searchExamSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamSetting> examSettings, long count) = await TableDataProvider.GetTableData2<ExamSetting>(request.Content, token);
                List<ExamSettingTableDataViewModel> examSettingDetailsViewModels = new List<ExamSettingTableDataViewModel>();

                if (examSettings.Count > 0)
                {
                    List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);

                    foreach (ExamSetting examSetting in examSettings)
                    {
                        
                        ExamSettingTableDataViewModel examSettingDetailsViewModel = new ExamSettingTableDataViewModel
                        {
                            Id = examSetting.Id,
                            ExamSettingNo = examSetting.ExamSettingNo,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            ClassName = classSettingDetails.Find(x => x.Id == examSetting.ClassSettingId).ClassName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                            ValidFromDate = examSetting.ValidFromAcademicYear,
                            ValidToDate = examSetting.ValidToAcademicYear,
                            ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromAcademicYear),
                            ValidToDateString = examSetting.ValidToAcademicYear != null ? Formater.FormatDateddMMyyyy(examSetting.ValidToAcademicYear) : "Continuing",
                            InstituteId = examSetting.InstituteId,
                            CampusId = examSetting.CampusId,
                            Status = examSetting.Status,
                            ApplicableTypeId = examSetting.ApplicableTypeId,
                            StatusName = Formater.GetEnumValueDescription<ExamSettingStatus>(examSetting.Status),
                            Actions = HistoryDetector.GetActionPerformer(examSetting.ActionHistory),
                            CreatedBy = examSetting.ObjActionHistory.CreatedBy
                        };
                        examSettingDetailsViewModels.Add(examSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = examSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<ExamSettingStatus, ExamSetting>(request.Content, "Status", token),
                    applicableOptions = TableDataProvider.GetAllStatusWithValue<ExamApplicableType, ExamSetting>(request.Content, "ApplicableTypeId", token),
                    //classNameOptions = TableDataProvider.GetNestedReferenceTableValueAndId<ClassSetting, ExamSetting, ClassName>(
                    //        request.Content, "ClassSettingId", new string[] { "ClassNameId" }, token, new string[] { "Name" }),
                    examNameOptions = TableDataProvider.GetReferenceTableValueAndId<ExamName,
                        ExamSetting>(request.Content, "ExamNameId", "Name", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ExamSettingTableDataViewModel> GetTableData(ExamSetting examSetting, string accessToken)
        {
            ClassSettingDetailsViewModel classSettingDetails = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(examSetting.ClassSettingId.ToString(), "ClassSetting/searchDetails", accessToken);

            ExamSettingTableDataViewModel examSettingDetailsViewModel = new ExamSettingTableDataViewModel
            {
                Id = examSetting.Id,
                ExamSettingNo = examSetting.ExamSettingNo,
                ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                ClassName = classSettingDetails.ClassName,
                ApplicableTypeName = Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                ValidFromDate = examSetting.ValidFromAcademicYear,
                ValidToDate = examSetting.ValidToAcademicYear,
                ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromAcademicYear),
                ValidToDateString = examSetting.ValidToAcademicYear != null ? Formater.FormatDateddMMyyyy(examSetting.ValidToAcademicYear) : "Continuing",
                InstituteId = examSetting.InstituteId,
                CampusId = examSetting.CampusId,
                Status = examSetting.Status,
                ApplicableTypeId = examSetting.ApplicableTypeId,
                StatusName = Formater.GetEnumValueDescription<ExamSettingStatus>(examSetting.Status),
                Actions = HistoryDetector.GetActionPerformer(examSetting.ActionHistory),
                CreatedBy = examSetting.ObjActionHistory.CreatedBy
            };
            return examSettingDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(id);

                    if (examSetting != null)
                    {
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        ExamSettingTableDataViewModel examSettingViewModel = new ExamSettingTableDataViewModel
                        {
                            Id = examSetting.Id,
                            ExamSettingNo = examSetting.ExamSettingNo,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            ClassName = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                            ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromAcademicYear),
                            ValidToDateString = examSetting.ValidToAcademicYear != null ? Formater.FormatDateddMMyyyy(examSetting.ValidToAcademicYear) : "Continuing",
                            ActionHistory = await HistoryDetector.GetHistory(examSetting.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<ExamSettingStatus>(examSetting.Status),
                            MonthName = examSetting.ApplicableMonthId > 0 ?
                            Formater.GetEnumValueDescription<MonthsOfYear>((byte)examSetting.ApplicableMonthId) : null
                        };
                        List<ExamSettingTableDataViewModel> examSettingDetailsViewModels =
                           new List<ExamSettingTableDataViewModel>();
                        List<ExamSettingDetails> examSettingDetails = await
                            examSettingDetailsRepository.FilterListAsync(x => x.ExamSettingId == examSetting.Id);                        
                        foreach (ExamSettingDetails item in examSettingDetails)
                        {
                            ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ClassSubjectId);
                            ExamSettingTableDataViewModel examSettingDetailsViewModel = new ExamSettingTableDataViewModel
                            {
                                Id = item.ExamSettingId,
                                ClassSubjectId = item.ClassSubjectId,
                                ClassSubjectNo = classSubject.ClassSubjectNo,
                                ClassSubjectName = classSubject.SubjectName,
                                ClassSubjectCode = classSubject.SubjectCode,
                                FullMarks = item.FullMark,
                                MarkDetails = item.ExamScheduleAndMark,
                                Status = item.Status
                            };
                            MarkDistribution mark = item.ObjExamScheduleAndMark.MarkDetails;
                            MarkDistribution markDistribution = new MarkDistribution()
                            {
                                Written = mark.Written,
                                Mcq = mark.Mcq,
                                Tutorial = mark.Tutorial,
                                InCourse = mark.InCourse,
                                Viva = mark.Viva
                            };
                            examSettingDetailsViewModel.MarkDistribution = markDistribution;


                            examSettingDetailsViewModels.Add(examSettingDetailsViewModel);
                        }
                        examSettingViewModel.ExamSettingDetails = examSettingDetailsViewModels;
                        response.ResponseObj = examSettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamSettingToAddMark(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(id);

                    if (examSetting != null && DataController.IsReturnable(examSetting, token))
                    {                       
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        ExamSettingAddMarkViewModel examSettingViewModel = new ExamSettingAddMarkViewModel
                        {
                            Id = examSetting.Id,
                            ExamSettingNo = examSetting.ExamSettingNo,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            ClassName = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                            ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromAcademicYear),
                            ValidToDateString = Formater.FormatDateddMMyyyy(examSetting.ValidToAcademicYear),
                            ActionHistory = await HistoryDetector.GetHistory(examSetting.ActionHistory, accessToken),
                            Status = examSetting.Status
                        };
                        classSubjects = classSubjects.FindAll(x => x.ClassSettingId == examSetting.ClassSettingId &&
                            (x.CampusId == examSetting.CampusId || x.CampusId == 0) && x.InstituteId == examSetting.InstituteId);

                        foreach (ClassSubjectViewModel item in classSubjects)
                        {
                            ExamSettingDetails examSettingDetails = await examSettingDetailsRepository.FilterOneAsync(x =>
                            x.ClassSubjectId == item.Id && x.ExamSettingId == examSetting.Id);
                            ClassSubjectMarkDistrubutionViewModel classSubjectViewModel = new ClassSubjectMarkDistrubutionViewModel
                            {
                                Id = item.Id,
                                SubjectNo = item.ClassSubjectNo,
                                SubjectName = item.SubjectName,
                                SubjectCode = item.SubjectCode,
                                Status = item.Status,
                                IsComplete = examSettingDetails != null
                            };
                            examSettingViewModel.ClassSubjects.Add(classSubjectViewModel);
                            if (examSettingDetails != null && examSetting.Id == examSettingDetails.ExamSettingId
                                && examSettingDetails.FullMark > 0)
                            {
                                classSubjectViewModel.ExamSettingDetailsId = examSettingDetails.Id;
                                classSubjectViewModel.IsComplete = true;
                            };
                        }
                        response.ResponseObj = examSettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public void CheckIfAllSettingIsCompleted()
        {

        }
    }
}
