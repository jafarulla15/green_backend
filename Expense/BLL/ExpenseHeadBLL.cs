using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.Common;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class ExpenseHeadBLL
    {
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        AuditLog auditLog = new AuditLog();
        public ExpenseHeadBLL(IRepository<ExpenseHead> expenseHeadRepository)
        {
            this.expenseHeadRepository = expenseHeadRepository;
        }
        public async Task<ResponseMessage> CreateExpenseHead(ExpenseHeadViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExpenseHead>
                    (await expenseHeadRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExpenseHead expenseHead = new ExpenseHead();
                expenseHead.Id = codeAndId.Id + 1;
                expenseHead.InstituteId = token.InstituteID;
                expenseHead.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                expenseHead.ExpenseHeadNo = codeAndId.No;
                expenseHead.Name = model.Name;
                expenseHead.ExpenseTypeId = (byte)model.ExpenseTypeId;
                expenseHead.ParentId = model.ParentId;
                expenseHead.Description = model.Description;
                expenseHead.Status = (byte)Status.Active;
                (expenseHead, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExpenseHead>("Create", expenseHead, token);
                ExpenseHead result = await expenseHeadRepository.AddAsync(expenseHead);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Expense Head:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Expense Head Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Expense Head! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateExpenseHead(ExpenseHeadViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                ExpenseHead expenseHead = await expenseHeadRepository.GetAsync((long)model.Id);
                ExpenseHead oldExpenseHead = HistoryDetector.CloneObject<ExpenseHead>(expenseHead);
                if (expenseHead != null)
                {
                    bool isChanges = false;
                    expenseHead.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    expenseHead.Name = model.Name;
                    expenseHead.ExpenseTypeId = (byte)model.ExpenseTypeId;
                    expenseHead.ParentId = model.ParentId;
                    expenseHead.Description = model.Description;

                    HistoryDetector.ObjectChangeDetector<ExpenseHead>(oldExpenseHead, expenseHead, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        ExpenseHead result = await expenseHeadRepository.UpdateAsync(expenseHead);
                        response.ResponseObj = result;
                        auditLog.Result = "Success";
                        response.Message = "Expense Head Updated Successfully";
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Expense Head Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteExpenseHead(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(id);
                    if (expenseHead != null && DataController.IsReturnable(expenseHead, token))
                    {
                        ExpenseHead expenseHeads = await expenseHeadRepository.FilterOneAsync(x => x.InstituteId == expenseHead.InstituteId
                            && x.CampusId == expenseHead.CampusId && x.ParentId == expenseHead.Id);
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExpenseHead>(expenseHead))
                        {
                            if (expenseHeads == null)
                            {
                                await expenseHeadRepository.DeleteAsync(expenseHead);
                                auditLog.Action = "Expense Head:Delete record with id " + expenseHead.Id;
                                auditLog.Result = "Success";
                                response.Message = "Expense Head Deleted Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = expenseHead;
                            }
                            else
                            {
                                response.Message = "You can't delete this record. This record is referenced to another Expense Head.";
                                auditLog.Result = "Failed";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }

                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Expense Head";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchExpenseHead(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(id);
                    if (expenseHead != null && DataController.IsReturnable(expenseHead, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = expenseHead;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExpenseHead> expenseHeads = await DataController.GetDataList<ExpenseHead>(token);
                    if (expenseHeads != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = expenseHeads;
                    }
                    else
                    {
                        response.Message = "Not found any Expense Head";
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
        public async Task<ResponseMessage> SearchExpenseHeadUtils(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                byte typeId = 0;
                if (!string.IsNullOrEmpty(request.Content))
                    typeId = JsonConvert.DeserializeObject<byte>(request.Content);
                IEnumerable<ExpenseHead> lstHead = await DataController.GetDataList<ExpenseHead>(token);
                IEnumerable<ExpenseHead> lstHeadRef = await DataController.GetDataList<ExpenseHead>(token);

                if (typeId > 0)
                {
                    lstHead = lstHead.Where(x => x.ExpenseTypeId == typeId).ToList();
                    lstHeadRef = lstHeadRef.Where(x => x.ExpenseTypeId == typeId).ToList();
                }

                foreach (var item in lstHead)
                {
                    int parentID = item.ParentId != null ? (int)(item.ParentId) : 0;
                    if (parentID > 0)
                    {
                        ExpenseHead obj = lstHeadRef.Where(o => o.Id == parentID).FirstOrDefault();
                        if (obj != null)
                        {
                            item.Name = obj.Name + " - " + item.Name;
                            parentID = obj.ParentId != null ? (int)(obj.ParentId) : 0;
                        }
                    }
                }
                response.ResponseObj = lstHead;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchFixedExpenseHead(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(id);
                    if (expenseHead != null && expenseHead.ExpenseTypeId == (byte)ExpenseType.FixedExpense
                        && DataController.IsReturnable(expenseHead, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = expenseHead;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    var data = await DataController.GetDataList<ExpenseHead>(token);
                    List<ExpenseHead> expenseHeads = data.Where(x => x.ExpenseTypeId == (byte)ExpenseType.FixedExpense).ToList();
                    if (expenseHeads.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = expenseHeads;
                    }
                    else
                    {
                        response.Message = "Not found any Expense Head";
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

        public async Task<ResponseMessage> SearchExpenseHeadForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<ExpenseHead> expenseHeads, long count) = await TableDataProvider.GetTableData2<ExpenseHead>(request.Content, token);
                List<ExpenseHeadDetailsViewModel> expenseHeadDetailsViewModels = new List<ExpenseHeadDetailsViewModel>();

                if (expenseHeads.Count > 0)
                {
                    foreach (ExpenseHead expenseHead in expenseHeads)
                    {
                        ExpenseHeadDetailsViewModel expenseHeadDetailsViewModel = new ExpenseHeadDetailsViewModel
                        {
                            Id = expenseHead.Id,
                            ExpenseHeadNo = expenseHead.ExpenseHeadNo,
                            Name = expenseHead.Name,
                            ExpenseTypeName = Formater.GetEnumValueDescription<ExpenseType>(expenseHead.ExpenseTypeId),
                            InstituteId = expenseHead.InstituteId,
                            CampusId = expenseHead.CampusId,
                            Status = expenseHead.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(expenseHead.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(expenseHead)
                        };
                        if (expenseHead != null)
                        {
                            if (0 < expenseHead.ParentId)
                            {
                                ExpenseHead parentExpenseHead = expenseHeads.Where(e => e.Id == expenseHead.ParentId).FirstOrDefault();
                                if (parentExpenseHead != null)
                                {
                                    expenseHead.Name = parentExpenseHead.Name + " > " + expenseHead.Name;
                                    expenseHead.ParentId = parentExpenseHead.ParentId;
                                }
                            }
                            expenseHeadDetailsViewModel.Name = expenseHead.Name;
                            expenseHeadDetailsViewModels.Add(expenseHeadDetailsViewModel);
                        }
                    }
                }
                response.ResponseObj = new
                {
                    data = expenseHeadDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ExpenseHead>(request.Content, "Status", token),
                    expenseTypeOptions = TableDataProvider.GetAllStatusWithValue<ExpenseType, ExpenseHead>(request.Content, "ExpenseTypeId", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(id);

                    if (expenseHead != null)
                    {
                        ExpenseHeadDetailsViewModel expenseHeadDetailsViewModel = new ExpenseHeadDetailsViewModel
                        {
                            Id = expenseHead.Id,
                            ExpenseHeadNo = expenseHead.ExpenseHeadNo,
                            ParentHeadName = expenseHead.ParentId != null ? expenseHeadRepository.Get(expenseHead.ParentId).Name : null,
                            Name = expenseHead.Name,
                            Description = expenseHead.Description,
                            ExpenseTypeName = Formater.GetEnumValueDescription<ExpenseType>(expenseHead.ExpenseTypeId),
                            ActionHistory = await HistoryDetector.GetHistory(expenseHead.ActionHistory, accessToken),
                            Status = expenseHead.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(expenseHead.Status)
                        };
                        if (0 < expenseHead.ParentId)
                        {
                            List<ExpenseHead> expenseHeads = await DataController.GetDataList<ExpenseHead>(token);
                            ExpenseHead parentExpenseHead = expenseHeads.Where(e => e.Id == expenseHead.ParentId).FirstOrDefault();
                            if (parentExpenseHead != null)
                            {
                                expenseHead.Name = parentExpenseHead.Name + " > " + expenseHead.Name;
                                expenseHead.ParentId = parentExpenseHead.ParentId;
                            }
                        }
                        expenseHeadDetailsViewModel.Name = expenseHead.Name;
                        response.ResponseObj = expenseHeadDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Expense Head";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Expense Head:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
    }
}
