using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeBLL
    {
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAddress> employeeAddressRepository;
        private readonly IRepository<EmployeeRefPersonDetails> employeeRefPersonDetailsRepository;
        private readonly IRepository<EmployeeEduQual> employeeEduQualRepository;
        private readonly IRepository<EmployeeDocument> employeeDocumentsRepository;
        private readonly IRepository<EmployeeBasicInfo> employeeBasicInfoRepository;
        private readonly IRepository<EmployeeType> employeeTypeRepository;
        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
        private readonly AddressFormater addressFormater;
        private readonly IRepository<Designation> designationRepository;

        public EmployeeBLL(IRepository<Employee> employeeRepository, IRepository<EmployeeBasicInfo> employeeBasicInfoRepository,
            IRepository<EmployeeAddress> employeeAddressRepository, IRepository<EmployeeRefPersonDetails> employeeRefPersonDetailsRepository,
            IRepository<EmployeeEduQual> employeeEduQualRepository, IRepository<EmployeeDocument> employeeDocumentsRepository,
            IRepository<EmployeeType> employeeTypeRepository, IRepository<EmployeeSalarySetting> employeeSalarySettingRepository,
            AddressFormater addressFormater, IRepository<Designation> designationRepository)
        {
            this.employeeRepository = employeeRepository;
            this.employeeAddressRepository = employeeAddressRepository;
            this.employeeRefPersonDetailsRepository = employeeRefPersonDetailsRepository;
            this.employeeEduQualRepository = employeeEduQualRepository;
            this.employeeDocumentsRepository = employeeDocumentsRepository;
            this.employeeBasicInfoRepository = employeeBasicInfoRepository;
            this.employeeTypeRepository = employeeTypeRepository;
            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
            this.addressFormater = addressFormater;
            this.designationRepository = designationRepository;
        }
        public async Task<ResponseMessage> CreateEmployee(EmployeeViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Employee>
                        (await employeeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    Employee employee = new Employee();
                    employee.Id = codeAndId.Id + 1;
                    employee.InstituteId = model.InstituteId == null ? token.InstituteID : (long)model.InstituteId;
                    employee.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    employee.EmployeeName = model.EmployeeName;
                    employee.FirstName = model.FirstName;
                    employee.LastName = model.LastName;
                    employee.EmployeeNo = codeAndId.No;
                    employee.IndexNo = model.IndexNo;
                    employee.MobileNo = model.MobileNo;
                    employee.ResidanceMobileNo = model.ResidanceMobileNo;
                    employee.Email = model.Email;
                    employee.JoiningDate = model.JoiningDate;
                    employee.SalaryTypeId = model.SalaryTypeId;
                    employee.DesignationId = model.DesignationId;
                    employee.objSubjectId = model.SubjectId;
                    employee.objClassGroupId = model.ClassGroupId;
                    employee.objClassLevelId = model.ClassLevelId;
                    employee.ClassSettingId = JsonConvert.SerializeObject(model.ClassSettingId);
                    employee.Status = (byte)EmployeeStatus.Drafted;
                    (employee, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Employee>("Create", employee, token);
                    Employee result = await employeeRepository.AddAsync(employee);

                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployee(EmployeeViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    Employee employee = await employeeRepository.GetAsync((long)model.Id);
                    string content = "{ personTypeId: " + (byte)PersonType.Employee + ", personId: " + employee.Id + "}";
                    User user = await ApiHelper.ApiPostAsync<User>(content, "User/searchWithTypeIdPersonId", accessToken);
                    User oldUser = HistoryDetector.CloneObject<User>(user);
                    bool isChanges = false;
                    bool isUserChange = false;
                    UserCreateRequest userCreateRequest = null;
                    MessengeDetails messengeDetails = null;
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        employee.Status = model.Status > 0 ? (byte)model.Status : employee.Status;
                        employee.TerminationDate = model.TerminateDate != null ? model.TerminateDate : null;
                        if (!string.IsNullOrEmpty(model.ActionName))
                        {
                            string reason = model.TerminateReason ?? model.SuspendReason;
                            (employee, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Employee>(model.ActionName, employee, token, reason);
                            if (user != null && employee.Status > 6)
                            {
                                user.Status = (byte)Status.InActive;
                            }
                        }
                        else
                        {
                            Employee oldEmployee = HistoryDetector.CloneObject<Employee>(employee);
                            if (user != null)
                            {
                                Employee existingEmployee = await employeeRepository.FilterOneAsync(x => x.Email.ToLower() == model.Email.ToLower());
                                if (employee.Email.ToLower() != model.Email.ToLower() && existingEmployee == null)
                                {
                                    userCreateRequest = new UserCreateRequest
                                    {
                                        //Id = userCreateRequestId + 1,
                                        CampusId = user.CampusId,
                                        InstituteId = user.InstituteId,
                                        PersonName = user.FullName,
                                        Email = model.Email,
                                        IsVarified = false,
                                        VarificationCode = Guid.NewGuid().ToString(),
                                        MobileNo = user.MobileNo,
                                        PersonId = employee.Id,
                                        PersonTypeId = (byte)PersonType.Employee,
                                        //UserId = user.Id,
                                        Status = (byte)Status.Active
                                    };
                                    model.ConfirmLink = model.ConfirmLink + "token=" + userCreateRequest.VarificationCode;
                                    string message = Messenger.GetEmailChangeMessage(model.ConfirmLink, user.FullName, token.UserName,
                                        user.Email, model.Email);
                                    CampusesViewModel campuses = await ApiHelper.ApiPostAsync<CampusesViewModel>(user.CampusId.ToString(), "Campuses/search", accessToken);
                                    InstituteDetailsViewModel institute = await ApiHelper.ApiPostAsync<InstituteDetailsViewModel>(user.InstituteId.ToString(), "Institute/search", accessToken);
                                    messengeDetails = new MessengeDetails
                                    {
                                        CampusName = campuses == null ? institute.InstituteName : campuses.CampusName,
                                        MailForm = campuses == null ? institute.EmailForSystemGeneratedMail :
                                            campuses.EmailForSystemGeneratedMail,
                                        MailFormPassword = campuses == null ? institute.PasswordForSystemGeneratedMail :
                                            campuses.PasswordForSystemGeneratedMail,
                                        MailTo = model.Email,
                                        MailToUserName = user.FullName,
                                        MessageBodyInHTML = message,
                                        MessageSubject = "Email Confirmation"
                                    };
                                }
                                else
                                {
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    response.Message = "This email has aleady been exist! Try another one";
                                }
                                user.FullName = employee.EmployeeName;
                                HistoryDetector.ObjectChangeDetector<User>(oldUser, user, token, out isUserChange);
                            }
                            else
                            {
                                employee.Email = model.Email;
                            }
                            employee.InstituteId = model.InstituteId == null ? token.InstituteID : (long)model.InstituteId;
                            employee.CampusId = model.CampusId == null ? token.CampusID : (long)model.CampusId;
                            employee.EmployeeName = model.EmployeeName;
                            employee.FirstName = model.FirstName;
                            employee.LastName = model.LastName;
                            employee.IndexNo = model.IndexNo;
                            employee.MobileNo = model.MobileNo;
                            //employee.Email = model.Email;
                            employee.ResidanceMobileNo = model.ResidanceMobileNo;
                            employee.objClassGroupId = model.ClassGroupId;
                            employee.objClassLevelId = model.ClassLevelId;
                            employee.objClassSettingId = model.ClassSettingId;
                            employee.JoiningDate = model.JoiningDate;
                            employee.SalaryTypeId = model.SalaryTypeId;
                            employee.DesignationId = model.DesignationId;
                            employee.objSubjectId = model.SubjectId;
                            //await userBLL.UpdateUserName(employee.Id, (byte)PersonType.Employee, model.EmployeeName, token);
                            HistoryDetector.ObjectChangeDetector<Employee>(oldEmployee, employee, token, out isChanges);
                        }
                        Employee result = employee;
                        string content1 = JsonConvert.SerializeObject(user);
                        string content2 = JsonConvert.SerializeObject(userCreateRequest);
                        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            if (user != null && isUserChange)
                                await ApiHelper.ApiPostAsync<UserViewModel>(content1, "user/update", accessToken);
                            if (userCreateRequest != null)
                                await ApiHelper.ApiPostAsync<UserViewModel>(content2, "userCreateRequest/save", accessToken);
                            if (messengeDetails != null)
                            {
                                await Messenger.SendConfirmMailWithHTMLFormat(messengeDetails);
                            }
                            if (await UpdateEmployeeeRelatedTableAsync(employee, employee.Status, token) && isChanges)
                            {
                                result = await employeeRepository.UpdateAsync(employee);
                            };
                            transaction.Complete();
                        };
                        if (result != null)
                        {
                            response.ResponseObj = model;
                            response.Message = AppHelper.GetResponseMessage<Employee>(model.ActionName);
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Employee! Please try again...";
            }
            return response;
        }
        public async Task<bool> UpdateEmployeeeRelatedTableAsync(Employee employee, byte status, UserAuthorization token)
        {
            List<EmployeeEduQual> employeeEduQual = await employeeEduQualRepository.FilterListAsync(x => x.EmployeeId == employee.Id);
            List<EmployeeRefPersonDetails> employeeRefPersonDetails = await employeeRefPersonDetailsRepository.FilterListAsync(
                x => x.EmployeeId == employee.Id);
            EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.FilterOneAsync(x => x.EmployeeId == employee.Id);
            EmployeeAddress employeeAddress = await employeeAddressRepository.FilterOneAsync(x => x.EmployeeId == employee.Id);
            if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
            {
                string s = "";
                status = (byte)EmployeeStatus.Approved;
                (employee, s) = HistoryDetector.DetectChangesOnRowAction<Employee>("Submit", employee, token);
                (employee, s) = HistoryDetector.DetectChangesOnRowAction<Employee>("Forward", employee, token);
                (employee, s) = HistoryDetector.DetectChangesOnRowAction<Employee>("Approve", employee, token);
            }
            employee.Status = status;
            foreach (var item in employeeEduQual)
            {
                item.Status = status;
            }
            foreach (var item in employeeRefPersonDetails)
            {
                item.Status = status;
            }
            if (employeeBasicInfo != null)
            {
                employeeBasicInfo.Status = status;
                await employeeBasicInfoRepository.UpdateAsync(employeeBasicInfo);
            }
            if (employeeAddress != null)
            {
                employeeAddress.Status = status;
                await employeeAddressRepository.UpdateAsync(employeeAddress);
            }
            await employeeRepository.UpdateAsync(employee);
            await employeeEduQualRepository.UpdateRangeAsync(employeeEduQual);
            await employeeRefPersonDetailsRepository.UpdateRangeAsync(employeeRefPersonDetails);
            return true;
        }
        public async Task<ResponseMessage> DeleteEmployee(RequestMessage request,
        ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Employee>(employee, "EmployeeId", "TeacherId", "SentBy", "SentTo", "SubjectTeacherId"))
                        {
                            await employeeRepository.DeleteAsync(employee);
                            response.Message = "Employee Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employee;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee";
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
        public async Task<ResponseMessage> SearchEmployee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = AsignDataToEmployeeViewModel(employee);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Employee> employees = await DataController.GetDataList<Employee>(token);
                    if (employees.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employees;
                    }
                    else
                    {
                        response.Message = "Not found any employee";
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
        public async Task<ResponseMessage> SearchEmployeeByNo(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                string employeeNo = JsonConvert.DeserializeObject<string>(request.Content);
                if (employeeNo != null)
                {
                    Employee employee = await employeeRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID && x.EmployeeNo == employeeNo);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.FilterOneAsync(x => x.EmployeeId == employee.Id);
                        EmployeeAddress employeeAddress = await employeeAddressRepository.FilterOneAsync(x => x.EmployeeId == employee.Id);
                        PersonSearchDataViewModel model = new PersonSearchDataViewModel();
                        model.Id = employee.Id;
                        model.Name = employee.EmployeeName;
                        model.FathersName = employeeBasicInfo.FathersName;
                        model.Mobile = employee.MobileNo;
                        model.Email = employee.Email;
                        model.Status = employee.Status;
                        model.Address = await addressFormater.FormatAddress(new AddressViewModel
                        {
                            District = employeeAddress.PresentDistrict.ToString(),
                            PostCode = employeeAddress.PresentPostCode,
                            PostOffice = employeeAddress.PresentPostOffice,
                            RoadBlockSector = employeeAddress.PresentRoadBlockSector,
                            Upazila = employeeAddress.PresentUpazila,
                            VillageHouse = employeeAddress.PresentVillageHouse
                        }, accessToken);

                        response.ResponseObj = model;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + employeeNo;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + employeeNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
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
                    Employee employee = await employeeRepository.GetAsync(id);

                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        EmployeeFullDetailsViewModel employeeFullDetailsViewModel = new EmployeeFullDetailsViewModel();
                        string content = "{ instituteId: " + employee.InstituteId + ", campusId: " + employee.CampusId + ", designationId: " + employee.DesignationId + "}";
                        EmployeeDetailsServiceDataViewModel detailsData = await ApiHelper.ApiPostAsync<EmployeeDetailsServiceDataViewModel>(content, "CommonService/employeeDetailsData", accessToken);
                        EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                        {
                            Id = employee.Id,
                            CampusId = employee.CampusId,
                            CampusName = detailsData.CampusName,
                            DesignationId = employee.DesignationId,
                            DesignationName = detailsData.DesignationName,
                            Email = employee.Email,
                            EmployeeName = employee.EmployeeName,
                            EmployeeNo = employee.EmployeeNo,
                            EmployeeTypeName = employeeTypeRepository.Get(detailsData.EmployeeTypeId).Name,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            IndexNo = employee.IndexNo,
                            InstituteName = detailsData.InstituteName,
                            JoiningDateString = Formater.FormatDateddMMyyyy(employee.JoiningDate),
                            TerminationDateString = employee.TerminationDate != null ? Formater.FormatDateddMMyyyy(employee.TerminationDate) : null,
                            MobileNo = employee.MobileNo,
                            ActionHistory = await HistoryDetector.GetHistory(employee.ActionHistory, accessToken),
                            Status = employee.Status,
                            ClassLavelsName = employee.ClassLevelId != null ? Formater.GetEnumValueDescriptionByArrayOfVlaue<InstituteType>
                                (JsonConvert.DeserializeObject<List<byte>>(employee.ClassLevelId)) : null,
                            StatusName = Formater.GetEnumValueDescription<EmployeeStatus>(employee.Status)
                        };
                        long[] classSettingsId = JsonConvert.DeserializeObject<long[]>(employee.ClassSettingId);

                        for (int i = 0; i < classSettingsId.Length; i++)
                        {
                            string comma = classSettingsId.Length == i ? "" : ", ";
                            //ClassSetting classSetting = await classSettingRepository.GetAsync(classSettingsId[i]);
                            //if (classSetting != null)
                            //{
                            //    ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                            //    if (className != null)
                            //        employeeDetailsViewModel.ClassNames += className.Name + comma;
                            //}
                        }
                        long[] classGroupsId = JsonConvert.DeserializeObject<long[]>(employee.ClassGroupId);

                        for (int i = 0; i < classGroupsId.Length; i++)
                        {
                            string comma = classGroupsId.Length == i ? "" : ", ";
                            // ClassGroup classGroup = await classGroupRepository.GetAsync(classGroupsId[i]);
                            // employeeDetailsViewModel.GroupsName += classGroup.GroupName + comma;
                        }
                        EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.FilterOneAsync(x => x.EmployeeId == id);
                        EmployeeBasicInfoDetailsViewModel employeeBasicInfoDetailsViewModel = new EmployeeBasicInfoDetailsViewModel
                        {
                            FathersName = employeeBasicInfo.FathersName,
                            FathersProfessionName = Formater.GetEnumValueDescription<ProfessionEnum>(employeeBasicInfo.FathersProfession),
                            MothersName = employeeBasicInfo.MothersName,
                            DateOfBirth = employeeBasicInfo.DateOfBirth,
                            DateOfBirthString = Formater.FormatDateddMMyyyy(employeeBasicInfo.DateOfBirth),
                            ReligionId = employeeBasicInfo.ReligionId,
                            Religion = Formater.GetEnumValueDescription<Religion>(employeeBasicInfo.ReligionId),
                            Nationality = detailsData.Country.Find(x => x.Id == employeeBasicInfo.NationalityId).CountryName,
                            CitizenShipStatus = Formater.GetEnumValueDescription<CitizenshipStatus>(employeeBasicInfo.CitizenShipStatusId),
                            CountryOfBirth = detailsData.Country.Find(x => x.Id == employeeBasicInfo.CountryOfBirthId).CountryName,
                            OtherDistricOfBirth = employeeBasicInfo.OtherDistricOfBirth,
                            DistictOfBirth = employeeBasicInfo.DistictOfBirthId > 0 ?
                             detailsData.District.Find(x => x.Id == employeeBasicInfo.DistictOfBirthId).DistrictName : null,
                            Gender = Formater.GetEnumValueDescription<Gender>(employeeBasicInfo.GenderId),
                            BirthRegNo = employeeBasicInfo.BirthRegNo,
                            NationalityId = employeeBasicInfo.NationalityId,
                            NationalIdno = employeeBasicInfo.NationalIdno,
                            PassportNo = employeeBasicInfo.PassportNo,
                            Height = employeeBasicInfo.Height,
                            BloodGroup = Formater.GetEnumValueDescription<BloodGroup>(employeeBasicInfo.BloodGroupId),
                        };
                        EmployeeAddress employeeAddress = await employeeAddressRepository.FilterOneAsync(x => x.EmployeeId == id);
                        EmployeeAddressViewModel employeeAddressViewModel = new EmployeeAddressViewModel();
                        if (employeeAddress != null)
                        {
                            employeeAddressViewModel.PresentVillageHouse = employeeAddress.PresentVillageHouse;
                            employeeAddressViewModel.PresentRoadBlockSector = employeeAddress.PresentRoadBlockSector;
                            employeeAddressViewModel.PresentPostOffice = detailsData.PostOffice.Find(x => x.Id == employeeAddress.PresentPostOffice).PostOfficeName;
                            employeeAddressViewModel.PresentPostCode = employeeAddress.PresentPostCode;
                            employeeAddressViewModel.PresentUpazila = detailsData.DistrictUpazila.Find(x => x.Id == employeeAddress.PresentUpazila).UpazilaName;
                            employeeAddressViewModel.PresentDistrict = detailsData.District.Find(x => x.Id == employeeAddress.PresentDistrict).DistrictName;
                            employeeAddressViewModel.PermanentVillageHouse = employeeAddress.PermanentVillageHouse;
                            employeeAddressViewModel.PermanentDistrict = detailsData.District.Find(x => x.Id == employeeAddress.PermanentDistrict).DistrictName;
                            employeeAddressViewModel.PermanentRoadBlockSector = employeeAddress.PermanentRoadBlockSector;
                            employeeAddressViewModel.PermanentUpazila = detailsData.DistrictUpazila.Find(x => x.Id == employeeAddress.PermanentUpazila).UpazilaName;
                            employeeAddressViewModel.PermanentPostCode = employeeAddress.PermanentPostCode;
                            employeeAddressViewModel.PermanentPostOffice = detailsData.PostOffice.Find(x => x.Id == employeeAddress.PermanentPostOffice).PostOfficeName;
                        }
                        List<EmployeeRefPersonDetailsViewModel> employeeRefPersonDetailsViewModels = new List<EmployeeRefPersonDetailsViewModel>();
                        List<EmployeeRefPersonDetails> employeeRefPersonDetails = await employeeRefPersonDetailsRepository.FilterListAsync(x => x.EmployeeId == id);
                        if (employeeRefPersonDetails != null)
                        {
                            foreach (var refPersonalDetails in employeeRefPersonDetails)
                            {
                                EmployeeRefPersonDetailsViewModel employeeRefPersonDetailsViewModel = new EmployeeRefPersonDetailsViewModel
                                {
                                    ReletionShip = Formater.GetEnumValueDescription<Relationship>((int)refPersonalDetails.ReletionShipId),
                                    RefPersonName = refPersonalDetails.RefPersonName,
                                    Profession = detailsData.Profession.Find(x => x.Id == refPersonalDetails.ProfessionId).ProfessionName,
                                    MobileNo = refPersonalDetails.MobileNo,
                                    Email = refPersonalDetails.Email,
                                    Country = detailsData.Country.Find(x => x.Id == refPersonalDetails.CountryId).CountryName,
                                    Distict = detailsData.District.Find(x => x.Id == refPersonalDetails.DistictId).DistrictName,
                                    PoliceStation = detailsData.DistrictUpazila.Find(x => x.Id == refPersonalDetails.PoliceStationId).UpazilaName,
                                    PostOfficeName = detailsData.PostOffice.Find(x => x.Id == refPersonalDetails.PostOffice).PostOfficeName,
                                    PostCode = refPersonalDetails.PostCode,
                                    RoadBlockSector = refPersonalDetails.RoadBlockSector,
                                    HouseVillage = refPersonalDetails.HouseVillage,
                                };
                                employeeRefPersonDetailsViewModels.Add(employeeRefPersonDetailsViewModel);
                            }
                        }
                        List<EmployeeEduQual> employeeEduQual = await employeeEduQualRepository.FilterListAsync(x => x.EmployeeId == id);
                        List<EmployeeEduQualViewModel> employeeEduQualViewModels = new List<EmployeeEduQualViewModel>();
                        if (employeeEduQual.Count > 0)
                        {
                            foreach (var eduQual in employeeEduQual)
                            {
                                long examId;
                                long boardId;
                                long.TryParse(eduQual.ExamName, out examId);
                                EmployeeEduQualViewModel employeeEduQualViewModel = new EmployeeEduQualViewModel
                                {
                                    RegistrationNo = eduQual.RegistrationNo,
                                    RollNo = eduQual.RollNo,
                                    SubjectName = eduQual.SubjectName,
                                    BordorUniversityName = long.TryParse(eduQual.BordorUniversity, out boardId) && boardId > 0 && detailsData.EducationBoard.Count > 0 ?
                                        detailsData.EducationBoard.Find(x => x.Id == boardId).BoardUniversityName : eduQual.BordorUniversity,
                                    PassingYear = eduQual.PassingYear,
                                    Result = eduQual.Result,
                                    ResultString = Formater.GetEnumValueDescription<Result>(eduQual.Result),
                                    ExamName = eduQual.ExamName,
                                    Gpascale = eduQual.Gpascale,
                                    ResultCgpa = eduQual.ResultCgpa
                                };
                                employeeEduQualViewModels.Add(employeeEduQualViewModel);
                            }
                        }
                        List<EmployeeDocument> employeeDocuments = await employeeDocumentsRepository
                            .FilterListAsync(x => x.EmployeeId == id);
                        List<EmployeeDocumentsViewModel> employeeDocumentsViewModels = new List<EmployeeDocumentsViewModel>();
                        foreach (var employeeDoc in employeeDocuments)
                        {
                            EmployeeDocumentsViewModel employeeDocumentsViewModel = new EmployeeDocumentsViewModel
                            {
                                DocumentName = employeeDoc.DocumentName,
                                FileName = employeeDoc.FileName,
                                FileForView = ImageConverter.ConvertToBase64FormCDrive("EmployeesImages", employeeDoc.FileName)
                            };
                            employeeDocumentsViewModels.Add(employeeDocumentsViewModel);
                        }
                        employeeFullDetailsViewModel.Employee = employeeDetailsViewModel;
                        employeeFullDetailsViewModel.Address = employeeAddressViewModel;
                        employeeFullDetailsViewModel.Documents = employeeDocumentsViewModels;
                        employeeFullDetailsViewModel.BasicInfo = employeeBasicInfoDetailsViewModel;
                        employeeFullDetailsViewModel.EduQual = employeeEduQualViewModels;
                        employeeFullDetailsViewModel.RefPersonDetails = employeeRefPersonDetailsViewModels;

                        response.ResponseObj = employeeFullDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee Information";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public EmployeeViewModel AsignDataToEmployeeViewModel(Employee employee)
        {
            EmployeeViewModel employeeViewModel = new EmployeeViewModel
            {
                Id = employee.Id,
                CampusId = employee.CampusId,
                DesignationId = employee.DesignationId,
                Email = employee.Email,
                EmployeeName = employee.EmployeeName,
                EmployeeNo = employee.EmployeeNo,
                FirstName = employee.FirstName,
                IndexNo = employee.IndexNo,
                InstituteId = employee.InstituteId,
                JoiningDate = employee.JoiningDate,
                LastName = employee.LastName,
                MobileNo = employee.MobileNo,
                ResidanceMobileNo = employee.ResidanceMobileNo,
                SalaryTypeId = employee.SalaryTypeId,
                Status = employee.Status,
                SubjectId = employee.SubjectId != null ? JsonConvert.DeserializeObject<List<byte>>(employee.SubjectId) : null,
                ClassSettingId = JsonConvert.DeserializeObject<List<byte>> (employee.ClassSettingId),
                ClassLevelId = JsonConvert.DeserializeObject<List<byte>>(employee.ClassLevelId),
                ClassGroupId = JsonConvert.DeserializeObject<List<byte>>(employee.ClassGroupId)
            };
            return employeeViewModel;
        }
        public async Task<ResponseMessage> SearchEmployeeBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "EmployeeName", No = "EmployeeNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<Employee> employees = new List<Employee>();
                if (decision != null)
                {
                    employees = await DataController.GetDataList<Employee>(token);
                    employees = employees.Where(e => e[decision].ToString().ToLower().Contains(key)).ToList();
                }
                response.ResponseObj = employees;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeForTable(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();
                (List<Employee> employees, long count) = await TableDataProvider.GetTableData2<Employee>(request.Content, token);
                if (employees.Count > 0)
                {
                    foreach (Employee employee in employees)
                    {
                        Designation designation = await designationRepository.GetAsync(employee.DesignationId);
                        EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                        {
                            Id = employee.Id,
                            EmployeeNo = employee.EmployeeNo,
                            EmployeeName = employee.EmployeeName,
                            DesignationId = employee.DesignationId,
                            EmployeeTypeName = employeeTypeRepository.Get(designation.EmployeeTypeId).Name,
                            JoiningDate = employee.JoiningDate,
                            JoiningDateString = Formater.FormatDateddMMyyyy(employee.JoiningDate),
                            DesignationName = designation.DesignationName,
                            Email = employee.Email,
                            MobileNo = employee.MobileNo,
                            InstituteId = employee.InstituteId,
                            CampusId = employee.CampusId,
                            Status = employee.Status,
                            StatusName = Formater.GetEnumValueDescription<EmployeeStatus>(employee.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employee, "EmployeeId", "TeacherId", "SentBy", "SentTo", "PersonId", "SubjectTeacherId"),
                            CreatedBy = employee.ObjActionHistory.CreatedBy,
                            Actions = HistoryDetector.GetActionPerformer(employee.ActionHistory),
                            TerminateDate = employee.ObjActionHistory.TerminatedDate,
                            TerminationDate = employee.TerminationDate,
                            SuspendedDate = employee.ObjActionHistory.SuspendedDate
                        };
                        employeeDetailsViewModels.Add(employeeDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<EmployeeStatus, Employee>(request.Content, "Status", token),
                    designationOptions = TableDataProvider.GetReferenceTableValueAndId<Designation, Employee>(
                            request.Content, "DesignationId", "DesignationName", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<long> employeesId = new List<long>();
                byte type = 0;
                if (!string.IsNullOrEmpty(request.Content))
                {
                    type = JsonConvert.DeserializeObject<byte>(request.Content);
                    if (type == (byte)SalarySettingType.New)
                    {
                        List<EmployeeSalarySetting> employeeSalarySettings = await DataController.GetDataListWithExpression
                            <EmployeeSalarySetting>(x => (x.Status != (byte)SalarySettingStatus.Cancelled
                            && x.Status != (byte)SalarySettingStatus.Closed && x.Status != (byte)SalarySettingStatus.Rejected), token);
                        employeesId = employeeSalarySettings.SelectMany(e => e.ObjEmployeesId).ToList();
                    }
                }
                List<Employee> employeeList = await DataController.GetDataListWithExpression<Employee>(x =>
                    (type == (byte)SalarySettingType.New ? !employeesId.Contains(x.Id) : true) &&
                    x.Status == (byte)EmployeeStatus.Approved, token);
                List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();
                if (employeeList.Count > 0)
                {
                    foreach (Employee employee in employeeList)
                    {
                        Designation designation = await designationRepository.GetAsync(employee.DesignationId);
                        EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                        {
                            Id = employee.Id,
                            EmployeeNo = employee.EmployeeNo,
                            EmployeeName = employee.EmployeeName,
                            EmployeeTypeName = employeeTypeRepository.Get(designation.EmployeeTypeId).Name,
                            JoiningDate = employee.JoiningDate,
                            DesignationName = designation.DesignationName,
                            Email = employee.Email,
                            MobileNo = employee.MobileNo,
                            InstituteId = employee.InstituteId,
                            InstituteName = token.InstituteName,
                            CampusName = token.CampusName,
                            CampusId = employee.CampusId,
                            Status = employee.Status,
                            StatusName = Formater.GetEnumValueDescription<EmployeeStatus>(employee.Status)
                        };
                        employeeDetailsViewModels.Add(employeeDetailsViewModel);
                    }
                }
                response.ResponseObj = new { lstEmployee = employeeDetailsViewModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public List<ValueAndId> GetDesignationOptions(List<EmployeeDetailsViewModel> model)
        {
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            foreach (EmployeeDetailsViewModel employee in model)
            {
                ValueAndId valueAndId = new ValueAndId()
                {
                    Id = employee.DesignationId,
                    Name = employee.DesignationName
                };
                valueAndIds.Add(valueAndId);
            }
            valueAndIds = valueAndIds.DistinctBy(x => x.Id).ToList();
            return valueAndIds;
        }
        public List<ValueAndId> GetEmployeeTypeOptions(List<EmployeeDetailsViewModel> model, List<Designation> designations)
        {
            model = model.DistinctBy(x => x.DesignationId).ToList();
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            foreach (EmployeeDetailsViewModel employee in model)
            {
                Designation designation = designations.Where(x => x.Id == employee.DesignationId).FirstOrDefault();
                ValueAndId valueAndId = new ValueAndId()
                {
                    Id = designation.EmployeeTypeId,
                    Name = employeeTypeRepository.Get(designation.EmployeeTypeId).Name
                };
                valueAndIds.Add(valueAndId);
            }
            valueAndIds = valueAndIds.DistinctBy(x => x.Id).ToList();
            return valueAndIds;
        }
    }
}
