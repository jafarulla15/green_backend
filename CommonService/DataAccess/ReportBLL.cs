//using Common.EntityModels;
//using Common.Models;
//using Common.Repository;
//using Common.ViewModels;
//using Microsoft.AspNetCore.Hosting;
//using Newtonsoft.Json;
//using System;
//using System.Threading.Tasks;

//namespace CommonBLL
//{
//    public class ReportBLL
//    {
//        private readonly IRepository<ReportTemplate> reportRepository;
//        private readonly IRepository<Student> applicantRepository;
//        private readonly IRepository<User> userRepository;
//        private readonly IRepository<Campus> campusesRepository;
//        private readonly IRepository<ClassSetting> classSettingRepository;
//        private readonly IRepository<Student> studentRepository;
//        private readonly IRepository<ClassGroup> classGroupRepository;
//        private readonly IRepository<ShiftSection> shiftSectionRepository;
//        private readonly IRepository<Subject> subjectRepository;
//        private readonly IRepository<AcademicYear> academicYearRepository;
//        private readonly IRepository<Institute> instituteRepository;
//        private readonly IRepository<Campus> campusRepository;
//        private readonly IRepository<Country> countryRepository;
//        private readonly IRepository<Profession> professionRepository;
//        private readonly IRepository<RelationShip> relationShipRepository;
//        private readonly IRepository<MonthlyIncome> monthlyIncomeRepository;
//        private readonly IRepository<FeeSetting> feeSettingRepository;
//        private readonly IRepository<StudentDocument> studentDocumentRepository;
//        private readonly IRepository<District> districtRepository;
//        private readonly IRepository<ClassName> classNameRepository;
//        private readonly IRepository<StudentGurdian> studentGurdianRepository;

//        public ReportBLL(IRepository<ReportTemplate> reportRepository, IRepository<Student> applicantRepository,
//            IRepository<User> userRepository, IRepository<Campus> campusesRepository,
//            IRepository<ClassSetting> classSettingRepository, IRepository<Student> studentRepository,
//            IRepository<ClassGroup> classGroupRepository, IRepository<ShiftSection> shiftSectionRepository, IRepository<Subject> subjectRepository,
//            IRepository<AcademicYear> academicYearRepository, IRepository<Institute> instituteRepository,
//            IRepository<Campus> campusRepository, IRepository<Country> countryRepository, IRepository<Profession> professionRepository,
//            IRepository<RelationShip> relationShipRepository, IRepository<MonthlyIncome> monthlyIncomeRepository,
//            IRepository<FeeSetting> feeSettingRepository, IRepository<StudentDocument> studentDocumentRepository,
//            IRepository<District> districtRepository, IRepository<ClassName> classNameRepository,
//            IRepository<StudentGurdian> studentGurdianRepository)
//        {
//            this.reportRepository = reportRepository;
//            this.applicantRepository = applicantRepository;
//            this.userRepository = userRepository;
//            this.campusesRepository = campusesRepository;
//            this.classSettingRepository = classSettingRepository;
//            this.studentRepository = studentRepository;
//            this.classGroupRepository = classGroupRepository;
//            this.shiftSectionRepository = shiftSectionRepository;
//            this.subjectRepository = subjectRepository;
//            this.academicYearRepository = academicYearRepository;
//            this.instituteRepository = instituteRepository;
//            this.campusRepository = campusRepository;
//            this.countryRepository = countryRepository;
//            this.professionRepository = professionRepository;
//            this.relationShipRepository = relationShipRepository;
//            this.monthlyIncomeRepository = monthlyIncomeRepository;
//            this.feeSettingRepository = feeSettingRepository;
//            this.studentDocumentRepository = studentDocumentRepository;
//            this.districtRepository = districtRepository;
//            this.classNameRepository = classNameRepository;
//            this.studentGurdianRepository = studentGurdianRepository;
//        }
//        public async Task<ResponseMessage> SearchReport(RequestMessage request, ResponseMessage response,
//            UserAuthorization token)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(request.Content);
//                if (token.UserRoles.Count > 0 && id > 0)
//                {
//                    Student applicant = await applicantRepository.GetAsync(id);
//                    if (applicant != null && DataController.IsReturnable(applicant, token))
//                    {
//                        ApplicantDetailsViewModel applicantsViewModel = new ApplicantDetailsViewModel
//                        {
//                            //Address = applicant.Address,
//                            Id = applicant.Id,
//                            ApplicantNo = applicant.ApplicantNo,
//                            StudentName = applicant.StudentName,
//                            ApplyingInfo = applicant.ApplyingInfo,
//                            BasicInfo = applicant.BasicInfo,
//                            EducationalQualification = applicant.EducationalQualification,
//                            Email = applicant.Email,
//                            ExtraQualification = applicant.ExtraQualification,
//                            //GardianInfo = applicant.GardianInfo,
//                            MobileNo = applicant.MobileNo,
//                            Status = applicant.Status,
//                            //ForwardedDateString = applicant.ForwardedDate != null ? Formater.FormatDateddMMyyyy(applicant.ForwardedDate) : null,
//                            //ApprovedDateString = applicant.ApprovedDate != null ? Formater.FormatDateddMMyyyy(applicant.ApprovedDate) : null,
//                            //UpdatedDateString = applicant.UpdatedDate != null ? Formater.FormatDateddMMyyyy(applicant.UpdatedDate) : null,
//                            //SavedDateString = applicant.SavedDate != null ? Formater.FormatDateddMMyyyy(applicant.SavedDate) : null,
//                            //DraftedDateString = applicant.DraftedDate != null ? Formater.FormatDateddMMyyyy(applicant.DraftedDate) : null,
//                            //RejectedDateString = applicant.RejectedDate != null ? Formater.FormatDateddMMyyyy(applicant.RejectedDate) : null,
//                            //SubmittedDateString = applicant.SubmittedDate != null ? Formater.FormatDateddMMyyyy(applicant.SubmittedDate) : null,
//                            StatusName = Formater.GetEnumValueDescription<ApplicationStatus>(applicant.Status)
//                        };
//                        StudentGurdian applicantGurdianInfo = await studentGurdianRepository.FilterOneAsync(x =>
//                            x.StudentId == applicant.Id);

