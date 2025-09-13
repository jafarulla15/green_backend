using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamObtainedMarkDetailsBLL
    {
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamineSetting> examineSettingRepository;
        private readonly IRepository<ExamineSettingDetails> examineSettingDetailsRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;
        private readonly IRepository<Examiner> examinerRepository;
        private readonly IRepository<ExamObtainedMark> examObtainedMarkRepository;

        public ExamObtainedMarkDetailsBLL(IRepository<ExamApplicable> examApplicableRepository,
            IRepository<Examiner> examinerRepository, IRepository<ExamObtainedMark> examObtainedMarkRepository,
            IRepository<ExamineSetting> examineSettingRepository, IRepository<ExamineSettingDetails> examineSettingDetailsRepository,
            IRepository<ExamSetting> examSettingRepository, IRepository<ExamineCommittee> examineCommitteeRepository)
        {
            this.examApplicableRepository = examApplicableRepository;
            this.examineSettingRepository = examineSettingRepository;
            this.examineSettingDetailsRepository = examineSettingDetailsRepository;
            this.examSettingRepository = examSettingRepository;
            this.examineCommitteeRepository = examineCommitteeRepository;
            this.examinerRepository = examinerRepository;
            this.examObtainedMarkRepository = examObtainedMarkRepository;
        }
        public async Task<ResponseMessage> CreateExamObtainedMarkDetails(
            List<ExamObtainedMarkDetailsAddDataViewModel> models, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models.Count > 0)
                {
                    ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync(models[0].ExamObtainedMarkId);
                    ExamObtainedMark oldExamObtainedMark = HistoryDetector.CloneObject<ExamObtainedMark>(examObtainedMark);
                    if (examObtainedMark != null)
                    {
                        List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels = JsonConvert.DeserializeObject
                               <List<ExamObtainedMarkDetailsViewModel>>(examObtainedMark.ObtainedMarkDetails);
                        ExamObtainedMarkDetailsViewModel examObtainedMarkDetailsViewModel = examObtainedMarkDetailsViewModels
                            .FirstOrDefault(x => x.ClassSubjectId == models[0].ClassSubjectId);
                        ExaminerMarkDistribution oldMarkDistribution = null;
                        if (models.FirstOrDefault().MarkAndExaminers.Count > 0)
                        {
                            foreach (var exminer in models.FirstOrDefault().MarkAndExaminers)
                            {
                                var examinerMark = examObtainedMarkDetailsViewModel.ExaminerMarkDistribution
                                    .FirstOrDefault(x => x.ExaminerId == exminer.ExaminerId);
                                List<StudentMarkDistribution> studentMarkDistributions = new List<StudentMarkDistribution>();
                                foreach (var model in models)
                                {
                                    var mark = models.Find(e => e.StudentId == model.StudentId)
                                        .MarkAndExaminers.Find(x => x.ExaminerId == exminer.ExaminerId).MarkDistribution;
                                    StudentMarkDistribution marksObtainedDetails = new StudentMarkDistribution
                                    {
                                        StudentId = model.StudentId,
                                        MarksObtainedDetails = mark,
                                        Status = (byte)ExamResultState.Pass
                                    };
                                    studentMarkDistributions.Add(marksObtainedDetails);
                                }
                                examinerMark.StudentMarkDistribution = studentMarkDistributions;
                                if (!(models.FirstOrDefault().MarkAndExaminers.Count > 1))
                                {
                                    if (models[0].Status == (byte)ExamObtainedMarkStatus.Submitted)
                                    {
                                        examinerMark.SubmittedBy = token.UserID;
                                        examinerMark.SubmittedDate = DateTime.UtcNow;
                                    }
                                    else
                                    {
                                        examinerMark.SavedBy = token.UserID;
                                        examinerMark.SavedDate = DateTime.UtcNow;
                                    }
                                    examinerMark.Status = models[0].Status > 0 ? models[0].Status : (byte)ExamObtainedMarkStatus.Saved;
                                    if (CheckIfAllExaminerDistributeMarks(examObtainedMarkDetailsViewModel.ExaminerMarkDistribution))
                                    {
                                        (bool result, List<long> list) = await CheckDistrbutedMakInterval(examObtainedMarkDetailsViewModel.ExaminerMarkDistribution,
                                            examObtainedMark.ExamApplicableId, models[0].ClassSubjectId, false);
                                        if (result)
                                        {
                                            examObtainedMarkDetailsViewModel.Status = (byte)ExamObtainedMarkStatus.Submitted;
                                        }
                                        else
                                        {
                                            examObtainedMarkDetailsViewModel.Status = (byte)ExamObtainedMarkStatus.Interval;
                                        }
                                    }
                                    else
                                    {
                                        examObtainedMarkDetailsViewModel.Status = (byte)ExamObtainedMarkStatus.Drafted;
                                    }
                                }
                            }
                        }
                        examObtainedMark.ObtainedMarkDetails = JsonConvert.SerializeObject(examObtainedMarkDetailsViewModels);
                        if (examObtainedMark.Status < (byte)ExamObtainedMarkStatus.Submitted
                            && CheckIfAllSubjectsAreSubmitted(examObtainedMarkDetailsViewModels))
                        {
                            examObtainedMark.Status = (byte)ExamObtainedMarkStatus.Submitted;
                        }
                        if (oldMarkDistribution != null && oldMarkDistribution.StudentMarkDistribution != null
                            && !(models.FirstOrDefault().MarkAndExaminers.Count > 1))
                            examObtainedMark = HistoryDetector.ObjectChangeDetector<ExamObtainedMark>
                            (oldExamObtainedMark, examObtainedMark, token, out bool isChanges);
                        await examObtainedMarkRepository.UpdateAsync(examObtainedMark);
                        response.Message = models[0].Status == (byte)ExamObtainedMarkStatus.Submitted ? "Exam Obtained Mark Submitted Successfully" : "Mark distribution is completed.";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Obtained mark Details! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamObtainedDetailsMark(ExamObtainedMarkDetailsRowAction rowAction,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync(rowAction.ExamobtainedMarkId);
                if (examObtainedMark != null)
                {
                    List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels = JsonConvert.DeserializeObject
                               <List<ExamObtainedMarkDetailsViewModel>>(examObtainedMark.ObtainedMarkDetails);
                    ExamObtainedMarkDetailsViewModel examObtainedMarkDetailsViewModel = examObtainedMarkDetailsViewModels
                        .FirstOrDefault(x => x.ClassSubjectId == rowAction.ClassSubjectId);

                    var data = examObtainedMarkDetailsViewModel.ExaminerMarkDistribution.FirstOrDefault(x => x.ExaminerId == rowAction.ExaminerId);

                    if (data != null)
                    {
                        data.Status = rowAction.Status;
                        if (rowAction.Status == (byte)ExamObtainedMarkStatus.Submitted)
                        {
                            data.SubmittedBy = token.UserID;
                            data.SubmittedDate = DateTime.UtcNow;
                        }
                        examObtainedMark.ObtainedMarkDetails = JsonConvert.SerializeObject(examObtainedMarkDetailsViewModels);
                        await examObtainedMarkRepository.UpdateAsync(examObtainedMark);
                    }
                    //examObtainedMark.Status = model.Status;
                    //if (model.Status == (byte)ExamObtainedMarkStatus.Rejected)
                    //{
                    //    examObtainedMark.RejectReason = model.RejectReason;
                    //    examObtainedMark.RejectedBy = token.UserID;
                    //    examObtainedMark.RejectedDate = DateTime.Now;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Submitted)
                    //{
                    //    examObtainedMark.SubmittedDate = DateTime.UtcNow;
                    //    examObtainedMark.SubmittedBy = token.UserID;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Forwarded)
                    //{
                    //    examObtainedMark.ForwardedBy = token.UserID;
                    //    examObtainedMark.ForwardedDate = DateTime.Now;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Published)
                    //{
                    //    examObtainedMark.PublishedBy = token.UserID;
                    //    examObtainedMark.PublishedDate = DateTime.Now;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Cancelled)
                    //{
                    //    examObtainedMark.CanceledBy = token.UserID;
                    //    examObtainedMark.CanceledDate = DateTime.Now;
                    //}
                    //ExamObtainedMark result = await examObtainedMarkRepository.UpdateAsync(examObtainedMark);

                    //if (model.Status == (byte)ExamObtainedMarkStatus.Rejected)
                    //{
                    //    response.Message = "Exam Obtained Mark Rejected Successfully With ID: " + result.ExamObtainedMarkNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Cancelled)
                    //{
                    //    response.Message = "Exam Obtained Mark Cancelled Successfully With ID: " + result.ExamObtainedMarkNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Forwarded)
                    //{
                    //    response.Message = "Exam Obtained Mark Forwarded Successfully With ID: " + result.ExamObtainedMarkNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Submitted)
                    //{
                    //    response.Message = "Exam Obtained Mark Submitted Successfully With ID: " + result.ExamObtainedMarkNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                    //else if (model.Status == (byte)ExamObtainedMarkStatus.Published)
                    //{
                    //    response.Message = "Exam Obtained Mark Published Successfully With ID: " + result.ExamObtainedMarkNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
                //ExamObtainedMarkDetails examObtainedMarkDetails = await examObtainedMarkDetailsRepository.GetAsync(models[0].Id);
                //if (examObtainedMarkDetails != null)
                //{
                //    List<MarksObtainedDetails> obtainedDetails = new List<MarksObtainedDetails>();
                //    foreach (var model in models)
                //    {
                //        MarkDistribution markDistribution = JsonConvert.DeserializeObject<MarkDistribution>(model.MarksObtainedDetails);
                //        MarksObtainedDetails marksObtainedDetails = new MarksObtainedDetails
                //        {
                //            StudentId = model.StudentId,
                //            MarkDistribution = markDistribution,
                //            State = (byte)ExamResultState.Pass
                //        };
                //        obtainedDetails.Add(marksObtainedDetails);
                //    }
                //    examObtainedMarkDetails.MarksObtainedDetails = JsonConvert.SerializeObject(obtainedDetails);

                //    ExamObtainedMarkDetails result = await examObtainedMarkDetailsRepository.UpdateAsync(examObtainedMarkDetails);
                //    response.ResponseObj = result;
                //    response.Message = "Exam Obtained Mark Updated Successfully";
                //    response.StatusCode = (byte)StatusCode.Success;
                //}
                //else
                //{
                //    response.Message = "Not found any data";
                //    response.StatusCode = (byte)StatusCode.NotFound;
                //}
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Exam Setting Details Please try again...";
            }
            return response;
        }
        //public async Task<ResponseMessage> DeleteExamSetting(RequestMessage request, ResponseMessage response)
        //{
        //    try
        //    {
        //        long id = JsonConvert.DeserializeObject<long>(request.Content);
        //        if (id > 0)
        //        {
        //            ExamSetting examSetting = await examSettingRepository.GetExamSetting(id);
        //            if (examSetting != null)
        //            {
        //                await examSettingRepository.DeleteExamSetting(examSetting);
        //                response.Message = "Exam Setting Succesfully";
        //                response.StatusCode = (byte)StatusCode.Success;
        //                response.ResponseObj = examSetting;
        //            }
        //            else
        //            {
        //                response.Message = "Not found any Exam Setting";
        //                response.StatusCode = (byte)StatusCode.NotFound;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //       //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> SearchExamObtainedMark(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //long id = JsonConvert.DeserializeObject<long>(request.Content);
                //if (id > 0)
                //{
                //    ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetExamObtainedMark(id);
                //    if (examObtainedMark != null)
                //    {
                //        response.StatusCode = (byte)StatusCode.Success;
                //        response.ResponseObj = examObtainedMark;

                //    }
                //    else
                //    {
                //        response.Message = "Not found any data with id: " + id;
                //        response.StatusCode = (byte)StatusCode.NotFound;
                //    }
                //}
                //else
                //{
                //    List<ExamObtainedMark> examObtainedMarks = await examObtainedMarkRepository.GetExamObtainedMark()
                //.Where(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID).ToList();
                //    if (examObtainedMarks != null)
                //    {
                //        response.StatusCode = (byte)StatusCode.Success;
                //        response.ResponseObj = examObtainedMarks;
                //    }
                //    else
                //    {
                //        response.Message = "Not found any Exam Obtained Marks";
                //        response.StatusCode = (byte)StatusCode.NotFound;
                //    }
                //}
            }
            catch (Exception e)
            {
                // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        //public async Task<ResponseMessage> searchExamSettingForTable(ResponseMessage response, UserAuthorization token)
        //{
        //    try
        //    {
        //        List<ExamSetting> examSettings = await examSettingRepository.GetExamSettings()Where(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID).ToList();
        //        List<ExamSettingDetailsViewModel> examSettingDetailsViewModels = new List<ExamSettingDetailsViewModel>();

        //        if (examSettings != null)
        //        {
        //            foreach (ExamSetting examSetting in examSettings)
        //            {
        //                ExamSettingDetailsViewModel examSettingDetailsViewModel = new ExamSettingDetailsViewModel
        //                {
        //                    Id = examSetting.Id,
        //                    ExamName = await examNameRepository.GetExamName(examSetting.ExamNameId).Name,
        //                    ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(examSetting.ApplicableTypeId),
        //                    ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromDate),
        //                    ValidToDateString = Formater.FormatDateddMMyyyy(examSetting.ValidToDate),
        //                    Status = examSetting.Status,
        //                    ExamSettingNo = examSetting.ExamSettingNo
        //                };
        //                examSettingDetailsViewModels.Add(examSettingDetailsViewModel);
        //            }
        //        }
        //        if (examSettings != null)
        //        {
        //            response.ResponseObj = examSettingDetailsViewModels;
        //            response.StatusCode = (byte)StatusCode.Success;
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
        //public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        //{
        //    try
        //    {
        //        long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
        //        if (id > 0)
        //        {
        //            ExamSetting examSetting = await examSettingRepository.GetExamSetting(id);

        //            if (examSetting != null)
        //            {
        //                ExamSettingDetailsViewModel examSettingViewModel = new ExamSettingDetailsViewModel
        //                {
        //                    Id = examSetting.Id,
        //                    ExamSettingNo = examSetting.ExamSettingNo,
        //                    ExamName = await examNameRepository.GetExamName(examSetting.ExamNameId).Name,
        //                    ClassName = classNameDAL.GetClassName(examSetting.ClassNameId).Name,
        //                    ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(examSetting.ApplicableTypeId),
        //                    ValidFromDateString = Formater.FormatDateddMMyyyy(examSetting.ValidFromDate),
        //                    ValidToDateString = Formater.FormatDateddMMyyyy(examSetting.ValidToDate),
        //                    CreatedByName = userRepository.Get(Convert.ToInt64(examSetting.CreatedBy)).FullName,
        //                    CreatedDateString = examSetting.CreatedDate != null ? Formater.FormatDateddMMyyyy(examSetting.CreatedDate) : null,
        //                    UpdatedByName = examSetting.UpdatedBy != null ? userRepository.Get(examSetting.UpdatedBy).FullName : null,
        //                    UpdatedDateString = examSetting.UpdatedDate != null ? Formater.FormatDateddMMyyyy(examSetting.UpdatedDate) : null,
        //                    Status = examSetting.Status
        //                };
        //                List<ExamSettingDetailsViewModel> examSettingDetailsViewModels =
        //                   new List<ExamSettingDetailsViewModel>();
        //                List<ExamSettingDetails> examSettingDetails =
        //                    await examSettingDetailsRepository.GetAllExamSettingDetails()
        //                    .Where(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ExamSettingId == examSetting.Id).ToList();
        //                foreach (ExamSettingDetails item in examSettingDetails)
        //                {
        //                    ExamSettingDetailsViewModel examSettingDetailsViewModel = new ExamSettingDetailsViewModel
        //                    {
        //                        Id = item.ExamSettingId,
        //                        ClassSubjectName = await subjectRepository.GetSubject(item.ClassSubjectId).SubjectName,
        //                        //FullMarks = item.FullMarks,
        //                        //MarkDetails = item.MarkDetails,
        //                        Status = item.Status
        //                    };
        //                    examSettingDetailsViewModels.Add(examSettingDetailsViewModel);
        //                }
        //                examSettingViewModel.ExamSettingDetails = examSettingDetailsViewModels;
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
        public async Task<ResponseMessage> SearchExamObtainedMarkSubjectWise(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                dynamic keys = JsonConvert.DeserializeObject(requestObject.Content);
                ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync((long)keys.id);
                if (examObtainedMark != null)
                {
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    UserViewModel user = users.Find(x => x.Id == token.UserID);
                    Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                        x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                        x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);

                    List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels = JsonConvert.DeserializeObject
                        <List<ExamObtainedMarkDetailsViewModel>>(examObtainedMark.ObtainedMarkDetails);
                    ExamObtainedMarkDetailsViewModel examObtainedMarkDetailsViewModel = examObtainedMarkDetailsViewModels
                        .FirstOrDefault(x => x.ClassSubjectId == (long)keys.classSubjectId);
                    if (examObtainedMarkDetailsViewModel != null)
                    {
                        ReportingDataFromEducationViewModel educationData = await ApiHelper.ApiPostAsync<ReportingDataFromEducationViewModel>(keys.classSubjectId.Tostring(), "EducationCommonOperation/examObtainMarkData", accessToken);

                        ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examObtainedMark.ExamApplicableId);
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(examApplicable.ApplicableDetails);
                        ApplicableDetails applicableDetails1 = applicableDetails.Find(x => x.ClassSubjectId == examObtainedMarkDetailsViewModel.ClassSubjectId);
                        ExamineCommittee examineCommittee = await examineCommitteeRepository.FilterOneAsync(x =>
                            x.ObjApplicableExamId.Contains(examApplicable.Id));
                        if (examiner != null && examObtainedMark.Status < (byte)ExamObtainedMarkStatus.Submitted)
                        {
                            var data = examObtainedMarkDetailsViewModel.ExaminerMarkDistribution.FirstOrDefault(x => x.ExaminerId == examiner.Id);
                            if (data != null && data.StudentMarkDistribution != null)
                            {
                                List<ExaminerDetailsWithAction> list = new List<ExaminerDetailsWithAction>();
                                list.Add(new ExaminerDetailsWithAction
                                {
                                    Name = examiner.Name,
                                    ExaminerType = Formater.GetEnumValueDescription<ExaminerType>(data.ExaminerTypeId),
                                    //Mode = examiner.IsInternalExaminer ? "Internal" : "External",
                                    SavedByName = data.SavedBy > 0 ? users.Find(x => x.Id == data.SavedBy).FullName : null,
                                    SavedByDateSting = data.SavedBy > 0 ? Formater.FormatDateTimeddMMyyyyHHMMSSmm(data.SavedDate) : null,
                                    SubmittedByName = data.SubmittedBy > 0 ? users.Find(x => x.Id == data.SubmittedBy).FullName : null,
                                    SubmittedDateString = data.SubmittedBy > 0 ? Formater.FormatDateTimeddMMyyyyHHMMSSmm((DateTime)data.SubmittedDate) : null,
                                    StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(data.Status)
                                });
                                List<ExaminerMarkdistributionSubWiseViewModel> examObtainedMarksDetails =
                                    new List<ExaminerMarkdistributionSubWiseViewModel>();
                                foreach (StudentMarkDistribution markDistribution in data.StudentMarkDistribution)
                                {
                                    Student student = educationData.StudentList.Find(x => x.Id == markDistribution.StudentId);
                                    ExaminerMarkdistributionSubWiseViewModel examinerMarkdistribution =
                                        new ExaminerMarkdistributionSubWiseViewModel()
                                        {
                                            StudentNo = student.StudentNo,
                                            StudentName = student.StudentName,
                                            RollNo = student.ClassRoll
                                        };
                                    List<MarkDistributionWithExaminer> markDistributionWithExaminers = new List<MarkDistributionWithExaminer>();
                                    MarkDistributionWithExaminer markDistributionWith = new MarkDistributionWithExaminer
                                    {
                                        ExaminerTypeId = data.ExaminerTypeId
                                    };
                                    if (data.StudentMarkDistribution != null)
                                    {
                                        markDistributionWith.Marks =
                                            data.StudentMarkDistribution.Find(x => x.StudentId == student.Id).MarksObtainedDetails;
                                        markDistributionWithExaminers.Add(markDistributionWith);
                                    }
                                    examinerMarkdistribution.MarkDistribution = markDistributionWithExaminers;
                                    examObtainedMarksDetails.Add(examinerMarkdistribution);
                                }
                                response.ResponseObj = new { examObtainedMarksDetails, applicableDetails1.ExamScheduleAndMark.MarkDetails, examinerDetails = list };
                            }
                        }
                        else
                        {
                            List<ExaminerDetailsWithAction> list = new List<ExaminerDetailsWithAction>();
                            foreach (var item in examObtainedMarkDetailsViewModel.ExaminerMarkDistribution)
                            {
                                Examiner subjectExaminer = await examinerRepository.GetAsync(item.ExaminerId);
                                var examinerDetails = new ExaminerDetailsWithAction
                                {
                                    Name = subjectExaminer.Name,
                                    ExaminerType = Formater.GetEnumValueDescription<ExaminerType>(item.ExaminerTypeId),
                                    //Mode = subjectExaminer.IsInternalExaminer ? "Internal" : "External",
                                    ExaminerTypeId = item.ExaminerTypeId,
                                    SavedByName = item.SavedBy > 0 ? users.Find(x => x.Id == item.SavedBy).FullName : null,
                                    SavedByDateSting = item.SavedBy > 0 ? Formater.FormatDateTimeddMMyyyyHHMMSSmm(item.SavedDate) : null,
                                    SubmittedByName = item.SubmittedBy > 0 ? users.Find(x => x.Id == item.SubmittedBy).FullName : null,
                                    SubmittedDateString = item.SubmittedBy > 0 ? Formater.FormatDateTimeddMMyyyyHHMMSSmm((DateTime)item.SubmittedDate) : null,
                                    StatusName = Formater.GetEnumValueDescription<ExamObtainedMarkStatus>(item.Status)
                                };
                                list.Add(examinerDetails);
                            }
                            List<ExaminerMarkdistributionSubWiseViewModel> examObtainedMarksDetails =
                                new List<ExaminerMarkdistributionSubWiseViewModel>();
                            List<Student> students = educationData.StudentList.FindAll(x => x.ClassSettingId == examSetting.ClassSettingId);
                            foreach (Student student in students)
                            {
                                ExaminerMarkdistributionSubWiseViewModel examinerMarkdistribution =
                                    new ExaminerMarkdistributionSubWiseViewModel()
                                    {
                                        StudentNo = student.StudentNo,
                                        StudentName = student.StudentName,
                                        RollNo = student.ClassRoll
                                    };
                                List<MarkDistributionWithExaminer> markDistributionWithExaminers = new List<MarkDistributionWithExaminer>();
                                foreach (var exm in examObtainedMarkDetailsViewModel.ExaminerMarkDistribution)
                                {
                                    MarkDistributionWithExaminer markDistributionWith = new MarkDistributionWithExaminer
                                    {
                                        ExaminerTypeId = exm.ExaminerTypeId
                                    };
                                    if (exm.StudentMarkDistribution != null)
                                    {
                                        var mark = exm.StudentMarkDistribution.Find(x => x.StudentId == student.Id);
                                        if (mark != null)
                                            markDistributionWith.Marks = mark.MarksObtainedDetails;
                                        else
                                            markDistributionWith.Marks = new MarkDistribution();
                                        markDistributionWithExaminers.Add(markDistributionWith);
                                    }
                                }
                                examinerMarkdistribution.MarkDistribution = markDistributionWithExaminers.OrderBy(x => x.ExaminerTypeId).ToList();
                                examObtainedMarksDetails.Add(examinerMarkdistribution);
                            }
                            response.ResponseObj = new
                            {
                                examObtainedMarksDetails,
                                applicableDetails1.ExamScheduleAndMark.MarkDetails,
                                examinerDetails = list.OrderBy(x => x.ExaminerTypeId).ToList(),
                                subject = educationData.SubjectList
                            };
                        }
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
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                dynamic keys = JsonConvert.DeserializeObject(requestMessage.Content);
                ExamObtainedMark examObtainedMark = await examObtainedMarkRepository.GetAsync((long)keys.id);
                if (examObtainedMark != null)
                {
                    Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                        x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                        x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);

                    if (examiner != null || examObtainedMark.Status >= (byte)ExamObtainedMarkStatus.Submitted)
                    {
                        List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels = JsonConvert.DeserializeObject
                            <List<ExamObtainedMarkDetailsViewModel>>(examObtainedMark.ObtainedMarkDetails);
                        ExamObtainedMarkDetailsViewModel examObtainedMarkDetailsViewModel = examObtainedMarkDetailsViewModels
                            .FirstOrDefault(x => x.ClassSubjectId == (long)keys.classSubjectId);
                        if (examObtainedMarkDetailsViewModel != null)
                        {
                            var data = examObtainedMarkDetailsViewModel.ExaminerMarkDistribution
                                .FindAll(x => (examObtainedMark.Status < (byte)ExamObtainedMarkStatus.Submitted ? x.ExaminerId == examiner.Id : true));
                            if (data.Count > 0)
                            {
                                ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examObtainedMark.ExamApplicableId);
                                ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);

                                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                                if (examObtainedMarkDetailsViewModel.ExaminerMarkDistribution.Count == 3)
                                {
                                    (bool result, List<long> studentsId) = await CheckDistrbutedMakInterval(examObtainedMarkDetailsViewModel.ExaminerMarkDistribution,
                                        examObtainedMark.ExamApplicableId, (long)keys.classSubjectId, true);
                                    students = students.FindAll(x => studentsId.Contains(x.Id));
                                }
                                else
                                {
                                    students = students.FindAll(x => x.CampusId == examObtainedMark.CampusId && x.InstituteId == examObtainedMark.InstituteId &&
                                    x.ClassSettingId == examSetting.ClassSettingId && x.Status == (byte)StudentStatus.Student);
                                }
                                List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(examApplicable.ApplicableDetails);
                                ApplicableDetails applicableDetails1 = applicableDetails.Find(x => x.ClassSubjectId == examObtainedMarkDetailsViewModel.ClassSubjectId);
                                List<ExamObtainedMarkDetailsAddDataViewModel> examObtainedMarksDetails =
                                    new List<ExamObtainedMarkDetailsAddDataViewModel>();

                                foreach (Student student in students)
                                {
                                    ExamObtainedMarkDetailsAddDataViewModel examObtainedMarkDetailsAddDataViewModel =
                                        new ExamObtainedMarkDetailsAddDataViewModel()
                                        {
                                            ExamApplicableId = examApplicable.Id,
                                            StudentId = student.Id,
                                            StudentNo = student.StudentNo,
                                            StudentName = student.StudentName,
                                            RollNo = student.ClassRoll
                                        };
                                    foreach (var item in data)
                                    {
                                        StudentMarkDistribution marks = item.StudentMarkDistribution != null
                                            && item.StudentMarkDistribution.Count > 0 ?
                                            item.StudentMarkDistribution.Find(x => x.StudentId == student.Id) : null;
                                        MarkAndExaminer markAndExaminer = new MarkAndExaminer
                                        {
                                            ExaminerId = item.ExaminerId,
                                            ExaminerTypeName = Formater.GetEnumValueDescription<ExaminerType>(item.ExaminerTypeId)
                                        };
                                        if (marks != null)
                                        {
                                            markAndExaminer.MarkDistribution = marks.MarksObtainedDetails;
                                        }
                                        else
                                        {
                                            markAndExaminer.MarkDistribution = new MarkDistribution();
                                        }
                                        examObtainedMarkDetailsAddDataViewModel.MarkAndExaminers.Add(markAndExaminer);
                                    }
                                    examObtainedMarksDetails.Add(examObtainedMarkDetailsAddDataViewModel);
                                }
                                ClassSubjectViewModel classSubject = await ApiHelper.ApiPostAsync<ClassSubjectViewModel>(examObtainedMarkDetailsViewModel.ClassSubjectId.ToString(), "ClassSubject/search", accessToken);
                                response.ResponseObj = new
                                {
                                    examObtainedMarksDetails = examObtainedMarksDetails,
                                    markDistribution = applicableDetails1.ExamScheduleAndMark.MarkDetails,
                                    status = data.FirstOrDefault().Status,
                                    subjectName = classSubject.SubjectName
                                };
                            }
                        }
                    }

                }
                //if (examApplicable != null && DataController.IsReturnable(examApplicable, token))
                //{

                //    //MarkDistribution markDistribution = JsonConvert.DeserializeObject<MarkDistribution>
                //    //    (examApplicable.MarkDetails);
                //    ExamObtainedMarkDetails examObtainedMarkDetails = await examObtainedMarkDetailsRepository.FilterOneAsync(
                //        x => x.ExamApplicableId == examApplicable.Id);
                //    List<MarksObtainedDetails> obtainedDetails = new List<MarksObtainedDetails>();
                //    if (examObtainedMarkDetails != null)
                //    {
                //        obtainedDetails = JsonConvert.DeserializeObject<List<MarksObtainedDetails>>
                //        (examObtainedMarkDetails.MarksObtainedDetails);
                //    } 


                //    response.ResponseObj = new
                //    {
                //        examObtainedMarksDetails = examObtainedMarksDetails,
                //        markDistribution = markDistribution
                //    };
                //}
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public bool CheckIfAllExaminerDistributeMarks(List<ExaminerMarkDistribution> examinerMarkDistributions)
        {
            var notAssignedMark = examinerMarkDistributions.FirstOrDefault(x => x.StudentMarkDistribution == null);
            if (notAssignedMark != null)
                return false;
            else
            {
                var notSubmittedData = examinerMarkDistributions.FirstOrDefault(x => x.Status == 0 || x.Status == (byte)ExamObtainedMarkStatus.Saved);
                if (notSubmittedData != null)
                    return false;
            }
            return true;
        }
        public bool CheckIfAllSubjectsAreSubmitted(List<ExamObtainedMarkDetailsViewModel> examinerMarkDistributions)
        {

            var notSubmittedSubject = examinerMarkDistributions.FirstOrDefault(x => x.Status == 0
            || x.Status == (byte)ExamObtainedMarkStatus.Saved || x.Status == (byte)ExamObtainedMarkStatus.Interval
            || x.Status == (byte)ExamObtainedMarkStatus.Drafted);
            if (notSubmittedSubject != null)
                return false;
            return true;
        }
        public async Task<(bool, List<long>)> CheckDistrbutedMakInterval(List<ExaminerMarkDistribution> examinerMarkDistributions,
            long examApplicableId, long classSubjectId, bool needStudentId)
        {
            List<long> listStudentId = new List<long>();
            foreach (var markDistribution in examinerMarkDistributions[0].StudentMarkDistribution)
            {
                List<ObtainedMarkInterval> obtainedMarkIntervals = new List<ObtainedMarkInterval>();
                long studentId = 0;
                int count = 0;
                foreach (var item in examinerMarkDistributions)
                {
                    count++;
                    if (count == 3)
                        break;
                    decimal mark = 0;
                    ObtainedMarkInterval obtainedMarkInterval = new ObtainedMarkInterval();
                    obtainedMarkInterval.ExaminerTypeId = item.ExaminerTypeId;
                    studentId = markDistribution.StudentId;
                    var student = item.StudentMarkDistribution.Find(x => x.StudentId == markDistribution.StudentId);
                    if (student.MarksObtainedDetails.InCourse != null && student.MarksObtainedDetails.InCourse > 0)
                        mark += (decimal)student.MarksObtainedDetails.InCourse;
                    if (student.MarksObtainedDetails.Mcq != null && student.MarksObtainedDetails.Mcq > 0)
                        mark += (decimal)student.MarksObtainedDetails.Mcq;
                    if (student.MarksObtainedDetails.Tutorial != null && student.MarksObtainedDetails.Tutorial > 0)
                        mark += (decimal)student.MarksObtainedDetails.Tutorial;
                    if (student.MarksObtainedDetails.Viva != null && student.MarksObtainedDetails.Viva > 0)
                        mark += (decimal)student.MarksObtainedDetails.Viva;
                    if (student.MarksObtainedDetails.Written != null && student.MarksObtainedDetails.Written > 0)
                        mark += (decimal)student.MarksObtainedDetails.Written;
                    obtainedMarkInterval.FullMark = mark;
                    obtainedMarkIntervals.Add(obtainedMarkInterval);
                }
                if (obtainedMarkIntervals.Count == 2 && (count != 3 || needStudentId))
                {
                    decimal examinerMarkDifference = 0;
                    if (obtainedMarkIntervals[0].FullMark > obtainedMarkIntervals[1].FullMark)
                        examinerMarkDifference = obtainedMarkIntervals[0].FullMark - obtainedMarkIntervals[1].FullMark;
                    else
                        examinerMarkDifference = obtainedMarkIntervals[1].FullMark - obtainedMarkIntervals[0].FullMark;
                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examApplicableId);
                    ApplicableDetails applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(
                        examApplicable.ApplicableDetails).FirstOrDefault(x => x.ClassSubjectId == classSubjectId);
                    decimal totalExamMark = applicableDetails.FullMark;
                    decimal twentyPercentOfTotalMark = (totalExamMark * 20) / 100;

                    if (examinerMarkDifference >= twentyPercentOfTotalMark)
                    {
                        if (needStudentId)
                            listStudentId.Add(studentId);
                        else
                            return (false, listStudentId);
                    }
                }
            }
            return (true, listStudentId);
        }
    }
}
