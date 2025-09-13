using Admission.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Admission.BLL
{
    public class ReportBLL
    {
        private readonly IRepository<Student> applicantRepository;
        private readonly IRepository<StudentGurdian> studentGurdianRepository;
        private readonly IRepository<StudentDocument> studentDocumentRepository;

        public ReportBLL(IRepository<Student> applicantRepository, IRepository<StudentGurdian> studentGurdianRepository,
            IRepository<StudentDocument> studentDocumentRepository)
        {
            this.applicantRepository = applicantRepository;
            this.studentGurdianRepository = studentGurdianRepository;
            this.studentDocumentRepository = studentDocumentRepository;
        }
        public async Task<ResponseMessage> SearchReport(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    Student applicant = await applicantRepository.GetAsync(id);
                    if (applicant != null && DataController.IsReturnable(applicant, token))
                    {
                        ApplicantDetailsViewModel applicantsViewModel = new ApplicantDetailsViewModel
                        {
                            Id = applicant.Id,
                            ApplicantNo = applicant.ApplicantNo,
                            StudentName = applicant.StudentName,
                            ApplyingInfo = applicant.ApplyingInfo,
                            BasicInfo = applicant.BasicInfo,
                            EducationalQualification = applicant.EducationalQualification,
                            Email = applicant.Email,
                            ExtraQualification = applicant.ExtraQualification,
                            MobileNo = applicant.MobileNo,
                            Status = applicant.Status,
                            StatusName = Formater.GetEnumValueDescription<ApplicationStatus>(applicant.Status)
                        };
                        StudentGurdian applicantGurdianInfo = await studentGurdianRepository.FilterOneAsync(x =>
                            x.StudentId == applicant.Id);
                        string content = " { instituteId : " + applicant.InstituteId + ", campusId : " + applicant.CampusId + ", academicYearId : " + applicant.AcademicYearId + "}";
                        GetStudentDetailsDataViewModel modelData = await ApiHelper.ApiPostAsync<GetStudentDetailsDataViewModel>(content, "CommonService/studentDetailsData", accessToken);

                        ApplicantGurdianInfoDetailsViewModel applicantGurdianInfoDetailsViewModel = new ApplicantGurdianInfoDetailsViewModel
                        {
                            GuardianName = applicantGurdianInfo.GuardianName,
                            GurdianEmail = applicantGurdianInfo.Email,
                            mobileNo = applicantGurdianInfo.MobileNo,
                            otherProfession = applicantGurdianInfo.otherProfession,
                            ProfessionName = applicantGurdianInfo.ProfessionId != 0 ? modelData.Professions.Find(x => x.Id == applicantGurdianInfo.ProfessionId).ProfessionName : applicantGurdianInfo.otherProfession,
                            RelationShipName = modelData.RelationShip.Find(x => x.Id == applicantGurdianInfo.RelationShipId).RelationShipName
                        };
                        applicantsViewModel.ApplicantGurdianInfo = applicantGurdianInfoDetailsViewModel;
                        ApplyingInfoViewModel applyingInfoViewModel = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(applicant.ApplyingInfo);
                        ClassGroup classGroup = await ApiHelper.ApiPostAsync<ClassGroup>(applyingInfoViewModel.GroupId.ToString(), "ClassGroup/search", accessToken);
                        ShiftSection shiftSection = null;
                        if (applyingInfoViewModel.ShiftId > 0)
                            shiftSection = await ApiHelper.ApiPostAsync<ShiftSection>(applyingInfoViewModel.ShiftId.ToString(), "ShiftSection/search", accessToken);
                        ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(applyingInfoViewModel.ClassSettingId.ToString(), "ClassSetting/search", accessToken);
                        ApplyingInfoDetailsViewModel applyingInfoDetailsViewModel = new ApplyingInfoDetailsViewModel()
                        {
                            InstituteName = modelData.InstituteName,
                            CampusName = modelData.CampusName,
                            ClassName = classSetting.ClassName != null ? classSetting.ClassName : "",
                            GroupName = classGroup != null ? classGroup.GroupName : "[Not imported]",
                            AcademicYearName = modelData.AcademicYearName,
                            ShiftName = shiftSection != null ? shiftSection.ShiftSectionName : "[Not imported]",
                            //SubjectName = subjectRepository.Get(applyingInfoViewModel.SubjectId).SubjectName
                        };
                        applicantsViewModel.ApplyingInfoDetails = applyingInfoDetailsViewModel;
                        ApplicantBasicInfoViewModel applicantBasicInfo = JsonConvert.DeserializeObject<ApplicantBasicInfoViewModel>(applicant.BasicInfo);
                        MonthlyIncome fatherMonthlyIncome = applicantBasicInfo.FatherIncomeId > 0 ?
                            modelData.MonthlyIncomes.Find(x => x.Id == applicantBasicInfo.FatherIncomeId) : null;
                        MonthlyIncome motherMonthlyIncome = applicantBasicInfo.MotherIncomeId > 0 ?
                            modelData.MonthlyIncomes.Find(x => x.Id == applicantBasicInfo.MotherIncomeId) : null;
                        long districtId;
                        ApplicantBasicInfoDetailsViewModel applicantBasicInfoDetailsViewModel = new ApplicantBasicInfoDetailsViewModel
                        {
                            BloodGroup = applicantBasicInfo.BloodGroupId > 0 ? Formater.GetEnumValueDescription<BloodGroup>((byte)applicantBasicInfo.BloodGroupId) : "N/A",
                            CitizenshipStatus = Formater.GetEnumValueDescription<CitizenshipStatus>(applicantBasicInfo.CitizenshipStatusId),
                            DateOfBirthString = Formater.FormatDateddMMyyyy(applicantBasicInfo.DateOfBirth),
                            FatherEmail = applicantBasicInfo.FatherEmail,
                            FatherIncome = fatherMonthlyIncome != null ? (fatherMonthlyIncome.IncomeFromRange + "-" + fatherMonthlyIncome.IncomeToRange) : null,
                            MotherIncome = motherMonthlyIncome != null ? (motherMonthlyIncome.IncomeFromRange + "-" + motherMonthlyIncome.IncomeToRange) : null,
                            MotherMobileNo = applicantBasicInfo.MotherMobileNo,
                            MotherName = applicantBasicInfo.MotherName,
                            MotherProfession = modelData.Professions.Find(x => x.Id == applicantBasicInfo.MotherProfessionId).ProfessionName,
                            Nationality = modelData.Countries.Find(x => x.Id == applicantBasicInfo.NationalityId).NationalityName,
                            PassportNo = applicantBasicInfo.PassportNo,
                            Religion = Formater.GetEnumValueDescription<Religion>(applicantBasicInfo.ReligionId),
                            Surname = applicantBasicInfo.Surname,
                            BirthRegNo = applicantBasicInfo.BirthRegNo,
                            CitizenCertificateNo = applicantBasicInfo.CitizenCertificateNo,
                            MotherEmail = applicantBasicInfo.MotherEmail,
                            Height = applicantBasicInfo.Height,
                            FatherMobileNo = applicantBasicInfo.FatherMobileNo,
                            FullName = applicantBasicInfo.FullName,
                            FirstName = applicantBasicInfo.FirstName,
                            FatherName = applicantBasicInfo.FatherName,
                            NationalID = applicantBasicInfo.NationalID,
                            FatherProfession = modelData.Professions.Find(x => x.Id == applicantBasicInfo.FatherProfessionId).ProfessionName,
                            GenderName = Formater.GetEnumValueDescription<Gender>(applicantBasicInfo.GenderId),
                            BirthCountryName = modelData.Countries.Find(x => x.Id == applicantBasicInfo.BirthCountryId).CountryName,
                            BirthDistrictName = Int64.TryParse(applicantBasicInfo.BirthDistrictId, out districtId) ?
                                modelData.Districts.Find(x => x.Id == districtId).DistrictName : applicantBasicInfo.BirthDistrictId
                        };
                        applicantsViewModel.ApplicantBasicInfo = applicantBasicInfoDetailsViewModel;
                        List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);
                        ReportTemplate report = reportTemplates.Find(x => x.InstituteId == token.InstituteID
                            && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.AdmissionApplication);
                        if (report == null)
                        {
                            report = reportTemplates.Find(x => x.InstituteId == 0
                            && x.CampusId == 0 && x.ReportId == (byte)Reports.AdmissionApplication);
                        }
                        List<FeeSetting> feeSettings = await ApiHelper.ApiPostAsync<List<FeeSetting>>("0", "FeeSetting/search", accessToken);
                        FeeSetting feeSetting = feeSettings.Find(x =>
                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.FeeId == (byte)FeeTypes.ApplicationFee);
                        var html = report.Html.Replace("(ApplicationFee)", feeSetting != null ? feeSetting.FeeAmount.ToString() : "N/A");

                        report.Html = await ReportDataInitializer.InitializeData(applicantsViewModel, html);
                        StudentDocument applicantDocument = await studentDocumentRepository.FilterOneAsync(x =>
                            x.StudentId == applicant.Id && x.DocumentName == "Photo");
                        CampusesViewModel campus = await ApiHelper.ApiPostAsync<CampusesViewModel>(applicant.CampusId.ToString(), "Campuses/search", accessToken);
                        var profileImage = applicantDocument != null ?
                            ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", applicantDocument.FileName) : null;
                        var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                        response.ResponseObj = new { report = report, profileImage = profileImage, campusImage = campusImage };
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

    }
}