//                        ApplicantGurdianInfoDetailsViewModel applicantGurdianInfoDetailsViewModel = new ApplicantGurdianInfoDetailsViewModel
//                        {
//                            GuardianName = applicantGurdianInfo.GuardianName,
//                            GurdianEmail = applicantGurdianInfo.Email,
//                            mobileNo = applicantGurdianInfo.MobileNo,
//                            otherProfession = applicantGurdianInfo.otherProfession,
//                            ProfessionName = applicantGurdianInfo.ProfessionId != 0 ? professionRepository.Get(applicantGurdianInfo.ProfessionId).ProfessionName : applicantGurdianInfo.otherProfession,
//                            RelationShipName = relationShipRepository.Get(applicantGurdianInfo.RelationShipId).RelationShipName
//                        };
//                        applicantsViewModel.ApplicantGurdianInfo = applicantGurdianInfoDetailsViewModel;
//                        ApplyingInfoViewModel applyingInfoViewModel = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(applicant.ApplyingInfo);
//                        var classGroup = await DataController.GetActiveDataListAsync<ClassGroup>(token);
//                        var shiftSection = await DataController.GetActiveDataListAsync<ShiftSection>(token);
//                        var classSetting = await classSettingRepository.GetAsync(applyingInfoViewModel.ClassSettingId);
//                        ClassName className = null;
//                        if (classSetting != null)
//                            className = await classNameRepository.GetAsync(classSetting.ClassNameId);
//                        ApplyingInfoDetailsViewModel applyingInfoDetailsViewModel = new ApplyingInfoDetailsViewModel()
//                        {
//                            InstituteName = instituteRepository.Get(applicant.InstituteId).InstituteName,
//                            CampusName = campusesRepository.Get(applyingInfoViewModel.CampusId).CampusName,
//                            ClassName = className != null? className.Name: "",
//                            GroupName = applyingInfoViewModel.GroupId > 0? classGroupRepository.Get(applyingInfoViewModel.GroupId).GroupName
//                                : classGroup.Count > 0? "[Not imported]": null,
//                            AcademicYearName = academicYearRepository.Get(applyingInfoViewModel.AcademicYearId).YearName,
//                            ShiftName = applyingInfoViewModel.ShiftId > 0? shiftSectionRepository.Get(applyingInfoViewModel.ShiftId).ShiftSectionName
//                                : shiftSection.Count > 0 ? "[Not imported]" : null,
//                            //SubjectName = subjectRepository.Get(applyingInfoViewModel.SubjectId).SubjectName
//                        };
//                        applicantsViewModel.ApplyingInfoDetails = applyingInfoDetailsViewModel;
//                        ApplicantBasicInfoViewModel applicantBasicInfo = JsonConvert.DeserializeObject<ApplicantBasicInfoViewModel>(applicant.BasicInfo);
//                        MonthlyIncome fatherMonthlyIncome = applicantBasicInfo.FatherIncomeId > 0?
//                            monthlyIncomeRepository.Get(applicantBasicInfo.FatherIncomeId): null;
//                        MonthlyIncome motherMonthlyIncome = applicantBasicInfo.MotherIncomeId > 0?
//                            monthlyIncomeRepository.Get(applicantBasicInfo.MotherIncomeId): null;
//                        long districtId;
//                        var mothersProfession = await professionRepository.GetAsync(applicantBasicInfo.MotherProfessionId);
//                        ApplicantBasicInfoDetailsViewModel applicantBasicInfoDetailsViewModel = new ApplicantBasicInfoDetailsViewModel
//                        {
//                            BloodGroup = applicantBasicInfo.BloodGroupId> 0? Formater.GetEnumValueDescription<BloodGroup>((byte)applicantBasicInfo.BloodGroupId): "N/A",
//                            CitizenshipStatus = Formater.GetEnumValueDescription<CitizenshipStatus>(applicantBasicInfo.CitizenshipStatusId),
//                            DateOfBirthString = Formater.FormatDateddMMyyyy(applicantBasicInfo.DateOfBirth),
//                            FatherEmail = applicantBasicInfo.FatherEmail,
//                            FatherIncome = fatherMonthlyIncome != null? (fatherMonthlyIncome.IncomeFromRange + "-" + fatherMonthlyIncome.IncomeToRange): null,
//                            MotherIncome = motherMonthlyIncome != null? (motherMonthlyIncome.IncomeFromRange + "-" + motherMonthlyIncome.IncomeToRange): null,
//                            MotherMobileNo = applicantBasicInfo.MotherMobileNo,
//                            MotherName = applicantBasicInfo.MotherName,
//                            MotherProfession = mothersProfession != null? mothersProfession.ProfessionName: null,
//                            Nationality = countryRepository.Get(applicantBasicInfo.NationalityId).NationalityName,
//                            PassportNo = applicantBasicInfo.PassportNo,
//                            Religion = Formater.GetEnumValueDescription<Religion>(applicantBasicInfo.ReligionId),
//                            Surname = applicantBasicInfo.Surname,
//                            BirthRegNo = applicantBasicInfo.BirthRegNo,
//                            CitizenCertificateNo = applicantBasicInfo.CitizenCertificateNo,
//                            MotherEmail = applicantBasicInfo.MotherEmail,
//                            Height = applicantBasicInfo.Height,
//                            FatherMobileNo = applicantBasicInfo.FatherMobileNo,
//                            FullName = applicantBasicInfo.FullName,
//                            FirstName = applicantBasicInfo.FirstName,
//                            FatherName = applicantBasicInfo.FatherName,
//                            NationalID = applicantBasicInfo.NationalID,
//                            FatherProfession = professionRepository.Get(applicantBasicInfo.FatherProfessionId).ProfessionName,
//                            GenderName = Formater.GetEnumValueDescription<Gender>(applicantBasicInfo.GenderId),
//                            BirthCountryName = countryRepository.Get(applicantBasicInfo.BirthCountryId).CountryName,
//                            BirthDistrictName = Int64.TryParse(applicantBasicInfo.BirthDistrictId, out districtId) ?
//                                districtRepository.Get(districtId).DistrictName : applicantBasicInfo.BirthDistrictId
//                        };
//                        applicantsViewModel.ApplicantBasicInfo = applicantBasicInfoDetailsViewModel;
//                        ReportTemplate report = await reportRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
//                            && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.AdmissionApplication);
//                        if (report == null)
//                        {
//                            report = await reportRepository.FilterOneAsync(x => x.InstituteId == 0
//                            && x.CampusId == 0 && x.ReportId == (byte)Reports.AdmissionApplication);
//                        }
//                        FeeSetting feeSetting = await feeSettingRepository.FilterOneAsync(x =>
//                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.FeeId == (byte)Fees.ApplicationFee);
//                        var html = report.Html.Replace("(ApplicationFee)", feeSetting != null ? feeSetting.FeeAmount.ToString() : "N/A");

//                        report.Html = await ReportDataInitializer.InitializeData(applicantsViewModel, html);
//                        StudentDocument applicantDocument = await studentDocumentRepository.FilterOneAsync(x =>
//                            x.StudentId == applicant.Id && x.DocumentName == "Photo");
//                        Campus campus = await campusRepository.GetAsync(applicant.CampusId);
//                        var profileImage = applicantDocument != null ?
//                            ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", applicantDocument.FileName) : null;
//                        var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
//                        response.ResponseObj = new { report = report, profileImage = profileImage, campusImage = campusImage };
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }

//    }
//}
