using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class NonEmployeeBLL
    {
        private readonly IRepository<NonEmployee> nonEmployeeRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Designation> designationRepository;
        private readonly UserBLL userBLL;
        private readonly IRepository<Country> countryRepository;
        private readonly IRepository<EducationBoard> educationBoardRepository;
        private readonly AddressFormaterForHelper addressFormater;
        private readonly IRepository<User> userRepository;

        public NonEmployeeBLL(IRepository<NonEmployee> nonEmployeeRepository, IRepository<Institute> instituteRepository,
            IRepository<Designation> designationRepository, UserBLL userBLL, IRepository<Country> countryRepository,
            IRepository<EducationBoard> educationBoardRepository, AddressFormaterForHelper addressFormater,
            IRepository<User> userRepository)
        {
            this.nonEmployeeRepository = nonEmployeeRepository;
            this.instituteRepository = instituteRepository;
            this.designationRepository = designationRepository;
            this.userBLL = userBLL;
            this.countryRepository = countryRepository;
            this.educationBoardRepository = educationBoardRepository;
            this.addressFormater = addressFormater;
            this.userRepository = userRepository;
        }
        public async Task<ResponseMessage> CreateNonEmployee(NonEmployeeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<NonEmployee>(await nonEmployeeRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID);
                NonEmployee nonEmployee = new NonEmployee()
                {
                    Id = codeAndId.Id + 1,
                    NonEmployeeNo = codeAndId.No,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    DateOfBirth = model.DateOfBirth,
                    DesignationId = model.DesignationId,
                    EducationalQualification = model.EducationalQualification,
                    Email = model.Email,
                    FathersName = model.FathersName,
                    MobileNo = model.MobileNo,
                    InstituteName = model.InstituteName,
                    Name = model.Name,
                    NationalIdNo = model.NationalIdNo,
                    NationalityId = model.NationalityId,
                    PresentDistrict = model.PresentDistrict,
                    PresentPostCode = model.PresentPostCode,
                    PresentPostOffice = model.PresentPostOffice,
                    PresentRoadBlockSector = model.PresentRoadBlockSector,
                    PresentUpazila = model.PresentUpazila,
                    PresentVillageHouse = model.PresentVillageHouse,
                    ReligionId = model.ReligionId,
                    PersonDeatils = model.PersonDeatils,
                    Status = token.UserRoles[0] == 1 ? (byte)NonEmployeeStatus.Active : (byte)NonEmployeeStatus.Saved
                };
                (nonEmployee, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<NonEmployee>("Create", nonEmployee, token);

                var result = await nonEmployeeRepository.AddAsync(nonEmployee);

                response.ResponseObj = result;
                response.Message = "Non Employee Created Successfully";
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Non Employee! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateNonEmployee(NonEmployeeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                NonEmployee nonEmployee = await nonEmployeeRepository.GetAsync(model.Id);
                NonEmployee oldNonEmployee = ServiceHelperHistoryDetector.CloneObject<NonEmployee>(nonEmployee);
                if (nonEmployee != null)
                {
                    nonEmployee.Status = model.Status > 0 ? (byte)model.Status : nonEmployee.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (nonEmployee, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<NonEmployee>(model.ActionName,
                            nonEmployee, token, model.RejectReason);
                    }
                    else
                    {
                        nonEmployee.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : nonEmployee.InstituteId;
                        nonEmployee.CampusId = model.CampusId > 0 ? (long)model.CampusId : nonEmployee.CampusId;
                        nonEmployee.DateOfBirth = model.DateOfBirth;
                        nonEmployee.DesignationId = model.DesignationId;
                        nonEmployee.EducationalQualification = model.EducationalQualification;
                        nonEmployee.Email = model.Email;
                        nonEmployee.FathersName = model.FathersName;
                        nonEmployee.MobileNo = model.MobileNo;
                        nonEmployee.InstituteName = model.InstituteName;
                        nonEmployee.Name = model.Name;
                        nonEmployee.NationalIdNo = model.NationalIdNo;
                        nonEmployee.NationalityId = model.NationalityId;
                        nonEmployee.PresentDistrict = model.PresentDistrict;
                        nonEmployee.PresentPostCode = model.PresentPostCode;
                        nonEmployee.PresentPostOffice = model.PresentPostOffice;
                        nonEmployee.PresentRoadBlockSector = model.PresentRoadBlockSector;
                        nonEmployee.PresentUpazila = model.PresentUpazila;
                        nonEmployee.PresentVillageHouse = model.PresentVillageHouse;
                        nonEmployee.ReligionId = model.ReligionId;
                        nonEmployee.PersonDeatils = model.PersonDeatils;

                        await userBLL.UpdateUserName(nonEmployee.Id, (byte)PersonType.NonEmployee, model.Name, token);
                        nonEmployee = ServiceHelperHistoryDetector.ObjectChangeDetector<NonEmployee>(oldNonEmployee, nonEmployee, token, out bool isChanges);
                    }
                    var result = await nonEmployeeRepository.UpdateAsync(nonEmployee);
                    if (result != null)
                    {
                        response.ResponseObj = await GetTableData(result);
                        response.Message = AppHelper.GetResponseMessage<NonEmployee>(model.ActionName);
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Non Employee Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteNonEmployee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    var nonEmployee = await nonEmployeeRepository.GetAsync(id);
                    if (nonEmployee != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<NonEmployee>(nonEmployee))
                        {
                            await nonEmployeeRepository.DeleteAsync(nonEmployee);
                            response.Message = "Non Employee Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = nonEmployee;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Non Employee";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchNonEmployee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    var nonEmployee = await nonEmployeeRepository.GetAsync(id);
                    if (nonEmployee != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = nonEmployee;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    var nonEmployees = await DataController.GetDataList<NonEmployee>(token);
                    if (nonEmployees.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = nonEmployees;
                    }
                    else
                    {
                        response.Message = "Not found any non employee";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchNonEmployeeByNo(RequestMessage request,
      ResponseMessage response, UserAuthorization token)
        {
            try
            {
                string nonEmployeeNo = JsonConvert.DeserializeObject<string>(request.Content);
                if (nonEmployeeNo != null)
                {
                    NonEmployee nonEmployee = await nonEmployeeRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID && x.NonEmployeeNo == nonEmployeeNo);
                    if (nonEmployee != null && DataController.IsReturnable(nonEmployee, token))
                    {
                        PersonSearchDataViewModel model = new PersonSearchDataViewModel();
                        model.Id = nonEmployee.Id;
                        model.Name = nonEmployee.Name;
                        model.FathersName = nonEmployee.FathersName;
                        model.Mobile = nonEmployee.MobileNo;
                        model.Email = nonEmployee.Email;
                        model.Status = nonEmployee.Status;
                        model.Address = await addressFormater.FormatAddress(new AddressViewModel
                        {
                            District = nonEmployee.PresentDistrict.ToString(),
                            PostCode = nonEmployee.PresentPostCode,
                            PostOffice = nonEmployee.PresentPostOffice,
                            RoadBlockSector = nonEmployee.PresentRoadBlockSector,
                            Upazila = nonEmployee.PresentUpazila,
                            VillageHouse = nonEmployee.PresentVillageHouse
                        });

                        response.ResponseObj = model;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + nonEmployeeNo;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + nonEmployeeNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchNonEmployeeForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<NonEmployee> nonEmployees, long count) = await TableDataProvider.GetTableData2<NonEmployee>(request.Content, token);
                List<NonEmployeeTableDataViewModel> nonEmployeeTableDataViewModels = new List<NonEmployeeTableDataViewModel>();
                if (nonEmployees.Count > 0)
                {
                    foreach (var nonEmployee in nonEmployees)
                    {
                        nonEmployeeTableDataViewModels.Add(await GetTableData(nonEmployee));
                    }
                }
                if (nonEmployees.Count > 0)
                {
                    response.ResponseObj = new
                    {
                        data = nonEmployeeTableDataViewModels,
                        numberOfRow = count,
                        enumVal = TableDataProvider.GetAllStatusWithValue<NonEmployeeStatus, NonEmployee>(request.Content, "Status", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any non employee";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<NonEmployeeTableDataViewModel> GetTableData(NonEmployee nonEmployee)
        {
            NonEmployeeTableDataViewModel nonEmployeeTableDataViewModel = new NonEmployeeTableDataViewModel
            {
                Id = nonEmployee.Id,
                NonEmployeeNo = nonEmployee.NonEmployeeNo,
                Name = nonEmployee.Name,
                MobileNo = nonEmployee.MobileNo,
                FathersName = nonEmployee.FathersName,
                InstituteId = nonEmployee.InstituteId,
                InstituteName = nonEmployee.InstituteId > 0 ? instituteRepository.Get(nonEmployee.InstituteId).InstituteName : null,
                CampusId = nonEmployee.CampusId,
                Status = nonEmployee.Status,
                StatusName = Formater.GetEnumValueDescription<NonEmployeeStatus>(nonEmployee.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(nonEmployee),
                CreatedBy = nonEmployee.ObjActionHistory.CreatedBy,
                Actions = ServiceHelperHistoryDetector.GetActionPerformer(nonEmployee.ActionHistory)
            };
            return nonEmployeeTableDataViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    NonEmployee nonEmployee = await nonEmployeeRepository.GetAsync(id);

                    if (nonEmployee != null)
                    {
                        NonEmployeeTableDataViewModel nonEmployeeTableDataViewModel = new NonEmployeeTableDataViewModel
                        {
                            Id = nonEmployee.Id,
                            NonEmployeeNo = nonEmployee.NonEmployeeNo,
                            Name = nonEmployee.Name,
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(nonEmployee.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<NonEmployeeStatus>(nonEmployee.Status),
                            MobileNo = nonEmployee.MobileNo,
                            Email = nonEmployee.Email,
                            DesignationName = nonEmployee.DesignationId > 0 ? designationRepository.Get(nonEmployee.DesignationId).DesignationName : null,
                            DateOfBirthString = Formater.FormatDateddMMyyyy(nonEmployee.DateOfBirth),
                            InstituteName = nonEmployee.InstituteName,
                            FathersName = nonEmployee.FathersName,
                            ReligionName = Formater.GetEnumValueDescription<Religion>(nonEmployee.ReligionId),
                            NationalIdNo = nonEmployee.NationalIdNo,
                            NationalityName = countryRepository.Get(nonEmployee.NationalityId).CountryName,
                            PersonDeatils = nonEmployee.PersonDeatils,
                            Address = await addressFormater.FormatAddress(new AddressViewModel
                            {
                                Country = nonEmployee.NationalityId,
                                District = nonEmployee.PresentDistrict.ToString(),
                                PostCode = nonEmployee.PresentPostCode,
                                PostOffice = nonEmployee.PresentPostOffice,
                                RoadBlockSector = nonEmployee.PresentRoadBlockSector,
                                Upazila = nonEmployee.PresentUpazila,
                                VillageHouse = nonEmployee.PresentVillageHouse
                            }),
                            IsInternalExaminer = false,
                        };
                        if(nonEmployee.EducationalQualification != null)
                        {
                            List<EmployeeEduQual> eduQuals = JsonConvert.DeserializeObject<List<EmployeeEduQual>>(nonEmployee.EducationalQualification);
                            if (eduQuals.Count > 0)
                            {
                                foreach (var eduQual in eduQuals)
                                {
                                    long boardId;
                                    EmployeeEduQualViewModel eduQualViewModel = new EmployeeEduQualViewModel
                                    {
                                        ExamName = eduQual.ExamName,
                                        RegistrationNo = eduQual.RegistrationNo,
                                        RollNo = eduQual.RollNo,
                                        SubjectName = eduQual.SubjectName,
                                        BordorUniversityName = Int64.TryParse(eduQual.BordorUniversity, out boardId) == true && boardId > 0 ?
                                            educationBoardRepository.Get(boardId).BoardUniversityName : null,
                                        PassingYear = eduQual.PassingYear,
                                        Result = eduQual.Result,
                                        Gpascale = eduQual.Gpascale,
                                        ResultCgpa = eduQual.ResultCgpa
                                    };
                                    nonEmployeeTableDataViewModel.EduQual.Add(eduQualViewModel);
                                }
                            }
                        }                        
                        response.ResponseObj = nonEmployeeTableDataViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any non employee";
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
