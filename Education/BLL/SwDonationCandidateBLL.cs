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
    public class SwDonationCandidateBLL
    {
        private readonly IRepository<DonationCandidate> donationCandidateRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<StudentDocument> studentDocumentRepository;

        public SwDonationCandidateBLL(IRepository<DonationCandidate> donationCandidateRepository, IRepository<Student> studentRepository,
            IRepository<ClassSetting> classSettingRepository, IRepository<ClassName> classNameRepository,
            IRepository<StudentDocument> studentDocumentRepository)
        {
            this.donationCandidateRepository = donationCandidateRepository;
            this.studentRepository = studentRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.studentDocumentRepository = studentDocumentRepository;
        }
        public async Task<ResponseMessage> SaveDonationCandidate(DonationCandidateViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            string destinationPath = "";
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationCandidate>(await donationCandidateRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                Student student = await studentRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID && x.StudentNo == model.StudentNo);
                if (student != null)
                {
                    StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                    var data = new DonationCandidateBasicInfo
                    {
                        Email = student.Email,
                        Mobile = student.MobileNo,
                        FathersEmail = studentBasicInfo.FatherEmail,
                        FathersMobile = studentBasicInfo.FatherMobileNo,
                        FathersName = studentBasicInfo.FatherName,
                        MothersEmail = studentBasicInfo.MotherEmail,
                        FathersProfessionId = studentBasicInfo.FatherProfessionId,
                        GenderId = studentBasicInfo.GenderId,
                        MothersMobile = studentBasicInfo.MotherMobileNo,
                        MothersName = studentBasicInfo.MotherName,
                        MothersProfessionId = studentBasicInfo.MotherProfessionId
                    };
                    string candidateBasicInfo = JsonConvert.SerializeObject(data);

                    DonationCandidate donationCandidate = new DonationCandidate()
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        DonationCandidateNo = codeAndId.No,
                        ClassSettingId = student.ClassSettingId,
                        DateOfBirth = studentBasicInfo.DateOfBirth,
                        EnrollmentDate = model.EnrollmentDate,
                        FinancialStatus = model.FinancialStatus,
                        StudentId = student.Id,
                        CandidateBasicInfo = candidateBasicInfo,
                        Address = student.Address,
                        AdmissionDate = AppHelper.GetDateWithTimeSpan((DateTime)AppHelper.GetStudentDate(student)),
                        AppliedBy = model.AppliedBy,
                        AppliedDate = DateTime.UtcNow,
                        CandidateName = student.StudentName,
                        GurdianInformation = student.GardianInfo,
                        Recomend = model.Recomend,
                        Status = (byte)Status.Active,
                        CandidatePhoto = model.FileName != null ? FileUploader.UploadFileToCDrive(model.CandidatePhoto, "DonationCandidateImages", model.FileName) : null,
                    };
                    (donationCandidate, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationCandidate>("Create", donationCandidate, token);
                    DonationCandidate result = await donationCandidateRepository.AddAsync(donationCandidate);

                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.Message = "Donation Candidate Saved Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        File.Delete(destinationPath);
                        response.Message = "Donation Candidate Saved Failed";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                File.Delete(destinationPath);
                response.Message = "Failed To Create Donation Candidate! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDonationCandidate(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationCandidate donationCandidate = await donationCandidateRepository.GetAsync(id);
                    if (donationCandidate != null && DataController.IsReturnable(donationCandidate, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DonationCandidate>(donationCandidate, "CandidateId"))
                        {
                            await donationCandidateRepository.DeleteAsync(donationCandidate);
                            response.Message = "Donation Candidate Deleted Successfully with id: " +
                                donationCandidate.DonationCandidateNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = donationCandidate;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Donation Candidate";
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
        public async Task<ResponseMessage> SearchDonationCandidateForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<DonationCandidate> donationCandidates, long count) = await TableDataProvider.GetTableData2<DonationCandidate>(request.Content, token);
                List<DonationCandidateDetailsViewModel> donationCandidateDetailsViewModels = new List<DonationCandidateDetailsViewModel>();
                if (donationCandidates.Count > 0)
                {
                    foreach (DonationCandidate donationCandidate in donationCandidates)
                    {
                        DonationCandidateDetailsViewModel donationCandidateDetailsViewModel =
                            new DonationCandidateDetailsViewModel
                            {
                                Id = donationCandidate.Id,
                                CandidateNo = donationCandidate.DonationCandidateNo,
                                CandidateName = donationCandidate.CandidateName,
                                ClassName = classNameRepository.Get(classSettingRepository.Get(donationCandidate.ClassSettingId).ClassNameId).Name,
                                EnrollmentDate = donationCandidate.EnrollmentDate,
                                EnrollmentDateString = Formater.FormatDateddMMyyyy(donationCandidate.EnrollmentDate),
                                FinancialStatus = donationCandidate.FinancialStatus,
                                InstituteId = donationCandidate.InstituteId,
                                CampusId = donationCandidate.CampusId,
                                Status = donationCandidate.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(donationCandidate.Status),
                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(donationCandidate, "CandidateId")
                            };
                        donationCandidateDetailsViewModels.Add(donationCandidateDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = donationCandidateDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, DonationCandidate>(request.Content, "Status", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchCandidateDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DonationCandidate donationCandidate = await donationCandidateRepository.GetAsync(id);

                    if (donationCandidate != null)
                    {
                        Student student = await studentRepository.GetAsync(donationCandidate.StudentId);

                        string content = " { instituteId : " + student.InstituteId + ", campusId : " + student.CampusId + ", academicYearId : " + student.AcademicYearId + "}";
                        GetStudentDetailsDataViewModel modelData = await ApiHelper.ApiPostAsync<GetStudentDetailsDataViewModel>(content, "CommonService/studentDetailsData", accessToken);

                        DonationCandidateDetailsViewModel donationCandidateDetailsViewModel = new DonationCandidateDetailsViewModel
                        {
                            Id = donationCandidate.Id,
                            CampusId = donationCandidate.CampusId,
                            CampusName = modelData.CampusName,
                            CandidateName = donationCandidate.CandidateName,
                            CandidateNo = donationCandidate.DonationCandidateNo,
                            StudentNo = student.StudentNo,
                            CandidatePhoto = donationCandidate.CandidatePhoto,
                            EnrollmentDateString = Formater.FormatDateddMMyyyy(donationCandidate.EnrollmentDate),
                            Status = donationCandidate.Status,

                            AdmissionDateString = Formater.FormatDateddMMyyyy(donationCandidate.AdmissionDate),
                            DateOfBirthString = Formater.FormatDateddMMyyyy(donationCandidate.DateOfBirth),
                            StatusName = Formater.GetEnumValueDescription<Status>(donationCandidate.Status),
                            ClassName = classNameRepository.Get(classSettingRepository.Get(donationCandidate.ClassSettingId).ClassNameId).Name,
                            AppliedBy = donationCandidate.AppliedBy,
                            AppliedDateString = Formater.FormatDateddMMyyyy(donationCandidate.AppliedDate),
                            ActionHistory = await HistoryDetector.GetHistory(donationCandidate.ActionHistory, accessToken),
                            FileForView = ImageConverter.ConvertToBase64FormCDrive("DonationCandidateImages", donationCandidate.CandidatePhoto)
                        };
                        StudentAddressJson studentAddress = JsonConvert.DeserializeObject<StudentAddressJson>(student.Address);
                        StudentAddressDetailsViewModel studentAddressDetailsViewModel = new StudentAddressDetailsViewModel
                        {
                            PermanentDistrictName = modelData.Districts.Find(x => x.Id == studentAddress.PermanentDistrictId).DistrictName,
                            PermanentPostCode = modelData.PostOffices.Find(x => x.Id == studentAddress.PermanentPostOfficeId).PostCode,
                            PermanentPostOfficeName = modelData.PostOffices.Find(x => x.Id == studentAddress.PermanentPostOfficeId).PostOfficeName,
                            PermanentUpazilaName = modelData.Upazilas.Find(x => x.Id == studentAddress.PermanentUpazilaId).UpazilaName,
                            PermanentRoadBlockSector = studentAddress.PermanentRoadBlockSector,
                            PermanentVillageHouse = studentAddress.PermanentVillageHouse,
                            PresentDistrictName = modelData.Districts.Find(x => x.Id == studentAddress.PresentDistrictId).DistrictName,
                            PresentPostCode = modelData.PostOffices.Find(x => x.Id == studentAddress.PresentPostOfficeId).PostCode,
                            PresentPostOfficeName = modelData.PostOffices.Find(x => x.Id == studentAddress.PresentPostOfficeId).PostOfficeName,
                            PresentRoadBlockSector = studentAddress.PresentRoadBlockSector,
                            PresentUpazilaName = modelData.Upazilas.Find(x => x.Id == studentAddress.PresentUpazilaId).UpazilaName,
                            PresentVillageHouse = studentAddress.PresentVillageHouse
                        };
                        StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                        DonationCandidateBasicInfoDetails basicInfoDetails = new DonationCandidateBasicInfoDetails
                        {
                            Email = student.Email,
                            FathersEmail = studentBasicInfo.FatherEmail,
                            FathersMobile = studentBasicInfo.FatherMobileNo,
                            FathersName = studentBasicInfo.FatherName,
                            FathersProfessionName = modelData.Professions.Find(x => x.Id == studentBasicInfo.FatherProfessionId).ProfessionName,
                            GenderName = Formater.GetEnumValueDescription<Gender>(studentBasicInfo.GenderId),
                            Mobile = student.MobileNo,
                            MothersEmail = studentBasicInfo.MotherEmail,
                            MothersMobile = studentBasicInfo.MotherMobileNo,
                            MothersName = studentBasicInfo.MotherName,
                            MothersProfessionName = modelData.Professions.Find(x => x.Id == studentBasicInfo.MotherProfessionId).ProfessionName
                        };
                        StudentGuardianDetailsJson studentGuardianDetails = JsonConvert.DeserializeObject<StudentGuardianDetailsJson>(student.GardianInfo);
                        StudentGurdianDetailsViewModel studentGurdianDetails = new StudentGurdianDetailsViewModel
                        {
                            GuardianName = studentGuardianDetails.GuardianName,
                            RelationShipName = modelData.RelationShip.Find(x => x.Id == studentGuardianDetails.RelationShipId).RelationShipName,
                            ProfessionName = modelData.Professions.Find(x => x.Id == studentGuardianDetails.ProfessionId).ProfessionName,
                            Email = studentGuardianDetails.Email,
                            MobileNo = studentGuardianDetails.MobileNo,
                            RoadBlockSector = studentGuardianDetails.RoadBlockSector,
                            PostCode = studentGuardianDetails.PostCode,
                            PostOfficeName = modelData.PostOffices.Find(x => x.Id == studentGuardianDetails.PostOfficeId).PostOfficeName,
                            DistrictUpazilaName = modelData.Upazilas.Find(x => x.Id == studentGuardianDetails.DistrictId).UpazilaName,
                            DistrictName = modelData.Districts.Find(x => x.Id == studentGuardianDetails.DistrictId).DistrictName,
                            CountryName = modelData.Countries.Find(x => x.Id == studentGuardianDetails.CountryId).CountryName,
                            VillageHouse = studentGuardianDetails.VillageHouse
                        };
                        List<Recommand> recommands = JsonConvert.DeserializeObject<List<Recommand>>(donationCandidate.Recomend);
                        List<RecommandDetails> recommandDetails = new List<RecommandDetails>();
                        foreach (var recommand in recommands)
                        {
                            RecommandDetails recommanddetail = new RecommandDetails
                            {
                                Name = recommand.Name,
                                MobileNo = recommand.MobileNo,
                                Address = recommand.Address,
                                Designation = recommand.Designation,
                                RecommendedDateString = Formater.FormatDateddMMyyyy(recommand.RecommendedDate),
                                Note = recommand.Note
                            };
                            recommandDetails.Add(recommanddetail);
                        }
                        FinancialStatus financialStatus = JsonConvert.DeserializeObject<FinancialStatus>(donationCandidate.FinancialStatus);
                        FinancialStatusDetails financialStatusDetails = new FinancialStatusDetails
                        {
                            FatherIncome = financialStatus.Father > 0 ? modelData.MonthlyIncomes.Find(x => x.Id == financialStatus.Father).IncomeFromRange + " - " +
                               modelData.MonthlyIncomes.Find(x => x.Id == financialStatus.Father).IncomeToRange : null,
                            MotherIncome = financialStatus.Father > 0 ? modelData.MonthlyIncomes.Find(x => x.Id == financialStatus.Mother).IncomeFromRange + " - " +
                                 modelData.MonthlyIncomes.Find(x => x.Id == financialStatus.Mother).IncomeToRange : null,
                            Brother = financialStatus.Brother,
                            Sister = financialStatus.Sister
                        };
                        donationCandidateDetailsViewModel.RecommandDetails = recommandDetails;
                        donationCandidateDetailsViewModel.FinancialStatusDetails = financialStatusDetails;
                        donationCandidateDetailsViewModel.GurdianInformationDetails = studentGurdianDetails;
                        donationCandidateDetailsViewModel.CandidateBasicInfo = basicInfoDetails;
                        donationCandidateDetailsViewModel.AddressDetails = studentAddressDetailsViewModel;
                        response.ResponseObj = donationCandidateDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation candidate";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchCandidateBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "CandidateName", No = "DonationCandidateNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<DonationCandidate> donationCandidates = new List<DonationCandidate>();
                if (decision != null)
                {
                    donationCandidates = await DataController.GetDataList<DonationCandidate>(token);
                    if (decision == "MobileNo")
                    {
                        donationCandidates = donationCandidates.Where(x => JsonConvert.DeserializeObject<DonationCandidateBasicInfo>
                        (x.CandidateBasicInfo).Mobile.Contains(key) && x.Status == (byte)Status.Active).ToList();
                    }
                    else
                    {
                        donationCandidates = donationCandidates.Where(e => e[decision].ToString().ToLower().Contains(key)
                        && e.Status == (byte)Status.Active).ToList();
                    }
                }
                response.ResponseObj = new { donationCandidates = donationCandidates };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationCandidateAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);

                DonationCandidate donationCandidate = await donationCandidateRepository.FilterOneAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.StudentId == id);
                if (donationCandidate != null)
                {
                    if (donationCandidate.Status == (byte)Status.Active)
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "This student is already a donation candidate.";
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "This student is already a donation candidate but inactive.";
                    }

                }
                else
                {
                    Student student = await studentRepository.GetAsync(id);
                    string content = " { instituteId : " + student.InstituteId + ", campusId : " + student.CampusId + ", academicYearId : " + student.AcademicYearId + "}";
                    GetStudentDetailsDataViewModel modelData = await ApiHelper.ApiPostAsync<GetStudentDetailsDataViewModel>(content, "CommonService/studentDetailsData", accessToken);

                    if (student != null)
                    {
                        StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel();
                        if (student.ApplyingInfo != null)
                        {
                            ApplyingInfoViewModel applyingInfo = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(student.ApplyingInfo);

                            studentDetailsViewModel.StudentId = student.Id;
                            studentDetailsViewModel.CampusId = student.CampusId;
                            studentDetailsViewModel.CampusName = modelData.CampusName;
                            studentDetailsViewModel.AcademicYearId = student.AcademicYearId;
                            studentDetailsViewModel.GroupsId = applyingInfo.GroupId;
                            studentDetailsViewModel.ClassSettingId = student.ClassSettingId;
                            studentDetailsViewModel.ClassName = classNameRepository.Get(classSettingRepository.Get(student.ClassSettingId).ClassNameId).Name;
                            studentDetailsViewModel.StudentNo = student.StudentNo;
                            studentDetailsViewModel.StudentName = student.StudentName;
                            studentDetailsViewModel.ClassRoll = student.ClassRoll;
                            studentDetailsViewModel.MobileNo = student.MobileNo;
                            studentDetailsViewModel.Email = student.Email;
                            studentDetailsViewModel.StudentDateString = Formater.FormatDateddMMyyyy(student.LatestStudentDate);
                            studentDetailsViewModel.Status = student.Status;
                        }
                        StudentAddressDetailsViewModel studentAddressDetailsViewModel = new StudentAddressDetailsViewModel();
                        if (student.Address != null)
                        {
                            StudentAddressJson studentAddress = JsonConvert.DeserializeObject<StudentAddressJson>(student.Address);
                            studentAddressDetailsViewModel.PermanentDistrictName = modelData.Districts.Find(x => x.Id == studentAddress.PermanentDistrictId).DistrictName;
                            studentAddressDetailsViewModel.PermanentPostCode = modelData.PostOffices.Find(x => x.Id == studentAddress.PermanentPostOfficeId).PostCode;
                            studentAddressDetailsViewModel.PermanentPostOfficeName = modelData.PostOffices.Find(x => x.Id == studentAddress.PermanentPostOfficeId).PostOfficeName;
                            studentAddressDetailsViewModel.PermanentUpazilaName = modelData.Upazilas.Find(x => x.Id == studentAddress.PermanentUpazilaId).UpazilaName;
                            studentAddressDetailsViewModel.PermanentRoadBlockSector = studentAddress.PermanentRoadBlockSector;
                            studentAddressDetailsViewModel.PermanentVillageHouse = studentAddress.PermanentVillageHouse;
                            studentAddressDetailsViewModel.PresentDistrictName = modelData.Districts.Find(x => x.Id == studentAddress.PresentDistrictId).DistrictName;
                            studentAddressDetailsViewModel.PresentPostCode = modelData.PostOffices.Find(x => x.Id == studentAddress.PresentPostOfficeId).PostCode;
                            studentAddressDetailsViewModel.PresentPostOfficeName = modelData.PostOffices.Find(x => x.Id == studentAddress.PresentPostOfficeId).PostOfficeName;
                            studentAddressDetailsViewModel.PresentRoadBlockSector = studentAddress.PresentRoadBlockSector;
                            studentAddressDetailsViewModel.PresentUpazilaName = modelData.Upazilas.Find(x => x.Id == studentAddress.PresentUpazilaId).UpazilaName;
                            studentAddressDetailsViewModel.PresentVillageHouse = studentAddress.PresentVillageHouse;

                        }
                        StudentBasicInfoDetailsViewModel studentBasicInfoDetailsViewModel = new StudentBasicInfoDetailsViewModel();
                        if (student.BasicInfo != null)
                        {
                            long districtOfBirthId;
                            StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);

                            studentBasicInfoDetailsViewModel.DateOfBirthString = Formater.FormatDateddMMyyyy(studentBasicInfo.DateOfBirth);
                            studentBasicInfoDetailsViewModel.DistrictOfBirthName = Int64.TryParse(studentBasicInfo.BirthDistrictId, out districtOfBirthId) == true
                                && districtOfBirthId > 0 ? modelData.Districts.Find(x => x.Id == districtOfBirthId).DistrictName : null;
                            studentBasicInfoDetailsViewModel.CountryOfBirthName = modelData.Countries.Find(x => x.Id == studentBasicInfo.BirthCountryId).CountryName;
                            studentBasicInfoDetailsViewModel.NationalityName = modelData.Countries.Find(x => x.Id == studentBasicInfo.NationalityId).NationalityName;
                            studentBasicInfoDetailsViewModel.CitizenCertificateNo = studentBasicInfo.CitizenCertificateNo;
                        }
                        StudentGurdianDetailsViewModel studentGurdianDetailsViewModel = new StudentGurdianDetailsViewModel();
                        if (student.GardianInfo != null)
                        {
                            StudentGuardianDetailsJson studentGuardianDetails = JsonConvert.DeserializeObject<StudentGuardianDetailsJson>(student.GardianInfo);

                            studentGurdianDetailsViewModel.GuardianName = studentGuardianDetails.GuardianName;
                            studentGurdianDetailsViewModel.RelationShipName = modelData.RelationShip.Find(x => x.Id == studentGuardianDetails.RelationShipId).RelationShipName;
                            studentGurdianDetailsViewModel.ProfessionName = modelData.Professions.Find(x => x.Id == studentGuardianDetails.ProfessionId).ProfessionName;
                            studentGurdianDetailsViewModel.Email = studentGuardianDetails.Email;
                            studentGurdianDetailsViewModel.MobileNo = studentGuardianDetails.MobileNo;
                            studentGurdianDetailsViewModel.RoadBlockSector = studentGuardianDetails.RoadBlockSector;
                            studentGurdianDetailsViewModel.PostCode = studentGuardianDetails.PostCode;
                            studentGurdianDetailsViewModel.PostOfficeName = modelData.PostOffices.Find(x => x.Id == studentGuardianDetails.PostOfficeId).PostOfficeName;
                            studentGurdianDetailsViewModel.DistrictUpazilaName = modelData.Upazilas.Find(x => x.Id == studentGuardianDetails.DistrictId).UpazilaName;
                            studentGurdianDetailsViewModel.DistrictName = modelData.Districts.Find(x => x.Id == studentGuardianDetails.DistrictId).DistrictName;
                            studentGurdianDetailsViewModel.CountryName = modelData.Countries.Find(x => x.Id == studentGuardianDetails.CountryId).CountryName;
                            studentGurdianDetailsViewModel.VillageHouse = studentGuardianDetails.VillageHouse;
                        }
                        List<StudentDocument> studentDocuments = await studentDocumentRepository.FilterListAsync(x => x.StudentId == student.Id);
                        StudentDocument studentDocument = studentDocuments.Find(x => x.DocumentName == "Photo");
                        StudentDocumentViewModel studentDocumentViewModel = new StudentDocumentViewModel();
                        if (studentDocuments != null)
                        {
                            studentDocumentViewModel.FileName = studentDocument.FileName;
                            studentDocumentViewModel.FileForView = ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", studentDocument.FileName);
                        }
                        DonationCandidateAddViewModel donationCandidateAddViewModel = new DonationCandidateAddViewModel()
                        {
                            AddressDetails = studentAddressDetailsViewModel,
                            GurdianInfo = studentGurdianDetailsViewModel,
                            StudentBasicInfo = studentBasicInfoDetailsViewModel,
                            StudentDetails = studentDetailsViewModel,
                            StudentDocument = studentDocumentViewModel
                        };
                        response.ResponseObj = donationCandidateAddViewModel;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = " Your student id is incorrect or this student is not approved.";
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
