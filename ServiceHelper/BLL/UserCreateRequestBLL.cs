using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;
using System.Transactions;

namespace ServiceHelper.BLL
{
    public class UserCreateRequestBLL
    {
        private readonly IRepository<User> userRepository;
        private readonly IRepository<UserCreateRequest> userCreateRequestRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusesRepository;
        private readonly IRepository<UserRole> userRoleRepository;
        private readonly IRepository<NonEmployee> nonEmployeeRepository;

        public UserCreateRequestBLL(IRepository<User> userRepository, IRepository<UserCreateRequest> userCreateRequestRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusesRepository,
            IRepository<UserRole> userRoleRepository, IRepository<NonEmployee> nonEmployeeRepository)
        {
            this.userRepository = userRepository;
            this.userCreateRequestRepository = userCreateRequestRepository;
            this.instituteRepository = instituteRepository;
            this.nonEmployeeRepository = nonEmployeeRepository;
            this.campusesRepository = campusesRepository;
            this.userRoleRepository = userRoleRepository;
        }
        public async Task<ResponseMessage> CreateUserCreateRequest(UserCreateRequestUserData model, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                var request = await userRepository.FilterOneAsync(x => x.MobileNo == model.MobileNo
                    && x.Email == model.Email && x.Status == (byte)Status.Active);
                if (request == null)
                {
                    using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<UserCreateRequest>(await userCreateRequestRepository.GetAsync(), model.CampusId > 0 ?
                            (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                        UserCreateRequest userCreateRequest = new UserCreateRequest();
                        userCreateRequest.Id = codeAndId.Id + 1;
                        userCreateRequest.UserCreateRequestNo = codeAndId.No;
                        userCreateRequest.InstituteId = model.InstituteId != null ? (long)model.InstituteId : token.InstituteID;
                        userCreateRequest.CampusId = model.CampusId != null ? (long)model.CampusId : token.CampusID;
                        userCreateRequest.PersonName = model.Name;
                        userCreateRequest.PersonTypeId = model.PersonTypeId;
                        userCreateRequest.PersonId = model.PersonId;
                        userCreateRequest.Email = model.Email;
                        userCreateRequest.MobileNo = model.MobileNo;
                        userCreateRequest.UserRoleId = model.UserRoleId;
                        userCreateRequest.Status = (byte)RequestConfirmation.Pending;
                        userCreateRequest.CodeGenerateDate = DateTime.UtcNow;
                        userCreateRequest.VarificationCode = Guid.NewGuid().ToString() + Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
                        (userCreateRequest, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<UserCreateRequest>("Create", userCreateRequest, token);
                        (userCreateRequest, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<UserCreateRequest>("Request", userCreateRequest, token);

                        UserCreateRequest result = await userCreateRequestRepository.AddAsync(userCreateRequest);

                        if (result != null)
                        {
                            Campus campuses = await campusesRepository.GetAsync(result.CampusId);
                            Institute institute = await instituteRepository.GetAsync(result.InstituteId);
                            model.Url = model.Url + "token=" + result.VarificationCode;
                            string name = campuses == null ? institute.InstituteName
                                : institute.InstituteName + ", " + campuses.CampusName;
                            string htmlBody = Messenger.GetHTMLMessage(model.Url, model.Name, name);
                            MessengeDetails messengeDetails = new MessengeDetails
                            {
                                CampusName = campuses == null ? institute.InstituteName : campuses.CampusName,
                                MailForm = campuses == null ? institute.EmailForSystemGeneratedMail :
                                    campuses.EmailForSystemGeneratedMail,
                                MailFormPassword = campuses == null ? institute.PasswordForSystemGeneratedMail :
                                    campuses.PasswordForSystemGeneratedMail,
                                MailTo = model.Email,
                                MailToUserName = model.Name,
                                MessageBodyInHTML = htmlBody,
                                MessageSubject = "Email Confirmation"
                            };
                            transactionScope.Complete();
                            response.ResponseObj = result;
                            bool messageSent = await Messenger.SendConfirmMailWithHTMLFormat(messengeDetails);
                            if (messageSent)
                            {
                                response.Message = "User Create Request Send Successfull! Please check your email to confirm.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Fail to send mail. Please check your email address.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        else
                        {
                            response.Message = "User Create Request Send failed.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
                else
                {
                    response.Message = "You have already requested! Please check your email to confirm or resend confirmation.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response.Message = "User Create Request Send Failed! Please try again...";
                response.StatusCode = (byte)StatusCode.Exception;
            }
            return response;
        }
        public async Task<ResponseMessage> ResendConfirmation(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { userId = 0, url = "" };
                dynamic obj = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long requestId = obj.userId;
                UserCreateRequest createRequest = await userCreateRequestRepository.GetAsync(requestId);
                if (createRequest != null)
                {
                    Campus campuses = await campusesRepository.GetAsync(createRequest.CampusId);
                    Institute institute = await instituteRepository.GetAsync(createRequest.InstituteId);
                    string url = "";
                    createRequest.VarificationCode = Guid.NewGuid().ToString() + Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
                    url = obj.url + "token=" + createRequest.VarificationCode;
                    string name = campuses == null ? institute.InstituteName
                        : institute.InstituteName + ", " + campuses.CampusName;
                    string htmlBody = Messenger.GetHTMLMessage(url, createRequest.PersonName, name);
                    MessengeDetails messengeDetails = new MessengeDetails
                    {
                        CampusName = campuses == null ? institute.InstituteName : campuses.CampusName,
                        MailForm = campuses == null ? institute.EmailForSystemGeneratedMail :
                            campuses.EmailForSystemGeneratedMail,
                        MailFormPassword = campuses == null ? institute.PasswordForSystemGeneratedMail :
                            campuses.PasswordForSystemGeneratedMail,
                        MailTo = createRequest.Email,
                        MailToUserName = createRequest.PersonName,
                        MessageBodyInHTML = htmlBody,
                        MessageSubject = "Email Confirmation"
                    };
                    using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        bool messageSent = await Messenger.SendConfirmMailWithHTMLFormat(messengeDetails);
                        createRequest.CodeGenerateDate = DateTime.UtcNow;
                        await userCreateRequestRepository.UpdateAsync(createRequest);
                        if (messageSent)
                        {
                            transactionScope.Complete();
                            response.Message = "Resend email confirmation successfull! Please check your email to confirm.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.Message = "Failed resend email confirmation. Is email address correct!";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "User Create Request Send Failed! Please try again...";
                response.StatusCode = (byte)StatusCode.Exception;
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDataForUserCreateRequest(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                User user = await userRepository.GetAsync(token.UserID);
                if (user != null)
                {
                    List<Institute> institutes = new List<Institute>();
                    List<Campus> campuses = new List<Campus>();
                    List<UserRole> userRoles = new List<UserRole>();
                    long[] userTypeForSuperAdmin = { (byte)UserAccessType.SuperAdmin };
                    long[] userTypeForInstituteAdmin = { (byte)UserAccessType.SuperAdmin, (byte)UserAccessType.InstituteAdmin };
                    long[] userTypeForOthers = { (byte)UserAccessType.SuperAdmin, (byte)UserAccessType.InstituteAdmin, (byte)UserAccessType.CampusAdmin };
                    UserCreateRequestCreateViewModel userCreateRequestCreateViewModel = new UserCreateRequestCreateViewModel();
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        institutes = await instituteRepository.GetAsync();
                        campuses = await campusesRepository.GetAsync();
                        userRoles = await userRoleRepository.FilterListAsync(x => !userTypeForSuperAdmin.Contains(x.Id) && (x.InstituteId == 0 || x.CampusId == 0));
                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        campuses = await campusesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID);
                        userRoles = await userRoleRepository.FilterListAsync(x => !userTypeForInstituteAdmin.Contains(x.Id)
                        && (x.InstituteId == token.InstituteID || x.InstituteId == 0));
                    }
                    else
                    {
                        userRoles = await userRoleRepository.FilterListAsync(x => !userTypeForOthers.Contains(x.Id)
                        && ((x.InstituteId == 0 && x.CampusId == 0) || x.CampusId == token.CampusID));
                    }

                    userCreateRequestCreateViewModel.Campuses = campuses;
                    userCreateRequestCreateViewModel.UserRoles = userRoles;
                    userCreateRequestCreateViewModel.Institutes = institutes;
                    response.StatusCode = (byte)StatusCode.Success;
                    response.ResponseObj = userCreateRequestCreateViewModel;
                }
                else
                {
                    response.Message = "Not found any related data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        //public async Task<ResponseMessage> UpdateUserCreateRequest(UserCreateRequestViewModel model,
        //    ResponseMessage response, UserAuthorization token, string accessToken)
        //{
        //    try
        //    {
        //        if (model != null)
        //        {
        //            UserCreateRequest userCreateRequest = await userCreateRequestRepository.GetAsync((long)model.Id);
        //            if (userCreateRequest != null && userCreateRequest.InstituteId == token.InstituteID
        //                && userCreateRequest.CampusId == token.CampusID)
        //            {
        //                bool changeUser = false;
        //                EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(model.Employee.Id.ToString(), "Employee/search", accessToken);
        //                userCreateRequest.Email = employee.Email;
        //                userCreateRequest.MobileNo = employee.MobileNo;
        //                userCreateRequest.Status = (byte)RequestConfirmation.Pending;
        //                userCreateRequest.CodeGenerateDate = DateTime.UtcNow;

        //                UserCreateRequest result = await userCreateRequestRepository.UpdateAsync(userCreateRequest);

        //                if (result != null)
        //                {
        //                    if (changeUser)
        //                    {
        //                        Campus campuses = await campusesRepository.GetAsync(result.CampusId);
        //                        Institute institute = await instituteRepository.GetAsync(result.InstituteId);
        //                        model.Url = model.Url + "token=" + result.VarificationCode;
        //                        string htmlBody = Messenger.GetHTMLMessage(model.Url, employee.EmployeeName, campuses.CampusName);
        //                        MessengeDetails messengeDetails = new MessengeDetails
        //                        {
        //                            CampusName = campuses.CampusName,
        //                            MailForm = campuses.EmailForSystemGeneratedMail,
        //                            MailFormPassword = campuses.PasswordForSystemGeneratedMail,
        //                            MailTo = employee.Email,
        //                            MailToUserName = employee.EmployeeName,
        //                            MessageBodyInHTML = htmlBody,
        //                            MessageSubject = "Email Confirmation"
        //                        };
        //                        bool messageSent = await Messenger.SendConfirmMailWithHTMLFormat(messengeDetails);
        //                        if (messageSent)
        //                        {
        //                            response.ResponseObj = result;
        //                            response.Message = "User update and create request send successfull! Please check your email to confirm.";
        //                            response.StatusCode = (byte)StatusCode.Success;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        response.Message = "User Create Request update successfull.";
        //                        response.StatusCode = (byte)StatusCode.Success;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        response.Message = "Failed To update User. Please try again...";
        //        response.StatusCode = (byte)StatusCode.Exception;
        //    }
        //    return response;
        //}

        public async Task<ResponseMessage> SearchUserCreateRequest(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    UserCreateRequest userCreateRequest = await userCreateRequestRepository.GetAsync(id);
                    if (userCreateRequest != null && DataController.IsReturnable(userCreateRequest, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = AsignDataToUserCreateRequestViewModel(userCreateRequest);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<UserCreateRequest> userCreateRequests = await DataController.GetDataList<UserCreateRequest>(token);
                    if (userCreateRequests.Count > 0)
                    {
                        List<UserCreateRequestViewModel> userCreateRequestViewModels = new List<UserCreateRequestViewModel>();
                        foreach (UserCreateRequest createRequest in userCreateRequests)
                        {
                            userCreateRequestViewModels.Add(AsignDataToUserCreateRequestViewModel(createRequest));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = userCreateRequestViewModels;
                    }
                    else
                    {
                        response.Message = "Not found any user create requests";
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
        public async Task<ResponseMessage> SearchUserCreateRequestDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    UserCreateRequest userCreRequest = await userCreateRequestRepository.GetAsync(id);
                    if (userCreRequest != null)
                    {
                        if (DataController.IsReturnable(userCreRequest, token))
                        {
                            UserCreateRequestDetailsViewModel createRequestViewModel = new UserCreateRequestDetailsViewModel
                            {
                                Id = userCreRequest.Id,
                                UserCreateRequestNo = userCreRequest.UserCreateRequestNo,
                                MobileNo = userCreRequest.MobileNo,
                                Email = userCreRequest.Email,
                                PersonTypeName = Formater.GetEnumValueDescription<PersonType>(userCreRequest.PersonTypeId),
                                CodeGenerateDate = userCreRequest.CodeGenerateDate,
                                IsVarified = userCreRequest.IsVarified,
                                IsVarifiedString = userCreRequest.IsVarified == true ? "Yes" : "Not Yet",
                                CampusId = userCreRequest.CampusId,
                                PersonName = userCreRequest.PersonName,
                                CampusName = userCreRequest.CampusId > 0 ? campusesRepository.Get(userCreRequest.CampusId).CampusName : null,
                                StatusName = Formater.GetEnumValueDescription<Status>(userCreRequest.Status),
                                ActionHistory = ServiceHelperHistoryDetector.GetHistory(userCreRequest.ActionHistory, userRepository)
                            };
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = createRequestViewModel;
                        }
                        else
                        {
                            response.Message = "You can't see details of this data.";
                            response.StatusCode = (byte)StatusCode.NotFound;
                        }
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
        public UserCreateRequestDetailsViewModel AsignDataToUserCreateRequestViewModel
            (UserCreateRequest userCreateRequest)
        {
            UserCreateRequestDetailsViewModel userCreateRequestDetailsViewModel = new UserCreateRequestDetailsViewModel
            {
                Id = userCreateRequest.Id,
                InstituteId = userCreateRequest.InstituteId,
                CampusId = userCreateRequest.CampusId,
                UserCreateRequestNo = userCreateRequest.UserCreateRequestNo,
                VarificationCode = userCreateRequest.VarificationCode,
                PersonId = userCreateRequest.PersonId,
                PersonTypeId = userCreateRequest.PersonTypeId,
                PersonName = userCreateRequest.PersonName,
                MobileNo = userCreateRequest.MobileNo,
                Email = userCreateRequest.Email,
                IsVarified = userCreateRequest.IsVarified,
                CodeGenerateDate = userCreateRequest.CodeGenerateDate,
                CampusName = userCreateRequest.CampusId > 0 ? campusesRepository.Get(userCreateRequest.CampusId).CampusName : null,
                PersonTypeName = userCreateRequest.PersonTypeId > 0 ? Formater.GetEnumValueDescription<PersonType>(userCreateRequest.PersonTypeId) : null,
                StatusName = Formater.GetEnumValueDescription<RequestConfirmation>(userCreateRequest.Status)
            };
            return userCreateRequestDetailsViewModel;
        }
        public async Task<ResponseMessage> GetCreateRequestToVarify(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                string verificationCode = JsonConvert.DeserializeObject<string>(request.Content);
                if (verificationCode != null)
                {
                    UserCreateRequest userCreateRequest = await userCreateRequestRepository.FilterOneAsync
                        (x => x.VarificationCode == verificationCode);
                    if (userCreateRequest != null)
                    {
                        CreateRequestToVarifyViewModel createRequestToVarifyViewModel = new CreateRequestToVarifyViewModel
                        {
                            Id = userCreateRequest.Id,
                            InstituteId = userCreateRequest.InstituteId,
                            CampusId = userCreateRequest.CampusId,
                            UserCreateRequestNo = userCreateRequest.UserCreateRequestNo,
                            PersonName = userCreateRequest.PersonName,
                            PersonId = userCreateRequest.PersonId,
                            PersonTypeId = userCreateRequest.PersonTypeId,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(userCreateRequest.PersonTypeId),
                            Mobile = userCreateRequest.MobileNo,
                            Email = userCreateRequest.Email,
                            IsVerified = userCreateRequest.IsVarified,
                            IsExpired = (userCreateRequest.CodeGenerateDate).AddMinutes(30) < DateTime.UtcNow
                        };
                        response.ResponseObj = createRequestToVarifyViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchUserCreateRequestForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<UserCreateRequestDetailsViewModel> userCreateRequestDetailsViewModels = new List<UserCreateRequestDetailsViewModel>();
                (List<UserCreateRequest> userCreateRequests, long count) = await TableDataProvider.GetTableData2<UserCreateRequest>(request.Content, token);
                if (userCreateRequests.Count > 0)
                {
                    foreach (UserCreateRequest userCreRequest in userCreateRequests)
                    {
                        UserCreateRequestDetailsViewModel createRequestViewModel = new UserCreateRequestDetailsViewModel
                        {
                            Id = userCreRequest.Id,
                            UserCreateRequestNo = userCreRequest.UserCreateRequestNo,
                            Email = userCreRequest.Email,
                            MobileNo = userCreRequest.MobileNo,
                            IsVarified = userCreRequest.IsVarified,
                            Actions = ServiceHelperHistoryDetector.GetActionPerformer(userCreRequest.ActionHistory),
                            PersonName = userCreRequest.PersonName,
                            PersonTypeName = userCreRequest.PersonTypeId > 0 ? Formater.GetEnumValueDescription<PersonType>(userCreRequest.PersonTypeId) : null,
                            Status = userCreRequest.Status,
                            StatusName = Formater.GetEnumValueDescription<RequestConfirmation>(userCreRequest.Status)
                        };
                        userCreateRequestDetailsViewModels.Add(createRequestViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = userCreateRequestDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<RequestConfirmation, UserCreateRequest>(request.Content, "Status", token),
                    personTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, UserCreateRequest>(request.Content, "PersonTypeId", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //public async Task<ResponseMessage> DeleteUserCreateRequest(RequestMessage request,
        //    ResponseMessage response, UserAuthorization token)
        //{
        //    try
        //    {
        //        long id = JsonConvert.DeserializeObject<long>(request.Content);
        //        if (id > 0)
        //        {
        //            UserCreateRequest userCreateRequest = await userCreateRequestRepository.GetAsync(id);
        //            if (userCreateRequest != null)
        //            {
        //                await userCreateRequestRepository.DeleteAsync(userCreateRequest);
        //                response.Message = "User Create Request Has been Deleted Succesfully";
        //                response.StatusCode = (byte)StatusCode.Success;
        //                response.ResponseObj = userCreateRequest;
        //            }
        //            else
        //            {
        //                response.Message = "Not found any Subject";
        //                response.StatusCode = (byte)StatusCode.NotFound;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> GetPersonByUserType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { userRoleId = 0, campusId = 0, instituteId = 0 };
                dynamic keys = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long campusId = keys.campusId > 0 || token.UserRoles[0] == 1 ? keys.campusId : token.CampusID;
                long instituteId = keys.instituteId > 0 ? keys.instituteId : token.InstituteID;
                if (keys.userRoleId > 0)
                {
                    List<UserCreateRequest> users = new List<UserCreateRequest>();
                    List<UserCreateRequestUserData> userCreateRequestUserDatas = new List<UserCreateRequestUserData>();
                    users = await userCreateRequestRepository.FilterListAsync(x => x.InstituteId == instituteId
                                    && x.PersonTypeId == (byte)PersonType.NonEmployee);
                    List<NonEmployee> nonEmployees = await nonEmployeeRepository
                        .FilterListAsync(x => x.InstituteId == instituteId && x.Status == (byte)NonEmployeeStatus.Active
                        && !users.Select(y => y.PersonId).Contains(x.Id));
                    if (campusId > 0)
                        nonEmployees = nonEmployees.FindAll(x => x.CampusId == campusId).ToList();
                    userCreateRequestUserDatas.AddRange(nonEmployees.Select(nonEmp =>
                        new UserCreateRequestUserData
                        {
                            Id = nonEmp.Id,
                            Name = nonEmp.Name,
                            MobileNo = nonEmp.MobileNo,
                            Email = nonEmp.Email,
                            PersonTypeId = (byte)PersonType.Guardian
                        }).ToList());
                    response.ResponseObj = userCreateRequestUserDatas.OrderBy(x => x.Name).ToList();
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
