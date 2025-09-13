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
    public class ApplicantBLL
    {
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<StudentGurdian> studentGurdianRepository;
        AuditLog auditLog = new AuditLog();
        public ApplicantBLL(IRepository<Student> studentRepository, IRepository<StudentGurdian> studentGurdianRepository)
        {
            this.studentRepository = studentRepository;
            this.studentGurdianRepository = studentGurdianRepository;
        }
        public async Task SaveApplicants(ApplicantsViewModel model, ResponseMessage response, UserAuthorization token,
            HttpRequest httpRequest, string accessToken)
        {
            try
            {
                ApplyingInfoViewModel applyingInfoViewModel = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(model.ApplyingInfo);
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Student>(await studentRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? model.InstituteId : token.InstituteID, accessToken);
                Student applicant = new Student()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    StudentName = model.StudentName,
                    ApplyingInfo = model.ApplyingInfo,
                    AcademicYearId = applyingInfoViewModel.AcademicYearId,
                    BasicInfo = model.BasicInfo,
                    ClassSettingId = applyingInfoViewModel.ClassSettingId,
                    EducationalQualification = model.EducationalQualification,
                    Email = model.Email,
                    ExtraQualification = model.ExtraQualification,
                    //GardianInfo = model.GardianInfo,
                    LatestStudentDate = model.LatestStudentDate,
                    MobileNo = model.MobileNo,
                    Address = model.Address,
                    StudentNo = codeAndId.No,
                    ApplicantNo = IdGenerator.GetAutoCode(""),
                    Status = (byte)StudentStatus.Drafted,
                };
                (applicant, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Student>("Create", applicant, token);
                await studentRepository.AddAsync(applicant);
                if (applicant.Id > 0)
                {
                    auditLog.Action = "Student:Create record with id " + applicant.Id;
                    auditLog.Result = "Success";
                    response.Message = "Application save successfully.";
                    response.ResponseObj = applicant;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                }
                //AuditLogger.Log(auditLog, httpRequest, token);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Application save failed.";
            }
        }
        public async Task UpdateApplicants(ApplicantsViewModel model, ResponseMessage response, UserAuthorization token,
            HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model.Id > 0)
                {
                    Student applicant = await studentRepository.GetAsync(model.Id);
                    Student oldApplicant = HistoryDetector.CloneObject<Student>(applicant);
                    if (applicant != null)
                    {
                        bool isChanges = false;
                        applicant.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        applicant.Address = model.Address;
                        applicant.StudentName = model.StudentName;
                        applicant.ApplyingInfo = model.ApplyingInfo;
                        applicant.AcademicYearId = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(model.ApplyingInfo).AcademicYearId;
                        applicant.BasicInfo = model.BasicInfo;
                        applicant.EducationalQualification = model.EducationalQualification;
                        applicant.Email = model.Email;
                        applicant.ExtraQualification = model.ExtraQualification;
                        applicant.LatestStudentDate = model.LatestStudentDate;
                        //applicant.GardianInfo = model.GardianInfo;
                        applicant.MobileNo = model.MobileNo;

                        if (applicant.Status <= (byte)StudentStatus.Imported)
                        {
                            HistoryDetector.ObjectChangeDetector<Student>(oldApplicant, applicant, token, out isChanges, auditLog);
                        }
                        if (model.GardianInfo != null)
                        {
                            var studentGurdian = await studentGurdianRepository.FilterOneAsync(x =>
                               x.StudentId == applicant.Id);
                            var data = JsonConvert.DeserializeObject<StudentGurdian>(model.GardianInfo);
                            if (studentGurdian == null)
                            {
                                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StudentGurdian>(await
                                    studentGurdianRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                                    model.InstituteId > 0 ? model.InstituteId : token.InstituteID, accessToken);
                                data.Id = codeAndId.Id + 1;
                                data.StudentGurdianNo = codeAndId.No;
                                data.InstituteId = applicant.InstituteId;
                                data.StudentId = applicant.Id;
                                data.CampusId = applicant.CampusId;
                                await studentGurdianRepository.AddAsync(data);
                            }
                            else
                            {
                                data.Id = studentGurdian.Id;
                                studentGurdian.CountryId = data.CountryId;
                                studentGurdian.DistrictId = data.DistrictId;
                                studentGurdian.Email = data.Email;
                                studentGurdian.GuardianName = data.GuardianName;
                                studentGurdian.MobileNo = data.MobileNo;
                                studentGurdian.otherProfession = data.otherProfession;
                                studentGurdian.PostCode = data.PostCode;
                                studentGurdian.PostOfficeId = data.PostOfficeId;
                                studentGurdian.ProfessionId = data.ProfessionId;
                                studentGurdian.RelationShipId = data.RelationShipId;
                                studentGurdian.RoadBlockSector = data.RoadBlockSector;
                                studentGurdian.UpazilaId = data.UpazilaId;
                                studentGurdian.VillageHouse = data.VillageHouse;
                                await studentGurdianRepository.UpdateAsync(studentGurdian);
                            }
                        }
                        if (isChanges)
                        {
                            Student result = await studentRepository.UpdateAsync(applicant);
                            auditLog.Result = "Success";
                            response.Message = "Application update successfully.";
                            response.ResponseObj = applicant;
                        }
                    }
                    //AuditLogger.Log(auditLog, httpRequest, token);
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Application save failed.";
            }
        }
        public async Task<ResponseMessage> SearchApplicantForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<Student> applicants, List<AcademicYear> academicYears, long selectedAcademicYear) =
                   await DataController.GetFilteredDataWithAcademicYears<Student>(request, token, accessToken);
                List<ApplicantTableDataViewModel> applicantDetailsViewModels = new List<ApplicantTableDataViewModel>();
                applicants = applicants.Where(x => x.Status <= (byte)StudentStatus.Imported).ToList();

                //if(applicants.Count > 0)
                //{
                List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                foreach (Student applicant in applicants)
                {
                    ApplicantTableDataViewModel applicantDetailsViewModel = new ApplicantTableDataViewModel
                    {
                        Id = applicant.Id,
                        ApplicantNo = applicant.ApplicantNo,
                        StudentName = applicant.StudentName,
                        InstituteId = applicant.InstituteId,
                        CampusId = applicant.CampusId,
                        Status = applicant.Status,
                        StatusName = Formater.GetEnumValueDescription<StudentStatus>(applicant.Status),
                        IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(applicant, "ApplicantId", "StudentOrApplicantId"),
                        DraftedBy = applicant.ObjActionHistory.CreatedBy,
                        MobileNo = applicant.MobileNo,
                        Actions = HistoryDetector.GetActionPerformer(applicant.ActionHistory),
                    };
                    var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(applicant.BasicInfo);
                    applicantDetailsViewModel.FatherName = basicInfo.FatherName;
                    var applyInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);

                    applicantDetailsViewModel.ClassName = classSettings.Find(x => x.Id == applyInfo.ClassSettingId).ClassName;
                    applicantDetailsViewModels.Add(applicantDetailsViewModel);
                }
                response.ResponseObj = new { tableData = applicantDetailsViewModels, academicYears, selectedAcademicYear };

                //}
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchApplicants(RequestMessage message, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(message.Content));
                if (id > 0)
                {
                    Student applicant = await studentRepository.GetAsync(id);
                    StudentGurdian studentGurdian = await studentGurdianRepository.FilterOneAsync(x => applicant.Id == x.StudentId);
                    if (applicant != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = new
                        {
                            applicant,
                            studentGurdian = studentGurdian != null ? JsonConvert.SerializeObject(studentGurdian) : null
                        };
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Student> applicants = await DataController.GetDataList<Student>(token);
                    if (applicants.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = applicants;
                    }
                    else
                    {
                        response.Message = "Not found any applicant";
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
        public async Task SearchByApplicantNo(RequestMessage message, ResponseMessage response,
            UserAuthorization token, string accessToken)

        {
            try
            {
                string applicantNo = JsonConvert.DeserializeObject<string>(message.Content);
                if (applicantNo != null)
                {
                    Student applicant = await studentRepository.FilterOneAsync(x => x.ApplicantNo == applicantNo && x.InstituteId == token.InstituteID);
                    if (applicant != null && DataController.IsReturnable(applicant, token))
                    {
                        if (applicant.Status == ((byte)StudentStatus.Imported))
                        {
                            response.Message = applicant.StudentName + " has already been imported as student.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                        else
                        {
                            if (applicant.Status == (byte)StudentStatus.Approved)
                            {
                                message.Content = JsonConvert.SerializeObject(applicant.Id);
                                await SearchApplicantsDetails(message, response, token, accessToken);
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "This applicant is not approved. Please approved first and try again.";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }
                        }
                    }
                    else
                    {
                        response.Message = "Not found any applicant with number " + applicantNo;
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Please enter a applicant number.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Application search failed.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task SearchApplicantsDetails(RequestMessage message, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(message.Content == "" ? "0" : message.Content);
                if (id > 0)
                {
                    Student applicant = await studentRepository.GetAsync(id);
                    if (applicant != null)
                    {
                        ApplicantDetailsViewModel applicantsViewModel = new ApplicantDetailsViewModel
                        {
                            Id = applicant.Id,
                            ApplicantNo = applicant.StudentNo,
                            StudentName = applicant.StudentName,
                            ApplyingInfo = applicant.ApplyingInfo,
                            BasicInfo = applicant.BasicInfo,
                            EducationalQualification = applicant.EducationalQualification,
                            Address = applicant.Address,
                            Email = applicant.Email,
                            ExtraQualification = applicant.ExtraQualification,
                            //GardianInfo = applicant.GardianInfo,
                            LatestStudentDateString = Formater.FormatDateddMMyyyy(applicant.LatestStudentDate),
                            MobileNo = applicant.MobileNo,
                            Status = applicant.Status,
                            DraftedDateString = Formater.FormatDateddMMyyyy(applicant.ObjActionHistory.CreatedDate),
                            History = await HistoryDetector.GetHistory(applicant.ActionHistory, accessToken)
                        };
                        response.ResponseObj = applicantsViewModel;
                    }
                }
                else
                {
                    IEnumerable<Student> lst = await studentRepository.GetAsync();
                    response.ResponseObj = lst;
                }
            }
            catch (Exception e)
            {
                response.Message = "Application search failed.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task PreviewApplicantsDetails(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id;
                bool isId = long.TryParse(JsonConvert.DeserializeObject<string>(request.Content), out id);
                if (!isId)
                {
                    string studentNo = JsonConvert.DeserializeObject<string>(request.Content);
                    Student applicant = await studentRepository.FilterOneAsync(x => x.StudentNo == studentNo);
                    id = applicant.Id;
                }
                if (id > 0)
                {
                    Student applicant = await studentRepository.GetAsync(id);
                    if (applicant != null)
                    {
                        ApplicantDetailsViewModel applicantsViewModel = new ApplicantDetailsViewModel
                        {
                            Id = applicant.Id,
                            ApplicantNo = applicant.StudentNo,
                            StudentName = applicant.StudentName,
                            Email = applicant.Email,
                            MobileNo = applicant.MobileNo,
                            Status = applicant.Status,
                            LatestStudentDateString = Formater.FormatDateddMMyyyy(applicant.LatestStudentDate),
                            StatusName = Formater.GetEnumValueDescription<StudentStatus>(applicant.Status),
                            DraftedDateString = Formater.FormatDateddMMyyyy(applicant.ObjActionHistory.CreatedDate),
                            History = await HistoryDetector.GetHistory(applicant.ActionHistory, accessToken)
                        };
                        string content = " { instituteId : " + applicant.InstituteId + ", campusId : " + applicant.CampusId + ", academicYearId : " + applicant.AcademicYearId + "}";
                        GetStudentDetailsDataViewModel modelData = await ApiHelper.ApiPostAsync<GetStudentDetailsDataViewModel>(content, "CommonService/studentDetailsData", accessToken);
                        if (applicant.ApplyingInfo != null)
                        {
                            var applyInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);
                            if (applyInfo != null)
                            {
                                ClassGroup classGroup = await ApiHelper.ApiPostAsync<ClassGroup>(applyInfo.GroupId.ToString(), "ClassGroup/search", accessToken);
                                ShiftSection shiftSection = null;
                                if (applyInfo.ShiftId != null)
                                    shiftSection = await ApiHelper.ApiPostAsync<ShiftSection>(applyInfo.ShiftId.ToString(), "ShiftSection/search", accessToken);
                                ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(applyInfo.ClassSettingId.ToString(), "ClassSetting/search", accessToken);
                                //ClassSetting classSetting = await classSettingRepository.GetAsync(applyInfo.ClassSettingId);
                                ApplyingInfoDetailsViewModel applyingInfoDetailsViewModel = new ApplyingInfoDetailsViewModel
                                {
                                    CampusName = modelData.CampusName,
                                    GroupName = classGroup != null ? classGroup.GroupName : null,
                                    ClassName = classSetting.ClassName,
                                    ShiftName = shiftSection != null ? shiftSection.ShiftSectionName : "N/A",
                                    ClassLevelName = applyInfo.ClassLevelId > 0 ? Formater.GetEnumValueDescription<InstituteType>(applyInfo.ClassLevelId) : null,
                                    AcademicYearName = modelData.AcademicYearName
                                };
                                applicantsViewModel.ApplyingInfoDetails = applyingInfoDetailsViewModel;
                            }
                        };

                        if (applicant.BasicInfo != null)
                        {
                            var applicantBasicInfo = JsonConvert.DeserializeObject<ApplicantBasicInfoViewModel>(applicant.BasicInfo);
                            if (applicantBasicInfo != null)
                            {
                                MonthlyIncome fatherMonthlyIncome = applicantBasicInfo.FatherIncomeId > 0 ?
                                modelData.MonthlyIncomes.Find(x => x.Id == applicantBasicInfo.FatherIncomeId) : null;
                                MonthlyIncome motherMonthlyIncome = applicantBasicInfo.MotherIncomeId > 0 ?
                                    modelData.MonthlyIncomes.Find(x => x.Id == applicantBasicInfo.MotherIncomeId) : null;
                                long districtId;
                                var mothersProfession = modelData.Professions.Find(x => x.Id == applicantBasicInfo.MotherProfessionId);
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
                                    MotherProfession = mothersProfession != null ? mothersProfession.ProfessionName : null,
                                    Nationality = modelData.Countries.Find(x => x.Id == applicantBasicInfo.NationalityId).NationalityName,
                                    PassportNo = applicantBasicInfo.PassportNo,
                                    Religion = Formater.GetEnumValueDescription<Religion>(applicantBasicInfo.ReligionId),
                                    BirthRegNo = applicantBasicInfo.BirthRegNo,
                                    CitizenCertificateNo = applicantBasicInfo.CitizenCertificateNo,
                                    MotherEmail = applicantBasicInfo.MotherEmail,
                                    Height = applicantBasicInfo.Height,
                                    FatherMobileNo = applicantBasicInfo.FatherMobileNo,
                                    FullName = applicantBasicInfo.FullName,
                                    FirstName = applicantBasicInfo.FirstName,
                                    Surname = applicantBasicInfo.Surname,
                                    FatherName = applicantBasicInfo.FatherName,
                                    NationalID = applicantBasicInfo.NationalID,
                                    FatherProfession = modelData.Professions.Find(x => x.Id == applicantBasicInfo.FatherProfessionId).ProfessionName,
                                    GenderName = Formater.GetEnumValueDescription<Gender>(applicantBasicInfo.GenderId),
                                    BirthCountryName = modelData.Countries.Find(x => x.Id == applicantBasicInfo.BirthCountryId).CountryName,
                                    BirthDistrictName = Int64.TryParse(applicantBasicInfo.BirthDistrictId, out districtId) ?
                                        modelData.Districts.Find(x => x.Id == districtId).DistrictName : applicantBasicInfo.BirthDistrictId
                                };
                                applicantsViewModel.ApplicantBasicInfo = applicantBasicInfoDetailsViewModel;
                            }
                        }
                        var applicantGurdianInfo = await studentGurdianRepository.FilterOneAsync(x =>
                           x.StudentId == applicant.Id);
                        if (applicantGurdianInfo != null)
                        {
                            if (applicantGurdianInfo != null)
                            {
                                ApplicantGurdianInfoDetailsViewModel applicantGurdianInfoDetailsViewModel = new ApplicantGurdianInfoDetailsViewModel
                                {
                                    RelationShipName = modelData.RelationShip.Find(x => x.Id == applicantGurdianInfo.RelationShipId).RelationShipName,
                                    GuardianName = applicantGurdianInfo.GuardianName,
                                    GurdianEmail = applicantGurdianInfo.Email,
                                    mobileNo = applicantGurdianInfo.MobileNo,
                                    otherProfession = applicantGurdianInfo.otherProfession,
                                    ProfessionName = applicantGurdianInfo.ProfessionId != 0 ? modelData.Professions.Find(x => x.Id == applicantGurdianInfo.ProfessionId).ProfessionName : applicantGurdianInfo.otherProfession,
                                    VillageHouse = applicantGurdianInfo.VillageHouse,
                                    PostOfficeName = modelData.PostOffices.Find(x => x.Id == applicantGurdianInfo.PostOfficeId).PostOfficeName,
                                    PostCodeString = modelData.PostOffices.Find(x => x.Id == applicantGurdianInfo.PostOfficeId).PostCode,
                                    RoadBlockSector = applicantGurdianInfo.RoadBlockSector,
                                    UpazilaName = modelData.Upazilas.Find(x => x.Id == applicantGurdianInfo.UpazilaId).UpazilaName,
                                    DistrictName = modelData.Districts.Find(x => x.Id == applicantGurdianInfo.DistrictId).DistrictName,
                                    CountryName = modelData.Countries.Find(x => x.Id == applicantGurdianInfo.CountryId).CountryName
                                };
                                applicantsViewModel.ApplicantGurdianInfo = applicantGurdianInfoDetailsViewModel;
                            }
                        }
                        if (applicant.Address != null)
                        {
                            var addressInfo = JsonConvert.DeserializeObject<ApplicantAddressViewModel>(applicant.Address);
                            if (addressInfo != null)
                            {
                                ApplicantAddressDetailsViewModel applicantAddressDetailsViewModel = new ApplicantAddressDetailsViewModel
                                {
                                    PermanentDistrictName = modelData.Districts.Find(x => x.Id == addressInfo.PermanentDistrictId).DistrictName,
                                    PermanentPostCode = modelData.PostOffices.Find(x => x.Id == addressInfo.PermanentPostOfficeId).PostCode,
                                    PermanentPostOfficeName = modelData.PostOffices.Find(x => x.Id == addressInfo.PermanentPostOfficeId).PostOfficeName,
                                    PermanentUpazilaName = modelData.Upazilas.Find(x => x.Id == addressInfo.PermanentUpazilaId).UpazilaName,
                                    PermanentRoadBlockSector = addressInfo.PermanentRoadBlockSector,
                                    PermanentVillageHouse = addressInfo.PermanentVillageHouse,
                                    PresentDistrictName = modelData.Districts.Find(x => x.Id == addressInfo.PresentDistrictId).DistrictName,
                                    PresentPostCode = modelData.PostOffices.Find(x => x.Id == addressInfo.PresentPostOfficeId).PostCode,
                                    PresentPostOfficeName = modelData.PostOffices.Find(x => x.Id == addressInfo.PresentPostOfficeId).PostOfficeName,
                                    PresentRoadBlockSector = addressInfo.PresentRoadBlockSector,
                                    PresentUpazilaName = modelData.Upazilas.Find(x => x.Id == addressInfo.PresentUpazilaId).UpazilaName,
                                    PresentVillageHouse = addressInfo.PresentVillageHouse
                                };
                                applicantsViewModel.ApplicantAddressInfo = applicantAddressDetailsViewModel;
                            }
                        }
                        if (applicant.EducationalQualification != null)
                        {
                            List<ApplicantEduQual> eduQualifications = JsonConvert.DeserializeObject<List<ApplicantEduQual>>(applicant.EducationalQualification);
                            List<ApplicantEduQualViewModel> applicantEduQualViewModels = new List<ApplicantEduQualViewModel>();
                            if (eduQualifications != null)
                            {
                                List<EducationBoard> educationBoards = await ApiHelper.ApiPostAsync<List<EducationBoard>>("0", "EducationBoard/search", accessToken);
                                List<Subject> subjects = await ApiHelper.ApiPostAsync<List<Subject>>("0", "Subject/search", accessToken);
                                List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                                foreach (var eduQual in eduQualifications)
                                {
                                    ApplicantEduQualViewModel applicantEduQual = new ApplicantEduQualViewModel
                                    {
                                        InstituteId = eduQual.InstituteId,
                                        Board = eduQual.Board,
                                        subjectId = eduQual.subjectId,
                                        ResultInGPA = eduQual.ResultInGPA,
                                        BoardName = eduQual.Board > 0 ? educationBoards.Find(x => x.Id == eduQual.Board).PrevBoardUniversityName : null,
                                        ClassName = eduQual.ClassSettingId > 0 ? classSettings.Find(x => x.Id == eduQual.ClassSettingId).ClassName : "N/A",
                                        GPAScale = eduQual.GPAScale,
                                        InstituteName = eduQual.InstituteId > 0 ? modelData.InstituteName : null,
                                        OtherBoardUniversityName = eduQual.OtherBoardUniversityName,
                                        PassingYear = eduQual.PassingYear,
                                        RegistrationNo = eduQual.RegistrationNo,
                                        RollNo = eduQual.RollNo,
                                        Result = eduQual.Result,
                                        ResultString = Formater.GetEnumValueDescription<Result>(eduQual.Result),
                                        GpaScaleString = eduQual.GPAScale == 1 ? "5" : "4",
                                        subjectName = eduQual.subjectId != null ? subjects.Find(x => x.Id == eduQual.subjectId).SubjectName : "N/A",
                                        OthersInstituteName = eduQual.OthersInstituteName,
                                    };
                                    applicantEduQualViewModels.Add(applicantEduQual);
                                }
                            }
                            applicantsViewModel.ApplicantEduQuals = applicantEduQualViewModels;
                        }
                        response.ResponseObj = applicantsViewModel;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Application Preview is failed.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task SearchApplicantForFee(RequestMessage message, ResponseMessage response, UserAuthorization token)

        {
            try
            {
                SearchApplicantViewModel searchApplicantViewModel = JsonConvert.DeserializeObject<SearchApplicantViewModel>(message.Content);
                if (searchApplicantViewModel.Id != null)
                {
                    if (searchApplicantViewModel.IsNumber)
                    {
                        Student applicant = await studentRepository.FilterOneAsync(x => x.StudentNo == searchApplicantViewModel.Id);
                        if (applicant != null && DataController.IsReturnable(applicant, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = applicant;
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.Failed;
                            response.Message = "Not found any applicant with id " + searchApplicantViewModel.Id;
                        }
                    }
                    else
                    {
                        Student applicant = await studentRepository.GetAsync(Convert.ToInt64(searchApplicantViewModel.Id));
                        response.ResponseObj = applicant;
                    }
                }
                else
                {
                    response.Message = "Application search failed.";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Application search failed.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        //public async Task FilterApplicants(RequestMessage message, ResponseMessage response)
        //{
        //    try
        //    {
        //        Common.DTO.Applicants applicants = JsonConvert.DeserializeObject<Common.DTO.Applicants>(message.Content.ToString());
        //        dynamic value = null;
        //        dynamic Actualvalue = null;
        //        if (applicants != null)
        //        {
        //            Type table = applicants.GetType();
        //            PropertyInfo[] props = table.GetProperties();

        //            foreach (var prop in props)
        //            {
        //                value = table.GetProperty(prop.Name).GetValue(applicants, null).ToString();
        //                if (!string.IsNullOrEmpty(prop.Name) && (!string.IsNullOrEmpty(value) && value != 0.ToString() && prop.PropertyType != typeof(DateTime)))
        //                {
        //                    Actualvalue = table.GetProperty(prop.Name).GetValue(applicants, null).ToString();
        //                    message.Content = string.Concat(prop.Name, " LIKE '%", value, "%'");
        //                }
        //            }
        //        }
        //        if (string.IsNullOrEmpty(Actualvalue))
        //        {
        //            message.Content = "";
        //        }

        //        List<MERP.EntityFramworkDAL.EntityModels.Applicant> lst = manager.GetFilteredApplicants(message.Content);
        //        response.ResponseObj = lst;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = "Application filter failed.";
        //        response.StatusCode = (byte)StatusCode.Exception;
        //        await auditlogBll.ExceptionLogEntry(this.Token, ex.ToString(), ex.Message, message.Content, "FilterApplicants", 0, "ApplicantsManager");
        //    }
        //}
        public async Task ForwardApplicants(long applicantsID, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Student applicants = await studentRepository.GetAsync(applicantsID);
                if (applicants != null)
                {
                    applicants.Status = (byte)StudentStatus.Forwarded;
                    string s = "";
                    (applicants, s) = HistoryDetector.DetectChangesOnRowAction<Student>("Forward", applicants, token);
                    if (await studentRepository.UpdateAsync(applicants) != null)
                    {
                        response.Message = "Application forwarded successfully.";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Application forwarded failed.";
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task RejectApplicants(long applicantsID, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                Student applicants = await studentRepository.GetAsync(applicantsID);
                if (applicants != null)
                {
                    applicants.Status = (byte)StudentStatus.Rejected;
                    string s = "";
                    (applicants, s) = HistoryDetector.DetectChangesOnRowAction<Student>("Reject", applicants, token);
                    if (await studentRepository.UpdateAsync(applicants) != null)
                    {
                        response.Message = "Application rejected successfully.";
                        await SendMessageToApplicant(3, applicants, token, "Rejected", accessToken);
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Application rejected failed.";
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task ApproveApplicants(long applicantsID, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                Student applicants = await studentRepository.GetAsync(applicantsID);
                if (applicants != null)
                {
                    applicants.Status = (byte)StudentStatus.Approved;
                    string s = "";
                    (applicants, s) = HistoryDetector.DetectChangesOnRowAction<Student>("Approve", applicants, token);
                    if (await studentRepository.UpdateAsync(applicants) != null)
                    {
                        response.Message = "Application approved successfully.";
                        await SendMessageToApplicant(1, applicants, token, "Approved", accessToken);
                    }
                }
                else
                {
                    response.Message = "Application approved failed.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }

        public async Task SubmitApplicants(long applicantsID, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                Student applicants = await studentRepository.GetAsync(applicantsID);
                Student oldApplicant = HistoryDetector.CloneObject<Student>(applicants);
                if (applicants != null)
                {
                    ApplyingInfo applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicants.ApplyingInfo);
                    List<FeeSetting> feeSettings = await ApiHelper.ApiPostAsync<List<FeeSetting>>("0", "FeeSettings/search", accessToken);
                    FeeSetting feeSetting = feeSettings.Find(x => x.Status == (byte)FeeSettingStatus.Approved && x.FeeId == (byte)FeeTypes.ApplicationFee
                    && x.ObjClassSettingsId.Contains(applyingInfo.ClassSettingId));
                    if (applicants.Status <= (byte)StudentStatus.Saved)
                    {
                        if (feeSetting == null)
                        {
                            applicants.Status = (byte)StudentStatus.Submitted;
                            string s = "";
                            (applicants, s) = HistoryDetector.DetectChangesOnRowAction<Student>("Submit", applicants, token);
                        }
                        else
                        {
                            applicants.Status = (byte)StudentStatus.Saved;
                        }
                        if (applicants.Status == (byte)StudentStatus.Drafted)
                        {
                            string s = "";
                            (applicants, s) = HistoryDetector.DetectChangesOnRowAction<Student>("Save", applicants, token);
                        }
                        if (await studentRepository.UpdateAsync(applicants) != null)
                        {
                            response.Message = "Application submitted successfully.";
                            response.ResponseObj = applicants;

                            if (feeSetting == null)
                            {
                                await SendMessageToApplicant(2, applicants, token, "submitted", accessToken);
                            }
                        }
                    }
                    else
                    {
                        applicants = HistoryDetector.ObjectChangeDetector<Student>(oldApplicant, applicants, token, out bool isChanges);
                        await studentRepository.UpdateAsync(applicants);
                        response.ResponseObj = applicants;
                        response.Message = "Application updated successfully.";
                    }
                }
                else
                {
                    response.Message = "Application submission failed.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task PayApplicants(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                var searchKey = new { applicantId = 0, actionName = "", amount = 0 };
                dynamic data = JsonConvert.DeserializeObject(request.Content, searchKey.GetType());
                Student applicant = await studentRepository.GetAsync((long)data.applicantId);
                string actionName = data.actionName;
                if (applicant != null)
                {
                    try
                    {
                        await SendMessage(applicant, data.amount, token, accessToken);
                        applicant.Status = (byte)StudentStatus.Submitted;
                        (applicant, actionName) = HistoryDetector.DetectChangesOnRowAction<Student>("Submit", applicant, token);
                        //FeeCollection feeCollection = new FeeCollection();
                        ////CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeCollection>
                        ////    (await feeCollectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        ////    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                        //var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);
                        ////feeCollection.Id = codeAndId.Id + 1;
                        //feeCollection.StudentId = model.StudentId != null ? (long)model.StudentId : applicant.Id;
                        //feeCollection.CampusId = applyingInfo.CampusId;
                        //feeCollection.InstituteId = applyingInfo.InstituteId;
                        ////feeCollection.FeeCollectionNo = codeAndId.No;
                        //feeCollection.ClassSettingId = applyingInfo.ClassSettingId;
                        //feeCollection.CollectionModeId = model.CollectionModeId;
                        //feeCollection.Amount = model.Amount;
                        //feeCollection.CollectedDate = model.CollectedDate;
                        //feeCollection.CollectedBy = token.UserID;
                        ////feeCollection.FeeTypeId = (byte)FeeType.Collection;
                        //feeCollection.Status = model.CollectionModeId == (byte)PaymentMode.Cash ? (byte)FeeCollectionStatus.Approved
                        //             : (byte)FeeCollectionStatus.Requested;
                        //(feeCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeCollection>("Create", feeCollection, token);

                        //long feeCollectionDetailsId = await IdGenerator.GenerateChildClassIdAsync<FeeCollectionDetails>
                        //        (await feeCollectionDetailsRepository.GetAsync());
                        //FeeCollectionDetails collectionDetails = new FeeCollectionDetails()
                        //{
                        //    Id = feeCollectionDetailsId + 1,
                        //    FeeCollectionId = feeCollection.Id,
                        //    FeeId = model.FeeID,
                        //    FeeAmount = feeCollection.Amount
                        //};
                        //CodeAndId feePayableCodeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>
                        //    (await feePayableRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        //    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                        //FeePayable feePayable = new FeePayable()
                        //{
                        //    Id = feePayableCodeAndId.Id + 1,
                        //    FeeId = model.FeeID,
                        //    CampusId = token.CampusID,
                        //    InstituteId = token.InstituteID,
                        //    FeePayableNo = feePayableCodeAndId.No,
                        //    ApplicableTypeId = (byte)FeeTypes.ApplicationFee,
                        //    FeeAmount = feeCollection.Amount,
                        //    ApplicableFor = DateTime.UtcNow,
                        //    AppliedDate = DateTime.UtcNow,
                        //    FeeSettingId = model.FeeSettingId,
                        //    StudentId = applicant.Id,
                        //    Status = (byte)Status.Active
                        //};
                        //Campus campus = await campusRepository.GetAsync(applicant.CampusId);
                        //using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        //{
                        await studentRepository.UpdateAsync(applicant);
                        //    await feePayableRepository.AddAsync(feePayable);
                        //    await feeCollectionRepository.AddAsync(feeCollection);
                        //    await feeCollectionDetailsRepository.AddAsync(collectionDetails);

                        //    ReportTemplate report = await reportRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
                        //                                        && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.FeeCollection);
                        //    if (report == null)
                        //    {
                        //        report = await reportRepository.FilterOneAsync(x => x.InstituteId == 0
                        //        && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                        //    }

                        //    var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                        //    var data = new
                        //    {
                        //        StudentNo = applicant.StudentNo,
                        //        StudentName = applicant.StudentName,
                        //        InstituteName = instituteRepository.Get(applicant.InstituteId).InstituteName,
                        //        CampusName = campus.CampusName,
                        //        StudentAddress = "N/A",
                        //        PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(model.CollectedDate),
                        //        PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)model.CollectionModeId),
                        //        CollectedBy = userRepository.Get(feeCollection.CollectedBy).FullName,
                        //        CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                        //        ForwardedBy = "-",
                        //        ForwardedDate = "-",
                        //        ApprovedBy = "-",
                        //        ApprovedDate = "-",
                        //        FeeCollectionNo = feeCollection.FeeCollectionNo,
                        //    };

                        //    report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                        //    string total =
                        //        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                        //            NumberReader.ReadNumberToWords((int)model.Amount));
                        //    response.ResponseObj = new
                        //    {
                        //        report = report,
                        //        campusImage = campusImage,
                        //        total = total,
                        //        studentName = applicant.StudentName
                        //    };
                        //    //transaction.Complete();
                        //}
                        await SendMessage(applicant, data.amount, token, accessToken);
                        response.Message = "Application payment successful.";
                    }
                    catch (Exception e)
                    {
                        response.Message = "Faild to submit your application!";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Faild to submit your application!";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
        }
        public async Task<ResponseMessage> SearchApplicantDetailsByApplicantNo(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                string applicantNo = JsonConvert.DeserializeObject<string>(request.Content);
                if (applicantNo != null)
                {
                    Student applicant = await studentRepository.FilterOneAsync(x => x.StudentNo == applicantNo);
                    if (applicant != null && DataController.IsReturnable(applicant, token))
                    {
                        ApplicantDetailsViewModel applicantsViewModel = new ApplicantDetailsViewModel
                        {
                            Id = applicant.Id,
                            ApplicantNo = applicant.StudentNo,
                            StudentName = applicant.StudentName,
                            ApplyingInfo = applicant.ApplyingInfo,
                            BasicInfo = applicant.BasicInfo,
                            Address = applicant.Address,
                            EducationalQualification = applicant.EducationalQualification,
                            Email = applicant.Email,
                            ExtraQualification = applicant.ExtraQualification,
                            MobileNo = applicant.MobileNo,
                            Status = applicant.Status,
                            DraftedDateString = Formater.FormatDateddMMyyyy(applicant.ObjActionHistory.CreatedDate),
                            History = await HistoryDetector.GetHistory(applicant.ActionHistory, accessToken)
                        };
                        ApplyingInfoViewModel applyingInfoViewModel = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(applicant.ApplyingInfo);
                        ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(applyingInfoViewModel.ClassSettingId.ToString(), "ClassSetting/search", accessToken);
                        CampusesViewModel campus = await ApiHelper.ApiPostAsync<CampusesViewModel>(applyingInfoViewModel.CampusId.ToString(), "Campuses/search", accessToken);
                        ClassGroup classGroup = await ApiHelper.ApiPostAsync<ClassGroup>(applyingInfoViewModel.GroupId.ToString(), "ClassGroup/search", accessToken);
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(applyingInfoViewModel.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        ShiftSection shiftSection = await ApiHelper.ApiPostAsync<ShiftSection>(applyingInfoViewModel.AcademicYearId.ToString(), "ShiftSection/search", accessToken);
                        //ClassSetting classSetting = await classSettingRepository.GetAsync(applyingInfoViewModel.ClassSettingId);
                        ApplyingInfoDetailsViewModel applyingInfoDetailsViewModel = new ApplyingInfoDetailsViewModel()
                        {
                            CampusName = campus.CampusName,
                            ClassName = classSetting.ClassName,
                            GroupName = classGroup.GroupName,
                            AcademicYearName = academicYear.YearName,
                            ShiftName = shiftSection.ShiftSectionName
                        };
                        applicantsViewModel.ApplyingInfoDetails = applyingInfoDetailsViewModel;

                        response.ResponseObj = applicantsViewModel;
                    }
                }
                return response;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<byte> types;
                    if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        var data = await ApiHelper.ApiPostAsync<Institute>(token.InstituteID.ToString(), "Institute/search", accessToken);
                        types = JsonConvert.DeserializeObject<List<byte>>(data.InstituteTypeId);
                    }
                    else
                    {
                        CampusesDetailsViewModel camp = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(token.CampusID.ToString(), "Campuses/search", accessToken);
                        types = camp.CampusType;
                    }
                    if (types.Count > 0)
                    {
                        List<Object> lstTypes = new List<object>();
                        var keys = Enum.GetValues(typeof(InstituteType));
                        foreach (byte type in types)
                        {
                            foreach (var key in keys)
                            {
                                int keyValue = (int)key;
                                if (keyValue == type)
                                {
                                    lstTypes.Add(new { id = keyValue, name = key.ToString() });
                                }
                            }
                        }
                        response.ResponseObj = lstTypes;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task SendMessage(Student applicant, decimal amount, UserAuthorization token, string accessToken)
        {
            var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(applicant.BasicInfo);
            var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);
            var guardianInfo = await studentGurdianRepository.FilterOneAsync(x => x.StudentId == applicant.Id);
            ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(applyingInfo.ClassSettingId.ToString(), "ClassSetting/search", accessToken);
            //ClassSetting classSetting = await classSettingRepository.GetAsync(applyingInfo.ClassSettingId);
            InstituteViewModel institute = await ApiHelper.ApiPostAsync<InstituteViewModel>(applicant.InstituteId.ToString(), "Institute/search", accessToken);
            string sms = " application for class " + classSetting.ClassName + " has been submitted successfully with id " + applicant.StudentNo +
                         " and fee TK" + amount + " has been received.\n" + "-" + institute.InstituteName;
            string applicantMsg = "Dear " + applicant.StudentName + ",\n" + "Your" + sms;

            string sonOrDaughter = basicInfo.GenderId == (byte)Gender.FEMALE ? "daughter's" : "son's";

            string fatherMsg = "Dear " + basicInfo.FatherName + ",\n" + "Your " + sonOrDaughter + sms;

            string motherMsg = "Dear " + basicInfo.MotherName + ",\n" + "Your " + sonOrDaughter + sms;

            string gurdianMsg = "Dear " + guardianInfo.GuardianName + ",\n" + "Your foster child's " + sms;

            IDictionary<string, string> messages = new Dictionary<string, string>();

            messages.Add("MobileNo", applicantMsg);
            messages.Add("BasicInfo:FatherMobileNo", fatherMsg);
            messages.Add("BasicInfo:MotherMobileNo", motherMsg);
            messages.Add("GardianInfo:MobileNo", gurdianMsg);

            await MessengerHelper.RequestToSendSMS<Student>(2, applicant, messages, (byte)MessageSendTo.Student, accessToken);
            //SendMobileSMSViewModel<Student> model = new SendMobileSMSViewModel<Student>();
            //model.ActionId = 2;
            //model.ModelObj = applicant;
            //model.ToWhomAndMessage = messages;
            //string data = JsonConvert.SerializeObject(model);
            //SendMobileSMSRequestViewModel contentModel = new SendMobileSMSRequestViewModel
            //{
            //    EntityModelId = (byte)MessageSendTo.Student,
            //    Data = data
            //};
            //string content = JsonConvert.SerializeObject(contentModel);
            //await ApiHelper.ApiPostAsync<SendMobileSMSViewModel<Student>>(content, "SendMobileSMS/sendSMS", accessToken);
            //await Messenger.SendMobileMessage<Student>(2, token, messages, applicant);
        }
        public async Task SendMessageToApplicant(int actionId, Student applicant, UserAuthorization token, string status, string accessToken)
        {
            var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(applicant.BasicInfo);
            var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);
            var guardianInfo = await studentGurdianRepository.FilterOneAsync(x => x.StudentId == applicant.Id);
            ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(applyingInfo.ClassSettingId.ToString(), "ClassSetting/search", accessToken);
            InstituteViewModel institute = await ApiHelper.ApiPostAsync<InstituteViewModel>(applicant.InstituteId.ToString(), "Institute/search", accessToken);

            string sms = " application for class " + classSetting.ClassName + " has been " + status + ". For more information please contact with us.\n-"
                       + institute.InstituteName;
            string applicantMsg = "Dear " + applicant.StudentName + ",\n" + "Your" + sms;

            string sonOrDaughter = basicInfo.GenderId == (byte)Gender.FEMALE ? "daughter's" : "son's";

            string fatherMsg = "Dear " + basicInfo.FatherName + ",\n" + "Your " + sonOrDaughter + sms;

            string motherMsg = "Dear " + basicInfo.MotherName + ",\n" + "Your " + sonOrDaughter + sms;

            string gurdianMsg = "Dear " + guardianInfo.GuardianName + ",\n" + "Your foster child's" + sms;

            IDictionary<string, string> messages = new Dictionary<string, string>();

            messages.Add("MobileNo", applicantMsg);
            messages.Add("BasicInfo:FatherMobileNo", fatherMsg);
            messages.Add("BasicInfo:MotherMobileNo", motherMsg);
            messages.Add("GardianInfo:MobileNo", gurdianMsg);

            await MessengerHelper.RequestToSendSMS<Student>(actionId, applicant, messages, (byte)MessageSendTo.Student, accessToken);
            //await Messenger.SendMobileMessage<Student>(actionId, token, messages, applicant);
        }        
    }
}
