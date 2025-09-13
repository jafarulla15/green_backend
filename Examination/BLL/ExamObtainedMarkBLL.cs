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
    public class ExamObtainedMarkBLL
    {
        private readonly IRepository<Examiner> examinerRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamObtainedMark> examObtainedMarkRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;
        private readonly IRepository<ExamineSetting> examineSettingRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly ExamineSettingBLL examineSettingBLL;

        public ExamObtainedMarkBLL(IRepository<Examiner> examinerRepository, IRepository<ExamApplicable> examApplicableRepository,
            IRepository<ExamObtainedMark> examObtainedMarkRepository, IRepository<ExamName> examNameRepository,
            IRepository<ExamineCommittee> examineCommitteeRepository, IRepository<ExamineSetting> examineSettingRepository,
            IRepository<ExamSetting> examSettingRepository, ExamineSettingBLL examineSettingBLL)
        {
            this.examinerRepository = examinerRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examObtainedMarkRepository = examObtainedMarkRepository;
            this.examNameRepository = examNameRepository;
            this.examineCommitteeRepository = examineCommitteeRepository;
            this.examineSettingRepository = examineSettingRepository;
            this.examSettingRepository = examSettingRepository;
            this.examineSettingBLL = examineSettingBLL;
        }
        public async Task<ResponseMessage> CreateExamObtainedMark(ExamObtainedMarkViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    //CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamObtainedMark>
                    //    (await examObtainedMarkRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                    //ExamApplicable examApplicable = await examApplicableRepository.GetAsync(model.ExamApplicableId);
                    //ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                    //ExamObtainedMark examObtainedMark = new ExamObtainedMark()
                    //{
                    //    Id = codeAndId.Id + 1,
                    //    InstituteId = token.InstituteID,
                    //    CampusId = model.CampusId != null ? (long)model.CampusId : token.CampusID,
                    //    ExamObtainedMarkNo = codeAndId.No,
                    //    ClassSubjectId = model.ClassSubjectId,
                    //    ClassSettingId = model.ClassNameId,
                    //    AcademicYearId = model.AcademicYearId,
                    //    ExamNameId = examSetting.ExamNameId,
                    //    Status = (byte)ExamObtainedMarkStatus.Saved
                    //};
                    //long detailsId = await IdGenerator.GenerateChildClassIdAsync<ExamObtainedMarkDetails>
                    //    (await examObtainedMarkDetailsRepository.GetAsync());
                    //ExamObtainedMarkDetails examObtainedMarkDetails = new ExamObtainedMarkDetails
                    //{
                    //    Id = detailsId + 1,
                    //    ExamApplicableId = model.ExamApplicableId,
                    //    ExaminerId = model.ExaminerId,
                    //    ExaminerTypeId = model.ExaminerTypeId,
                    //    ExamObtainedMarkId = examObtainedMark.Id
                    //};
                    //(examObtainedMark, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamObtainedMark>("Create", examObtainedMark, token);
                    //using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    //{
                    //    ExamObtainedMark result = await examObtainedMarkRepository.AddAsync(examObtainedMark);
                    //    await examObtainedMarkDetailsRepository.AddAsync(examObtainedMarkDetails);
                    //    if (result != null)
                    //    {
                    //        transaction.Complete();
                    //        response.ResponseObj = result;
                    //        response.Message = "Exam obtained mark created Successfully";
                    //        response.StatusCode = (byte)StatusCode.Success;
                    //    }
                    //}
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam obtained mark! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamObtainedMark(ExamObtainedMarkViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync((long)model.Id);
                if (examObtainedMark != null)
                {
                    examObtainedMark.Status = (byte)model.Status > 0 ? (byte)model.Status : examObtainedMark.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (examObtainedMark, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamObtainedMark>
                            (model.ActionName, examObtainedMark, token, model.RejectReason);
                    }
                    ExamObtainedMark result = await examObtainedMarkRepository.UpdateAsync(examObtainedMark);

                    response.Message = AppHelper.GetResponseMessage<ExamObtainedMark>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Exam obtained mark! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamObtainedMark(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync(id);
                    if (examObtainedMark != null && DataController.IsReturnable(examObtainedMark, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examObtainedMark;

                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamObtainedMark> examObtainedMarks = await DataController.GetDataList<ExamObtainedMark>(token);
                    if (examObtainedMarks.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examObtainedMarks;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Obtained Marks";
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

        public async Task<ResponseMessage> SearchExamObtainedMarkForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamObtainedMark> examObtainedMarks, List<AcademicYear> academicYears, long selectedAcademicYear) =
                    await DataController.GetFilteredDataWithAcademicYears<ExamObtainedMark>(request, token, accessToken);

                List<ExamObtainedMarkTableDataViewModel> examObtainedMarkTableDataViewModels = new List<ExamObtainedMarkTableDataViewModel>();

                if (examObtainedMarks.Count > 0)
                {
                    EmployeeViewModel employee = null;
                    if (token.PersonTypeId == (byte)PersonType.Employee)
                    {
                        employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                    }
                    List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);

                    List<AcademicYear> years = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);

                    foreach (ExamObtainedMark examObtainedMark in examObtainedMarks)
                    {
                        ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examObtainedMark.ExamApplicableId);
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        ClassSettingDetailsViewModel classSetting = classSettingDetails.Find(x => x.Id == examSetting.ClassSettingId);
                        AcademicYear academicYear = years.Find(x => x.Id == examApplicable.AcademicYearId);
                        List<ExamineCommittee> examineCommittees = await examineCommitteeRepository.GetAsync();
                        ExamineCommittee examineCommittee = examineCommittees.Find(x => x.ObjApplicableExamId.Contains(examApplicable.Id));
                        ExamObtainedMarkTableDataViewModel examObtainedMarkTableDataViewModel = new ExamObtainedMarkTableDataViewModel
                        {
                            Id = examObtainedMark.Id,
                            ExamObtainedNo = examObtainedMark.ExamObtainedMarkNo,
                            AcademicYearName = academicYear.YearName,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            ClassName = classSetting.ClassName + '-' + classSetting.ClassKey,
                            InstituteId = examObtainedMark.InstituteId,
                            CampusId = examObtainedMark.CampusId,
                            Status = examObtainedMark.Status,
                            StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(examObtainedMark.Status),
                            ExamApplicableName = examSetting == null ? "N/A" : Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                            CreatedBy = examObtainedMark.ObjActionHistory.CreatedBy,
                            Actions = new long?[]
                            {
                                examObtainedMark.ObjActionHistory.RejectedBy,
                                examObtainedMark.ObjActionHistory.PublishedBy,
                                examObtainedMark.ObjActionHistory.SubmittedBy,
                                examObtainedMark.ObjActionHistory.ForwardedBy,
                                examObtainedMark.ObjActionHistory.ApprovedBy
                            }
                        };
                        if (employee != null)
                        {
                            var ex = examineCommittee.ObjCommitteeMember.FirstOrDefault(x => x.ExaminerId == employee.Id);
                            examObtainedMarkTableDataViewModel.IsActionPerformable = ex != null;
                            examObtainedMarkTableDataViewModel.IsHeadOfCommittee = ex != null && ex.CommitteeDesignation ==
                                (byte)ExamineCommitteeDesignation.Chairman;
                        }
                        examObtainedMarkTableDataViewModels.Add(examObtainedMarkTableDataViewModel);
                    }
                }
                if (examObtainedMarks != null)
                {
                    response.ResponseObj = new { tableData = examObtainedMarkTableDataViewModels, academicYears, selectedAcademicYear };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Obtained Marks";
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
                    ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync(id);

                    if (examObtainedMark != null && DataController.IsReturnable(examObtainedMark, token))
                    {
                        ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examObtainedMark.ExamApplicableId);
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        ClassSettingDetailsViewModel classSettingDetails = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(examSetting.ClassSettingId.ToString(), "ClassSetting/search", accessToken);

                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        ExamObtainedMarkForDetailsViewModel examObtainedMarkForDetailsViewModel = new ExamObtainedMarkForDetailsViewModel
                        {
                            Id = examObtainedMark.Id,
                            ExamObtainedNo = examObtainedMark.ExamObtainedMarkNo,
                            AcademicYearName = academicYear.YearName,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            ClassName = classSettingDetails.ClassName,
                            ExamApplicableName = examSetting == null ? "N/A" : Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId),
                            StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(examObtainedMark.Status),
                            Status = examObtainedMark.Status,
                            Actions = new long?[]
                            {
                                examObtainedMark.ObjActionHistory.RejectedBy,
                                examObtainedMark.ObjActionHistory.PublishedBy,
                                examObtainedMark.ObjActionHistory.SubmittedBy,
                                examObtainedMark.ObjActionHistory.ForwardedBy,
                                examObtainedMark.ObjActionHistory.ApprovedBy
                            }
                        };
                        List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels = JsonConvert.DeserializeObject
                            <List<ExamObtainedMarkDetailsViewModel>>(examObtainedMark.ObtainedMarkDetails);

                        Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                            x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);
                        List<SubjectWiseAllExaminerMarkDistribution> list = new List<SubjectWiseAllExaminerMarkDistribution>();

                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        if (examiner != null && examObtainedMark.Status < (byte)ExamObtainedMarkStatus.Submitted)
                        {
                            foreach (var item in examObtainedMarkDetailsViewModels)
                            {
                                ExaminerMarkDistribution examinerMarkDistribution = item.ExaminerMarkDistribution
                                    .FirstOrDefault(x => x.ExaminerId == examiner.Id);
                                if (examinerMarkDistribution != null) 
                                {
                                    ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ClassSubjectId);
                                    SubjectWiseAllExaminerMarkDistribution itemToAdd = new SubjectWiseAllExaminerMarkDistribution
                                    {
                                        SubjectId = item.ClassSubjectId,
                                        Status = item.Status,
                                        IsMarkDistributable = examinerMarkDistribution.StudentMarkDistribution == null
                                            || examinerMarkDistribution.StudentMarkDistribution.Count == 0,
                                        IsEditable = examinerMarkDistribution.Status == (byte)ExamObtainedMarkStatus.Saved,
                                        SubjectName = classSubject.SubjectName,
                                        StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(item.Status),
                                        SubjectCode = classSubject.SubjectCode,
                                        SubjectNo = classSubject.ClassSubjectNo
                                    };
                                    list.Add(itemToAdd);
                                }
                            }

                        }
                        else
                        {
                            foreach (var item in examObtainedMarkDetailsViewModels)
                            {
                                ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ClassSubjectId);
                                SubjectWiseAllExaminerMarkDistribution itemToAdd = new SubjectWiseAllExaminerMarkDistribution
                                {
                                    SubjectId = item.ClassSubjectId,
                                    Status = item.Status,
                                    SubjectName = classSubject.SubjectName,
                                    StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(item.Status),
                                    SubjectCode = classSubject.SubjectCode,
                                    SubjectNo = classSubject.ClassSubjectNo
                                };
                                list.Add(itemToAdd);
                            }
                        }
                        examObtainedMarkForDetailsViewModel.SubjectWiseAllExaminersMarks = list;
                        response.ResponseObj = examObtainedMarkForDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Obtained Mark";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //public async Task<ResponseMessage> SearchExamSettingToAddMark(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        //{
        //    try
        //    {
        //        int id = JsonConvert.DeserializeObject<int>(requestObject.Content);
        //        if (id > 0)
        //        {
        //            ExamSetting examSetting = await examSettingRepository.GetExamSetting(id);

        //            if (examSetting != null && examSetting.InstituteId == token.InstituteID && examSetting.CampusId == token.CampusID)
        //            {
        //                ExamSettingAddMarkViewModel examSettingViewModel = new ExamSettingAddMarkViewModel
        //                {
        //                    Id = examSetting.Id,
        //                    ExamSettingNo = examSetting.ExamSettingNo,
        //                    ExamName = await examNameRepository.GetExamName(examSetting.ExamNameId).Name,
        //                    ClassName = classNameRepository.GetClassName(examSetting.ClassNameId).Name,
        //                    ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(examSetting.ApplicableTypeId),
        //                    ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromDate),
        //                    ValidToDateString = Formater.FormatDateddMMyyyy(examSetting.ValidToDate),
        //                    CreatedByName = userRepository.GetAsync(Convert.ToInt64(examSetting.CreatedBy)).Result.FullName,
        //                    CreatedDateString = examSetting.CreatedDate != null ? Formater.FormatDateddMMyyyy(Convert.ToDateTime(examSetting.CreatedDate)) : null,
        //                    UpdatedByName = examSetting.UpdatedBy != null ? userRepository.GetAsync(Convert.ToInt64(examSetting.UpdatedBy)).Result.FullName : null,
        //                    UpdatedDateString = examSetting.UpdatedDate != null ? Formater.FormatDateddMMyyyy((DateTime)examSetting.UpdatedDate) : null,
        //                    Status = examSetting.Status
        //                };
        //                List<ClassSubject> classSubjects =
        //                    await classSubjectRepository.GetActiveClassSubjects()
        //                    .Where(x =>  x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ClassId == examSetting.ClassNameId).ToList();

        //                foreach (ClassSubject item in classSubjects)
        //                {
        //                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel
        //                    {
        //                        ClassSubjectId = item.ClassSubjectId,
        //                        SubjectName = subjectRepository.GetSubject(item.SubjectId).SubjectName,
        //                        SubjectCode = item.SubjectCode,
        //                        Status = item.Status,
        //                        SubjectNo = item.SubjectNo
        //                    };
        //                    examSettingViewModel.ClassSubjects.Add(classSubjectViewModel);
        //                }
        //                response.ResponseObj = examSettingViewModel;
        //                response.StatusCode = (byte)StatusCode.Success;
        //            }
        //        }
        //        else
        //        {
        //            response.StatusCode = (byte)StatusCode.NotFound;
        //            response.Message = "Not found any Exam Setting";
        //        }
        //    }

        //    catch (Exception e)
        //    {
        //        //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);
                if (examiner != null)
                {
                    ResponseMessage responseMessage = await examineSettingBLL.SearchAddData(requestMessage, response, token, accessToken);
                    response.ResponseObj = responseMessage.ResponseObj;
                }
                else
                {
                    response.Message = "Only examiner can distribute number.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamApplicable(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                var keys = JsonConvert.DeserializeObject<ApplicableExamSearchViewModel>(requestObject.Content);

                List<ExamSetting> examSettings = await examSettingRepository.FilterListAsync(x =>
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.ClassSettingId == keys.ClassSettingId);

                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    examSettings.Select(y => y.Id).Contains(x.ExamSettingId) && x.AcademicYearId == keys.AcademicYearId);
                long examinerId = 0;
                byte examinerTypeId = 1;
                List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                foreach (ExamApplicable item in examApplicables)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);
                    ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                    {
                        Id = item.Id,
                        Name = examNameRepository.Get(examSetting.ExamNameId).Name
                    };
                    List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(item.ApplicableDetails);
                    List<ApplicableDetailsViewModel> applicableDetailsViewModels = new List<ApplicableDetailsViewModel>();
                    foreach (var sub in applicableDetails)
                    {
                        ExamineSetting examineSetting = await examineSettingRepository.FilterOneAsync(x => x.ApplicableExamId == item.Id);
                        if (examineSetting != null)
                        {
                            List<ExamineExaminerSettingDetails> examinerSettingDetails = JsonConvert
                            .DeserializeObject<List<ExamineExaminerSettingDetails>>(examineSetting.SettingDetails);

                            ExamineExaminerSettingDetails details = examinerSettingDetails.Find(x => x.ClassSubjectId == sub.ClassSubjectId);
                            if (details != null)
                            {
                                Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                                    x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);
                                if (examiner != null)
                                {
                                    var assignedExaminer = details.Examiners.Find(x => x.ExaminerId == examiner.Id);
                                    if (assignedExaminer != null)
                                    {
                                        examinerTypeId = assignedExaminer.ExaminerType;
                                        examinerId = assignedExaminer.ExaminerId;
                                        //var createdObtainedMark = await examObtainedMarkDetailsRepository.FilterOneAsync(x =>
                                        //    x.ExaminerId == assignedExaminer.ExaminerId && x.ExamApplicableId == item.Id &&
                                        //    x.ExaminerTypeId == assignedExaminer.ExaminerType);
                                        //if (createdObtainedMark == null)
                                        //{
                                        //    ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                                        //    {
                                        //        Id = sub.ClassSubjectId
                                        //    };
                                        //    ClassSubject classSubject = await classSubjectRepository.GetAsync(sub.ClassSubjectId);
                                        //    Subject subject = await subjectRepository.GetAsync(classSubject.SubjectId);
                                        //    applicableDetailsViewModel.ClassSubjectName = subject.SubjectName;
                                        //    applicableDetailsViewModels.Add(applicableDetailsViewModel);
                                        //}
                                    }
                                }
                            }
                        }
                    }
                    examApplicableDetailsViewModel.ApplicableDetailsViewModels = applicableDetailsViewModels;
                    examApplicableDetails.Add(examApplicableDetailsViewModel);
                }
                if (examApplicableDetails.Count > 0)
                    response.ResponseObj = new { examApplicableDetails, nsData = new { examinerId, examinerTypeId } };
                else
                    response.Message = "Not found any exam applicable of this class";
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CheckIfHasExam(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var keys = JsonConvert.DeserializeObject<ApplicableExamSearchViewModel>(requestObject.Content);

                ExamineSetting examineSetting = await examineSettingRepository.FilterOneAsync(x =>
                    x.ApplicableExamId == keys.ExamApplicableId);
                if (examineSetting != null)
                {
                    List<ExamineExaminerSettingDetails> examinerSettingDetails = JsonConvert
                        .DeserializeObject<List<ExamineExaminerSettingDetails>>(examineSetting.SettingDetails);

                    ExamineExaminerSettingDetails details = examinerSettingDetails.Find(x => x.ClassSubjectId == keys.ClassSubjectId);
                    if (details != null)
                    {
                        var examiner = details.Examiners.Find(y => y.ExaminerId == token.UserID);
                        if (examiner != null)
                        {
                            response.ResponseObj = true;
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.NotFound;
                            response.Message = "You this subject";
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any examine setting with this subject";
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
