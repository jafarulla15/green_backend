using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ServiceHelper.Common;
using ServiceHelper.DAL.Models;
using System.Security.Claims;
using System.Transactions;

namespace ServiceHelper.BLL
{
    public class UserBLL
    {
        private readonly IRepository<User> userRepository;
        private readonly IRepository<UserCreateRequest> userCreateRequestRepository;
        private readonly IRepository<UserRole> userTypeRepository;
        private readonly IRepository<UserRoleManage> userAccessRightRepository;
        private readonly IRepository<Campus> campusesRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<PasswordChangeRequest> passwordChangeRequestRepository;
        private readonly IRepository<LoginInfo> loginInfoRepository;
        private readonly ServiceHelperSetting serviceHelperSetting;

        public UserBLL(IRepository<User> userRepository, IRepository<UserCreateRequest> userCreateRequestRepository,
            IRepository<UserRole> userTypeRepository, IRepository<PasswordChangeRequest> passwordChangeRequestRepository,
            IOptions<ServiceHelperSetting> serviceHelperSetting, IRepository<LoginInfo> loginInfoRepository,
            IRepository<UserRoleManage> userAccessRightRepository, IRepository<Institute> instituteRepository, IRepository<Campus> campusesRepository)
        {
            this.userCreateRequestRepository = userCreateRequestRepository;
            this.userTypeRepository = userTypeRepository;
            this.userAccessRightRepository = userAccessRightRepository;
            this.campusesRepository = campusesRepository;
            this.instituteRepository = instituteRepository;
            this.passwordChangeRequestRepository = passwordChangeRequestRepository;
            this.loginInfoRepository = loginInfoRepository;
            this.userRepository = userRepository;
            this.serviceHelperSetting = serviceHelperSetting.Value;
        }
        public async Task<ResponseMessage> CreateUser(CreateRequestToVarifyViewModel model, ResponseMessage response)
        {
            try
            {
                CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<User>(await userRepository.GetAsync(), (long)model.CampusId, (long)model.InstituteId);
                UserCreateRequest userCreateRequest = await userCreateRequestRepository.FilterOneAsync
                    (x => x.PersonTypeId == model.PersonTypeId && x.PersonId == model.PersonId);
                if (userCreateRequest != null)
                {
                    User user = new User()
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = (long)model.InstituteId,
                        CampusId = (long)model.CampusId,
                        UserNo = codeAndId.No,
                        FullName = model.PersonName,
                        MobileNo = model.Mobile,
                        Email = model.Email,
                        Password = Encrypter.Encrypt(model.Password),
                        PersonId = model.PersonId,
                        PersonTypeId = model.PersonTypeId,
                        Status = (byte)Status.Active,
                        ActionHistory = userCreateRequest.ActionHistory,
                        UserRoles = userCreateRequest.UserRoleId > 0 ? JsonConvert.SerializeObject(
                            new List<long>() { userCreateRequest.UserRoleId }) : null
                    };
                    switch (model.PersonTypeId)
                    {
                        case ((byte)PersonType.Employee):
                            {
                                //EmployeeDocument employeeDocument = await employeeDocumentRepository.FilterOneAsync(x => x.EmployeeId == model.PersonId && x.DocumentName == "Photo");
                                //if (employeeDocument != null)
                                //{
                                //    user.ProfilePicture = FileUploader.CopyFileFromCDrive("EmployeesImages", "UserImages", employeeDocument.FileName);
                                //}
                            }
                            break;
                        case ((byte)PersonType.Student):
                            {
                                //StudentDocument studentDocument = await studentDocumentRepository.FilterOneAsync(x => x.StudentId == model.PersonId && x.DocumentName == "Photo");
                                //if (studentDocument != null)
                                //{
                                //    user.ProfilePicture = FileUploader.CopyFileFromCDrive("StudentDocuments", "UserImages", studentDocument.FileName);
                                //}
                            }
                            break;
                        case ((byte)PersonType.Guardian):
                            {

                            }
                            break;
                        default:

                            break;
                    }
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        User result = await userRepository.AddAsync(user);
                        if (result != null)
                        {
                            userCreateRequest.Status = (byte)RequestConfirmation.Confirmed;
                            userCreateRequest.IsVarified = true;
                            await userCreateRequestRepository.UpdateAsync(userCreateRequest);
                            response.ResponseObj = result;
                            response.Message = "User Created Successfully. Wait for approval.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        transaction.Complete();
                    }

                }
            }
            catch (Exception e)
            {
                response.Message = "User Created Failed! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDataForUserCreateRequest(ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                User users = await userRepository.GetAsync(token.UserID);
                if (users != null)
                {

                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task UpdateUserName(long personId, byte personType, string newName, UserAuthorization token)
        {
            User user = await userRepository.FilterOneAsync(x => x.Id == personId && x.PersonTypeId == personType);
            if (user != null)
            {
                User oldUser = ServiceHelperHistoryDetector.CloneObject<User>(user);
                user = ServiceHelperHistoryDetector.ObjectChangeDetector<User>(oldUser, user, token, out bool isChanges);
                if (isChanges)
                {
                    user.FullName = newName;
                    await userRepository.UpdateAsync(user);
                }
            }
        }
        public async Task<ResponseMessage> UpdateUser(UserViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User user = await userRepository.GetAsync((long)model.Id);
                User oldUser = ServiceHelperHistoryDetector.CloneObject<User>(user);
                if (user != null)
                {
                    if (model.IsRowAction)
                    {
                        user.Status = (byte)model.Status;
                    }
                    else
                    {
                        user.FullName = model.FullName;
                        user.MobileNo = model.MobileNo;
                        user.Email = model.Email;
                        user.Password = model.Password;
                    }
                    user = ServiceHelperHistoryDetector.ObjectChangeDetector<User>(oldUser, user, token, out bool isChanges);
                    if (isChanges)
                    {
                        User result = await userRepository.UpdateAsync(user);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "User Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "User Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "User Updated Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any User";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update User Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteUser(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    User user = await userRepository.GetAsync(id);
                    if (user != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<User>(user))
                        {
                            await userRepository.DeleteAsync(user);

                            response.Message = "User Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = user;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";

                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any User!";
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

        public async Task<ResponseMessage> SearchUser(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    User user = await userRepository.GetAsync(id);
                    response.ResponseObj = user;
                }
                else
                {
                    //var users = await DataController.GetActiveDataListAsync<User>(token);
                    var users = await userRepository.GetAsync();
                    List<UserViewModel> userViewModels = new List<UserViewModel>();
                    foreach (var user in users)
                    {
                        //if (user.InstituteId == 0)
                        //{
                        //    continue;
                        //}
                        UserViewModel userViewModel = new UserViewModel
                        {
                            Id = user.Id,
                            UserId = user.Id,
                            InstituteId = user.InstituteId,
                            CampusId = user.CampusId,
                            FullName = user.FullName,
                            Status = user.Status
                        };
                        userViewModels.Add(userViewModel);
                    }
                    response.ResponseObj = userViewModels;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UserProfile(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User users = await userRepository.GetAsync(token.UserID);
                if (users != null)
                {
                    List<long> roleIds = null;
                    List<UserRoleManage> userAccessRights = new List<UserRoleManage>();

                    List<UserRole> userTypes = new List<UserRole>();

                    Campus campus = await campusesRepository.GetAsync(users.CampusId);
                    Institute institute = await instituteRepository.GetAsync(users.InstituteId);
                    UserDetailsViewModel userViewModel = new UserDetailsViewModel()
                    {
                        Id = users.Id,
                        FullName = users.FullName,
                        ProfilePicture = users.ProfilePicture,
                        CampusName = campus != null ? campus.CampusName : null,
                        InstituteName = institute != null ? institute.InstituteName : null,
                        CampusLogo = campus != null ? campus.LogoImage : null,
                        InstitueLogo = institute != null ? institute.LogoImage : null,
                        CampusType = JsonConvert.DeserializeObject<List<int>>(campus != null ? campus.CampusType : institute != null ?
                            institute.InstituteTypeId : "[]"),
                        CampusId = users.CampusId,
                        InstituteId = users.InstituteId,
                        InstituteLogoView = institute != null ? ImageConverter.ConvertToBase64FormCDrive("InstituteImages", institute.LogoImage) : null,
                        CampusLogoView = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null,
                        UserProfileView = users.ProfilePicture != null ? ImageConverter.ConvertToBase64FormCDrive("UserImages", users.ProfilePicture) : null
                    };

                    if (users.UserRoles != null)
                    {
                        roleIds = JsonConvert.DeserializeObject<List<long>>(users.UserRoles);
                        foreach (long roleId in roleIds)
                        {
                            UserRole userType = await userTypeRepository.GetAsync(roleId);

                            userTypes.Add(userType);
                            userAccessRights.AddRange(await userAccessRightRepository.FilterListAsync(x =>
                                x.UserRoleId == roleId && x.Status == (byte)Status.Active));

                            userViewModel.UserTypeName = userViewModel.UserTypeName != null ?
                                userViewModel.UserTypeName + ", " + userType.Name : userType.Name;
                        }
                        userViewModel.UserAccessRights = userAccessRights;
                        userViewModel.UserRoles = roleIds;
                    }
                    else
                    {
                        userViewModel.UserRoles = new List<long>();
                        userViewModel.UserTypeName = "General User";
                    }
                    response.ResponseObj = userViewModel;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUserForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    (List<User> users, long count) = await TableDataProvider.GetTableData2<User>(request.Content, token, x => x.Id > 2);
                    List<UserDetailsViewModel> userDetailsViewModels = new List<UserDetailsViewModel>();
                    if (users.Count > 0)
                    {
                        foreach (User item in users)
                        {
                            UserDetailsViewModel userDetailsViewModel = new UserDetailsViewModel
                            {
                                Id = item.Id,
                                CampusId = item.CampusId,
                                UserId = item.Id,
                                FullName = item.FullName,
                                MobileNo = item.MobileNo,
                                Email = item.Email,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status),
                                CampusName = item.CampusId > 0 ? campusesRepository.Get(item.CampusId).CampusName : null,
                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(item),
                                PersonTypeId = item.PersonTypeId,
                                PersonTypeName = Formater.GetEnumValueDescription<PersonType>(item.PersonTypeId)
                            };
                            if (item.UserRoles != null)
                            {
                                List<long> roleIds = JsonConvert.DeserializeObject<List<long>>(item.UserRoles);
                                foreach (var roleId in roleIds)
                                {
                                    UserRole userType = await userTypeRepository.GetAsync(roleId);
                                    userDetailsViewModel.UserTypeName = userDetailsViewModel.UserTypeName != null ?
                                        userDetailsViewModel.UserTypeName + ", " + userType.Name : userType.Name;
                                }
                                userDetailsViewModel.UserRoles = roleIds;
                            }
                            userDetailsViewModels.Add(userDetailsViewModel);
                        }
                    }
                    response.ResponseObj = new
                    {
                        data = userDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, User>(request.Content, "Status", token),
                        //personTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, User>(request.Content, "PersonTypeId", token)
                    };
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    User user = await userRepository.GetAsync(id);

                    if (user != null)
                    {
                        UserDetailsViewModel userViewModel = new UserDetailsViewModel
                        {
                            Id = user.Id,
                            UserNo = user.UserNo,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(user.PersonTypeId),
                            UserId = user.Id,
                            FullName = user.FullName,
                            MobileNo = user.MobileNo,
                            Email = user.Email,
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(user.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(user.Status),
                            ProfilePicture = user.ProfilePicture != null ?
                                ImageConverter.ConvertToBase64FormCDrive("UserImages", user.ProfilePicture) : null
                        };
                        if (user.UserRoles != null)
                        {
                            List<long> roleIds = JsonConvert.DeserializeObject<List<long>>(user.UserRoles);
                            foreach (var roleId in roleIds)
                            {
                                UserRole userType = await userTypeRepository.GetAsync(roleId);
                                userViewModel.UserTypeName = userViewModel.UserTypeName != null ?
                                    userViewModel.UserTypeName + ", " + userType.Name : userType.Name;
                            }
                            userViewModel.UserRoles = roleIds;
                        }
                        response.ResponseObj = userViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any User!";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUserToVarify(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                string varificationCode = JsonConvert.DeserializeObject<string>(requestObject.Content);
                if (varificationCode != null)
                {
                    PasswordChangeRequest passwordChangeRequest = await passwordChangeRequestRepository.
                        FilterOneAsync(x => x.Token == varificationCode);

                    if (passwordChangeRequest != null)
                    {
                        PasswordChangeViewModel passwordChangeViewModel = new PasswordChangeViewModel
                        {
                            Email = passwordChangeRequest.Email
                        };
                        response.ResponseObj = passwordChangeViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any request.";
                    }
                }
            }

            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GeneratePasswordResetLink(PasswordChangeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User user = await userRepository.FilterOneAsync(x => x.Email == model.Email);

                if (user != null)
                {
                    PasswordChangeRequest passwordChangeRequests = await passwordChangeRequestRepository.FilterOneAsync
                        (x => x.Email == model.Email && x.Status == (byte)RequestConfirmation.Pending);
                    if (passwordChangeRequests != null)
                    {
                        if (passwordChangeRequests.RequestedDate.AddMinutes(30) < DateTime.UtcNow)
                        {
                            passwordChangeRequests.Status = (byte)RequestConfirmation.Expired;
                            await passwordChangeRequestRepository.UpdateAsync(passwordChangeRequests);
                            passwordChangeRequests = null;
                        }
                    }
                    if (passwordChangeRequests == null)
                    {
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            PasswordChangeRequest passwordChangeRequest = new PasswordChangeRequest()
                            {
                                Id = await IdGenerator.GenerateChildClassIdAsync<PasswordChangeRequest>(await
                                passwordChangeRequestRepository.GetAsync()) + 1,
                                UserId = user.Id,
                                CampusId = user.CampusId > 0 ? user.CampusId : 0,
                                InstituteId = user.InstituteId > 0 ? user.InstituteId : 0,
                                RequestedBy = user.Id,
                                RequestedDate = DateTime.UtcNow,
                                Token = Guid.NewGuid().ToString() + Guid.NewGuid().ToString() + Guid.NewGuid().ToString(),
                                Email = model.Email,
                                Status = (byte)RequestConfirmation.Pending
                            };
                            var result = await passwordChangeRequestRepository.AddAsync(passwordChangeRequest);

                            Campus campuses = await campusesRepository.GetAsync(user.CampusId);
                            Institute institute = await instituteRepository.GetAsync(user.InstituteId);
                            model.Url = model.Url + "token=" + result.Token;
                            string htmlBody = Messenger.GetPasswordResetMessage(model.Url, user.FullName,
                                campuses != null ? campuses.CampusName : institute != null ? institute.InstituteName : "MERPService");
                            MessengeDetails messengeDetails = new MessengeDetails
                            {
                                CampusName = campuses != null ? campuses.CampusName : institute.InstituteName,
                                MailForm = campuses != null ? campuses.EmailForSystemGeneratedMail
                                    : institute.EmailForSystemGeneratedMail,
                                MailFormPassword = campuses != null ? campuses.PasswordForSystemGeneratedMail
                                    : institute.PasswordForSystemGeneratedMail,
                                MailTo = user.Email,
                                MailToUserName = user.FullName,
                                MessageBodyInHTML = htmlBody,
                                MessageSubject = "Reset Password"
                            };
                            bool messageSent = await Messenger.SendConfirmMailWithHTMLFormat(messengeDetails);
                            if (messageSent)
                            {
                                response.ResponseObj = result;
                                response.Message = "Password reset request send successfull! Please check your email to confirm.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Password reset request send failed! Please try again.";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }
                            transaction.Complete();
                        }
                    }
                    else
                    {
                        response.Message = "Password reset request has already been sent. Please check your email to confirm.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Your are not registered yet. Please register first.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Password reset send Failed! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> CheckCurrentPassword(PasswordChangeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User users = await userRepository.GetAsync(token.UserID);

                if (users != null && users.InstituteId == token.InstituteID && users.CampusId == token.CampusID)
                {
                    string oldPassword = Encrypter.Decrypt(users.Password);
                    if (oldPassword == model.Password)
                    {
                        response.ResponseObj = model;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.Message = "You password is not correct. Click forget password.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Your are not registered yet. Please register first.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Password reset send Failed! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> ForgetPassword(PasswordChangeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                PasswordChangeRequest passwordChangeRequest = await passwordChangeRequestRepository
                    .FilterOneAsync(x => x.Email == model.Email);
                User user = await userRepository.FilterOneAsync(x => x.Email == model.Email);
                if (passwordChangeRequest != null && user != null)
                {
                    user.Password = Encrypter.Encrypt(model.Password);
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        User result = await userRepository.UpdateAsync(user);
                        passwordChangeRequest.Status = (byte)RequestConfirmation.Confirmed;
                        await passwordChangeRequestRepository.UpdateAsync(passwordChangeRequest);
                        transaction.Complete();
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Password change successfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }

                }
                else
                {
                    response.Message = "Not found any User";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed to change password. Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> ChangePassword(PasswordChangeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User user = await userRepository.GetAsync(token.UserID);
                if (model != null)
                {
                    user.Password = Encrypter.Encrypt(model.Password);
                    User result = await userRepository.UpdateAsync(user);
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.Message = "Password change successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any User";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed to change password. Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> Login(ClaimsPrincipal claims, ResponseMessage response)
        {
            try
            {
                if (claims.Claims.FirstOrDefault() != null)
                {
                    long id = Convert.ToInt64(claims.Claims.First(c => c.Type == "id").Value);
                    User user = await userRepository.GetAsync(id);
                    if (user != null)
                    {
                        LoginInfo loginInfo = new LoginInfo();
                        loginInfo.LoginTime = DateTime.Now;
                        loginInfo.Status = (int)LoginStatus.LoggedIn;
                        loginInfo.UserId = user.Id;
                        loginInfo.Id = await IdGenerator.GenerateChildClassIdAsync<LoginInfo>(await loginInfoRepository.GetAsync()) + 1;
                        await loginInfoRepository.AddAsync(loginInfo);
                        if (loginInfo.Id > 0)
                        {
                            var type = "";
                            Institute institute = await instituteRepository.GetAsync(user.InstituteId);
                            Campus campus = await campusesRepository.GetAsync(user.CampusId);
                            if (campus == null)
                            {
                                type = institute != null ? institute.InstituteTypeId : "[]";
                            }
                            else
                            {
                                type = campus.CampusType;
                            }
                            response.ResponseObj = new { types = type };
                            return response;
                        }
                        else
                        {
                            response.StatusCode = (int)StatusCode.Failed;
                            response.Message = "Login failed.";
                        }
                    }
                    else
                    {
                        response.StatusCode = (int)StatusCode.NotFound;
                        response.Message = "Wrong Id or Password.";
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2146233079)
                {
                    response.Message = "Please contact with database administrator";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            return response;
        }
        //public async Task<ResponseMessage> Login(LoginViewModel model, ResponseMessage response)
        //{
        //    try
        //    {
        //        User userObj = await userRepository.FilterOneAsync(x => x.Email == model.Email
        //        && x.Password == Encrypter.Encrypt(model.Password) && x.Status == (byte)Status.Active);
        //        if (userObj != null)
        //        {
        //            LoginInfo loginInfo = new LoginInfo();
        //            loginInfo.LoginTime = DateTime.Now;
        //            loginInfo.Status = (int)LoginStatus.LoggedIn;
        //            loginInfo.UserId = userObj.Id;
        //            loginInfo.Id = await IdGenerator.GenerateChildClassIdAsync<LoginInfo>(await loginInfoRepository.GetAsync()) + 1;
        //            await loginInfoRepository.AddAsync(loginInfo);
        //            if (loginInfo.Id > 0)
        //            {
        //                //List<UserRoleDistribution> userRoleDistributions = await userRoleDistributionRepository
        //                //    .FilterListAsync(x => x.UserId == userObj.Id && x.Status == (byte)Status.Active);
        //                //List<UserAccessRight> userAccessRights = new List<UserAccessRight>();

        //                //List<UserType> userTypes = new List<UserType>();
        //                //if (userObj.UserRoles != null)
        //                //{
        //                //    long[] roleIds = JsonConvert.DeserializeObject<long[]>(userObj.UserRoles);
        //                //    for (int i = 0; i < roleIds.Length; i++)
        //                //    {
        //                //        userTypes.Add(await userTypeRepository.GetAsync(roleIds[i]));
        //                //        userAccessRights.AddRange(await userAccessRightRepository.FilterListAsync(x =>
        //                //            x.UserTypeId == roleIds[i] && x.Status == (byte)Status.Active));
        //                //    }
        //                //}
        //                var tokenDescriptor = new SecurityTokenDescriptor
        //                {
        //                    Subject = new ClaimsIdentity(new Claim[]
        //                    {
        //                        new Claim("id", userObj.Id.ToString()),
        //                        //new Claim("userTypes", JsonConvert.SerializeObject(userTypes, new JsonSerializerSettings{
        //                            //ContractResolver = new CamelCasePropertyNamesContractResolver()
        //                        //})),
        //                        //new Claim("userAccessRights", JsonConvert.SerializeObject(userAccessRights, new JsonSerializerSettings{
        //                            //ContractResolver = new CamelCasePropertyNamesContractResolver()
        //                        //})),
        //                        new Claim("instituteId", userObj.InstituteId.ToString()),
        //                        new Claim("campusId", userObj.CampusId.ToString())
        //                    }),
        //                    Expires = DateTime.UtcNow.AddDays(1),
        //                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8
        //                    .GetBytes(userSetting.UserSequrity)), SecurityAlgorithms.HmacSha256Signature)
        //                };
        //                var type = "";

        //                //var factory = new ConnectionFactory() { HostName = "localhost" };
        //                //using (var connection = factory.CreateConnection())
        //                //using (var channel = connection.CreateModel())
        //                //{
        //                //    channel.QueueDeclare(queue: "campus",
        //                //                         durable: false,
        //                //                         exclusive: false,
        //                //                         autoDelete: false,
        //                //                         arguments: null);

        //                //    var consumer = new EventingBasicConsumer(channel);
        //                //    consumer.Received += (model, ea) =>
        //                //    {
        //                //        var body = ea.Body.ToArray();
        //                //        var message = Encoding.UTF8.GetString(body);
        //                //    };
        //                //    channel.BasicConsume(queue: "campus",
        //                //                         autoAck: true,
        //                //                         consumer: consumer);
        //                //}
        //                RequestMessage message = new RequestMessage();
        //                message.Content = JsonConvert.SerializeObject(userObj.CampusId);
        //                //HttpClient httpClient = new HttpClient();
        //                string baseUri = $"https://localhost:7192/api/Publich";
        //                var json = JsonConvert.SerializeObject(message);
        //                var data = new StringContent(json, Encoding.UTF8, "application/json");
        //                using var client = new HttpClient();
        //                var res = await client.PostAsync(baseUri, data);
        //                var result = res.Content.ReadAsStringAsync().Result;
        //                UserInfoViewModel info = JsonConvert.DeserializeObject<UserInfoViewModel>(result);
        //                Institute institute = info.Institute;
        //                Campus campus = info.Campus;
        //                //var campus = await campusesRepository.GetAsync(userObj.CampusId);
        //                if (campus == null)
        //                {
        //                    //var institue = await instituteRepository.GetAsync(userObj.InstituteId);
        //                    type = institute != null ? institute.InstituteTypeId : "[]";
        //                }
        //                else
        //                {
        //                    type = campus.CampusType;
        //                }
        //                var tokenHandler = new JwtSecurityTokenHandler();
        //                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        //                var token = tokenHandler.WriteToken(securityToken);
        //                response.ResponseObj = new { token, types = type };
        //                return response;
        //            }
        //            else
        //            {
        //                response.StatusCode = (int)StatusCode.Failed;
        //                response.Message = "Login failed.";
        //            }
        //        }
        //        else
        //        {
        //            response.StatusCode = (int)StatusCode.NotFound;
        //            response.Message = "Wrong Id or Password.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.HResult == -2146233079)
        //        {
        //            response.Message = "Please contact with database administrator";
        //            response.StatusCode = (byte)StatusCode.Failed;
        //        }
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> ChangeEmailAddress(RequestMessage requestMessage, ResponseMessage response,
            string accessToken)
        {
            try
            {
                var obj = JsonConvert.DeserializeObject<PasswordChangeViewModel>(requestMessage.Content);
                if (obj != null)
                {
                    UserCreateRequest userCreateRequest = await userCreateRequestRepository.FilterOneAsync(x =>
                        x.VarificationCode == obj.Url);
                    if (userCreateRequest != null)
                    {
                        User user = await userRepository.FilterOneAsync(x => x.PersonId == userCreateRequest.PersonId &&
                        x.PersonTypeId == userCreateRequest.PersonTypeId && x.Status == (byte)Status.Active);
                        if (user != null)
                        {
                            Employee employee = await ApiHelper.ApiPostAsync<Employee>(user.PersonId.ToString(), "Employee/search", accessToken);
                            //Employee employee = await employeeRepository.GetAsync(user.PersonId);
                            user.Email = userCreateRequest.Email;
                            user.Password = Encrypter.Encrypt(obj.Password);
                            employee.Email = userCreateRequest.Email;
                            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                            {
                                await userRepository.UpdateAsync(user);
                                string content = JsonConvert.SerializeObject(employee);
                                await ApiHelper.ApiPostAsync<Employee>(content, "Employee/update", accessToken);
                                transaction.Complete();
                                response.StatusCode = (int)StatusCode.Success;
                                response.Message = "Email address updated successfully";
                            }
                        }
                    }
                }
                else
                {
                    response.StatusCode = (int)StatusCode.NotFound;
                    response.Message = "Failed to update email address";
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2146233079)
                {
                    response.Message = "Please contact with database administrator";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            return response;
        }
        public async Task<long> Logout(ClaimsPrincipal claims)
        {
            long id = 0;
            try
            {
                id = Convert.ToInt64(claims.Claims.First(c => c.Type == "id").Value);
                if (id > 0)
                {
                    LoginInfo loginInfo = await loginInfoRepository.FilterOneAsync(x => x.UserId == id && x.Status != (int)LoginStatus.LoggedOut);
                    if (loginInfo != null)
                    {
                        loginInfo.LogOutTime = DateTime.Now;
                        loginInfo.Status = (int)LoginStatus.LoggedOut;
                        await loginInfoRepository.UpdateAsync(loginInfo);
                    }
                    //id = loginInfo.UserId;
                }
            }
            catch (Exception e)
            {

            }
            return id;
        }
        public async Task<UserAuthorization> GetuserInfo(ClaimsPrincipal claims)
        {
            try
            {
                if (claims.Claims.FirstOrDefault() != null)
                {
                    long id = Convert.ToInt64(claims.Claims.First(c => c.Type == "id").Value);
                    User user = await userRepository.GetAsync(id);
                    LoginInfo loginInfo = loginInfoRepository.GetAsync().Result.Where(x => x.UserId == id && x.LogOutTime == null).LastOrDefault();
                    if (user != null && loginInfo != null)
                    {
                        UserAuthorization applicationUser = new UserAuthorization
                        {
                            UserID = user.Id,
                            InstituteID = user.InstituteId != 0 ? user.InstituteId : 0,
                            CampusID = user.CampusId != 0 ? user.CampusId : 0,
                            UserName = user.FullName,
                            SessionID = loginInfo.Id,
                            UserRoles = user.UserRoles != null ? JsonConvert.DeserializeObject<List<long>>(user.UserRoles) : new List<long>(),
                            CampusName = user.CampusId > 0 ? campusesRepository.Get(user.CampusId).CampusName : null,
                            InstituteName = user.InstituteId > 0 ? instituteRepository.Get(user.InstituteId).InstituteName : null,
                            PersonId = (long)user.PersonId,
                            PersonTypeId = user.PersonTypeId
                        };
                        return applicationUser;
                    }
                }
            }
            catch (Exception)
            {

            }
            return null;
        }
        public async Task<EmployeeAddDataViewModel> LoginInfo(ClaimsPrincipal claims)
        {
            EmployeeAddDataViewModel userInfoViewModel = new EmployeeAddDataViewModel();
            try
            {
                if (claims.Claims.FirstOrDefault() != null)
                {
                    List<Campus> campuses = new List<Campus>();
                    Institute institute = new Institute();
                    Campus campus = new Campus();
                    long id = Convert.ToInt64(claims.Claims.First(c => c.Type == "id").Value);
                    User user = await userRepository.GetAsync(id);
                    if (user.InstituteId > 0)
                    {
                        institute = await instituteRepository.FilterOneAsync(x => x.Id == user.InstituteId);
                    }
                    if (user.CampusId == 0)
                    {
                        campuses = await campusesRepository.FilterListAsync(x => x.InstituteId == user.InstituteId);
                    }
                    else
                    {
                        campus = await campusesRepository.FilterOneAsync(x => x.Id == user.CampusId);
                    }
                    userInfoViewModel.Institute = institute;
                    userInfoViewModel.Campus = campus;
                    userInfoViewModel.Campuses = campuses;
                    return userInfoViewModel;
                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }
        public async Task<ResponseMessage> SearchUserByUserTypePersonId(RequestMessage request,
        ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var obj = new { personTypeId = 0, personId = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());

                long personTypeId = (long)searchKey.personTypeId;
                long personId = (long)searchKey.personId;

                User user = await userRepository.FilterOneAsync(x => x.PersonTypeId == personTypeId && x.PersonId == personId);
                //UserDetailsViewModel userViewModel = new UserDetailsViewModel()
                //{
                //    Id = item.Id,
                //    CampusId = item.CampusId,
                //    UserId = item.Id,
                //    FullName = item.FullName,
                //    MobileNo = item.MobileNo,
                //    Email = item.Email,
                //    Status = item.Status,
                //    StatusName = Formater.GetEnumValueDescription<Status>(item.Status),
                //    InstituteName = item.InstituteId  > 0 ? instituteRepository.Get(item.InstituteId).InstituteName: null,
                //    CampusName = item.CampusId > 0 ? campusesRepository.Get(item.CampusId).CampusName : null,
                //    PersonTypeId = item.PersonTypeId,
                //    PersonTypeName = Formater.GetEnumValueDescription<PersonType>(item.PersonTypeId)
                //};
                response.ResponseObj = user;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
