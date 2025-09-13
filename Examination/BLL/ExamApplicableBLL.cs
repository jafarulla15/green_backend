using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Examination.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Examination.BLL
{
    public class ExamApplicableBLL
    {
        List<ExamApplicable> newExamsApplicables = new List<ExamApplicable>();
        AcademicYear academicYear = null;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<ExamSettingDetails> examSettingDetailsRepository;

        public ExamApplicableBLL(IRepository<ExamSetting> examSettingRepository, IRepository<ExamApplicable> examApplicableRepository,
            IRepository<ExamName> examNameRepository, IRepository<ExamSettingDetails> examSettingDetailsRepository)
        {
            this.examSettingRepository = examSettingRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examNameRepository = examNameRepository;
            this.examSettingDetailsRepository = examSettingDetailsRepository;
        }
        public async Task<ResponseMessage> CreateExamsApplicable(UserAuthorization token, ResponseMessage response, string accessToken)
        {
            try
            {
                academicYear = await DataController.GetCampusDataIfHasElseInstituteData<AcademicYear>(x =>
                x.StartDate.Date <= DateTime.UtcNow.Date && x.EndDate.Date >= DateTime.UtcNow.Date, token);
                if (academicYear != null)
                {
                    IEnumerable<ExamSetting> examSettings = await examSettingRepository.FilterListAsync
                        (x => ((x.CampusId == token.CampusID && x.InstituteId == token.InstituteID) || (x.CampusId == 0 && x.InstituteId == token.InstituteID))
                        && x.ValidFromAcademicYear.Date <= DateTime.UtcNow.Date && x.ValidToAcademicYear.Date >= DateTime.UtcNow.Date
                        && x.Status == (byte)ExamSettingStatus.Approved);

                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        foreach (ExamSetting examSetting in examSettings)
                        {
                            byte applicableType = examSetting.ApplicableTypeId;
                            if (applicableType == (byte)ExamApplicableType.InSpecificMonth)
                            {
                                List<ExamApplicableCount> examCounts = await GetSpecificMonthCount(examSetting);
                                foreach (ExamApplicableCount examApplicableCount in examCounts)
                                {
                                    await InsertIntoExamApplicable(examSetting, examApplicableCount.ApplicableDate, token, accessToken);
                                }
                            }
                            else
                            {
                                DateTime startDate = await GetDateToExamCount(examSetting, applicableType);
                                List<ExamApplicableCount> examCounts = GetExamApplicableCount(startDate, applicableType);
                                foreach (ExamApplicableCount examCount in examCounts)
                                {
                                    await InsertIntoExamApplicable(examSetting, examCount.ApplicableDate, token, accessToken);
                                }
                            }

                            //IEnumerable<ExamSettingDetails> lstExamSettingDetails = await examSettingDetailsRepository.FilterListAsync
                            //    (x => x.ExamSettingId == examSetting.Id);
                            //foreach (ExamSettingDetails examSettingDetails in lstExamSettingDetails)
                            //{
                            //    if (applicableType == (byte)ExamApplicableType.InSpecificMonth)
                            //    {
                            //        List<ExamApplicableCount> examCounts = await GetSpecificMonthCount(examSetting);
                            //        foreach(ExamApplicableCount examApplicableCount in examCounts)
                            //        {
                            //            await InsertIntoExamApplicable(examSetting, examSettingDetails, examApplicableCount.ApplicableDate);
                            //        }
                            //    }
                            //    else
                            //    {
                            //        DateTime startDate = await GetDateToExamCount(examSettingDetails, examSetting, applicableType);
                            //        List<ExamApplicableCount> examCounts = GetExamApplicableCount(startDate, applicableType, examSetting);
                            //        foreach (ExamApplicableCount examCount in examCounts)
                            //        {
                            //            await InsertIntoExamApplicable(examSetting, examSettingDetails, examCount.ApplicableDate);
                            //        }
                            //    }
                            //}
                        }
                        if (newExamsApplicables.Count > 0)
                        {
                            await examApplicableRepository.AddRangeAsync(newExamsApplicables);
                            response.Message = newExamsApplicables.Count + " Exam applicable generate successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.Message = "Exam applicable is already generated";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                        transaction.Complete();
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any academic year to create exam applicable";
                }
            }
            catch (Exception e)
            {
                await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<DateTime> GetDateToExamCount(ExamSetting examSetting, byte applicableId)
        {
            List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync
                    (x => x.InstituteId == examSetting.InstituteId && x.CampusId == examSetting.CampusId
                    && x.ExamSettingId == examSetting.Id);
            DateTime returnDate = academicYear.StartDate;
            if (examApplicables.Count > 0)
            {
                ExamApplicable examApplicable = examApplicables.OrderBy(x => x.ApplicableFor).LastOrDefault();
                if (examApplicable.AcademicYearId == academicYear.Id)
                {
                    if (applicableId == (byte)ExamApplicableType.Monthly)
                    {
                        return examApplicable.ApplicableFor.AddMonths(1);
                    }
                    else if (applicableId == (byte)ExamApplicableType.Daily)
                    {
                        return examApplicable.ApplicableFor.AddDays(1);
                    }
                    else if (applicableId == (byte)ExamApplicableType.Weekly)
                    {
                        return examApplicable.ApplicableFor.AddDays(7);
                    }
                }
            }
            return returnDate;
        }
        public List<ExamApplicableCount> GetExamApplicableCount(DateTime countFormDate, byte applicableType)
        {
            List<ExamApplicableCount> examCounts = new List<ExamApplicableCount>();
            DateTime todaysDate = academicYear.EndDate;
            DateTime countingDate = countFormDate;
            while (countingDate.Date <= todaysDate.Date)
            {
                (DateTime firstDay, DateTime lastDay) = ApplicableDateCounter.GetExamApplicableStartToEndDate(applicableType, countingDate);
                if (lastDay <= todaysDate)
                {
                    if (applicableType == (byte)ExamApplicableType.Monthly)
                    {
                        examCounts.Add(new ExamApplicableCount
                        {
                            ApplicableDate = new DateTime(lastDay.Year, lastDay.Month, 1)
                        });
                    }
                    else
                    {
                        examCounts.Add(new ExamApplicableCount
                        {
                            ApplicableDate = lastDay
                        });
                    }
                }
                countingDate = lastDay.AddDays(1);
            }
            return examCounts;
        }
        //public async Task<ExamApplicableCount> GetSpecificMonthCount(ExamSetting examSetting)
        //{
        //    ExamApplicable examApplicable = await examApplicableRepository.FilterOneAsync
        //            (x => x.InstituteId == examSetting.InstituteId && x.CampusId == examSetting.CampusId
        //            && x.ExamSettingId == examSetting.Id && x.AcademicYearId == academicYear.Id);
        //    ExamApplicableCount examApplicableCount = null;
        //    if (examApplicable == null)
        //    {
        //        DateTime applicableMonthDate = new DateTime(academicYear.StartDate.Year, (byte)examSetting.ApplicableMonthId, 1);
        //        if (academicYear.StartDate < applicableMonthDate)
        //        {
        //            examApplicableCount = new ExamApplicableCount
        //            {
        //                ApplicableDate = applicableMonthDate
        //            };
        //        }
        //    }
        //    return examApplicableCount;
        //}
        public async Task<List<ExamApplicableCount>> GetSpecificMonthCount(ExamSetting examSetting)
        {
            List<ExamApplicableCount> examApplicableCounts = new List<ExamApplicableCount>();
            ExamApplicable examApplicable = await examApplicableRepository.FilterOneAsync
                     (x => x.InstituteId == examSetting.InstituteId && x.CampusId == examSetting.CampusId
                     && x.ExamSettingId == examSetting.Id && x.AcademicYearId == academicYear.Id);
            if (examApplicable == null)
            {
                DateTime academicYearStartDate = academicYear.StartDate;
                DateTime academicYearEndDate = academicYear.EndDate;
                while (academicYearStartDate <= academicYearEndDate)
                {
                    if (academicYearStartDate.Month == examSetting.ApplicableMonthId)
                    {
                        ExamApplicableCount examApplicableCount = new ExamApplicableCount
                        {
                            ApplicableDate = new DateTime(academicYearStartDate.Year, (int)examSetting.ApplicableMonthId, 1)
                        };
                        examApplicableCounts.Add(examApplicableCount);
                    }
                    academicYearStartDate = academicYearStartDate.AddMonths(1);
                }
            }
            return examApplicableCounts;
        }
        private async Task<bool> InsertIntoExamApplicable(ExamSetting examSetting, DateTime applicableDate, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = null;
                if (newExamsApplicables.Count > 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamApplicable>(newExamsApplicables,
                        examSetting.CampusId, examSetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamApplicable>(
                        await examApplicableRepository.GetAsync().ConfigureAwait(false), examSetting.CampusId,
                        examSetting.InstituteId, accessToken).ConfigureAwait(false);
                }
                ExamApplicable examsApplicable = new ExamApplicable
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = examSetting.InstituteId,
                    CampusId = examSetting.CampusId,
                    AcademicYearId = academicYear.Id,
                    ExamSettingId = examSetting.Id,
                    ExamApplicableNo = codeAndId.No,
                    Status = (byte)Status.Active,
                    ApplicableFor = applicableDate,
                    AppliedDate = DateTime.UtcNow
                };
                List<ExamSettingDetails> lstExamSettingDetails = await examSettingDetailsRepository.FilterListAsync
                                (x => x.ExamSettingId == examSetting.Id);
                List<ApplicableDetails> applicableDetails = new List<ApplicableDetails>();
                foreach (var item in lstExamSettingDetails)
                {
                    ApplicableDetails details = new ApplicableDetails
                    {
                        ClassSubjectId = item.ClassSubjectId,
                        FullMark = item.FullMark,
                        ExamScheduleAndMark = item.ObjExamScheduleAndMark
                    };
                    applicableDetails.Add(details);
                }
                examsApplicable.ApplicableDetails = JsonConvert.SerializeObject(applicableDetails);
                newExamsApplicables.Add(examsApplicable);
                return true;
            }
            catch (Exception ex)
            {
                await ExceptionLogger.LogExceptionAsync(ex, token, new ResponseMessage());
            }
            return false;
        }
        public async Task<ResponseMessage> SearchExamApplicable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(id);
                    if (examApplicable != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examApplicable;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamApplicable> examApplicables = await DataController.GetDataList<ExamApplicable>(token);
                    if (examApplicables.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examApplicables;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Applicable";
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
        public async Task<ResponseMessage> SearchExamApplicableToPublish(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                //if (id > 0 && token.UserTypes.Count > 0)
                //{
                //    ExamObtainedMark model = await examObtainedMarkRepository.GetAsync(id);
                //    if (model != null && DataController.IsReturnable(model, token))
                //    {
                //        ClassSubject classSubject = await classSubjectRepository.GetAsync(model.ClassSubjectId);
                //        ClassSetting classSetting = await classSettingRepository.GetAsync(model.ClassSettingId);
                //        ExamObtainedMarkTableDataViewModel examObtainedMarkTableDataViewModel = new ExamObtainedMarkTableDataViewModel
                //        {
                //            Id = model.Id,
                //            AcademicYearName = academicYearRepository.Get(model.AcademicYearId).YearName,
                //            ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                //            ClassSubjectName = subjectRepository.Get(classSubject.SubjectId).SubjectName,
                //            ExamName = examNameRepository.Get(model.ExamNameId).Name,
                //            ExamObtainedNo = model.ExamObtainedMarkNo
                //        };
                //        //List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync
                //        //    (x => x.AcademicYearId == model.AcademicYearId && x.ClassSettingId == model.ClassSettingId
                //        //    && x.ClassSubjectId == model.ClassSubjectId && x.ExamNameId == model.ExamNameId);
                //        //ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicables.FirstOrDefault().ExamSettingId);
                //        //examObtainedMarkTableDataViewModel.ExamApplicableName = Formater.GetEnumValueDescription<ExamApplicableType>
                //        //    (examSetting.ApplicableTypeId);
                //        //if (examApplicables.Count > 0)
                //        //{
                //        //    List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                //        //    foreach (ExamApplicable examApplicable in examApplicables)
                //        //    {
                //        //        ExamObtainedMarkDetails examObtainedMarkDetails = await examObtainedMarkDetailsRepository
                //        //            .FilterOneAsync(x => x.ExamApplicableId == examApplicable.Id);
                //        //        ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                //        //        {
                //        //            Id = examApplicable.Id,
                //        //            Name = examApplicable.ExamApplicableNo + " - " +
                //        //            Formater.FormatDateddMMyyyy(examApplicable.ApplicableDate) + " - "
                //        //            + Formater.GetDayShortName((DateTime)examApplicable.ApplicableDate),
                //        //            ExamApplicableNo = examApplicable.ExamApplicableNo,
                //        //            ApplicableDateString = Formater.FormatDateddMMyyyy(examApplicable.ApplicableDate),
                //        //            ApplicableMonthName = Formater.GetMonthName(examApplicable.ApplicableDate) + "-" + examApplicable.ApplicableDate.Year,
                //        //            StatusName = examObtainedMarkDetails != null ? "Complete" : "Incomplete"
                //        //        };
                //        //        examApplicableDetails.Add(examApplicableDetailsViewModel);
                //        //    }
                //        //    response.ResponseObj = new
                //        //    {
                //        //        examApplicable = examApplicableDetails,
                //        //        examObtainedMark = examObtainedMarkTableDataViewModel
                //        //    };
                //        //    response.StatusCode = (byte)StatusCode.Success;
                //        //}
                //    }
                //    else
                //    {
                //        response.StatusCode = (byte)StatusCode.NotFound;
                //        response.Message = "Not found any Exam applicable";
                //    }
                //}
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchExamApplicabeForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamApplicable> examApplicables, List<AcademicYear> academicYears, long selectedAcademicYear) =
                    await DataController.GetFilteredDataWithAcademicYears<ExamApplicable>(request, token, accessToken);

                List<ExamApplicableDetailsViewModel> examApplicableDetailsViewModels = new List<ExamApplicableDetailsViewModel>();
                if (examApplicables.Count > 0)
                {
                    List<AcademicYear> acaYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                    List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                    foreach (ExamApplicable examApplicable in examApplicables)
                    {
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        ClassSettingDetailsViewModel classDetails = classSettingDetails.Find(x => x.Id == examSetting.ClassSettingId);
                        ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                        {
                            Id = examApplicable.Id,
                            ExamApplicableNo = examApplicable.ExamApplicableNo,
                            ClassName = classDetails.ClassName + " " + classDetails.ClassKey,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            AcademicYearName = acaYears.Find(x => x.Id == examApplicable.AcademicYearId).YearName,
                            InstituteId = examApplicable.InstituteId,
                            CampusId = examApplicable.CampusId,
                            Status = examApplicable.Status,
                            ApplicableTypeName = AppHelper.GetExamApplicableTypeName(examApplicable.ApplicableFor, examSetting),
                            NumberOfSubject = JsonConvert.DeserializeObject<List<ApplicableDetails>>(examApplicable.ApplicableDetails).Count,
                            StatusName = Formater.GetEnumValueDescription<Status>(examApplicable.Status),
                        };
                        examApplicableDetailsViewModels.Add(examApplicableDetailsViewModel);
                    }
                    response.ResponseObj = new { tableData = examApplicableDetailsViewModels, academicYears, selectedAcademicYear };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Applicable Exam";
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
                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(id);

                    if (examApplicable != null)
                    {
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                        {
                            Id = examApplicable.Id,
                            ExamApplicableNo = examApplicable.ExamApplicableNo,
                            ClassName = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName,
                            ApplicableTypeName = Enum.GetName(typeof(ExamApplicableType), examSettingRepository.Get(examApplicable.ExamSettingId).ApplicableTypeId),
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            AcademicYearName = academicYear.YearName,
                            StatusName = Formater.GetEnumValueDescription<Status>(examApplicable.Status),
                        };
                        List<MarkDistributionViewModel> markDistributionViewModels = new List<MarkDistributionViewModel>();
                        List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(examApplicable.ApplicableDetails);                        
                        foreach (ApplicableDetails item in applicableDetails)
                        {
                            ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ClassSubjectId);
                            MarkDistributionViewModel markDistributionViewModel = new MarkDistributionViewModel
                            {
                                SubjectNo = classSubject.ClassSubjectNo,
                                SubjectName = classSubject.SubjectName,
                                SubjectCode = classSubject.SubjectCode,
                            };
                            //MarkDistribution distribution = JsonConvert.DeserializeObject<MarkDistribution>(item.MarkDetails);
                            //MarkDistribution markDistribution = new MarkDistribution()
                            //{
                            //    Written = distribution.Written,
                            //    Mcq = distribution.Mcq,
                            //    Tutorial = distribution.Tutorial,
                            //    InCourse = distribution.InCourse,
                            //    Viva = distribution.Viva
                            //};
                            //markDistributionViewModel.MarkDistributions = markDistribution;
                        }
                        examApplicableDetailsViewModel.MarkDistributionDetails = markDistributionViewModels;
                        response.ResponseObj = examApplicableDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Applicable";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
    public class ExamApplicableCount
    {
        public DateTime ApplicableDate { get; set; }
    }
}
