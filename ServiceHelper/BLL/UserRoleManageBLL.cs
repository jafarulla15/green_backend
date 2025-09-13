using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class UserRoleManageBLL
    {
        private readonly IRepository<UserRoleManage> userAccessRightRepository;
        private readonly IRepository<UserRole> userTypeRepository;
        public UserRoleManageBLL(IRepository<UserRoleManage> userAccessRightRepository, IRepository<UserRole> userTypeRepository)
        {
            this.userAccessRightRepository = userAccessRightRepository;
            this.userTypeRepository = userTypeRepository;
        }
        public async Task<ResponseMessage> SaveUserAccessRight(AccessRightAddDataViewModel model, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                if (model.AppModule.Count > 0)
                {
                    CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<UserRoleManage>(
                        await userAccessRightRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                    UserRoleManage userAccessRight = new UserRoleManage()
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = token.CampusID,
                        UserRoleManageNo = codeAndId.No,
                        Status = (byte)Status.Active,
                        UserRoleId = model.UserRoleId
                    };
                    List<int> moduleId = new List<int>();
                    List<int> formId = new List<int>();
                    List<int> actionId = new List<int>();
                    foreach (var module in model.AppModule)
                    {
                        int count = 0;
                        foreach (var form in module.AppForms)
                        {
                            foreach (var action in form.AppFormActions)
                            {
                                if (action.IsChecked)
                                {
                                    actionId.Add(action.Id);
                                }
                            }
                            if (form.IsChecked)
                            {
                                formId.Add(form.Id);
                                count++;
                            }
                        }
                        if (count > 0)
                            moduleId.Add(module.Id);
                    }
                    userAccessRight.ModuleId = JsonConvert.SerializeObject(moduleId);
                    userAccessRight.FormId = JsonConvert.SerializeObject(formId);
                    userAccessRight.ActionId = JsonConvert.SerializeObject(actionId);
                    (userAccessRight, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<UserRoleManage>("Create", userAccessRight, token);
                    UserRoleManage result = await userAccessRightRepository.AddAsync(userAccessRight);
                    if (result != null)
                    {
                        response.Message = "User access right created successfully";
                    }
                }
                else
                {
                    response.StatusCode = (int)StatusCode.Failed;
                    response.Message = "Create User Access Right failed.";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateUserAccessRight(AccessRightAddDataViewModel model, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                UserRoleManage userRoleManage = await userAccessRightRepository.GetAsync(model.Id);
                if (userRoleManage != null)
                {
                    UserRoleManage oldUserccessRight = ServiceHelperHistoryDetector.CloneObject<UserRoleManage>(userRoleManage);
                    if (model.AppModule.Count > 0)
                    {
                        List<int> moduleId = new List<int>();
                        List<int> formId = new List<int>();
                        List<int> actionId = new List<int>();
                        foreach (var module in model.AppModule)
                        {
                            int count = 0;
                            foreach (var form in module.AppForms)
                            {
                                foreach (var action in form.AppFormActions)
                                {
                                    if (action.IsChecked)
                                    {
                                        actionId.Add(action.Id);
                                    }
                                }
                                if (form.IsChecked)
                                {
                                    formId.Add(form.Id);
                                    count++;
                                }
                            }
                            if (count > 0)
                                moduleId.Add(module.Id);
                        }
                        userRoleManage.ModuleId = JsonConvert.SerializeObject(moduleId);
                        userRoleManage.FormId = JsonConvert.SerializeObject(formId);
                        userRoleManage.ActionId = JsonConvert.SerializeObject(actionId);

                        userRoleManage = ServiceHelperHistoryDetector.ObjectChangeDetector<UserRoleManage>
                            (oldUserccessRight, userRoleManage, token, out bool isChanges);
                        if (isChanges)
                        {
                            await userAccessRightRepository.UpdateAsync(userRoleManage);
                        }
                        response.Message = "User role manages updated successfully";
                    }
                    else
                    {
                        response.StatusCode = (int)StatusCode.Failed;
                        response.Message = "User access right updated failed";
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "User access right updated failed";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAccessRightAddData(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long userRoleId = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (userRoleId > 0)
                {
                    List<AppModule> appModules = ApplicationStructure.GetAppModules();
                    List<AppForm> appForms = ApplicationStructure.GetAppForms();
                    List<AppFormAction> appFormActions = ApplicationStructure.GetAppFormAction();
                    AccessRightAddDataViewModel accessRightAddData = new AccessRightAddDataViewModel();
                    UserRoleManage userAccessRight = await userAccessRightRepository.FilterOneAsync(x => x.UserRoleId == userRoleId && x.Status == (byte)Status.Active);
                    foreach (AppModule appModule in appModules)
                    {
                        AppModule module = new AppModule
                        {
                            Id = appModule.Id,
                            Name = appModule.Name
                        };
                        List<AppForm> forms = appForms.Where(x => x.AppModuleId == appModule.Id).Select((e, selector) =>
                                new AppForm { Id = e.Id, AppModuleId = e.AppModuleId, Name = e.Name, IsChecked = false }).ToList();
                        foreach (var form in forms)
                        {
                            if (userAccessRight != null && JsonConvert.DeserializeObject<List<int>>(userAccessRight.FormId).Contains(form.Id))
                            {
                                form.IsChecked = true;
                                accessRightAddData.IsUpdate = true;
                            }
                            form.AppFormActions = appFormActions.Where(x => x.AppFormId == form.Id)
                                .Select((e, selector) =>
                                new AppFormAction
                                {
                                    Id = e.Id,
                                    AppFormId = e.AppFormId,
                                    Name = e.Name,
                                    IsChecked = userAccessRight != null && JsonConvert.DeserializeObject<List<int>>(userAccessRight.ActionId)
                                        .Contains(e.Id)
                                }).ToList();
                        }
                        appModule.AppForms = forms;
                        accessRightAddData.AppModule.Add(appModule);
                    }
                    UserRole userRole = await userTypeRepository.FilterOneAsync(x => x.Id == userRoleId);
                    accessRightAddData.UserRoleName = userRole.Name;
                    accessRightAddData.Id = userAccessRight != null ? userAccessRight.Id : 0;
                    response.ResponseObj = accessRightAddData;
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
