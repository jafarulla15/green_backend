using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Fee.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Fee.BLL
{
    public class FeePayableBLL
    {
        private readonly IRepository<FeeSetting> feeSettingRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<Fees> feeRepository;
        List<FeePayable> addAbleFeePayables = new List<FeePayable>();
        AuditLog auditLog = new AuditLog();
        public FeePayableBLL(IRepository<FeeSetting> feeSettingRepository, IRepository<FeePayable> feePayableRepository,
            IRepository<Fees> feeRepository)
        {
            this.feeSettingRepository = feeSettingRepository;
            this.feePayableRepository = feePayableRepository;
            this.feeRepository = feeRepository;
        }
        public async Task<ResponseMessage> SearchFeePaybleForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FeePayable> feePayables, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<FeePayable>("ApplicableFor", request.Content, token);
                List<FeePayableDetailsViewModel> feePayableDetailsViewModels = new List<FeePayableDetailsViewModel>();

                if (feePayables.Count > 0)
                {
                    long[] key = { 1, 2 };
                    foreach (FeePayable feePayable in feePayables)
                    {
                        Student student = await ApiHelper.ApiPostAsync<Student>(feePayable.StudentId.ToString(), "Student/search", accessToken);

                        //Student student = await studentRepository.GetAsync(feePayable.StudentId);
                        FeePayableDetailsViewModel feePayableDetailsViewModel = new FeePayableDetailsViewModel
                        {
                            Id = feePayable.Id,
                            PayableFeeNo = feePayable.FeePayableNo,
                            StudentNo = student.StudentNo,
                            StudentName = student.StudentName,
                            FeeAmount = feePayable.FeeAmount,
                            FeeName = feeRepository.Get(feePayable.FeeId).FeeName,
                            ApplicableDate = feePayable.ApplicableFor,
                            AppliedDate = feePayable.AppliedDate,
                            ApplicableDateString = Formater.FormatDateddMMyyyy(feePayable.ApplicableFor),
                            AppliedDateString = Formater.FormatDateddMMyyyy(feePayable.AppliedDate),
                            ApplicableTypeName = Enum.GetName(typeof(ApplicableType), feePayable.ApplicableTypeId),
                            InstituteId = feePayable.InstituteId,
                            CampusId = feePayable.CampusId,
                            Status = feePayable.Status,
                            StatusName = Formater.GetEnumValueDescription<FeePaybleStatus>(feePayable.Status)
                        };
                        feePayableDetailsViewModels.Add(feePayableDetailsViewModel);
                    }
                    if (feePayableDetailsViewModels.Count > 0)
                    {
                        response.ResponseObj = new { data = feePayableDetailsViewModels, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Fee Payble";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CreateFeePayable(UserAuthorization token, ResponseMessage response,
            HttpRequest httpRequest, string accessToken)
        {
            try
            {
                List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);

                AcademicYear academicYear = academicYears.Find(x => x.StartDate.Date <= DateTime.UtcNow.Date && x.EndDate.Date >= DateTime.UtcNow.Date);
                List<FeeSetting> validFeeSettings = await feeSettingRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                            ((x.ValidFromDate <= DateTime.UtcNow && x.ValidToDate >= DateTime.UtcNow) ||
                            (x.ValidFromDate <= DateTime.UtcNow && x.ValidToDate == null))
                            && x.Status == (byte)FeeSettingStatus.Approved);
                long[] key = { 1, 2, 3 };
                foreach (FeeSetting validFeeSetting in validFeeSettings)
                {
                    if (key.ToList().Contains(validFeeSetting.FeeId))
                    {
                        continue;
                    }
                    else
                    {
                        byte applicableTypeId = (byte)validFeeSetting.ApplicableTypeId;
                        List<long> classesID = validFeeSetting.ObjClassSettingsId;
                        long[] notApplicableStudents = validFeeSetting.NotApplicableForWhom != null ?
                            JsonConvert.DeserializeObject<long[]>(validFeeSetting.NotApplicableForWhom) : new long[0];

                        List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                        students = students.FindAll(x => !notApplicableStudents.Contains(x.Id)
                        && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && classesID.Contains(x.ClassSettingId)
                        && x.Status == (byte)StudentStatus.Student);
                        // List<Student> students = await studentRepository.FilterListAsync(x => !notApplicableStudents.Contains(x.Id)
                        // && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && classesID.Contains(x.ClassSettingId)
                        // && x.ObjActionHistory.StudentDate <= validFeeSetting.ValidFromDate && x.Status == (byte)StudentStatus.Student);
                        //List<Student> terminateStudents = await studentRepository.FilterListAsync(x => !notApplicableStudents.Contains(x.Id)
                        // && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && classesID.Contains(x.ClassSettingId)
                        // && x.Status != (byte)StudentStatus.Student && x.ObjActionHistory.StudentDate >= validFeeSetting.ValidFromDate &&
                        // x.ObjActionHistory.TerminatedDate < validFeeSetting.ValidToDate);
                        //students.AddRange(terminateStudents);
                        if (students.Any())
                        {
                            foreach (Student student in students)
                            {
                                //List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(x => x.FeeId == validFeeSetting.FeeId &&
                                //               x.StudentId == student.Id && x.ApplicableTypeId == applicableTypeId);
                                List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(x => x.FeeId == validFeeSetting.FeeId &&
                                                x.StudentId == student.Id && x.ApplicableTypeId == applicableTypeId && x.ApplicableFor >= academicYear.StartDate && x.FeeId == validFeeSetting.FeeId);
                                DateTime dateTime = new DateTime();
                                //DateTime studentDate = (DateTime)AppHelper.GetStudentDate(student);
                                DateTime studentDate = student.LatestStudentDate;
                                if (studentDate.Date > validFeeSetting.ValidFromDate.Date)
                                    dateTime = studentDate;
                                else
                                    dateTime = validFeeSetting.ValidFromDate;
                                List<DateTime> dateTimes = new List<DateTime>();
                                if (applicableTypeId == (byte)ApplicableType.AcademicYearly)
                                    dateTimes = await GetAcademicYearlyCount(academicYear, student.Id, key, validFeeSetting.Id);
                                else
                                    dateTimes = ApplicableDateCounter.GetDateTimes(applicableTypeId, dateTime, validFeeSetting.ApplicableForDate);

                                decimal amount = (dateTimes.Count() * validFeeSetting.FeeAmount) - feePayables.Sum(x => x.FeeAmount);
                                if (feePayables.Count() < dateTimes.Count)
                                {
                                    for (int i = feePayables.Count(); i < dateTimes.Count; i++)
                                    {
                                        addAbleFeePayables.Add(await AssignDataIntoFeePayable(student, validFeeSetting,
                                            token, dateTimes[i], validFeeSetting.FeeAmount, accessToken));
                                    }
                                }
                                else if (amount > 0)
                                {
                                    addAbleFeePayables.Add(await AssignDataIntoFeePayable(student, validFeeSetting,
                                        token, DateTime.UtcNow, amount, accessToken));
                                }
                            }
                        }
                    }
                }
                List<FeePayable> result = new List<FeePayable>();
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    if (addAbleFeePayables.Count > 0)
                    {
                        result = await feePayableRepository.AddRangeAsync(addAbleFeePayables);
                        if (result.Count > 0)
                        {
                            transaction.Complete();
                            auditLog.Action = $"Fee Payable:{ addAbleFeePayables.Count} record Generated";
                            auditLog.Result = "Success";
                            response.Message = $"{addAbleFeePayables.Count} Fee payable generated successfully";
                        }
                    }
                    else
                    {
                        transaction.Complete();
                        response.Message = $"No Fee payable generated";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                if (result.Count > 0)
                {
                    //foreach (var item in result)
                    //{
                    //    Student student = await studentRepository.GetAsync(item.StudentId);
                    //    Campus campus = await campusesRepository.GetAsync(item.CampusId);
                    //    Institute institute = await instituteRepository.GetAsync(item.InstituteId);
                    //    Fees fee = await feeRepository.GetAsync(item.FeeId);
                    //    string paybleDetails = $"have to pay TK {item.FeeAmount} as {fee.FeeName} for {Formater.GetMonthName(item.ApplicableFor)}-" +
                    //        $"{item.ApplicableFor.Year}. Please pay within due time.\n-{institute.InstituteName}";

                    //    //await studentsBLL.SendMessage(12, student, token, paybleDetails);
                    //}
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<List<DateTime>> GetAcademicYearlyCount(AcademicYear academicYear, long studentId, long[] feesId,
            long feeSettingId)
        {
            List<DateTime> dateTimes = new List<DateTime>();
            if (academicYear != null)
            {
                FeePayable feePayable = await feePayableRepository.FilterOneAsync(x => x.ApplicableTypeId == (byte)ApplicableType.AcademicYearly
                    && x.StudentId == studentId && !feesId.Contains(x.FeeId) && x.ApplicableFor.Date == academicYear.StartDate.Date
                    && feeSettingId == x.FeeSettingId);
                if (feePayable == null)
                {
                    dateTimes.Add(academicYear.StartDate);
                }
            }
            return dateTimes;
        }
        private async Task<FeePayable> AssignDataIntoFeePayable(Student student, FeeSetting validFeeSetting,
            UserAuthorization token, DateTime applicableDate, decimal amount, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = new CodeAndId();
                if (addAbleFeePayables.Count == 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>(await feePayableRepository.GetAsync(),
                        student.CampusId > 0 ? student.CampusId : token.CampusID, student.InstituteId > 0 ? student.InstituteId : token.InstituteID, accessToken);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>(addAbleFeePayables, student.CampusId,
                        student.InstituteId, accessToken);
                }
                FeePayable feePayable = new FeePayable
                {
                    Id = codeAndId.Id + 1,
                    StudentId = student.Id,
                    CampusId = token.CampusID,
                    ApplicableFor = applicableDate,
                    AppliedDate = DateTime.UtcNow,
                    FeeId = validFeeSetting.FeeId,
                    FeeAmount = amount,
                    FeeSettingId = validFeeSetting.Id,
                    InstituteId = token.InstituteID,
                    FeePayableNo = codeAndId.No,
                    Status = (byte)FeePaybleStatus.Active,
                    ApplicableTypeId = validFeeSetting.ApplicableTypeId
                };
                return feePayable;
            }
            catch (Exception ex)
            {

            }
            return null;
        }
    }
}
