using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class ClassSettingBLL
    {
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<ClassGroup> classGroupRepository;

        public ClassSettingBLL(IRepository<ClassSetting> classSettingRepository, IRepository<ClassName> classNameRepository,
            IRepository<ClassGroup> classGroupRepository)
        {
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.classGroupRepository = classGroupRepository;
        }
        public async Task<ResponseMessage> CreateClassSetting(ClassSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ClassSetting>
                    (await classSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ClassSetting classSetting = new ClassSetting();
                CampusesViewModel campus = null;
                long campusId = 0;
                if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                {
                    campusId = (long)model.CampusId;
                }
                else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                {
                    campusId = (long)model.CampusId;
                }
                else
                {
                    campusId = token.CampusID;
                }
                campus = await ApiHelper.ApiPostAsync<CampusesViewModel>(campusId.ToString(), "Campuses/search", accessToken);

                classSetting.ClassLevelId = campus.CampusType.Count > 1 ? model.ClassLevelId : campus.CampusType[0];
                //className.ClassLevel = model.ClassLevel != null ? model.ClassLevel : 0;
                classSetting.Id = codeAndId.Id + 1;
                classSetting.ClassSettingNo = codeAndId.No;
                classSetting.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                classSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                classSetting.ClassNameId = model.ClassNameId;
                classSetting.Sequence = model.ClassNo;
                classSetting.Admissible = model.Admissible;
                classSetting.IsPrevEduQual = model.IsPrevEduQual;
                classSetting.ClassKey = model.ClassKey;
                classSetting.Note = model.Note;
                classSetting.ClassGroupId = model.ClassGroupId;
                classSetting.ObjEducationBoardId = model.EducationBoardId;
                classSetting.Status = (byte)Status.Active;
                classSetting.Sequence = model.Sequence;
                (classSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassSetting>("Create", classSetting, token);
                ClassSetting result = await classSettingRepository.AddAsync(classSetting);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Class Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Class Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateClassSetting(ClassSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ClassSetting classSetting = await classSettingRepository.GetAsync((long)model.Id);
                ClassSetting oldClassSetting = HistoryDetector.CloneObject<ClassSetting>(classSetting);
                if (classSetting != null)
                {
                    bool isChanges = false;
                    classSetting.Status = model.Status > 0 ? (byte)model.Status : classSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (classSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ClassSetting>(model.ActionName, classSetting, token);
                    }
                    else
                    {
                        classSetting.ClassLevelId = model.ClassLevelId > 0 ? model.ClassLevelId : classSetting.ClassLevelId;
                        classSetting.InstituteId = token.InstituteID;
                        classSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        classSetting.ClassNameId = model.ClassNameId;
                        classSetting.Sequence = model.ClassNo;
                        classSetting.ClassKey = model.ClassKey;
                        classSetting.Note = model.Note;
                        classSetting.ClassGroupId = model.ClassGroupId;
                        classSetting.Sequence = model.Sequence;
                        classSetting.Admissible = model.Admissible;
                        classSetting.IsPrevEduQual = model.IsPrevEduQual;
                        classSetting.ObjEducationBoardId = model.EducationBoardId;
                        classSetting = HistoryDetector.ObjectChangeDetector<ClassSetting>
                            (oldClassSetting, classSetting, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        ClassSetting result = await classSettingRepository.UpdateAsync(classSetting);
                        response.ResponseObj = result;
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
                response.Message = "Failed To Update Class Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteClassSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassSetting classSetting = await classSettingRepository.GetAsync(id);
                    if (classSetting != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ClassSetting>(classSetting))
                        {

                            await classSettingRepository.DeleteAsync(classSetting);
                            response.Message = "Class Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = classSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Class Setting";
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
        public async Task<ResponseMessage> SearchClassSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ClassSetting classSetting = await classSettingRepository.GetAsync(id);
                    if (classSetting != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToViewModel(classSetting);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ClassSetting> classSettings = await DataController.GetDataList<ClassSetting>(token);
                    if (classSettings.Count > 0)
                    {
                        List<ClassSettingDetailsViewModel> models = new List<ClassSettingDetailsViewModel>();
                        foreach (ClassSetting setting in classSettings)
                        {
                            models.Add(assignDataToViewModel(setting));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = models;
                    }
                    else
                    {
                        response.Message = "Not found any Class Setting";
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
        public async Task<ResponseMessage> searchClassSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<ClassSettingDetailsViewModel> classNameViewModels = new List<ClassSettingDetailsViewModel>();
                (List<ClassSetting> classSettings, long count) = await TableDataProvider.GetTableData2<ClassSetting>(request.Content, token);
                if (classSettings.Count > 0)
                {
                    foreach (ClassSetting classSetting in classSettings)
                    {
                        ClassName className1 = await classNameRepository.GetAsync(classSetting.ClassNameId);
                        ClassGroup classGroup = await classGroupRepository.GetAsync(classSetting.ClassGroupId);
                        ClassSettingDetailsViewModel classNameViewModel = new ClassSettingDetailsViewModel
                        {
                            Id = classSetting.Id,
                            ClassSettingNo = classSetting.ClassSettingNo,
                            ClassName = className1.Name,
                            ClassSettingId = classSetting.ClassNameId,
                            ClassKey = classSetting.ClassKey,
                            ClassNo = classSetting.Sequence,
                            Note = classSetting.Note,
                            Status = classSetting.Status,
                            InstituteId = classSetting.InstituteId,
                            CampusId = classSetting.CampusId,
                            ClassLevelId = classSetting.ClassLevelId,
                            ClassGroupName = classGroup.GroupName,
                            IsPrevEduQual = classSetting.IsPrevEduQual,
                            ClassLevelName = classSetting.ClassLevelId > 0 ? Formater.GetEnumValueDescription<InstituteType>((int)classSetting.ClassLevelId) : null,
                            StatusName = Formater.GetEnumValueDescription<Status>(classSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(classSetting),
                            SettingFor = classSetting.IsPrevEduQual ? "Previous" : "Regular"
                        };
                        classNameViewModels.Add(classNameViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = classNameViewModels.OrderBy(x => x.ClassNo).ToList(),
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<InstituteType, ClassSetting>(request.Content, "ClassLevelId", token),
                    classGroupOption = TableDataProvider.GetReferenceTableValueAndId<ClassGroup, ClassSetting>(
                            request.Content, "ClassGroupId", "GroupName", token),
                    classNameOption = TableDataProvider.GetReferenceTableValueAndId<ClassName, ClassSetting>(
                            request.Content, "ClassNameId", "Name", token),
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ClassSetting>(request.Content, "Status", token),
                    settingForVal = new Object[] { new { id = true, name = "Previous" }, new { id = false, name = "Regular" } },
                };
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
                    ClassSetting classSetting = await classSettingRepository.GetAsync(id);
                    if (classSetting != null)
                    {
                        ClassSettingDetailsViewModel classNameViewModel = new ClassSettingDetailsViewModel
                        {
                            ClassSettingNo = classSetting.ClassSettingNo,
                            Sequence = classSetting.Sequence,
                            ClassSettingId = classSetting.ClassNameId,
                            ClassGroupName = classGroupRepository.Get(classSetting.ClassGroupId).GroupName,
                            ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(classSetting.ClassLevelId),
                            ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                            Note = classSetting.Note,
                            ClassKey = classSetting.ClassKey,
                            ActionHistory = await HistoryDetector.GetHistory(classSetting.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(classSetting.Status),
                            IsPrevEduQual = classSetting.IsPrevEduQual,
                            EducationBoardFor = await GetEducationBoardName(classSetting.ObjEducationBoardId, accessToken)
                        };
                        response.ResponseObj = classNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Class";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public ClassSettingViewModel AsignDataToClassSettingViewModel(ClassSetting classSetting)
        {
            ClassSettingViewModel classNameViewModel = new ClassSettingViewModel
            {
                Id = classSetting.Id,
                CampusId = classSetting.CampusId,
                ClassSettingId = classSetting.ClassNameId,
                ClassNo = classSetting.Sequence,
                ClassKey = classSetting.ClassKey,
                Note = classSetting.Note,
                ActionHistory = classSetting.ActionHistory,
                Status = classSetting.Status,
                ClassLevelId = classSetting.ClassLevelId
            };
            return classNameViewModel;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<Institute> institutes = null;
                    IEnumerable<Campus> campuses = null;
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        campuses = await ApiHelper.ApiPostAsync<List<Campus>>("0", "Campuses/search", accessToken);

                        institutes = await ApiHelper.ApiPostAsync<List<Institute>>("0", "Institute/search", accessToken);
                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        campuses = await ApiHelper.ApiPostAsync<List<Campus>>("0", "Campuses/search", accessToken);
                        campuses = campuses.Where(x => x.InstituteId == token.InstituteID);
                    }
                    //else
                    //{
                    //    var data = await campusRepository.GetAsync(token.CampusID);
                    //    types = JsonConvert.DeserializeObject<List<byte>>(data.CampusType);
                    //}
                    //if (types.Count > 0)
                    //{
                    //    List<Object> list = new List<object>();
                    //    var keys = Enum.GetValues(typeof(InstituteType));
                    //    foreach (byte type in types)
                    //    {
                    //        foreach (var key in keys)
                    //        {
                    //            int keyValue = (int)key;
                    //            if (keyValue == type)
                    //            {
                    //                list.Add(new { id = keyValue, name = key.ToString() });
                    //            }
                    //        }
                    //    }
                    List<ClassSetting> lstClassSetting = await DataController.GetActiveDataListAsync<ClassSetting>(token);
                    List<ClassGroup> lstClassGroups = await DataController.GetActiveDataListAsync<ClassGroup>(token);
                    List<ClassName> lstClassNames = await DataController.GetActiveDataListAsync<ClassName>(token);
                    List<EducationBoard> educationBoards = await ApiHelper.ApiPostAsync<List<EducationBoard>>("0", "EducationBoard/search", accessToken);
                    response.ResponseObj = new
                    {
                        lstClassSetting = lstClassSetting,
                        campuses = campuses,
                        lstClassGroups = lstClassGroups,
                        lstClassNames = lstClassNames,
                        lstInstitute = institutes,
                        lstEducationBoard = educationBoards
                    };
                    //}
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public ClassSettingDetailsViewModel assignDataToViewModel(ClassSetting classSetting)
        {
            ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel
            {
                Id = classSetting.Id,
                CampusId = classSetting.CampusId,
                ClassSettingId = classSetting.ClassNameId,
                ClassNo = classSetting.Sequence,
                ClassKey = classSetting.ClassKey,
                Note = classSetting.Note,
                ActionHistory = classSetting.ActionHistory,
                Status = classSetting.Status,
                ClassGroupId = classSetting.ClassGroupId,
                ClassNameId = classSetting.ClassNameId,
                ClassLevelId = classSetting.ClassLevelId,
                ClassSettingNo = classSetting.ClassSettingNo,
                Sequence = classSetting.Sequence,
                IsPrevEduQual = classSetting.IsPrevEduQual,
                EducationBoardId = classSetting.ObjEducationBoardId,
                ClassGroupName = classGroupRepository.Get(classSetting.ClassGroupId).GroupName,
                ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(classSetting.ClassLevelId),
                ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                StatusName = Formater.GetEnumValueDescription<Status>(classSetting.Status),
                Admissible = classSetting.Admissible
            };
            return classSettingDetailsViewModel;
        }
        public async Task<string> GetEducationBoardName(List<long?> lstBoardId, string accessToken)
        {

            string name = "";
            if(lstBoardId != null)
            {
                List<EducationBoard> educationBoards = await ApiHelper.ApiPostAsync<List<EducationBoard>>("0", "EducationBoard/search", accessToken);
                educationBoards = educationBoards.FindAll(x => lstBoardId.Contains(x.Id));
                int i = 0;
                foreach(EducationBoard educationBoard in educationBoards)
                {
                    name += educationBoard.BoardUniversityName + (i == educationBoards.Count - 1 ? "" : ", ");
                    i++;
                }
            }
            return name;
        }
    }
}
