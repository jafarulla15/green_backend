using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace GreenLeafServiceHelperBLL
{
    public class CampusesBLL
    {
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<District> districtRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Country> countryRepository;
        private readonly IRepository<DistrictUpazila> upazilaRepository;
        AuditLog auditLog = new AuditLog();
        public CampusesBLL(IRepository<Campus> campusRepository, IRepository<District> districtRepository,
            IRepository<Institute> instituteRepository, IRepository<Country> countryRepository, IRepository<DistrictUpazila> upazilaRepository)
        {
            this.campusRepository = campusRepository;
            this.districtRepository = districtRepository;
            this.instituteRepository = instituteRepository;
            this.countryRepository = countryRepository;
            this.upazilaRepository = upazilaRepository;
        }

        public async Task<ResponseMessage> CreateCampus(CampusesViewModel model, ResponseMessage response,
            UserAuthorization token, IWebHostEnvironment hostingEnvironment, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    long id = Convert.ToInt64(IdGenerator.GenerateChildClassIdAsync<Campus>(await campusRepository.GetAsync()));
                    Campus campuses = new Campus();
                    campuses.Id = id + 1;
                    campuses.LogoImage = FileUploader.UploadFileToCDrive(model.LogoImage, "CampusImages", model.LogoImageName);
                    campuses.NameCardImage = FileUploader.UploadFileToCDrive(model.NameCardImage, "CampusImages", model.NameCardImageName);
                    campuses.CampusNo = DateTime.Now.ToString("ddMMyyhhmmssmmm");
                    campuses.CampusName = model.CampusName;
                    campuses.CampusType = JsonConvert.SerializeObject(model.CampusType);
                    campuses.CampusEstablishedOn = model.CampusEstablishedOn;
                    campuses.CampusTelephoneNo = model.CampusTelephoneNo;
                    campuses.CampusMobileNo = model.CampusMobileNo;
                    campuses.CampusEmail = model.CampusEmail;
                    campuses.CampusRegistrationNo = model.CampusRegistrationNo;
                    campuses.CampusRegisteredDate = model.CampusRegisteredDate;
                    campuses.AddressVillageHouse = model.AddressVillageHouse;
                    campuses.AddressRoadBlockSector = model.AddressRoadBlockSector;
                    campuses.AddressPostOffice = model.AddressPostOffice;
                    campuses.AddressPostCode = model.AddressPostCode;
                    campuses.AddressUpazila = model.AddressUpazila;
                    campuses.AddressDistrict = model.AddressDistrict;
                    campuses.AddressCountry = model.AddressCountry;
                    campuses.ParentId = model.ParentId;
                    campuses.InstituteId = (long)model.InstituteId;
                    campuses.CampusWebAddress = model.CampusWebAddress;
                    campuses.EmailForSystemGeneratedMail = model.EmailForSystemGeneratedMail;
                    campuses.PasswordForSystemGeneratedMail = model.PasswordForSystemGeneratedMail;
                    campuses.Status = (byte)Status.Active;

                    (campuses, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Campus>("Create", campuses, token);
                    Campus result = await campusRepository.AddAsync(campuses);
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        auditLog.Action = "Campus:Create record with id " + result.Id;
                        auditLog.Result = "Success";
                        response.Message = "Campus Created Successfully With ID: " + result.CampusNo;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Campuses! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateCampus(CampusesViewModel model, ResponseMessage response,
            UserAuthorization token, IHostEnvironment hostingEnvironment, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    Campus campuses = await campusRepository.GetAsync(model.Id);
                    if (campuses != null)
                    {
                        if (model.IsRowAction)
                        {
                            campuses.Status = (byte)model.Status;
                        }
                        else
                        {
                            if (model.LogoImage != null)
                            {
                                FileDeleter.DeleteFormCDrive(campuses.LogoImage, "CampusImages");
                                campuses.LogoImage = FileUploader.UploadFileToCDrive(model.LogoImage, "CampusImages", model.LogoImageName);
                            }
                            if (model.NameCardImage != null)
                            {
                                FileDeleter.DeleteFormCDrive(campuses.NameCardImage, "CampusImages");
                                campuses.NameCardImage = FileUploader.UploadFileToCDrive(model.NameCardImage, "CampusImages", model.NameCardImageName);
                            }
                            campuses.CampusName = model.CampusName;
                            campuses.ParentId = model.ParentId;
                            campuses.CampusType = JsonConvert.SerializeObject(model.CampusType);
                            campuses.CampusEstablishedOn = model.CampusEstablishedOn;
                            campuses.CampusTelephoneNo = model.CampusTelephoneNo;
                            campuses.CampusMobileNo = model.CampusMobileNo;
                            campuses.CampusEmail = model.CampusEmail;
                            campuses.CampusWebAddress = model.CampusWebAddress;
                            campuses.CampusRegistrationNo = model.CampusRegistrationNo;
                            campuses.CampusRegisteredDate = model.CampusRegisteredDate;
                            campuses.AddressVillageHouse = model.AddressVillageHouse;
                            campuses.AddressRoadBlockSector = model.AddressRoadBlockSector;
                            campuses.AddressPostOffice = model.AddressPostOffice;
                            campuses.AddressPostCode = model.AddressPostCode;
                            campuses.AddressUpazila = model.AddressUpazila;
                            campuses.AddressDistrict = model.AddressDistrict;
                            campuses.AddressCountry = model.AddressCountry;
                            campuses.InstituteId = (long)model.InstituteId;
                            campuses.CampusWebAddress = model.CampusWebAddress;
                            campuses.EmailForSystemGeneratedMail = model.EmailForSystemGeneratedMail;
                            campuses.PasswordForSystemGeneratedMail = model.PasswordForSystemGeneratedMail;
                        }
                        Campus result = await campusRepository.UpdateAsync(campuses);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Campus Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Campus Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = GetTableData(result);
                                auditLog.Action = "Campus:Update record with id " + result.Id;
                                auditLog.Result = "Success";
                                response.Message = "Campuse Updated Successfully With ID: " + result.CampusNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        else
                        {
                            response.Message = "Campus Update Failed.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Updated Campus! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteCampus(RequestMessage request, ResponseMessage response, UserAuthorization token,
            HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Campus campuses = await campusRepository.GetAsync(id);
                    if (campuses != null)
                    {
                        Campus result = await campusRepository.DeleteAsync(campuses);
                        if (result != null)
                        {
                            response.Message = "Campus Deleted Successfully";
                            auditLog.Action = "Campus:Delete record with id " + result.Id;
                            auditLog.Result = "Success";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = result;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any campus";
                        auditLog.Result = "Failed";
                        response.StatusCode = (byte)StatusCode.NotFound;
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
        public async Task<ResponseMessage> SearchCampuses(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    Campus campus = null;
                    List<Campus> campuses = new List<Campus>();
                    List<CampusesViewModel> campusesViewModels = new List<CampusesViewModel>();
                    long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        if (id > 0)
                        {
                            campus = await campusRepository.GetAsync(id);
                        }
                        else
                        {
                            var institutes = await campusRepository.GetAsync();
                            campuses = institutes.ToList();
                        }

                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        if (id > 0)
                        {
                            campus = await campusRepository.FilterOneAsync(x =>
                            x.Id == id && x.InstituteId == token.InstituteID);
                        }
                        else
                        {
                            campuses = await campusRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID);
                        }
                    }
                    else
                    {
                        if (id > 0)
                        {
                            campus = await campusRepository.FilterOneAsync(x =>
                            x.Id == id && x.InstituteId == token.InstituteID && x.Id == token.CampusID);
                        }
                        else
                        {
                            campuses = await campusRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID && x.Id == token.CampusID);
                        }
                    }
                    if (campus != null)
                    {
                        CampusesViewModel campusesViewModel = new CampusesViewModel();
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = AsignDataToCampusesViewModel(campus);
                        return response;
                    }
                    if (campuses.Count > 0)
                    {
                        //foreach (var item in campuses)
                        //{
                        //    campusesViewModels.Add(AsignDataToCampusesViewModel(item));
                        //}
                        //var factory = new ConnectionFactory() { HostName = "localhost" };
                        //using (var connection = factory.CreateConnection())
                        //using (var channel = connection.CreateModel())
                        //{
                        //    channel.QueueDeclare(queue: "campus",
                        //                         durable: false,
                        //                         exclusive: false,
                        //                         autoDelete: false,
                        //                         arguments: null);
                        //    var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(campusesViewModels));
                        //    channel.BasicPublish(exchange: "",
                        //                         routingKey: "campus",
                        //                         basicProperties: null,
                        //                         body: body);
                        //}
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = campusesViewModels;
                        return response;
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

        public async Task<ResponseMessage> SearchDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    Campus campus = await campusRepository.GetAsync(id);

                    //if (campus != null && token.InstituteID == campus.InstituteId && (token.CampusID == campus.Id || token.UserRoles[0] > 2))
                    if (campus != null)
                    {
                        CampusesDetailsViewModel campusesDetailsViewModel = new CampusesDetailsViewModel()
                        {
                            Id = campus.Id,
                            CampusNo = campus.CampusNo,
                            CampusName = campus.CampusName,
                            InstituteName = instituteRepository.Get(campus.InstituteId).InstituteName,
                            CampusEstablishedOn = campus.CampusEstablishedOn,
                            CampusMobileNo = campus.CampusMobileNo,
                            AddressRoadBlockSector = campus.AddressRoadBlockSector,
                            AddressVillageHouse = campus.AddressVillageHouse,
                            Address = "House - " + campus.AddressVillageHouse + ", Road- " + campus.AddressRoadBlockSector + ", " +
                                upazilaRepository.Get(campus.AddressUpazila).UpazilaName + ", " + districtRepository.Get(campus.AddressDistrict).DistrictName
                                + "- " + campus.AddressPostCode + ", " + countryRepository.Get(campus.AddressCountry).CountryName,
                            CampusTelephoneNo = campus.CampusTelephoneNo,
                            CampusEmail = campus.CampusEmail,
                            CampusWebAddress = campus.CampusWebAddress,
                            CampusRegistrationNo = campus.CampusRegistrationNo,
                            LogoImage = campus.LogoImage,
                            NameCardImage = campus.NameCardImage,
                            CampusLogoView = ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage),
                            NameCardImageView = ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.NameCardImage),
                            PasswordForSystemGeneratedMail = campus.PasswordForSystemGeneratedMail
                        };
                        List<byte> types = JsonConvert.DeserializeObject<List<byte>>(campus.CampusType);
                        campusesDetailsViewModel.CampusTypeName = GetCampusTypeName(types);
                        response.ResponseObj = campusesDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + id;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
                auditLog.Result = "Success";
                auditLog.Action = "Campus:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public CampusesViewModel AsignDataToCampusesViewModel(Campus campuses)
        {
            CampusesDetailsViewModel campusViewModel = new CampusesDetailsViewModel
            {
                Id = campuses.Id,
                CampusName = campuses.CampusName,
                CampusEstablishedOn = campuses.CampusEstablishedOn,
                InstituteId = campuses.InstituteId,
                CampusType = JsonConvert.DeserializeObject<List<byte>>(campuses.CampusType),
                InstituteName = instituteRepository.Get(campuses.InstituteId).InstituteName,
                CampusNo = campuses.CampusNo,
                CampusWebAddress = campuses.CampusWebAddress,
                CampusTelephoneNo = campuses.CampusTelephoneNo,
                CampusMobileNo = campuses.CampusMobileNo,
                CampusEmail = campuses.CampusEmail,
                CampusRegistrationNo = campuses.CampusRegistrationNo,
                CampusRegisteredDate = campuses.CampusRegisteredDate,
                AddressVillageHouse = campuses.AddressVillageHouse,
                AddressRoadBlockSector = campuses.AddressRoadBlockSector,
                AddressPostOffice = campuses.AddressPostOffice,
                AddressPostCode = campuses.AddressPostCode,
                AddressUpazila = campuses.AddressUpazila,
                AddressDistrict = campuses.AddressDistrict,
                AddressCountry = campuses.AddressCountry,
                EmailForSystemGeneratedMail = campuses.EmailForSystemGeneratedMail,
                PasswordForSystemGeneratedMail = campuses.PasswordForSystemGeneratedMail,
                LogoImage = campuses.LogoImage,
                NameCardImage = campuses.NameCardImage,
                Status = campuses.Status,
                StatusName = Enum.GetName(typeof(Status), campuses.Status),
                CampusLogoView = ImageConverter.ConvertToBase64FormCDrive("CampusImages", campuses.LogoImage),
                NameCardImageView = ImageConverter.ConvertToBase64FormCDrive("CampusImages", campuses.NameCardImage)
            };
            return campusViewModel;
        }
        public async Task<ResponseMessage> searchCampusesForTable(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<Campus> campuses = new List<Campus>();
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        var cam = await campusRepository.GetAsync();
                        campuses = cam.ToList();
                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        campuses = await campusRepository.FilterListAsync
                                            (x => x.InstituteId == token.InstituteID);
                    }
                    List<CampusesDetailsViewModel> campusesViewModels = new List<CampusesDetailsViewModel>();

                    if (campuses != null)
                    {
                        foreach (Campus campus in campuses)
                        {
                            campusesViewModels.Add(GetTableData(campus));
                        }
                    }
                    if (campusesViewModels != null)
                    {
                        response.ResponseObj = campusesViewModels;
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
        public CampusesDetailsViewModel GetTableData(Campus campus)
        {
            CampusesDetailsViewModel campusesViewModel = new CampusesDetailsViewModel
            {
                Id = campus.Id,
                InstituteId = campus.InstituteId,
                CampusNo = campus.CampusNo,
                Address = districtRepository.Get(campus.AddressDistrict).DistrictName + ", " + countryRepository.Get(campus.AddressCountry).CountryName,
                CampusWebAddress = campus.CampusWebAddress,
                AddressCountry = campus.AddressCountry,
                AddressDistrict = campus.AddressDistrict,
                CampusEmail = campus.CampusEmail,
                CampusEstablishedOnString = Formater.FormatDateddMMyyyy(campus.CampusEstablishedOn),
                CampusEstablishedOn = campus.CampusEstablishedOn,
                CampusMobileNo = campus.CampusMobileNo,
                CampusName = campus.CampusName,
                CampusRegistrationNo = campus.CampusRegistrationNo,
                CampusTelephoneNo = campus.CampusTelephoneNo,
                InstituteName = campus.InstituteId > 0 ? instituteRepository.Get(campus.InstituteId).InstituteName : null,
                Status = campus.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(campus.Status)
            };
            return campusesViewModel;
        }
        public string GetCampusTypeName(List<byte> id)
        {
            string name = "";
            foreach (byte item in id)
            {
                name += Enum.GetName(typeof(InstituteType), item) + ", ";
            }
            string typeName = name.Remove(name.Length - 2, 2);
            return typeName;
        }
        // test
        public async Task<UserInfoViewModel> SearchlogInfo(RequestMessage request)
        {
            UserInfoViewModel userInfoViewModel = new UserInfoViewModel();
            try
            {
                
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                Campus campus = await campusRepository.GetAsync(id);
                userInfoViewModel.Institute = await instituteRepository.FilterOneAsync(x => x.Id == campus.InstituteId);
                userInfoViewModel.Campus = campus;
                return userInfoViewModel;
            }
            catch (Exception e)
            {
            }
            return userInfoViewModel;
        }
    }
}
