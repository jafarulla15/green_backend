using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelperBLL
{
    public class CodeGenerateBLL
    {
        private readonly IRepository<CodeGenerate> codeGenerateRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<User> userRepository;
        AuditLog auditLog = new AuditLog();
        public CodeGenerateBLL(IRepository<CodeGenerate> codeGenerateRepository, IRepository<Campus> campusRepository,
            IRepository<Institute> instituteRepository, IRepository<User> userRepository)
        {
            this.codeGenerateRepository = codeGenerateRepository;
            this.campusRepository = campusRepository;
            this.instituteRepository = instituteRepository;
            this.userRepository = userRepository;
        }
        public async Task<ResponseMessage> CreateCodeGenerate(CodeGenerateViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                CodeGenerate result = null;
                string message = "";
                if (model.Id > 0)
                {
                    bool isChanges = false;
                    CodeGenerate codeGenerate = await codeGenerateRepository.GetAsync(model.Id);
                    CodeGenerate oldCodeGenerate = HistoryDetector.CloneObject<CodeGenerate>(codeGenerate);
                    if (codeGenerate != null && !IsChangeCodePrefixAndSufix(codeGenerate, model))
                    {
                        codeGenerate.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        codeGenerate.IsRandomPrefix = model.IsRandomPrefix;
                        codeGenerate.IsRandomSufix = model.IsRandomSufix;
                        codeGenerate.CodeNumberFrom = model.CodeNumberFrom;
                        codeGenerate.CodeNumberTo = model.CodeNumberTo;
                        codeGenerate.CodePrefix = model.CodePrefix;
                        codeGenerate.CodeNumberSufix = model.CodeNumberSufix;
                        codeGenerate.CodeGenerateNameId = model.CodeGenerateNameId;

                        codeGenerate = HistoryDetector.ObjectChangeDetector<CodeGenerate>
                            (oldCodeGenerate, codeGenerate, token, out isChanges, auditLog);
                        if (isChanges)
                        {
                            result = await codeGenerateRepository.UpdateAsync(codeGenerate);
                            auditLog.Result = "Success";
                        }
                    }
                    else
                    {
                        codeGenerate.Status = (byte)Status.InActive;
                        await codeGenerateRepository.UpdateAsync(codeGenerate);
                        CodeGenerate newCodeGenerate = await AddCodeGenerate(model, token);
                        result = await codeGenerateRepository.AddAsync(newCodeGenerate);
                    }
                    message = "Code Generate Updated Successfully";
                }
                else
                {
                    CodeGenerate codeGenerate = await AddCodeGenerate(model, token);
                    result = await codeGenerateRepository.AddAsync(codeGenerate);
                    auditLog.Action = "Code Generate:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    message = "Code Generate Created Successfully";
                }
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = message;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Code Generate! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<CodeGenerate> AddCodeGenerate(CodeGenerateViewModel model, UserAuthorization token)
        {
            CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<CodeGenerate>
                    (await codeGenerateRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
            CodeGenerate codeGenerate = new CodeGenerate
            {
                Id = codeAndId.Id + 1,
                InstituteId = token.InstituteID,
                CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                CodeGenerateNameId = model.CodeGenerateNameId,
                CodeGenerateNo = codeAndId.No,
                CodeNumberFrom = model.CodeNumberFrom,
                CodeNumberSufix = model.CodeNumberSufix,
                CodeNumberTo = model.CodeNumberTo,
                CodePrefix = model.CodePrefix,
                IsRandomPrefix = model.IsRandomPrefix,
                IsRandomSufix = model.IsRandomSufix,
                Status = (byte)Status.Active
            };
            (codeGenerate, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<CodeGenerate>("Create", codeGenerate, token);
            return codeGenerate;
        }
        public async Task<ResponseMessage> searchForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<CodeGenerate> codeGenerates, long count) = await TableDataProvider.GetTableData2<CodeGenerate>(request.Content, token);
                List<CodeGenerateDetailsViewModel> codeGenerateDetailsViewModels = new List<CodeGenerateDetailsViewModel>();
                if (codeGenerates.Count > 0)
                {
                    foreach (CodeGenerate codeGenerate in codeGenerates)
                    {
                        CodeGenerateDetailsViewModel codeGenerateDetailsViewModel = new CodeGenerateDetailsViewModel
                        {
                            Id = codeGenerate.Id,
                            CampusName = codeGenerate.CampusId > 0 ? campusRepository.Get(codeGenerate.CampusId).CampusName : null,
                            InstituteName = codeGenerate.InstituteId > 0 ? instituteRepository.Get(codeGenerate.InstituteId).InstituteName : null,
                            CodeGenerateName = Formater.GetEnumValueDescription<CodeGenerateName>(codeGenerate.CodeGenerateNameId),
                            CodeRange = codeGenerate.CodeNumberFrom + " - " + codeGenerate.CodeNumberTo,
                            CodeNumberFrom = codeGenerate.CodeNumberFrom,
                            CodeNumberTo = codeGenerate.CodeNumberTo,
                            CodeNumberSufix = !string.IsNullOrEmpty(codeGenerate.CodeNumberSufix) ? codeGenerate.CodeNumberSufix : "N/A",
                            CodePrefix = codeGenerate.CodePrefix,
                            CodeGenerateNo = codeGenerate.CodeGenerateNo,
                            InstituteId = codeGenerate.InstituteId,
                            CampusId = codeGenerate.CampusId,
                            Status = codeGenerate.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(codeGenerate.Status)
                        };
                        codeGenerateDetailsViewModels.Add(codeGenerateDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = codeGenerateDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, CodeGenerate>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteCodeGenerate(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    CodeGenerate codeGenerate = await codeGenerateRepository.GetAsync(id);
                    if (codeGenerate != null && DataController.IsReturnable(codeGenerate, token))
                    {
                        await codeGenerateRepository.DeleteAsync(codeGenerate);
                        response.Message = "Code Generate Deleted Successfully";
                        auditLog.Action = "CodeGenerate:Delete record with id " + codeGenerate.Id;
                        auditLog.Result = "Success";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = codeGenerate;
                    }
                    else
                    {
                        response.Message = "Not found any code generate";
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
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { id = 0, isUpdate = false, campusId = 0 };
                dynamic msg = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                List<Object> list = new List<object>();
                long campusId = msg.campusId;

                var keys = Enum.GetValues(typeof(CodeGenerateName));

                foreach (var key in keys)
                {
                    long id = (int)key;
                    CodeGenerate codeGenerate = await codeGenerateRepository.FilterOneAsync(x =>
                        x.CodeGenerateNameId == id && x.Status == (byte)Status.Active
                        && x.CampusId == campusId);
                    if (codeGenerate == null || (msg.isUpdate && codeGenerate.Id == msg.id))
                    {
                        var item = new { id = id, name = Formater.GetEnumValueDescription<CodeGenerateName>((int)key) };
                        list.Add(item);
                    }
                }
                CodeGenerate upData = null;
                if (msg.id > 0)
                {
                    upData = await codeGenerateRepository.GetAsync((long)msg.id);
                }
                response.ResponseObj = new { tables = list, upData = upData };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GetCodeGenerateSettingByTableId(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long tableId = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (tableId > 0)
                {
                    var codeGenerateSetting = await codeGenerateRepository.FilterListAsync(x => x.CodeGenerateNameId == tableId);
                    response.ResponseObj = new { settings = codeGenerateSetting };
                }
            }
            catch (Exception e)
            {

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
                    CodeGenerate codeGenerate = await codeGenerateRepository.GetAsync(id);

                    if (codeGenerate != null)
                    {
                        CodeGenerateDetailsViewModel codeGenerateDetailsViewModel = new CodeGenerateDetailsViewModel
                        {
                            Id = codeGenerate.Id,
                            CodeGenerateNo = codeGenerate.CodeGenerateNo,
                            CodeGenerateName = Formater.GetEnumValueDescription<CodeGenerateName>(codeGenerate.CodeGenerateNameId),
                            IsRandomPrefixString = codeGenerate.IsRandomPrefix == true ? "Random" : "Not Random",
                            IsRandomSufixString = codeGenerate.IsRandomSufix == true ? "Random" : "Not Random",
                            CodeNumberFrom = codeGenerate.CodeNumberFrom,
                            CodeNumberTo = codeGenerate.CodeNumberTo,
                            CodeNumberSufix = !string.IsNullOrEmpty(codeGenerate.CodeNumberSufix) ? codeGenerate.CodeNumberSufix : "N/A",
                            CodePrefix = codeGenerate.CodePrefix,
                            ActionHistory = HistoryDetector.GetHistory(codeGenerate.ActionHistory, userRepository),
                            Status = codeGenerate.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(codeGenerate.Status)
                        };
                        response.ResponseObj = codeGenerateDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any ID Generate";
                }
                auditLog.Result = "Success";
                auditLog.Action = "CodeGenerate:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> ActivateDeactivateCodeGenerate(DiningMealManageViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var codeGenerate = await codeGenerateRepository.GetAsync(model.Id);
                if (codeGenerate != null)
                {
                    (codeGenerate, model.ActionName) = HistoryDetector.DetectChangesOnRowAction(model.ActionName, codeGenerate, token);
                    if (model.Status == (byte)Status.Active)
                    {
                        var existsCodeGenerate = await codeGenerateRepository.FilterOneAsync(x => x.CodeGenerateNameId == codeGenerate.CodeGenerateNameId
                            & x.CampusId == codeGenerate.CampusId && x.InstituteId == codeGenerate.InstituteId && x.Status == (byte)Status.Active);
                        if (existsCodeGenerate != null)
                        {
                            response.StatusCode = (byte)StatusCode.Failed;
                            response.Message = "Already a Id generator is active for this table. To active this please inactive the active one.";
                            return response;
                        }
                    }
                    codeGenerate.Status = (byte)model.Status;
                    await codeGenerateRepository.UpdateAsync(codeGenerate);
                    response.Message = AppHelper.GetResponseMessage<CodeGenerate>(model.ActionName);
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public bool IsChangeCodePrefixAndSufix(CodeGenerate oldCodeGenerate, CodeGenerateViewModel newCodeGenerate)
        {
            bool result = false;
            if (oldCodeGenerate.CodePrefix.ToLower() != newCodeGenerate.CodePrefix.ToLower())
            {
                result = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(oldCodeGenerate.CodeNumberSufix))
                {
                    if (!string.IsNullOrEmpty(newCodeGenerate.CodeNumberSufix))
                    {
                        if (oldCodeGenerate.CodeNumberSufix.ToLower() != newCodeGenerate.CodeNumberSufix.ToLower())
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(newCodeGenerate.CodeNumberSufix))
                    {
                        result = true;
                    }
                }
            }
            return result;
        }
    }
}
