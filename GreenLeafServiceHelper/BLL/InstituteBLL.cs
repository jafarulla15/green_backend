using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper
{
    public class InstituteBLL
    {
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<District> districtRepository;
        private readonly IRepository<Country> countryRepository;
        private readonly IRepository<DistrictUpazila> upazilaRepository;
        AuditLog auditLog = new AuditLog();
        public InstituteBLL(IRepository<Institute> instituteRepository, IRepository<District> districtRepository,
            IRepository<Country> countryRepository, IRepository<DistrictUpazila> upazilaRepository)
        {
            this.instituteRepository = instituteRepository;
            this.districtRepository = districtRepository;
            this.countryRepository = countryRepository;
            this.upazilaRepository = upazilaRepository;
        }
        public async Task<ResponseMessage> CreateInstitute(InstituteViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest,
            IWebHostEnvironment hostingEnvironment)
        {
            try
            {
                if (model != null)
                {
                    long id = Convert.ToInt64(IdGenerator.GenerateChildClassIdAsync<Institute>
                        (await instituteRepository.GetAsync()));
                    Institute institute = new Institute();
                    institute.Id = id + 1;
                    institute.LogoImage = FileUploader.UploadFileToCDrive(model.LogoImage, "InstituteImages", model.LogoImageName);
                    institute.NameCardImage = FileUploader.UploadFileToCDrive(model.NameCardImage, "InstituteImages", model.NameCardImageName);
                    institute.InstituteNo = DateTime.Now.ToString("ddMMyyhhmmssmmm");
                    institute.InstituteName = model.InstituteName;
                    institute.FounderName = model.FounderName;
                    institute.ParentId = model.ParentId;
                    institute.Email = model.Email;
                    institute.CapturedDate = DateTime.Now;
                    institute.CapturedBy = token.UserID;
                    institute.AddressVillageHouse = model.AddressVillageHouse;
                    institute.AddressUpazila = model.AddressUpazila;
                    institute.AddressRoadBlockSector = model.AddressRoadBlockSector;
                    institute.AddressPostOffice = model.AddressPostOffice;
                    institute.AddressPostCode = model.AddressPostCode;
                    institute.AddressDistrict = model.AddressDistrict;
                    institute.AddressCountry = model.AddressCountry;
                    institute.EstablishedOn = model.EstablishedOn;
                    institute.InstituteTypeId = JsonConvert.SerializeObject(model.InstituteTypeId);
                    institute.MobileNo = model.MobileNo;
                    institute.RegisteredDate = model.RegisteredDate;
                    institute.OtherAddressDistrict = model.OtherAddressDistrict;
                    institute.OtherAddressUpazila = model.OtherAddressUpazila;
                    institute.RegistrationNo = model.RegistrationNo;
                    institute.WebAddress = model.WebAddress;
                    institute.TelephoneNo = model.TelephoneNo;
                    institute.Status = (byte)Status.Active;
                    institute.PasswordForSystemGeneratedMail = model.PasswordForSystemGeneratedMail;
                    institute.EmailForSystemGeneratedMail = model.EmailForSystemGeneratedMail;

                    (institute, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Institute>("Create", institute, token);
                    Institute result = await instituteRepository.AddAsync(institute);

                    if (result != null)
                    {
                        response.ResponseObj = result;
                        auditLog.Action = "Institute:Create record with id " + result.Id;
                        auditLog.Result = "Success";
                        response.Message = "Institute Created Successfully With ID: " + result.InstituteNo;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }

            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateInstitute(InstituteViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    Institute institute = await instituteRepository.FilterOneAsync(x => x.Id == ((int)model.Id));
                    if (institute != null)
                    {
                        if (model.LogoImage != null)
                        {
                            FileDeleter.DeleteFormCDrive(institute.LogoImage, "InstituteImages");
                            institute.LogoImage = FileUploader.UploadFileToCDrive(model.LogoImage, "InstituteImages", model.LogoImageName);
                        }
                        if (model.NameCardImage != null)
                        {
                            FileDeleter.DeleteFormCDrive(institute.NameCardImage, "InstituteImages");
                            institute.NameCardImage = FileUploader.UploadFileToCDrive(model.NameCardImage, "InstituteImages", model.NameCardImageName);
                        }
                        if (model.IsRowAction)
                        {
                            institute.Status = (byte)model.Status;
                        }
                        else
                        {
                            institute.InstituteName = model.InstituteName;
                            institute.FounderName = model.FounderName;
                            institute.Email = model.Email;
                            institute.AddressVillageHouse = model.AddressVillageHouse;
                            institute.AddressUpazila = model.AddressUpazila;
                            institute.AddressRoadBlockSector = model.AddressRoadBlockSector;
                            institute.AddressPostOffice = model.AddressPostOffice;
                            institute.AddressPostCode = model.AddressPostCode;
                            institute.AddressDistrict = model.AddressDistrict;
                            institute.AddressCountry = model.AddressCountry;
                            institute.EstablishedOn = model.EstablishedOn;
                            institute.ParentId = model.ParentId;
                            institute.InstituteTypeId = JsonConvert.SerializeObject(model.InstituteTypeId);
                            institute.MobileNo = model.MobileNo;
                            institute.OtherAddressDistrict = model.OtherAddressDistrict;
                            institute.OtherAddressUpazila = model.OtherAddressUpazila;
                            institute.RegisteredDate = model.RegisteredDate;
                            institute.RegistrationNo = model.RegistrationNo;
                            institute.WebAddress = model.WebAddress;
                            institute.TelephoneNo = model.TelephoneNo;
                            institute.UpdatedBy = token.UserID;
                            institute.UpdatedDate = DateTime.Now;
                            institute.PasswordForSystemGeneratedMail = model.PasswordForSystemGeneratedMail;
                            institute.EmailForSystemGeneratedMail = model.EmailForSystemGeneratedMail;
                        }
                        Institute result = await instituteRepository.UpdateAsync(institute);
                        if (result != null)
                        {
                            response.ResponseObj = AsignDataToInstituteViewModel(result);
                            auditLog.Action = "Institute:Create record with id " + result.Id;
                            auditLog.Result = "Success";
                            response.Message = "Institute Updated Successfully With ID: " + result.InstituteNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Updated Institute! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchInstitute(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    Institute institute = null;
                    List<Institute> institutes = new List<Institute>();
                    long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                    List<InstituteDetailsViewModel> instituteViewModels = new List<InstituteDetailsViewModel>();
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        if (id > 0)
                        {
                            institute = await instituteRepository.GetAsync(id);
                        }
                        else
                        {
                            var ins = await instituteRepository.GetAsync();
                            institutes = ins.ToList();
                        }
                    }
                    else
                    {
                        if (id > 0)
                        {
                            institute = await instituteRepository.FilterOneAsync(x =>
                            x.Id == id && x.Id == token.InstituteID);
                        }
                        else
                        {
                            var ins = await instituteRepository.FilterListAsync(e => e.Id == token.InstituteID);
                            institutes = ins.ToList();
                        }
                    }
                    if (institute != null)
                    {
                        InstituteDetailsViewModel instituteViewModel = new InstituteDetailsViewModel();
                        instituteViewModel = AsignDataToInstituteViewModel(institute);

                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = instituteViewModel;
                    }
                    if (institutes.Count > 0)
                    {
                        foreach (Institute ins in institutes)
                        {
                            instituteViewModels.Add(AsignDataToInstituteViewModel(ins));
                        }
                    }
                    if (institutes.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = instituteViewModels;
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInstituteForTable(ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<Institute> institutes = new List<Institute>();
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        var cam = await instituteRepository.GetAsync();
                        institutes = cam.ToList();
                    }
                    else
                    {
                        institutes = await instituteRepository.FilterListAsync
                                            (x => x.Id == token.InstituteID);
                    }
                    List<InstituteDetailsViewModel> instituteViewModels = new List<InstituteDetailsViewModel>();

                    if (institutes.Count > 0)
                    {
                        foreach (Institute institute in institutes)
                        {
                            instituteViewModels.Add(AsignDataToInstituteViewModel(institute));
                        }
                    }
                    if (instituteViewModels.Count > 0)
                    {
                        response.ResponseObj = instituteViewModels;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any campus";
                    }
                }

            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInstituteDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    Institute institute = await instituteRepository.GetAsync(id);

                    if (token.InstituteID == institute.Id || token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        InstituteDetailsViewModel instituteDetailsViewModel = new InstituteDetailsViewModel()
                        {
                            Id = institute.Id,
                            InstituteNo = institute.InstituteNo,
                            InstituteName = institute.InstituteName,
                            EstablishedOn = institute.EstablishedOn,
                            MobileNo = institute.MobileNo,
                            FounderName = institute.FounderName,
                            Address = "House - " + institute.AddressVillageHouse + ", Road- " + institute.AddressRoadBlockSector + ", " +
                                upazilaRepository.Get(institute.AddressUpazila).UpazilaName + ", " + districtRepository.Get(institute.AddressDistrict).DistrictName
                                + "- " + institute.AddressPostCode + ", " + countryRepository.Get(institute.AddressCountry).CountryName,
                            TelephoneNo = institute.TelephoneNo,
                            Email = institute.Email,
                            WebAddress = institute.WebAddress,
                            RegistrationNo = institute.RegistrationNo,
                            LogoImage = institute.LogoImage,
                            NameCardImage = institute.NameCardImage,
                            InstituteLogoView = ImageConverter.ConvertToBase64FormCDrive("InstituteImages", institute.LogoImage),
                            NameCardImageView = ImageConverter.ConvertToBase64FormCDrive("InstituteImages", institute.NameCardImage),
                        };
                        List<byte> type = JsonConvert.DeserializeObject<List<byte>>(institute.InstituteTypeId);
                        instituteDetailsViewModel.InstituteTypeName = this.GetInstituteTypeName(type);
                        response.ResponseObj = instituteDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + id;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public InstituteDetailsViewModel AsignDataToInstituteViewModel(Institute institute)
        {
            InstituteDetailsViewModel instituteDetailsViewModel = new InstituteDetailsViewModel
            {
                Id = institute.Id,
                InstituteNo = institute.InstituteNo,
                InstituteTypeId = JsonConvert.DeserializeObject<List<byte>>(institute.InstituteTypeId),
                AddressCountry = institute.AddressCountry,
                AddressDistrict = institute.AddressDistrict,
                AddressPostCode = institute.AddressPostCode,
                AddressPostOffice = institute.AddressPostOffice,
                AddressRoadBlockSector = institute.AddressRoadBlockSector,
                AddressUpazila = institute.AddressUpazila,
                AddressVillageHouse = institute.AddressVillageHouse,
                OtherAddressUpazila = institute.OtherAddressUpazila,
                OtherAddressDistrict = institute.OtherAddressDistrict,
                Email = institute.Email,
                EstablishedOn = institute.EstablishedOn,
                CapturedBy = institute.CapturedBy,
                FounderName = institute.FounderName,
                InstituteName = institute.InstituteName,
                InstituteTypeName = GetInstituteTypeName(JsonConvert.DeserializeObject<List<byte>>(institute.InstituteTypeId)),
                LogoImage = institute.LogoImage,
                NameCardImage = institute.NameCardImage,
                MobileNo = institute.MobileNo,
                RegisteredDate = institute.RegisteredDate,
                RegistrationNo = institute.RegistrationNo,
                TelephoneNo = institute.TelephoneNo,
                WebAddress = institute.WebAddress,
                EmailForSystemGeneratedMail = institute.EmailForSystemGeneratedMail,
                PasswordForSystemGeneratedMail = institute.PasswordForSystemGeneratedMail,
                EstablishedOnString = Formater.FormatDateddMMyyyy(institute.EstablishedOn),
                RegisteredDateString = Formater.FormatDateddMMyyyy(institute.RegisteredDate),
                Status = institute.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(institute.Status),
                InstituteLogoView = ImageConverter.ConvertToBase64FormCDrive("InstituteImages", institute.LogoImage),
                NameCardImageView = ImageConverter.ConvertToBase64FormCDrive("InstituteImages", institute.NameCardImage),
            };
            return instituteDetailsViewModel;
        }
        public string GetInstituteTypeName(List<byte> id)
        {
            string name = "";
            foreach (byte item in id)
            {
                name += Formater.GetEnumValueDescription<InstituteType>(item) + ", ";
            }
            string typeName = name.Remove(name.Length - 2, 2);
            return typeName;
        }
    }
}
