using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;
using System.Dynamic;

namespace Education.BLL
{
    public class StudentBLL
    {
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<Subject> subjectRepository;
        private readonly AddressFormater addressFormater;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassGroup> classGroupRepository;
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        private readonly IRepository<Student> applicantRepository;
        private readonly IRepository<StudentDocument> studentDocumentRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<StudentGurdian> studentGurdianRepository;
        public string _message;
        public StudentBLL(IRepository<Student> studentRepository, IRepository<ClassSetting> classSettingRepository,
            IRepository<ShiftSection> shiftSectionRepository,
            IRepository<ClassGroup> classGroupRepository, IRepository<Student> applicantRepository,
            IRepository<StudentDocument> studentDocumentRepository, IRepository<ClassName> classNameRepository,
            IRepository<StudentGurdian> studentGurdianRepository, IRepository<Subject> subjectRepository, 
            AddressFormater addressFormater)
        {
            this.studentRepository = studentRepository;
            this.classSettingRepository = classSettingRepository;
            this.shiftSectionRepository = shiftSectionRepository;
            this.classGroupRepository = classGroupRepository;
            this.subjectRepository = subjectRepository;
            this.addressFormater = addressFormater;
            this.applicantRepository = applicantRepository;
            this.studentDocumentRepository = studentDocumentRepository;
            this.classNameRepository = classNameRepository;
            this.studentGurdianRepository = studentGurdianRepository;
        }
        public async Task<ResponseMessage> SearchStudentsForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    (List<Student> students, long count) = await TableDataProvider.GetTableData2<Student>(request.Content, token,
                        x => x.Status >= (byte)StudentStatus.Imported);
                    List<StudentDetailsViewModel> studentsViewModels = new List<StudentDetailsViewModel>();
                    if (students.Count > 0)
                    {
                        foreach (Student student in students)
                        {
                            StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                            var ClassSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
                            ApplyingInfoViewModel applyingInfo = JsonConvert.DeserializeObject<ApplyingInfoViewModel>(student.ApplyingInfo);
                            StudentDetailsViewModel studentsViewModel = new StudentDetailsViewModel
                            {
                                Id = student.Id,
                                StudentId = student.Id,
                                StudentName = studentBasicInfo.FirstName + " " + studentBasicInfo.Surname,
                                StudentNo = student.Status > (byte)StudentStatus.Imported ? student.StudentNo : "Not Generated",
                                Email = student.Email,
                                MobileNo = student.MobileNo,
                                CalssGroupName = classGroupRepository.Get(applyingInfo.GroupId).GroupName,
                                Status = student.Status,
                                ClassSettingId = student.ClassSettingId,
                                InstituteId = student.InstituteId,
                                CampusId = student.CampusId,
                                ClassName = classNameRepository.Get(ClassSetting.ClassNameId).Name + '-' + ClassSetting.ClassKey,
                                FatherName = studentBasicInfo.FatherName,
                                StatusName = Formater.GetEnumValueDescription<StudentStatus>(student.Status)
                            };
                            studentsViewModels.Add(studentsViewModel);
                        }
                    }
                    response.ResponseObj = new
                    {
                        data = studentsViewModels,
                        numberOfRow = count,
                        studentDateOption = TableDataProvider.GetJasonTableValueAndId<Student>(request.Content, token, "ObjActionHistory", "StudentDate"),
                        classNameOption = TableDataProvider.GetNestedReferenceTableValueAndId<ClassSetting, Student, ClassName>(
                            request.Content, "ClassSettingId", new string[] { "ClassNameId", "ClassKey" }, token, new string[] { "Name" }),
                        statusVal = TableDataProvider.GetAllStatusWithDefaultValue<StudentStatus, Student>(request.Content, "[7,8,9,10,11,12]", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentsByClass(RequestMessage requestMessage, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long classSettingId = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (classSettingId > 0)
                {
                    List<Student> students = await DataController.GetDataList<Student>(token);
                    students = students.Where(x => x.ClassSettingId == classSettingId).ToList();
                    if (students.Count > 0)
                    {
                        List<StudentsViewModel> studentsViewModels = new List<StudentsViewModel>();

                        foreach (Student student in students)
                        {
                            var studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                            var ClassSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
                            StudentDetailsViewModel studentsViewModel = new StudentDetailsViewModel
                            {
                                StudentId = student.Id,
                                StudentName = student.StudentName,
                                StudentNo = student.StudentNo,
                                Email = student.Email,
                                MobileNo = student.MobileNo,
                                Status = student.Status,
                                ClassSettingId = student.ClassSettingId,
                                InstituteId = student.InstituteId,
                                LatestStudentDate = student.LatestStudentDate,
                                CampusId = student.CampusId,
                                ClassName = classNameRepository.Get(ClassSetting.ClassNameId).Name,
                                FatherName = studentBasicInfo.FatherName,
                                StatusName = Formater.GetEnumValueDescription<StudentStatus>(student.Status)
                            };
                            studentsViewModels.Add(studentsViewModel);
                        }
                        response.ResponseObj = studentsViewModels;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Student";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStudent(StudentsViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Student student = await studentRepository.GetAsync(model.Id);
                Student oldApplicant = HistoryDetector.CloneObject<Student>(student);

                var studentGurdian = await studentGurdianRepository.FilterOneAsync(x =>
                       x.StudentId == student.Id);
                if (student != null && DataController.IsReturnable(student, token))
                {
                    bool isChanges = false;
                    StudentHistoryViewModel viewModel = new StudentHistoryViewModel();
                    if (student.StudentHistory != null)
                    {
                        viewModel = JsonConvert.DeserializeObject<StudentHistoryViewModel>(student.StudentHistory);
                    }
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        student.Status = model.Status > 0 ? (byte)model.Status : student.Status;
                        if (model.Status != (byte)StudentStatus.Passed)
                            (student, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Student>(model.ActionName, student, token, model.ActionReason);
                        if (model.Status == (byte)StudentStatus.Passed)
                        {
                            ClassSetting classSetting = await classSettingRepository.GetAsync(student.ClassSettingId);

                            List<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x =>
                            x.ClassNameId == classSetting.ClassNameId && !x.IsPrevEduQual && x.ClassGroupId == classSetting.ClassGroupId
                                && x.Status == (byte)Status.Active);
                            ClassSetting nextClass = null;
                            if (classSettings.Count > 1)
                            {
                                nextClass = classSettings.FirstOrDefault(x => x.Sequence == classSetting.Sequence + 1);
                            }
                            else
                            {
                                nextClass = await classSettingRepository.FilterOneAsync(x => student.InstituteId == x.InstituteId
                                    && (student.CampusId == x.CampusId || x.CampusId == 0) && x.Sequence == classSetting.Sequence + 1
                                    && x.ClassGroupId == classSetting.ClassGroupId && !x.IsPrevEduQual && x.Status == (byte)Status.Active);
                            }
                            AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(student.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                            var s = academicYear.EndDate.Date.AddDays(1);
                            AcademicYear nextAcademicYear = await DataController.GetCampusDataIfHasElseInstituteData<AcademicYear>(x =>
                                x.StartDate.Date == academicYear.EndDate.Date.AddDays(1) && x.Status == (byte)Status.Active, token);
                            if ((nextAcademicYear != null || model.IsPassInSameAcademicYear) && nextClass != null)
                            {
                                var studentHistory = new StudentPassedHistoryViewModel
                                {
                                    AcademicYearId = student.AcademicYearId,
                                    ClassSettingId = student.ClassSettingId,
                                    ClassRoll = student.ClassRoll,
                                    Reason = model.ActionReason,
                                    PrevStudentDate = student.LatestStudentDate
                                };
                                List<StudentPassedHistoryViewModel> passedHistory = new List<StudentPassedHistoryViewModel>();
                                if (viewModel.Passed != null)
                                {
                                    passedHistory = viewModel.Passed;
                                }
                                passedHistory.Add(studentHistory);
                                if (passedHistory != null)
                                    viewModel.Passed = passedHistory;
                                //(student, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Student>("Pass", student, token);

                                //pass student to next class and next academic year with new roll
                                if (!model.IsPassInSameAcademicYear)
                                    student.AcademicYearId = nextAcademicYear.Id;
                                student.ClassSettingId = nextClass.Id;
                                student.ClassRoll = await ClassRollGenerator.GenerateClassRoll(
                                    model.IsPassInSameAcademicYear ? academicYear.Id : nextAcademicYear.Id, nextClass.Id, token);
                                student.Status = (byte)StudentStatus.Student;
                                if (!model.IsPassInSameAcademicYear)
                                    student.LatestStudentDate = nextAcademicYear.StartDate;
                                else
                                    student.LatestStudentDate = model.ActionDate;

                                //go to finance api----------------      await ApiHelper.ApiPostAsyn<>(student.ToString(), "CommonOperation/search", accessToken);

                                //await commonOperationBLL.GenerateStudentFeePayableById(student, token, response);
                            }
                            else
                            {
                                response.Message = "There is no any " + (nextClass != null ? "academic year" : "class") + " to pass this student";
                                response.StatusCode = (byte)StatusCode.Failed;
                                return response;
                            }
                        }
                        if (viewModel.Passed != null)
                            student.StudentHistory = JsonConvert.SerializeObject(viewModel);
                    }
                    else
                    {
                        student.MobileNo = model.MobileNo;
                        student.Email = model.Email;
                        //student.GardianInfo = model.GardianInfo;
                        student.BasicInfo = model.BasicInfo;
                        student.StudentName = model.StudentName;
                        student.Address = model.Address;
                        student.EducationalQualification = model.EducationalQualification;
                        //await userBLL.UpdateUserName(student.Id, (byte)PersonType.Student, model.StudentName, token);
                        HistoryDetector.ObjectChangeDetector<Student>(oldApplicant, student, token, out isChanges);
                    }
                    if (model.GardianInfo != null)
                    {
                        var data = JsonConvert.DeserializeObject<StudentGurdian>(model.GardianInfo);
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
                        studentGurdian.Status = model.Status > 0 ? (byte)model.Status : data.Status;
                        //await userBLL.UpdateUserName(studentGurdian.Id, (byte)PersonType.Guardian, data.GuardianName, token);
                        await studentGurdianRepository.UpdateAsync(studentGurdian);
                    }
                    Student result = null;
                    if (isChanges)
                        result = await studentRepository.UpdateAsync(student);
                    if (result != null)
                    {
                        string reasonDetails = " from " + token.InstituteName + " - " + token.CampusName + " on "
                            + Formater.FormatDateddMMyyyy(model.ActionDate) + ".\n" +
                            "Please contract to office if any query.";
                        response.StatusCode = (byte)StatusCode.Success;
                        if (model.Status == (byte)StudentStatus.Expelled)
                        {
                            response.Message = "Student expelled successfully.";
                            await SendMessageForStudentship(9, student, token, "expelled" + reasonDetails, accessToken);
                        }
                        else if (model.Status == (byte)StudentStatus.Passed)
                        {
                            response.Message = "Student passed successfully.";
                            await SendMessageForStudentship(8, student, token, "passed" + reasonDetails, accessToken);
                        }
                        else if (model.Status == (byte)StudentStatus.Rejected)
                        {
                            response.Message = "Student rejected successfully.";
                            await SendMessageForStudentship(7, student, token, "rejected" + reasonDetails, accessToken);
                        }
                        else if (model.Status == (byte)StudentStatus.Terminated)
                        {
                            response.Message = "Student terminated successfully.";
                            await SendMessageForStudentship(10, student, token, "terminated" + reasonDetails, accessToken);
                        }
                        else if (model.Status == (byte)StudentStatus.Transfered)
                        {
                            response.Message = "Student transfered successfully.";
                            await SendMessageForStudentship(11, student, token, "transfered" + reasonDetails, accessToken);
                        }
                        else
                        {
                            response.ResponseObj = new { student = result, gurdian = studentGurdian };
                            response.Message = "Student Updated Successfully";
                        }
                    }
                    response.ResponseObj = new { student = student, gurdian = studentGurdian };
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Student! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudent(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Student student = await studentRepository.GetAsync(id);
                    if (student != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = student;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Student> students = await DataController.GetDataList<Student>(token);
                    if (students.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = students;
                    }
                    else
                    {
                        response.Message = "Not found any student";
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
        public async Task<ResponseMessage> SearchStudentBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "StudentName", No = "StudentNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<Student> students = new List<Student>();
                if (decision != null)
                {
                    students = await DataController.GetDataList<Student>(token);
                    students = students.Where(e => e[decision].ToString().ToLower().Contains(key)
                                && e.Status >= (byte)StudentStatus.Student).ToList();
                }
                response.ResponseObj = students;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentByNo(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                string studentNo = JsonConvert.DeserializeObject<string>(request.Content);
                if (studentNo != null)
                {
                    Student student = await studentRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID && x.StudentNo == studentNo);
                    if (student != null && DataController.IsReturnable(student, token))
                    {
                        StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                        StudentAddressJson studentAddress = JsonConvert.DeserializeObject<StudentAddressJson>(student.Address);
                        PersonSearchDataViewModel model = new PersonSearchDataViewModel();
                        model.Id = student.Id;
                        model.Name = student.StudentName;
                        model.FathersName = studentBasicInfo.FatherName;
                        model.Mobile = student.MobileNo;
                        model.Email = student.Email;
                        model.Status = student.Status;
                        model.Address = await addressFormater.FormatAddress(new AddressViewModel
                        {
                            District = studentAddress.PresentDistrictId.ToString(),
                            PostCode = studentAddress.PresentPostCode,
                            PostOffice = studentAddress.PresentPostOfficeId,
                            RoadBlockSector = studentAddress.PresentRoadBlockSector,
                            Upazila = studentAddress.PresentUpazilaId,
                            VillageHouse = studentAddress.PresentVillageHouse
                        }, accessToken);

                        response.ResponseObj = model;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + studentNo;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + studentNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchByNo(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string id = JsonConvert.DeserializeObject<string>(request.Content);
                if (token.UserRoles.Count > 0 && id != null)
                {
                    Student student = await studentRepository.FilterOneAsync(x => x.StudentNo == id && x.InstituteId == token.InstituteID);
                    if (student != null && DataController.IsReturnable(student, token))
                    {
                        var ClassSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
                        var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(student.ApplyingInfo);
                        StudentDetailsViewModel studentsViewModel = new StudentDetailsViewModel
                        {
                            Id = student.Id,
                            StudentId = student.Id,
                            StudentName = student.StudentName,
                            InstituteId = student.InstituteId,
                            CampusId = student.CampusId,
                            AcademicYearId = student.AcademicYearId,
                            ShiftId = applyingInfo.ShiftId,
                            GroupsId = applyingInfo.GroupId,
                            ClassSettingId = student.ClassSettingId,
                            ClassLevelId = applyingInfo.ClassLevelId,
                            LatestStudentDate = student.LatestStudentDate,
                            ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(applyingInfo.ClassLevelId),
                            StudentNo = student.StudentNo,
                            ClassRoll = student.ClassRoll,
                            MobileNo = student.MobileNo,
                            Email = student.Email,
                            ClassName = classNameRepository.Get(ClassSetting.ClassNameId).Name,
                            Status = student.Status,
                            ActionHistory = student.ActionHistory,
                            GardianInfo = student.GardianInfo
                        };
                        response.Message = "Data has found ";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentsViewModel;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Student Data";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    Student student = await studentRepository.GetAsync(id);
                    if (student != null && DataController.IsReturnable(student, token))
                    {
                        var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(student.ApplyingInfo);
                        ClassGroup classGroup = await classGroupRepository.GetAsync(applyingInfo.GroupId);
                        ClassSetting className = await classSettingRepository.GetAsync(student.ClassSettingId);
                        ShiftSection shiftSection = await shiftSectionRepository.GetAsync(applyingInfo.ShiftId);
                        ClassSetting ClassSetting = await classSettingRepository.GetAsync(student.ClassSettingId);

                        string content = " { instituteId : " + student.InstituteId + ", campusId : " + student.CampusId + ", academicYearId : " + student.AcademicYearId + "}";
                        GetStudentDetailsDataViewModel modelData = await ApiHelper.ApiPostAsync<GetStudentDetailsDataViewModel>(content, "CommonService/studentDetailsData", accessToken);

                        StudentBasicInfoJson studentBasInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                        StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel
                        {
                            StudentId = student.Id,
                            InstituteId = student.InstituteId,
                            InstituteName = modelData.InstituteName,
                            CampusId = student.CampusId,
                            CampusName = modelData.CampusName,
                            AcademicYearId = student.AcademicYearId,
                            ShiftId = applyingInfo.ShiftId,
                            ShiftSectionName = shiftSection != null ? shiftSection.ShiftSectionName : null,
                            GroupsId = applyingInfo.GroupId,
                            GroupName = classGroup != null ? classGroup.GroupName : null,
                            ClassSettingId = student.ClassSettingId,
                            ClassName = classNameRepository.Get(ClassSetting.ClassNameId).Name + '-' + ClassSetting.ClassKey,
                            ClassLevelId = applyingInfo.ClassLevelId,
                            ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(applyingInfo.ClassLevelId),
                            SessionName = modelData.AcademicYearName,
                            StudentNo = student.StudentNo,
                            ApplicantNo = student.ApplicantNo,
                            StudentName = studentBasInfo.FirstName + " " + studentBasInfo.Surname,
                            ClassRoll = student.ClassRoll,
                            MobileNo = student.MobileNo,
                            Email = student.Email,
                            LatestStudentDateString = Formater.FormatDateddMMyyyy(student.LatestStudentDate),
                            StudentDateString = Formater.FormatDateddMMyyyy(AppHelper.GetStudentDate(student)),
                            ActionHistory = await HistoryDetector.GetHistory(student.ActionHistory, accessToken)
                        };
                        long districtId;
                        StudentBasicInfoDetailsViewModel studentBasicInfoDetailsViewModel = new StudentBasicInfoDetailsViewModel
                        {
                            FirstName = studentBasInfo.FirstName,
                            LastName = studentBasInfo.Surname,
                            FatherName = studentBasInfo.FatherName,
                            FatherIncomeName = studentBasInfo.FatherIncomeId > 0 ?
                                modelData.MonthlyIncomes.Find(x => x.Id == studentBasInfo.FatherIncomeId).IncomeFromRange + "-" +
                                 modelData.MonthlyIncomes.Find(x => x.Id == studentBasInfo.FatherIncomeId).IncomeToRange : null,
                            FatherMobileNo = studentBasInfo.FatherMobileNo,
                            FatherProfession = studentBasInfo.FatherProfessionId,
                            FatherProfessionName = studentBasInfo.FatherProfessionId > 0 ?
                                 modelData.Professions.Find(x => x.Id == studentBasInfo.FatherProfessionId).ProfessionName : null,
                            FatherEmail = studentBasInfo.FatherEmail,
                            MothersName = studentBasInfo.MotherName,
                            MotherEmail = studentBasInfo.MotherEmail,
                            MotherIncomeName = studentBasInfo.MotherIncomeId > 0 ?
                                 modelData.MonthlyIncomes.Find(x => x.Id == studentBasInfo.MotherIncomeId).IncomeFromRange + "-" +
                                 modelData.MonthlyIncomes.Find(x => x.Id == studentBasInfo.MotherIncomeId).IncomeToRange : null,
                            MothersMobileNo = studentBasInfo.MotherMobileNo,
                            MothersProfession = studentBasInfo.MotherProfessionId,
                            MothersProfessionName = studentBasInfo.MotherProfessionId > 0 ?
                                 modelData.Professions.Find(x => x.Id == studentBasInfo.MotherProfessionId).ProfessionName : null,
                            BirthRegNo = studentBasInfo.BirthRegNo,
                            BloodGroup = studentBasInfo.BloodGroupId,
                            DateOfBirthString = Formater.FormatDateddMMyyyy(studentBasInfo.DateOfBirth),
                            DistrictOfBirthName = Int64.TryParse(studentBasInfo.BirthDistrictId, out districtId) ?
                                 modelData.Districts.Find(x => x.Id == districtId).DistrictName : studentBasInfo.BirthDistrictId,
                            CountryOfBirthName = modelData.Countries.Find(x => x.Id == studentBasInfo.BirthCountryId).CountryName,
                            Gender = studentBasInfo.GenderId,
                            GenderName = Formater.GetEnumValueDescription<Gender>(studentBasInfo.GenderId),
                            NationalityName = modelData.Countries.Find(x => x.Id == studentBasInfo.NationalityId).NationalityName,
                            CitizenCertificateNo = studentBasInfo.CitizenCertificateNo,
                            Height = studentBasInfo.Height,
                            Religion = studentBasInfo.ReligionId,
                            NationalIdno = studentBasInfo.NationalId,
                            CitizenshipStatus = studentBasInfo.CitizenshipStatusId,
                            PassportNo = studentBasInfo.PassportNo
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
                        var studentGurdiandetails = await studentGurdianRepository.FilterOneAsync(x =>
                            x.StudentId == student.Id);
                        StudentGurdianDetailsViewModel studentGurdianDetailsViewModel = new StudentGurdianDetailsViewModel
                        {
                            GuardianName = studentGurdiandetails.GuardianName,
                            RelationShip = studentGurdiandetails.RelationShipId,
                            RelationShipName = modelData.RelationShip.Find(x => x.Id == studentGurdiandetails.RelationShipId).RelationShipName,
                            Profession = studentGurdiandetails.ProfessionId,
                            ProfessionName = modelData.Professions.Find(x => x.Id == studentGurdiandetails.ProfessionId).ProfessionName,
                            Email = studentGurdiandetails.Email,
                            MobileNo = studentGurdiandetails.MobileNo,
                            RoadBlockSector = studentGurdiandetails.RoadBlockSector,
                            PostCode = studentGurdiandetails.PostCode,
                            PostOfficeName = studentGurdiandetails.PostOfficeId > 0 ?
                                 modelData.PostOffices.Find(x => x.Id == studentGurdiandetails.PostOfficeId).PostOfficeName : null,
                            DistrictUpazilaName = studentGurdiandetails.UpazilaId > 0 ?
                                 modelData.Upazilas.Find(x => x.Id == studentGurdiandetails.UpazilaId).UpazilaName : null,
                            DistrictName = studentGurdiandetails.DistrictId > 0 ?
                                 modelData.Districts.Find(x => x.Id == studentGurdiandetails.DistrictId).DistrictName : null,
                            CountryName = studentGurdiandetails.CountryId > 0 ?
                                 modelData.Countries.Find(x => x.Id == studentGurdiandetails.CountryId).CountryName : null,
                            VillageHouse = studentGurdiandetails.VillageHouse
                        };
                        List<StudentPrevEduQualJson> studentPrevEduQuals = JsonConvert.DeserializeObject<
                            List<StudentPrevEduQualJson>>(student.EducationalQualification);
                        List<StudentPrevEduQualDetailsViewModel> studentPrevEduQualDetailsViewModels =
                        new List<StudentPrevEduQualDetailsViewModel>();
                        foreach (StudentPrevEduQualJson studentPrevEduQual in studentPrevEduQuals)
                        {
                            ClassSetting classSetting = await classSettingRepository.GetAsync(studentPrevEduQual.ClassSettingId);
                            StudentPrevEduQualDetailsViewModel studentPrevEduQualDetailsViewModel = new StudentPrevEduQualDetailsViewModel
                            {
                                ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                                ClassRole = studentPrevEduQual.ClassRole,
                                PrevEducQualBoardName = studentPrevEduQual.PrevEducQualBoardId > 0 ?
                                     modelData.EducationBoards.Find(x => x.Id == studentPrevEduQual.PrevEducQualBoardId).BoardUniversityName : null,
                                RegistrationNo = studentPrevEduQual.RegistrationNo,
                                OtherBoardUniversityName = studentPrevEduQual.OtherBoardUniversityName,
                                OthersInstituteName = studentPrevEduQual.OthersInstituteName,
                                Result = studentPrevEduQual.Result,
                                ResultGpa = studentPrevEduQual.ResultGpa,
                                Gpascale = studentPrevEduQual.Gpascale,
                                PassingYear = studentPrevEduQual.PassingYear,
                                SubjectName = subjectRepository.Get(studentPrevEduQual.SubjectId).SubjectName
                            };
                            studentPrevEduQualDetailsViewModels.Add(studentPrevEduQualDetailsViewModel);
                        };
                        //ApplicationProcessDetailsViewModel applicationProcessDetailsViewModel = new ApplicationProcessDetailsViewModel();
                        //if (student.ApplicantionProcess != null)
                        //{
                        //    ApplicationProcessViewModel applicationProcess = JsonConvert.DeserializeObject<ApplicationProcessViewModel>(student.ApplicantionProcess);

                        //    applicationProcessDetailsViewModel = new ApplicationProcessDetailsViewModel
                        //    {
                        //        ApprovedByName = applicationProcess.ApprovedBy > 0 ? userRepository.Get(applicationProcess.ApprovedBy).FullName : null,
                        //        DraftedByName = applicationProcess.DraftedBy > 0 ? userRepository.Get(applicationProcess.DraftedBy).FullName : null,
                        //        ForwardedByName = applicationProcess.ForwardedBy > 0 ? userRepository.Get(applicationProcess.ForwardedBy).FullName : null,
                        //        RejectedByName = applicationProcess.RejectedBy > 0 ? userRepository.Get(applicationProcess.RejectedBy).FullName : null,
                        //        SavedByName = applicationProcess.SavedBy > 0 ? userRepository.Get(applicationProcess.SavedBy).FullName : null,
                        //        SubmittedByName = applicationProcess.SubmittedBy > 0 ? userRepository.Get(applicationProcess.SubmittedBy).FullName : null,
                        //        UpdatedByName = applicationProcess.UpdatedBy > 0 ? userRepository.Get(applicationProcess.UpdatedBy).FullName : null,
                        //        ApprovedDateString = applicationProcess.ApprovedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.ApprovedDate) : null,
                        //        DraftedDateString = applicationProcess.DraftedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.DraftedDate) : null,
                        //        ForwardedDateString = applicationProcess.ForwardedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.ForwardedDate) : null,
                        //        RejectedDateString = applicationProcess.RejectedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.RejectedDate) : null,
                        //        SavedDateString = applicationProcess.SavedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.SavedDate) : null,
                        //        SubmittedDateString = applicationProcess.SubmittedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.SubmittedDate) : null,
                        //        UpdatedDateString = applicationProcess.UpdatedDate != null ? Formater.FormatDateddMMyyyy(applicationProcess.UpdatedDate) : null,
                        //    };
                        //}
                        //Student Extra Qualification
                        //List<StudentExtEduQual> studentExtEduQuals = await studentRepository.GetStudentExtEduQuals(id);
                        //List<StudentExtEduQualViewModel> studentExtEduQualViewModels = new List<StudentExtEduQualViewModel>();
                        //foreach (StudentExtEduQual studentExtEdu in studentExtEduQuals)
                        //{
                        //    StudentExtEduQualViewModel studentExtEduQualViewModel = new StudentExtEduQualViewModel
                        //    {
                        //        StudentExtEduQualId = studentExtEdu.StudentExtEduQualId,

                        //        //  StudentId = studentExtEdu.StudentId
                        //    };
                        //    studentExtEduQualViewModels.Add(studentExtEduQualViewModel);
                        //};
                        List<StudentDocument> studentDocuments =
                            await studentDocumentRepository.FilterListAsync(x => x.StudentId == student.Id);
                        List<StudentDocumentViewModel> studentDocumentViewModels = new List<StudentDocumentViewModel>();

                        foreach (StudentDocument stddocument in studentDocuments)
                        {
                            StudentDocumentViewModel studentDocumentViewModel = new StudentDocumentViewModel
                            {
                                StudentName = student.StudentName,
                                StudentId = stddocument.StudentId,
                                DocumentId = stddocument.Id,
                                DocumentName = stddocument.DocumentName,
                                FileName = stddocument.FileName,
                                Status = stddocument.Status,
                                FileForView = ImageConverter.ConvertToBase64FormCDrive("StudentDocuments", stddocument.FileName)
                            };
                            studentDocumentViewModels.Add(studentDocumentViewModel);
                        };
                        StudentFullDetailsViewModel fullDetailsViewModel = new StudentFullDetailsViewModel
                        {
                            studentDetais = studentDetailsViewModel,
                            studentAddress = studentAddressDetailsViewModel,
                            studentBasic = studentBasicInfoDetailsViewModel,
                            studentGurdian = studentGurdianDetailsViewModel,
                            studentPrevEduQual = studentPrevEduQualDetailsViewModels,
                            //ApplicationProcess = applicationProcessDetailsViewModel,
                            //studentExtEduQuals = studentExtEduQualViewModels,
                            studentDocument = studentDocumentViewModels
                        };
                        if (student.StudentHistory != null)
                        {
                            //StudentHistoryViewModel viewModel = JsonConvert.DeserializeObject<StudentHistoryViewModel>(student.StudentHistory);
                            //List<StudentPassedHistoryDetailsViewModel> viewModels = new List<StudentPassedHistoryDetailsViewModel>();
                            //foreach (var item in viewModel.Passed) 
                            //{
                            //    ClassSetting historyClassSetting = await classSettingRepository.GetAsync(item.ClassSettingId);
                            //    StudentPassedHistoryDetailsViewModel detailsViewModel = new StudentPassedHistoryDetailsViewModel
                            //    {
                            //        AcademicYearName = academicYearRepository.Get(item.AcademicYearId).YearName,
                            //        ClassName = classNameRepository.Get(historyClassSetting.ClassNameId).Name + '-'+ historyClassSetting.ClassKey,
                            //        ClassRoll = item.ClassRoll,
                            //        PassedDateString = Formater.FormatDateddMMyyyy(item.PassedDate),
                            //        reason = item.reason
                            //    };
                            //    viewModels.Add(detailsViewModel);
                            //}
                            //fullDetailsViewModel.PassedHistory = viewModels;
                        }
                        response.Message = "Data has found ";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fullDetailsViewModel;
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
        #region Insert Methods
        public async Task<ResponseMessage> ImportStudentAsync(RequestMessage requestObject, ResponseMessage
            response, UserAuthorization token)
        {
            try
            {
                long applicantId = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (applicantId > 0)
                {
                    Student applicants = await applicantRepository.GetAsync(applicantId);
                    if (applicants != null)
                    {
                        if (applicants.Status >= (byte)StudentStatus.Imported)
                        {
                            response.Message = applicants.StudentName + " has already been imported as student.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                        #region
                        //var isApplicantExistAsStudent = await studentRepository.FilterOneAsync(x => x.ApplicantId == applicantId);
                        //if (isApplicantExistAsStudent == null)
                        //{
                        //    var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicants.ApplyingInfo);
                        //    var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(applicants.BasicInfo);
                        //    var guardianInfo = JsonConvert.DeserializeObject<StudentGuardianDetailsJson>(applicants.GardianInfo);
                        //    var address = JsonConvert.DeserializeObject<StudentAddressJson>(applicants.Address);
                        //    var eduQuals = JsonConvert.DeserializeObject<List<ApplicantEduQual>>(applicants.EducationalQualification);
                        //    //var extraQual = JsonConvert.DeserializeObject<StudentPrevEduQual>(applicants.ExtraQualification);
                        //    var applicationProcess = new ApplicationProcessViewModel()
                        //    {
                        //        //ForwardedBy = applicants.ForwardedBy,
                        //        //ForwardedDate = applicants.ForwardedDate,
                        //        //SavedBy = applicants.SavedBy,
                        //        //SavedDate = applicants.SavedDate,
                        //        //ApprovedBy = applicants.ApprovedBy,
                        //        //ApprovedDate = applicants.ApprovedDate,
                        //        //SubmittedBy = applicants.ForwardedBy,
                        //        //SubmittedDate = applicants.SubmittedDate
                        //    };
                        //    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Student2>(
                        //            await studentRepository.GetAsync(), applicants.CampusId > 0 ? 
                        //            (long)applicants.CampusId : token.CampusID, applicants.InstituteId > 0 ? 
                        //            (long)applicants.InstituteId : token.InstituteID);
                        //    var student = new Student2()
                        //    {
                        //        Id = codeAndId.Id + 1,
                        //        ApplicantId = applicants.Id,
                        //        StudentNo = codeAndId.No,
                        //        InstituteId = applyingInfo.InstituteId,
                        //        CampusId = applyingInfo.CampusId,
                        //        AcademicYearId = applyingInfo.AcademicYearId,
                        //        ShiftId = applyingInfo.ShiftId,
                        //        GroupId = (long)applyingInfo.GroupId,
                        //        ClassSettingId = applyingInfo.ClassSettingId,
                        //        ClassLevelId = applyingInfo.ClassLevelId,
                        //        ApplicantNo = applicants.StudentNo,
                        //        StudentName = applicants.StudentName,
                        //        MobileNo = applicants.MobileNo,
                        //        ClassRoll = 0.ToString(),
                        //        Email = applicants.Email,
                        //        ApplicantionProcess = JsonConvert.SerializeObject(applicationProcess),
                        //        ImportedBy = token.UserID,
                        //        ImportedDate = DateTime.UtcNow,
                        //        Status = (byte)StudentStatus.Imported
                        //    };
                        //    long studentBasicInfoId = await IdGenerator.GenerateChildClassIdAsync<StudentBasicInfo>(
                        //            await studentBasicInfoRepository.GetAsync());
                        //    var studentBasicInfo = new StudentBasicInfo()
                        //    {
                        //        Id = studentBasicInfoId + 1,
                        //        StudentId = student.Id,
                        //        FirstName = basicInfo.FirstName,
                        //        LastName = basicInfo.Surname,
                        //        FatherName = basicInfo.FatherName,
                        //        FatherProfession = basicInfo.FatherProfessionId,
                        //        FatherMobileNo = basicInfo.FatherMobileNo,
                        //        FatherEmail = basicInfo.FatherEmail,
                        //        FatherIncome = basicInfo.FatherIncomeId,
                        //        NationalityId = basicInfo.NationalityId,
                        //        MothersName = basicInfo.MotherName,
                        //        MothersProfession = basicInfo.MotherProfessionId,
                        //        MothersMobileNo = basicInfo.MotherMobileNo,
                        //        MotherEmail = basicInfo.MotherEmail,
                        //        MotherIncome = basicInfo.MotherIncomeId,
                        //        CitizenshipStatus = basicInfo.CitizenshipStatusId,
                        //        CitizenCertificateNo = basicInfo.CitizenCertificateNo,
                        //        CountryOfBirth = basicInfo.BirthCountryId,
                        //        DistrictOfBirth = basicInfo.BirthDistrictId,
                        //        DateOfBirth = basicInfo.DateOfBirth,
                        //        Gender = basicInfo.GenderId,
                        //        NationalIdno = basicInfo.NationalId,
                        //        PassportNo = basicInfo.PassportNo,
                        //        BloodGroup = basicInfo.BloodGroupId,
                        //        BirthRegNo = basicInfo.BirthRegNo,
                        //        Height = basicInfo.Height,
                        //        Religion = basicInfo.ReligionId,
                        //        Status = (byte)Status.Active
                        //    };
                        //    long studentGuardianDetailsId = await IdGenerator.GenerateChildClassIdAsync<StudentGurdianDetails>(
                        //            await studentGurdianDetailsRepository.GetAsync());
                        //    var guardianDetail = new StudentGurdianDetails()
                        //    {
                        //        Id = studentGuardianDetailsId + 1,
                        //        StudentId = student.Id,
                        //        GuardianName = guardianInfo.GuardianName,
                        //        District = guardianInfo.DistrictId,
                        //        DistrictUpazila = guardianInfo.UpazilaId,
                        //        PostOffice = guardianInfo.PostOfficeId,
                        //        RoadBlockSector = guardianInfo.RoadBlockSector,
                        //        VillageHouse = guardianInfo.VillageHouse,
                        //        RelationShip = guardianInfo.RelationShipId,
                        //        Profession = guardianInfo.ProfessionId,
                        //        Country = guardianInfo.CountryId,
                        //        Email = guardianInfo.Email,
                        //        CapturedBy = token.UserID,
                        //        CapturedDate = DateTime.UtcNow,
                        //        MobileNo = guardianInfo.MobileNo,
                        //        PostCode = guardianInfo.DistrictId > 0 ? districtPostOfficeRepository.Get(guardianInfo.DistrictId).PostCode : null,
                        //        Status = (byte)Status.Active,
                        //    };
                        //    long studentAddressId = await IdGenerator.GenerateChildClassIdAsync<StudentAddress>(
                        //            await studentAddressRepository.GetAsync());
                        //    var studentAddress = new StudentAddress()
                        //    {
                        //        Id = studentAddressId + 1,
                        //        StudentId = student.Id,
                        //        PermanentDistrict = address.PermanentDistrictId,
                        //        PermanentUpazila = address.PermanentUpazilaId,
                        //        PermanentPostOffice = address.PermanentPostOfficeId,
                        //        PermanentRoadBlockSector = address.PermanentRoadBlockSector,
                        //        PermanentVillageHouse = address.PermanentVillageHouse,
                        //        PermanentPostCode = districtPostOfficeRepository.Get(address.PermanentDistrictId).PostCode,
                        //        PresentDistrict = address.PresentDistrictId,
                        //        PresentUpazila = address.PresentUpazilaId,
                        //        PresentPostOffice = address.PresentPostOfficeId,
                        //        PresentRoadBlockSector = address.PresentRoadBlockSector,
                        //        PresentVillageHouse = address.PresentVillageHouse,
                        //        PresentPostCode = districtPostOfficeRepository.Get(address.PresentPostOfficeId).PostCode,
                        //        Status = (byte)Status.Active
                        //    };
                        //    List<EntityFramworkDAL.EntityModels.StudentPrevEduQual> studentPrevEduQuals = new List<EntityFramworkDAL.EntityModels.StudentPrevEduQual>();
                        //    long studentEduQualId = await IdGenerator.GenerateChildClassIdAsync<EntityFramworkDAL.EntityModels.StudentPrevEduQual>(
                        //            await studentPrevEduQualRepository.GetAsync());
                        //    foreach (ApplicantEduQual eduQual in eduQuals)
                        //    {
                        //        EntityFramworkDAL.EntityModels.StudentPrevEduQual studentPrevEduQual = new EntityFramworkDAL.EntityModels.StudentPrevEduQual();
                        //        studentPrevEduQual.Id = studentEduQualId + 1;
                        //        studentPrevEduQual.StudentId = student.Id;
                        //        studentPrevEduQual.CreatedBy = token.UserID;
                        //        studentPrevEduQual.CreatedDate = DateTime.UtcNow;
                        //        studentPrevEduQual.ClassSettingId = eduQual.ClassSettingId;
                        //        studentPrevEduQual.ClassRole = eduQual.RollNo;
                        //        studentPrevEduQual.Gpascale = eduQual.GPAScale;
                        //        studentPrevEduQual.PassingYear = eduQual.PassingYear;
                        //        studentPrevEduQual.PrevEducQualBoardId = eduQual.Board;
                        //        studentPrevEduQual.PrevInstituteId = eduQual.InstituteId;
                        //        studentPrevEduQual.RegistrationNo = eduQual.RegistrationNo;
                        //        studentPrevEduQual.Result = eduQual.Result;
                        //        studentPrevEduQual.ResultGpa = eduQual.ResultInGPA;
                        //        studentPrevEduQual.Status = (byte)Status.Active;
                        //        studentPrevEduQual.SubjectId = (long)eduQual.subjectId;
                        //        studentPrevEduQual.OtherBoardUniversityName = eduQual.OtherBoardUniversityName;
                        //        studentPrevEduQual.OthersInstituteName = eduQual.OthersInstituteName;
                        //        studentPrevEduQuals.Add(studentPrevEduQual);
                        //        studentEduQualId++;
                        //    };
                        //    List<EntityFramworkDAL.EntityModels.StudentDocument> studentDocuments = new List<EntityFramworkDAL.EntityModels.StudentDocument>();
                        //    var applicantDocuments = await applicantDocumentRepository.FilterListAsync
                        //        (a => a.ApplicantId == applicants.Id);

                        //    if (applicantDocuments.Count > 0)
                        //    {
                        //        long studentDocumentId = await IdGenerator.GenerateChildClassIdAsync<EntityFramworkDAL.EntityModels.StudentDocument>(
                        //            await studentDocumentRepository.GetAsync());
                        //        foreach (var item in applicantDocuments)
                        //        {
                        //            var studentDocument = new EntityFramworkDAL.EntityModels.StudentDocument()
                        //            {
                        //                Id = studentDocumentId + 1,
                        //                StudentId = student.Id,
                        //                DocumentName = item.DocumentName,
                        //                Status = (byte)Status.Active
                        //            };
                        //            if (FileUploader.CopyFile("ApplicantDocuments", "StudentDocuments", item.FileName, hostingEnvironment))
                        //            {
                        //                studentDocument.FileName = item.FileName;
                        //                studentDocuments.Add(studentDocument);
                        //            }
                        //            studentDocumentId++;
                        //        }
                        //    };
                        //    AddStudentViewModel addStudentViewModel = new AddStudentViewModel
                        //    {
                        //        Student = student,
                        //        StudentBasicInfo = studentBasicInfo,
                        //        StudentAddres = studentAddress,
                        //        StudentDocument = studentDocuments,
                        //        StudentGurdianDetails = guardianDetail,
                        //        StudentPrevEduQuals = studentPrevEduQuals,
                        //        Applicants = applicants
                        //    };
                        //    var result = await AddStudentAsync(addStudentViewModel);
                        //    if (result)
                        //    {
                        //        Campus campus = await campusesRepository.GetAsync(applicants.CampusId);
                        //        Institute institute = await instituteRepository.GetAsync(applicants.InstituteId);
                        //        string importDetails = " imported as a student of " + institute.InstituteName +
                        //            ". For more information please contract with us.";
                        //        await SendMessage(5, student, token, importDetails);
                        //        applicants.Status = (byte)ApplicationStatus.Imported;
                        //        await applicantRepository.UpdateAsync(applicants);
                        //        response.Message = "Student imported successfully.";
                        //        response.StatusCode = (byte)StatusCode.Success;
                        //    }
                        //    else
                        //    {
                        //        foreach (EntityFramworkDAL.EntityModels.StudentDocument document in studentDocuments)
                        //        {
                        //            FileDeleter.Delete(document.FileName, "StudentDocuments", hostingEnvironment);
                        //        }
                        //        response.Message = "Student import failed.";
                        //        response.StatusCode = (byte)StatusCode.Failed;
                        //    }
                        //}
                        #endregion
                        else
                        {
                            string st = "";
                            applicants.LatestStudentDate = DateTime.UtcNow;
                            applicants.Status = (byte)StudentStatus.Imported;
                            (applicants, st) = HistoryDetector.DetectChangesOnRowAction<Student>("Import", applicants, token);
                            var result = await studentRepository.UpdateAsync(applicants);
                        }
                    }
                    else
                    {
                        response.Message = "Could not found any applicant";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed to import student please try again...";
            }
            return response;
        }
        //public async Task<bool> AddStudentAsync(AddStudentViewModel addStudentViewModel)
        //{
        //    try
        //    {
        //        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        //        {
        //            await studentDocumentRepository.AddRangeAsync(addStudentViewModel.StudentDocument);
        //            await studentPrevEduQualRepository.AddRangeAsync(addStudentViewModel.StudentPrevEduQuals);
        //            await studentRepository.AddAsync(addStudentViewModel.Student);
        //            await studentAddressRepository.AddAsync(addStudentViewModel.StudentAddres);
        //            await studentBasicInfoRepository.AddAsync(addStudentViewModel.StudentBasicInfo);
        //            await studentGurdianDetailsRepository.AddAsync(addStudentViewModel.StudentGurdianDetails);
        //            transaction.Complete();
        //            return true;
        //        }
        //    }
        //    catch (Exception e)
        //    {

        //    }
        //    return false;
        //}
        #endregion Insert Methods

        //#region Get Methods
        //public async Task<List<StudentGurdianDetails>> GetStudentGuardianDetails
        //    (StudentGurdianDetails studentGuardianDetails)
        //{
        //    var lstGuardianDetails = new List<StudentGurdianDetails>();
        //    try
        //    {
        //        if (studentGuardianDetails != null)
        //        {
        //            lstGuardianDetails = await studentGurdianDetailsRepository.FilterListAsync(l =>
        //            l.StudentId == studentGuardianDetails.StudentId || l.GuardianName ==
        //            studentGuardianDetails.GuardianName);
        //        }
        //        else
        //        {
        //            lstGuardianDetails = studentGurdianDetailsRepository.GetAsync().Result.ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        this._message = ex.ToString();
        //    }
        //    return lstGuardianDetails;
        //}
        //#endregion Get Methods
        public IDictionary<string, object> AssignValueToHistoryWithExpandoObj(string propertyName, string value)
        {
            var returnClass = new ExpandoObject() as IDictionary<string, object>;
            returnClass.Add(propertyName, value);
            return returnClass;
        }
        public async Task SendMessageForStudentship(byte actionId, Student student, UserAuthorization token, string sms, string accessToken)
        {
            var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
            var guardianInfo = await studentGurdianRepository.FilterOneAsync(x => x.StudentId == student.Id);

            string studentMsg = "Dear " + student.StudentName + ",\n" + "Your studentship has " + sms;

            string sonOrDaughter = basicInfo.GenderId == (byte)Gender.FEMALE ? "daughter's" : "son's";

            string fatherMsg = "Dear " + basicInfo.FatherName + ",\n" + "Your " + sonOrDaughter + " studentship has " + sms;

            string motherMsg = "Dear " + basicInfo.MotherName + ",\n" + "Your " + sonOrDaughter + " studentship has " + sms;

            string gurdianMsg = "Dear " + guardianInfo.GuardianName + ",\n" + "Your foster child's studentship has " + sms;

            IDictionary<string, string> messages = new Dictionary<string, string>();

            messages.Add("MobileNo", studentMsg);
            messages.Add("StudentBasicInfo>FatherMobileNo", fatherMsg);
            messages.Add("StudentBasicInfo>MothersMobileNo", motherMsg);
            messages.Add("StudentGurdianDetails>MobileNo", gurdianMsg);

            await MessengerHelper.RequestToSendSMS<Student>(actionId, student, messages, (byte)MessageSendTo.Student, accessToken);
        }
        public async Task SendMessage(byte actionId, Student student, UserAuthorization token, string sms, string accessToken)
        {
            var basicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
            var guardianInfo = await studentGurdianRepository.FilterOneAsync(x => x.StudentId == student.Id);

            string studentMsg = "Dear " + student.StudentName + ",\n" + "You have" + sms;

            string sonOrDaughter = basicInfo.GenderId == (byte)Gender.FEMALE ? "daughter's" : "son's";

            string fatherMsg = "Dear " + basicInfo.FatherName + ",\n" + "Your " + sonOrDaughter + " has" + sms;

            string motherMsg = "Dear " + basicInfo.MotherName + ",\n" + "Your " + sonOrDaughter + " has" + sms;

            string gurdianMsg = "Dear " + guardianInfo.GuardianName + ",\n" + "Your foster child's has" + sms;

            IDictionary<string, string> messages = new Dictionary<string, string>();

            messages.Add("MobileNo", studentMsg);
            messages.Add("StudentBasicInfo>FatherMobileNo", fatherMsg);
            messages.Add("StudentBasicInfo>MothersMobileNo", motherMsg);
            messages.Add("StudentGurdianDetails>MobileNo", gurdianMsg);

            await MessengerHelper.RequestToSendSMS<Student>(actionId, student, messages, (byte)MessageSendTo.Student, accessToken);
        }

        //preaper student2 table data form all student related table to insert into it
        //public async Task InsertIntoStudent2()
        //{
        //    List<Student> students = await studentRepository.GetAsync();
        //    List<Student2> student2s = new List<Student2>();
        //    foreach(var student in students)
        //    {
        //        Student2 student2 = new Student2()
        //        {
        //            Id = student.Id,
        //            AcademicYearId = student.AcademicYearId,
        //            CampusId = student.CampusId,
        //            Email = student.Email,
        //            InstituteId = student.InstituteId,
        //            MobileNo = student.MobileNo,
        //            Status = student.Status,
        //            StudentName = student.StudentName,
        //            StudentNo = student.StudentNo,
        //            StudentHistory = student.History
        //        };
        //        StudentBasicInfo studentBasicInfo = await studentBasicInfoRepository.FilterOneAsync(x => x.StudentId == student.Id);
        //        StudentBasicInfoJson studentBasicInfoJson = new StudentBasicInfoJson
        //        {
        //            BirthCountryId = studentBasicInfo.CountryOfBirth,
        //            BirthDistrictId = studentBasicInfo.DistrictOfBirth,
        //            BirthRegNo = studentBasicInfo.BirthRegNo,
        //            BloodGroupId = studentBasicInfo.BloodGroup,
        //            CitizenCertificateNo = studentBasicInfo.CitizenCertificateNo,
        //            CitizenshipStatusId = studentBasicInfo.CitizenshipStatus,
        //            DateOfBirth = studentBasicInfo.DateOfBirth,
        //            FatherEmail = studentBasicInfo.FatherEmail,
        //            FatherIncomeId = studentBasicInfo.FatherIncome,
        //            FatherMobileNo = studentBasicInfo.FatherMobileNo,
        //            FatherName = studentBasicInfo.FatherName,
        //            FatherProfessionId = studentBasicInfo.FatherProfession,
        //            FirstName = studentBasicInfo.FirstName,
        //            GenderId = studentBasicInfo.Gender,
        //            Height = studentBasicInfo.Height,
        //            MotherEmail = studentBasicInfo.MotherEmail,
        //            MotherIncomeId = studentBasicInfo.MotherIncome,
        //            MotherMobileNo = studentBasicInfo.MothersMobileNo,
        //            MotherName = studentBasicInfo.MothersName,
        //            MotherProfessionId = studentBasicInfo.MothersProfession,
        //            NationalId = studentBasicInfo.NationalIdno,
        //            NationalityId = studentBasicInfo.NationalityId,
        //            PassportNo = studentBasicInfo.PassportNo,
        //            ReligionId = studentBasicInfo.Religion,
        //            Surname = studentBasicInfo.LastName
        //        };
        //        student2.BasicInfo = JsonConvert.SerializeObject(studentBasicInfoJson);
        //        StudentGurdianDetails studentGurdianDetails = await studentGurdianDetailsRepository.FilterOneAsync(x => x.StudentId == student.Id);
        //        StudentGuardianDetailsJson studentGuardianDetailsJson = new StudentGuardianDetailsJson
        //        {
        //            CountryId = studentGurdianDetails.Country,
        //            DistrictId = studentGurdianDetails.District,
        //            Email = studentGurdianDetails.Email,
        //            GuardianName = studentGurdianDetails.GuardianName,
        //            MobileNo = studentGurdianDetails.MobileNo,
        //            PostOfficeId = studentGurdianDetails.PostOffice,
        //            ProfessionId = studentGurdianDetails.Profession,
        //            RelationShipId = studentGurdianDetails.RelationShip,
        //            RoadBlockSector = studentGurdianDetails.RoadBlockSector,
        //            UpazilaId = studentGurdianDetails.DistrictUpazila,
        //            VillageHouse = studentGurdianDetails.VillageHouse
        //        };
        //        student2.GardianInfo = JsonConvert.SerializeObject(studentGuardianDetailsJson);
        //        List<EntityFramworkDAL.Models.StudentPrevEduQual> studentPrevEduQuals = new List<EntityFramworkDAL.Models.StudentPrevEduQual>();
        //        List<EntityFramworkDAL.EntityModels.StudentPrevEduQual> studentPrevEduQuals1 =
        //            await studentPrevEduQualRepository.FilterListAsync(x => x.StudentId == student.Id);
        //        foreach(var eduQul in studentPrevEduQuals1)
        //        {
        //            EntityFramworkDAL.Models.StudentPrevEduQual studentPrevEduQual = new EntityFramworkDAL.Models.StudentPrevEduQual
        //            {
        //                ClassRole = eduQul.ClassRole,
        //                ClassSettingId = eduQul.ClassSettingId,
        //                Gpascale = eduQul.Gpascale,
        //                OtherBoardUniversityName = eduQul.OtherBoardUniversityName,
        //                OthersInstituteName = eduQul.OthersInstituteName,
        //                PassingYear = eduQul.PassingYear,
        //                PrevEducQualBoardId = eduQul.PrevEducQualBoardId,
        //                PrevInstituteId = eduQul.PrevInstituteId,
        //                RegistrationNo = eduQul.RegistrationNo,
        //                Result = eduQul.Result,
        //                ResultGpa = eduQul.ResultGpa,
        //                SubjectId = eduQul.SubjectId
        //            };
        //            studentPrevEduQuals.Add(studentPrevEduQual);
        //        }
        //        student2.EducationalQualification = JsonConvert.SerializeObject(studentPrevEduQuals);
        //        StudentAddress studentAddress = await studentAddressRepository.FilterOneAsync(x => x.StudentId == student.Id);
        //        StudentAddressJson studentAddressJson = new StudentAddressJson
        //        {
        //            PermanentDistrictId = studentAddress.PermanentDistrict,
        //            PermanentPostOfficeId = studentAddress.PermanentPostOffice,
        //            PermanentRoadBlockSector = studentAddress.PermanentRoadBlockSector,
        //            PermanentUpazilaId = studentAddress.PermanentUpazila,
        //            PermanentVillageHouse = studentAddress.PermanentVillageHouse,
        //            PresentDistrictId = studentAddress.PresentDistrict,
        //            PresentPostOfficeId = studentAddress.PresentPostOffice,
        //            PresentRoadBlockSector = studentAddress.PresentRoadBlockSector,
        //            PresentUpazilaId = studentAddress.PresentUpazila,
        //            PresentVillageHouse = studentAddress.PresentVillageHouse
        //        };
        //        student2.Address = JsonConvert.SerializeObject(studentAddressJson);
        //        ApplyingInfo applyingInfo = new ApplyingInfo
        //        {
        //            AcademicYearId = student.AcademicYearId,
        //            CampusId = student.CampusId,
        //            ClassLevelId = student.ClassLevelId,
        //            ClassSettingId = student.ClassSettingId,
        //            GroupId = student.GroupId,
        //            InstituteId = student.InstituteId,
        //            ShiftId = student.ShiftId,
        //            ClassRoll = student.ClassRoll
        //        };
        //        student2.ApplyingInfo = JsonConvert.SerializeObject(applyingInfo);
        //        var updatedHistory = new Dictionary<string, Object>();
        //        updatedHistory["UpdatedBy"] = student.UpdatedBy;
        //        updatedHistory["UpdatedDate"] = student.UpdatedDate;
        //        student2.UpdatedHistory = JsonConvert.SerializeObject(updatedHistory);

        //        var actionHistory = new Dictionary<string, Object>();

        //        actionHistory["ImportedBy"] = student.ImportedBy;
        //        actionHistory["ImportedDate"] = student.ImportedDate;

        //        actionHistory["RejectedBy"] = student.ImportedBy;
        //        actionHistory["RejectedDate"] = student.ImportedDate;

        //        actionHistory["StudentBy"] = student.ImportedBy;
        //        actionHistory["StudentDate"] = student.ImportedDate;

        //        actionHistory["ExpelledBy"] = student.ImportedBy;
        //        actionHistory["ExpelledDate"] = student.ImportedDate;

        //        actionHistory["TerminatedBy"] = student.ImportedBy;
        //        actionHistory["TerminatedDate"] = student.ImportedDate;

        //        actionHistory["TransferedBy"] = student.ImportedBy;
        //        actionHistory["TransferedDate"] = student.ImportedDate;

        //        student2.ActionHistory = JsonConvert.SerializeObject(actionHistory);

        //        student2s.Add(student2);
        //    }
        //    await student2Repository.AddRangeAsync(student2s);
        //}
        //public async Task<ResponseMessage> SMSSendByClick(UserAuthorization token, ResponseMessage response, RequestMessage request)
        //{
        //    var obj = new { number = "", message = "Assalamu Alikum" };
        //    //string message = "Dear Candidate,\nYou are shortlisted for Executive(Graphics Design and Video Editing) in Green Leaf Technology. You are requested to be scheduled for interview by making a call to 01915859489.\";
        //    //string message = "Please bring a copy of CV when you arrive.\nAddress:\nGreen Leaf Technology\n01, Green Avenue Park, House 01, Lift 06(A-6), Road 03, Block A, Section 06, Mirpur, Dhaka 1216.\nMobile 01915 859489";
        //    dynamic messageDetails = JsonConvert.DeserializeObject(request.Content, obj.GetType());
        //    response = await Messenger.SendMessageByNumber(messageDetails.number, messageDetails.message, response, token);
        //    return response;
        //}
        //public async Task SetStudentDate()
        //{
        //    List<Student> students = await studentRepository.GetAsync();
        //    foreach (Student stu in students)
        //    {
        //        if(stu.ObjActionHistory.StudentDate != null)
        //        {
        //            stu.LatestStudentDate = (DateTime)stu.ObjActionHistory.StudentDate;
        //            await studentRepository.UpdateAsync(stu);
        //        }                
        //    }
        //}
        public async Task<ResponseMessage> GetStudentHistoryDetails(RequestMessage request, ResponseMessage response, string accessToken)
        {
            long id = JsonConvert.DeserializeObject<long>(request.Content);
            Student student = await studentRepository.GetAsync(id);
            StudentBasicInfoJson studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
            ClassSetting classSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
            List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
            StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel()
            {
                StudentNo = student.StudentNo,
                AcademicYearName = academicYears.Find(x => x.Id == student.AcademicYearId).YearName,
                StudentName = student.StudentName,
                ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                ClassRoll = student.ClassRoll,
                FatherName = studentBasicInfo.FatherName,
                LatestStudentDateString = Formater.FormatDateddMMyyyy(student.ObjActionHistory.StudentDate),
                StudentDateString = Formater.FormatDateddMMyyyy(student.LatestStudentDate),
                ActionHistory = await HistoryDetector.GetHistory(student.ActionHistory, accessToken),
                StatusName = Formater.GetEnumValueDescription<StudentStatus>(student.Status),
            };
            List<StudentPassedHistoryDetailsViewModel> passHistoryDetailModels = new List<StudentPassedHistoryDetailsViewModel>();
            if (student.StudentHistory != null)
            {
                StudentHistoryViewModel histories = JsonConvert.DeserializeObject<StudentHistoryViewModel>(student.StudentHistory);
                foreach (StudentPassedHistoryViewModel pass in histories.Passed)
                {
                    ClassSetting passClassSetting = await classSettingRepository.GetAsync(pass.ClassSettingId);
                    StudentPassedHistoryDetailsViewModel passHistoryDetailModel = new StudentPassedHistoryDetailsViewModel()
                    {
                        AcademicYearName = academicYears.Find(x => x.Id == pass.AcademicYearId).YearName,
                        ClassName = classNameRepository.Get(passClassSetting.ClassNameId).Name,
                        ClassRoll = pass.ClassRoll,
                        Reason = pass.Reason,
                        PrevStudentDateString = Formater.FormatDateddMMyyyy(pass.PrevStudentDate)
                    };
                    passHistoryDetailModels.Add(passHistoryDetailModel);
                }
            }
            response.ResponseObj = new { student = studentDetailsViewModel, history = passHistoryDetailModels };
            return response;
        }
    }
}
