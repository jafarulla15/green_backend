using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassGroupBLL
    {
        private readonly IRepository<ClassGroup> classGroupRepository;
        public ClassGroupBLL(IRepository<ClassGroup> classGroupRepository)
        {
            this.classGroupRepository = classGroupRepository;
        }
        public async Task<ResponseMessage> CreateClassGroup(ClassGroupViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassGroup>
                    (await classGroupRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ClassGroup classGroup = new ClassGroup();
                classGroup.Id = codeAndId.Id + 1;
                classGroup.InstituteId = token.InstituteID;
                classGroup.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                classGroup.ClassGroupNo = codeAndId.No;
                classGroup.GroupName = model.GroupName;
                classGroup.Status = (byte)Status.Active;
                (classGroup, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassGroup>("Create", classGroup, token);
                ClassGroup result = await classGroupRepository.AddAsync(classGroup);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Class Group Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Class Group! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassGroup(ClassGroupViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassGroup classGroup = await classGroupRepository.GetAsync((long)model.Id);
                ClassGroup oldClassGroup = HistoryDetector.CloneObject<ClassGroup>(classGroup);
                if (classGroup != null)
                {
                    bool isChanges = false;
                    classGroup.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    classGroup.GroupName = model.GroupName;

                    classGroup = HistoryDetector.ObjectChangeDetector<ClassGroup>
                        (oldClassGroup, classGroup, token, out isChanges);
                    if (isChanges)
                    {
                        ClassGroup result = await classGroupRepository.UpdateAsync(classGroup);
                        response.ResponseObj = result;
                        response.Message = "Class Group Updated Successfully";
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
                response.Message = "Failed To Update Class Group Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassGroup(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassGroup classGroup = await classGroupRepository.GetAsync(id);
                    if (classGroup != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ClassGroup>(classGroup, "GroupId"))
                        {
                            await classGroupRepository.DeleteAsync(classGroup);

                            response.Message = "Class Group Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = classGroup;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";

                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Class Group";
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
        public async Task<ResponseMessage> SearchClassGroup(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassGroup classGroup = await classGroupRepository.GetAsync(id);
                    if (classGroup != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classGroup;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassGroup> classGroups = await DataController.GetDataList<ClassGroup>(token);
                    if (classGroups.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = classGroups;
                    }
                    else
                    {
                        response.Message = "Not found any class group";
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

        public async Task<ResponseMessage> SearchClassGroupForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<ClassGroupDetailsViewModel> classGroupDetailsViewModels = new List<ClassGroupDetailsViewModel>();
                    (List<ClassGroup> classGroups, long count) = await TableDataProvider.GetTableData2<ClassGroup>(request.Content, token);
                    if (classGroups.Count > 0)
                    {
                        foreach (ClassGroup classGroup in classGroups)
                        {
                            ClassGroupDetailsViewModel classGroupDetailsViewModel = new ClassGroupDetailsViewModel
                            {
                                Id = classGroup.Id,
                                ClassGroupNo = classGroup.ClassGroupNo,
                                GroupName = classGroup.GroupName,
                                InstituteId = classGroup.InstituteId,
                                CampusId = classGroup.CampusId,
                                Status = classGroup.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(classGroup.Status),
                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(classGroup, "GroupId")
                            };
                            classGroupDetailsViewModels.Add(classGroupDetailsViewModel);
                        }
                    }
                    response.ResponseObj = new
                    {
                        data = classGroupDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, ClassGroup>(request.Content, "Status", token)
                    };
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
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    ClassGroup classGroup = await classGroupRepository.GetAsync(id);
                    if (classGroup != null)
                    {
                        ClassGroupDetailsViewModel classGroupDetailsViewModel = new ClassGroupDetailsViewModel
                        {
                            Id = classGroup.Id,
                            ClassGroupNo = classGroup.ClassGroupNo,
                            GroupName = classGroup.GroupName,
                            ActionHistory = await HistoryDetector.GetHistory(classGroup.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(classGroup.Status)
                        };
                        response.ResponseObj = classGroupDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Class Group";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
