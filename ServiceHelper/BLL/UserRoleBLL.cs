using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class UserRoleBLL
    {
        private readonly IRepository<UserRole> userRoleRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<User> userRepository;

        public UserRoleBLL(IRepository<UserRole> userRoleRepository, IRepository<Institute> instituteRepository,
            IRepository<Campus> campusRepository, IRepository<User> userRepository)
        {
            this.userRoleRepository = userRoleRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
            this.userRepository = userRepository;
        }
        public async Task<ResponseMessage> CreateUserRole(UserRoleViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<UserRole>
                    (await userRoleRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                UserRole userRole = new UserRole();
                userRole.Id = codeAndId.Id + 1;
                userRole.InstituteId = token.InstituteID;
                userRole.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                userRole.UserRoleNo = codeAndId.No;
                userRole.Name = model.Name;
                userRole.Description = model.Description;
                userRole.Status = (byte)Status.Active;
                (userRole, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<UserRole>("Create", userRole, token);
                UserRole result = await userRoleRepository.AddAsync(userRole);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "User Type Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create User Type! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateUserRole(UserRoleViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                UserRole userRole = await userRoleRepository.GetAsync((long)model.Id);
                UserRole oldUserRole = ServiceHelperHistoryDetector.CloneObject<UserRole>(userRole);
                if (userRole != null && userRole.Id > 12)
                {
                    if (model.IsRowAction)
                    {
                        userRole.Status = (byte)model.Status;
                    }
                    else
                    {
                        userRole.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        userRole.Name = model.Name;
                        userRole.Description = model.Description;
                    }
                    userRole = ServiceHelperHistoryDetector.ObjectChangeDetector<UserRole>(oldUserRole, userRole, token, out bool isChanges);
                    if (isChanges)
                    {
                        UserRole result = await userRoleRepository.UpdateAsync(userRole);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "User Type Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "User Type Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "User Type Updated Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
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
                response.Message = "Failed To Update User Type Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteUserRole(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    UserRole userRole = await userRoleRepository.GetAsync(id);

                    if (userRole != null)
                    {
                        if (userRole.Id > 12)
                        {
                            if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<UserRole>(userRole))
                            {
                                await userRoleRepository.DeleteAsync(userRole);
                                response.Message = "User Type Deleted Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = userRole;
                            }
                            else
                            {
                                response.Message = "You can't delete this record. This record is referenced to another table.";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }
                        }
                        else
                        {
                            response.Message = "You can't delete this data";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any User Type";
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
        public async Task<ResponseMessage> SearchUserRole(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<UserRole> userRoles = new List<UserRole>();
                    List<UserRoleViewModel> userRoleViewModels = new List<UserRoleViewModel>();
                    UserRole userRole = null;
                    long id = JsonConvert.DeserializeObject<long>(request.Content);
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        if (id > 0)
                        {
                            userRole = await userRoleRepository.GetAsync(id);
                        }
                        else
                        {
                            var data = await userRoleRepository.GetAsync();
                            userRoles = data.ToList();
                        }
                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        if (id > 12)
                        {
                            userRole = await userRoleRepository.FilterOneAsync(x =>
                            x.Id == id && x.InstituteId == token.InstituteID);
                        }
                        else
                        {
                            userRoles = await userRoleRepository.FilterListAsync
                                (x => x.InstituteId == token.InstituteID);
                        }
                    }
                    else
                    {
                        if (id > 12)
                        {
                            userRole = await userRoleRepository.FilterOneAsync(x => x.Id == id
                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                        }
                        else
                        {
                            userRoles = await userRoleRepository.FilterListAsync
                                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                        }
                    }
                    if (userRole != null)
                    {
                        UserRoleViewModel userRoleViewModel = new UserRoleViewModel();
                        userRoleViewModel = AssignDataToUserRole(userRole);

                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = userRoleViewModel;
                    }
                    if (userRoles.Count > 0)
                    {
                        foreach (UserRole type in userRoles)
                        {
                            userRoleViewModels.Add(AssignDataToUserRole(type));
                        }
                    }
                    if (userRoles != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = userRoleViewModels;
                    }
                    if (userRoles.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = userRoles;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchUserRoleForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<long> ids = new List<long>() { 1, 3, 2 };
                    (List<UserRole> userRoles, long count) = await TableDataProvider.GetTableData2<UserRole>(request.Content, token, x => !ids.Contains(x.Id));
                    List<UserRoleDetailsViewModel> userRoleDetailsViewModels = new List<UserRoleDetailsViewModel>();
                    if (userRoles.Count > 0)
                    {
                        foreach (UserRole userRole in userRoles)
                        {
                            UserRoleDetailsViewModel userRoleDetailsViewModel = new UserRoleDetailsViewModel
                            {
                                Id = userRole.Id,
                                Name = userRole.Name,
                                UserRoleNo = userRole.UserRoleNo,
                                Description = userRole.Description,
                                InstituteId = userRole.InstituteId,
                                InstituteName = userRole.InstituteId > 0 ? instituteRepository.Get(userRole.InstituteId).InstituteName : null,
                                CampusName = userRole.CampusId > 0 ? campusRepository.Get(userRole.CampusId).CampusName : null,
                                CreatedBy = userRole.ObjActionHistory.CreatedBy,
                                CampusId = userRole.CampusId,
                                Status = userRole.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(userRole.Status),
                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(userRole)
                            };
                            userRoleDetailsViewModels.Add(userRoleDetailsViewModel);
                        }
                    }
                    response.ResponseObj = new
                    {
                        data = userRoleDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, UserRole>(request.Content, "Status", token)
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
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    UserRole userRole = await userRoleRepository.GetAsync(id);

                    if (userRole != null)
                    {
                        UserRoleDetailsViewModel userRoleDetailsViewModel = new UserRoleDetailsViewModel
                        {
                            Id = userRole.Id,
                            Name = userRole.Name,
                            UserRoleNo = userRole.UserRoleNo,
                            Description = userRole.Description,
                            InstituteId = userRole.InstituteId,
                            InstituteName = userRole.InstituteId > 0 ? instituteRepository.Get(userRole.InstituteId).InstituteName : null,
                            CampusName = userRole.CampusId > 0 ? campusRepository.Get(userRole.CampusId).CampusName : null,
                            CampusId = userRole.CampusId,
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(userRole.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(userRole.Status)
                        };
                        response.ResponseObj = userRoleDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Uesr Type";
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public UserRoleViewModel AssignDataToUserRole(UserRole userRole)
        {
            UserRoleViewModel userRoleViewModel = new UserRoleViewModel()
            {
                Id = userRole.Id,
                InstituteId = userRole.InstituteId,
                CampusId = userRole.CampusId,
                UserRoleNo = userRole.UserRoleNo,
                Name = userRole.Name,
                Description = userRole.Description,
                ActionHistory = userRole.ActionHistory,
                Status = userRole.Status
            };
            return userRoleViewModel;
        }
    }
}
