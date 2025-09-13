using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class UserRoleDistributionBLL
    {
        private readonly IRepository<User> userRepository;
        private readonly IRepository<UserRole> userTypeRepository;
        public UserRoleDistributionBLL(IRepository<User> userRepository, IRepository<UserRole> userTypeRepository)
        {
            this.userRepository = userRepository;
            this.userTypeRepository = userTypeRepository;
        }
        public async Task<ResponseMessage> SaveUserRoleDistribution(UserRoleDistributionAddDataViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    User user = await userRepository.GetAsync((long)model.User.Id);
                    var oldUser = ServiceHelperHistoryDetector.CloneObject<User>(user);
                    List<long> userRoles = new List<long>();
                    //long id = await IdGenerator.GenerateChildClassIdAsync<UserRoleDistribution>
                    //    (await userRoleDistributionRepository.GetAsync());
                    //List<UserRoleDistribution> userRoleDistributions = new List<UserRoleDistribution>();
                    foreach (var item in model.UserTypes)
                    {
                        if (!item.IsChecked)
                            continue;
                        userRoles.Add((long)item.Id);
                        //UserRoleDistribution userRoleDistribution = new UserRoleDistribution
                        //{
                        //    Id = id + 1,
                        //    FormDate = DateTime.UtcNow,
                        //    UserId = (long)model.User.UserId,
                        //    UserTypeId = (long)item.Id,
                        //    Status = (byte)Status.Active
                        //};
                        //id++;
                        //(userRoleDistribution, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<UserRoleDistribution>("Create", userRoleDistribution, token);
                        //userRoleDistributions.Add(userRoleDistribution);
                    }
                    //user.ProfilePicture = FileUploader.UploadFileToCDrive(model.User.ProfilePicture, "UserImages", model.User.FileName);
                    user.UserRoles = JsonConvert.SerializeObject(userRoles);
                    user = ServiceHelperHistoryDetector.ObjectChangeDetector<User>(oldUser, user, token, out bool isChanges);
                    await userRepository.UpdateAsync(user);
                    response.Message = "User role distribution successfully";
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "User role distribution failed.";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateUserRoleDistribution(UserRoleDistributionAddDataViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    //if (model.UserTypes.Count > 0)
                    //{
                    //    List<UserRoleDistribution> updateableUserRoleDistributions = new List<UserRoleDistribution>();
                    //    List<UserRoleDistribution> addbleUserRoleDistributions = new List<UserRoleDistribution>();
                    //    var data = await userRoleDistributionRepository.GetAsync();
                    //    long id = await IdGenerator.GenerateChildClassIdAsync<UserRoleDistribution>(data);
                    //    List<UserRoleDistribution> existUserRoleDistributions = data.FindAll(x => x.UserId == model.User.UserId);
                    //    foreach (var item in model.UserTypes)
                    //    {
                    //        UserRoleDistribution userRole = existUserRoleDistributions.Find(x =>
                    //        x.UserTypeId == item.Id && x.Status == (byte)Status.Active);
                    //        //UserRoleDistribution oldUserRoleDistribution = HistoryDetector.CloneObject<UserRoleDistribution>(userRole);

                    //        if (item.IsChecked && userRole == null)
                    //        {
                    //            UserRoleDistribution userRoleDistribution = new UserRoleDistribution
                    //            {
                    //                Id = id + 1,
                    //                FormDate = DateTime.UtcNow,
                    //                UserId = (long)model.User.UserId,
                    //                UserTypeId = (long)item.Id,
                    //                Status = (byte)Status.Active
                    //            };
                    //            (userRoleDistribution, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<UserRoleDistribution>("Create", userRoleDistribution, token);
                    //            id++;
                    //            addbleUserRoleDistributions.Add(userRoleDistribution);
                    //        }
                    //        else if (!item.IsChecked && userRole != null)
                    //        {
                    //            if (userRole != null)
                    //            {
                    //                userRole.ToDate = DateTime.UtcNow;
                    //                userRole.Status = (byte)Status.InActive;
                    //            }
                    //            //userRole = HistoryDetector.ObjectChangeDetector<UserRoleDistribution>(oldUserRole, userRole, token, out bool isChanges);
                    //            //if (isChanges)
                    //            //{
                    //            updateableUserRoleDistributions.Add(userRole);
                    //            //}                                
                    //        }
                    //    }
                    //    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    //    {
                    //        if (addbleUserRoleDistributions.Count > 0)
                    //        {
                    //            await userRoleDistributionRepository.AddRangeAsync(addbleUserRoleDistributions);
                    //        }
                    //        if (updateableUserRoleDistributions.Count > 0)
                    //        {
                    //            await userRoleDistributionRepository.UpdateRangeAsync(updateableUserRoleDistributions);
                    //        }
                    //        transaction.Complete();
                    //        response.Message = "User role distribution updated succesfully";
                    //    }
                    //}
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "User role distribution updated failed";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Updated role distribution! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUserRoleDistributionAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long userId = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (userId > 0)
                {
                    User user = await userRepository.GetAsync(userId);
                    UserRoleDistributionAddDataViewModel dataViewModel = new UserRoleDistributionAddDataViewModel();
                    if (user != null && DataController.IsReturnable(user, token))
                    {
                        List<long> rolesIds = user.UserRoles != null ? JsonConvert.DeserializeObject<List<long>>(user.UserRoles) : new List<long>();
                        UserDetailsViewModel userDetailsViewModel = new UserDetailsViewModel
                        {
                            Email = user.Email,
                            MobileNo = user.MobileNo,
                            ProfilePicture = user.ProfilePicture,
                            FullName = user.FullName,
                            UserNo = user.UserNo,
                            UserId = user.Id,
                            Id = user.Id,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(user.PersonTypeId),
                            UserProfileView = user.ProfilePicture != null ? ImageConverter.ConvertToBase64FormCDrive("UserImages", user.ProfilePicture) : null
                        };
                        List<long> ids = new List<long>() { 1, 3, 2 };
                        List<UserRole> userTypes = await userTypeRepository.FilterListAsync(x =>
                        ((x.CampusId == token.CampusID && x.InstituteId == token.InstituteID)
                        || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0))
                        && !ids.Contains(x.Id));
                        List<UserRoleViewModel> userTypeViewModels = new List<UserRoleViewModel>();
                        foreach (UserRole userType in userTypes)
                        {
                            UserRoleViewModel userTypeViewModel = new UserRoleViewModel
                            {
                                Id = userType.Id,
                                Name = userType.Name
                            };
                            userTypeViewModel.IsChecked = rolesIds.Contains(userType.Id);
                            userTypeViewModels.Add(userTypeViewModel);
                        }
                        dataViewModel.User = userDetailsViewModel;
                        dataViewModel.UserTypes = userTypeViewModels;
                        response.ResponseObj = dataViewModel;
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
