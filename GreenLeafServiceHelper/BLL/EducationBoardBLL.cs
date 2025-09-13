using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelperBLL
{
    public class EducationBoardBLL
    {
        private readonly IRepository<EducationBoard> educationBoardRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        AuditLog auditLog = new AuditLog();
        public EducationBoardBLL(IRepository<EducationBoard> educationBoardRepository, IRepository<User> userRepository,
            IRepository<ClassSetting> classSettingRepository, IRepository<Institute> instituteRepository,
            IRepository<Campus> campusRepository, IRepository<ClassName> classNameRepository)
        {
            this.educationBoardRepository = educationBoardRepository;
            this.userRepository = userRepository;
            this.classNameRepository = classNameRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
            this.classSettingRepository = classSettingRepository;
        }
        public async Task<ResponseMessage> CreateEducationBoard(EducationBoardViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EducationBoard>
                    (await educationBoardRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                EducationBoard educationBoard = new EducationBoard();
                educationBoard.Id = codeAndId.Id + 1;
                educationBoard.InstituteId = token.InstituteID;
                educationBoard.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                educationBoard.EducationBoardNo = codeAndId.No;
                educationBoard.PrevBoardUniversityName = model.PrevBoardUniversityName;
                educationBoard.ObjClassSettingsId = model.ClassSettingsId;
                educationBoard.Status = (byte)Status.Active;
                (educationBoard, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EducationBoard>("Create", educationBoard, token);
                EducationBoard result = await educationBoardRepository.AddAsync(educationBoard);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Education Board:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Education Board Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Education Board! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateEducationBoard(EducationBoardViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                EducationBoard educationBoard = await educationBoardRepository.GetAsync((long)model.Id);
                EducationBoard oldEducationBoard = HistoryDetector.CloneObject<EducationBoard>(educationBoard);
                if (educationBoard != null)
                {
                    bool isChanges = false;
                    educationBoard.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    educationBoard.PrevBoardUniversityName = model.PrevBoardUniversityName;
                    educationBoard.ObjClassSettingsId = model.ClassSettingsId;

                    educationBoard = HistoryDetector.ObjectChangeDetector<EducationBoard>(oldEducationBoard, educationBoard, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        EducationBoard result = await educationBoardRepository.UpdateAsync(educationBoard);
                        response.ResponseObj = result;
                        auditLog.Result = "Success";
                        response.Message = "Education Board Updated Successfully";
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Education Board Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteEducationBoard(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);
                    if (educationBoard != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EducationBoard>(educationBoard, "PrevEducQualBoardId"))
                        {
                            await educationBoardRepository.DeleteAsync(educationBoard);
                            auditLog.Action = "Education Board:Delete record with id " + educationBoard.Id;
                            auditLog.Result = "Success";
                            response.Message = "Education Board Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = educationBoard;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Education Board";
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
        public async Task<ResponseMessage> SearchEducationBoard(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);
                    if (educationBoard != null && DataController.IsReturnable(educationBoard, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = educationBoard;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EducationBoard> educationBoards = await DataController.GetDataList<EducationBoard>(token);
                    if (educationBoards.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = educationBoards;
                    }
                    else
                    {
                        response.Message = "Not found any education board";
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

        public async Task<ResponseMessage> SearchEducationBoardsForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EducationBoard> educationBoards, long count) = await TableDataProvider.GetTableData2<EducationBoard>(request.Content, token);
                List<EducationBoardDetailsViewModel> educationBoardDetailsViewModels = new List<EducationBoardDetailsViewModel>();
                if (educationBoards.Count > 0)
                {
                    foreach (EducationBoard educationBoard in educationBoards)
                    {

                        EducationBoardDetailsViewModel educationBoardDetailsViewModel = new EducationBoardDetailsViewModel
                        {
                            Id = educationBoard.Id,
                            PrevBoardUniversityNo = educationBoard.EducationBoardNo,
                            PrevBoardUniversityName = educationBoard.PrevBoardUniversityName,
                            ClassNameFor = await GetClassNameFromEducationBoard(educationBoard),
                            InstituteId = educationBoard.InstituteId,
                            InstituteName = educationBoard.InstituteId > 0 ? instituteRepository.Get(educationBoard.InstituteId).InstituteName : null,
                            CampusName = educationBoard.CampusId > 0 ? campusRepository.Get(educationBoard.CampusId).CampusName : null,
                            CampusId = educationBoard.CampusId,
                            Status = educationBoard.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(educationBoard.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(educationBoard, "PrevEducQualBoardId")
                        };
                        educationBoardDetailsViewModels.Add(educationBoardDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = educationBoardDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EducationBoard>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EducationBoard educationBoard = await educationBoardRepository.GetAsync(id);

                    if (educationBoard != null)
                    {
                        EducationBoardDetailsViewModel educationBoardViewModel = new EducationBoardDetailsViewModel
                        {
                            Id = educationBoard.Id,
                            PrevBoardUniversityNo = educationBoard.EducationBoardNo,
                            PrevBoardUniversityName = educationBoard.PrevBoardUniversityName,
                            ClassNameFor = await GetClassNameFromEducationBoard(educationBoard),
                            ActionHistory = HistoryDetector.GetHistory(educationBoard.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(educationBoard.Status)
                        };
                        response.ResponseObj = educationBoardViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Education Board";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Education Board:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<EducationBoard> educationBoards = await DataController.GetDataList<EducationBoard>(token);
                    List<ClassSetting> classSettings = await DataController.GetDataListWithExpression<ClassSetting>(x => x.Status == (byte)Status.Active
                        && x.IsPrevEduQual, token);
                    List<ClassName> classNam = await DataController.GetActiveDataListAsync<ClassName>(token);
                    var classNames = classNam.Join(classSettings,
                       className => className.Id, classSetting => classSetting.ClassNameId, (name, setting) => new ClassSettingDetailsViewModel
                       {
                           Id = setting.Id,
                           ClassName = name.Name + "-" + setting.ClassKey,
                           ClassLevelId = setting.ClassLevelId,
                           ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(setting.ClassLevelId),
                           ClassKey = setting.ClassKey,
                           InstituteId = setting.InstituteId,
                           CampusId = setting.CampusId,
                           ClassGroupId = setting.ClassGroupId
                       }).ToList();

                    if (classNames.Count > 0)
                    {
                        response.ResponseObj = new { lstClassName = classNames, lstEducationBoard = educationBoards };
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<string> GetClassNameFromEducationBoard(EducationBoard educationBoard)
        {
            string name = "";
            List<ClassSetting> classSetting = await classSettingRepository.FilterListAsync(x =>
                            educationBoard.ObjClassSettingsId.Contains(x.Id));
            List<ClassName> classNames = await classNameRepository.FilterListAsync(x =>
                classSetting.Select(y => y.ClassNameId).Contains(x.Id));
            for (int i = 0; i < classSetting.Count; i++)
            {
                name += classNames.Find(e => e.Id == classSetting[i].ClassNameId).Name
                    + "-" + classSetting[i].ClassKey + (i == classSetting.Count - 1 ? "" : ",");
            }
            return name;
        }
    }
}
