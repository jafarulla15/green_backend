using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class InternalTransferBLL
    {
        private readonly IRepository<InternalTransfer> internalTransferRepository;
        private readonly BalanceCheckerBLL balanceChecker;
        AuditLog auditLog = new AuditLog();

        public InternalTransferBLL(IRepository<InternalTransfer> internalTransferRepository,
            BalanceCheckerBLL balanceChecker)
        {
            this.internalTransferRepository = internalTransferRepository;
            this.balanceChecker = balanceChecker;
        }
        public async Task<ResponseMessage> CreateInternalTransfer(InternalTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InternalTransfer>
                    (await internalTransferRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                InternalTransfer internalTransfer = new InternalTransfer();
                internalTransfer.Id = codeAndId.Id + 1;
                internalTransfer.InstituteId = token.InstituteID;
                internalTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                internalTransfer.InternalTransferNo = codeAndId.No;
                internalTransfer.Status = (byte)TransferStatus.Saved;
                //if (await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    if (model.SentBy != token.UserID)
                //    {
                //        throw new InvalidOperationException();
                //    }
                //    internalTransfer.SentBy = token.UserID;
                //}
                //else
                //{
                //    internalTransfer.SentBy = model.SentBy;
                //}
                internalTransfer.SentTo = model.SentTo;
                internalTransfer.TransferDate = AppHelper.GetDateWithTimeSpan(model.TransferDate);
                internalTransfer.Note = model.Note;
                internalTransfer.Amount = model.Amount;
                if (model.SentBy > 0)
                {
                    internalTransfer.SentBy = model.SentBy;
                    internalTransfer.SentDate = DateTime.UtcNow;
                }
                (internalTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InternalTransfer>("Create", internalTransfer, token);
                InternalTransfer result = await internalTransferRepository.AddAsync(internalTransfer);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Internal Transfer:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Internal Transfer Created Successfully With ID: " + result.InternalTransferNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Internal Transfer! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateInternalTransfer(InternalTransferTableViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                InternalTransfer internalTransfer = await internalTransferRepository.GetAsync((long)model.Id);
                InternalTransfer oldInternalTransfer = HistoryDetector.CloneObject<InternalTransfer>(internalTransfer);
                if (internalTransfer != null)
                {
                    bool isChanges = false;
                    internalTransfer.Status = model.Status > 0 ? (byte)model.Status : internalTransfer.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (internalTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                            <InternalTransfer>(model.ActionName, internalTransfer, token);
                    }
                    else
                    {
                        internalTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        internalTransfer.Amount = model.Amount;
                        internalTransfer.TransferDate = model.TransferDate;
                        internalTransfer.SentTo = model.SentTo;
                        internalTransfer.Note = model.Note;

                        HistoryDetector.ObjectChangeDetector<InternalTransfer>
                            (oldInternalTransfer, internalTransfer, token, out isChanges, auditLog);
                        //if (internalTransfer.Status == (byte)TransferStatus.Cancelled)
                        //{
                        //    internalTransfer.Status = (byte)TransferStatus.Saved;
                        //}
                        //if (await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                        //{
                        //    if (model.SentBy != token.UserID)
                        //    {
                        //        throw new InvalidOperationException();
                        //    }
                        //    internalTransfer.SentBy = token.UserID;
                        //}
                        //else
                        //{
                        //    internalTransfer.SentBy = model.SentBy;
                        //}
                    }
                    InternalTransfer result = null;
                    decimal balance = 0;
                    if (model.Status == (byte)TransferStatus.Requested)
                        balance = await balanceChecker.CheckBalance((byte)PaymentMode.Cash, internalTransfer.ObjActionHistory.CreatedBy, token, accessToken);
                    if (model.Status != (byte)TransferStatus.Requested || balance - internalTransfer.Amount >= 0
                        || internalTransfer.Status == (byte)TransferStatus.Saved)
                    {
                        if (model.Status == (byte)TransferStatus.Requested)
                        {
                            internalTransfer.SentBy = token.UserID;
                            internalTransfer.SentDate = DateTime.UtcNow;
                        }
                        if (isChanges)
                        {
                            result = await internalTransferRepository.UpdateAsync(internalTransfer);
                            response.ResponseObj = await GetTableData(result, token, accessToken);
                            response.Message = AppHelper.GetResponseMessage<InternalTransfer>(model.ActionName) + " With ID: " + result.InternalTransferNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            auditLog.Result = "Success";
                        }
                    }
                    else
                    {
                        response.Message = "You don't have enough blance to submit this transfer";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Internal Transfer With ID: " + model.InternalTransferNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Internal Transfer! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchInternalTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    InternalTransfer internalTransfer = await internalTransferRepository.GetAsync(id);
                    if (internalTransfer != null && DataController.IsReturnable(internalTransfer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = internalTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InternalTransfer> internalTransfers = await DataController.GetDataList<InternalTransfer>(token);
                    if (internalTransfers != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = internalTransfers;
                    }
                    else
                    {
                        response.Message = "Not found any Internal Transfers";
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
        public async Task<ResponseMessage> DeleteInternalTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    InternalTransfer internalTransfer = await internalTransferRepository.GetAsync(id);
                    if (internalTransfer != null)
                    {
                        await internalTransferRepository.DeleteAsync(internalTransfer);
                        auditLog.Action = "Internal Transfer:Delete record with id " + internalTransfer.Id;
                        auditLog.Result = "Success";
                        response.Message = "Internal Transfer Deleted Succesfully with id: " +
                            internalTransfer.InternalTransferNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = internalTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any Internal Transfer";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> searchInternalTransferForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<InternalTransfer> internalTransfers, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<InternalTransfer>("TransferDate", request.Content, token);
                //(List<InternalTransfer> internalTransfers, long count) = await TableDataProvider.GetTableData2
                //    <InternalTransfer>(request.Content, token);
                if (token.CampusID != 0)
                {
                    internalTransfers = internalTransfers.FindAll(x => x.ObjActionHistory.CreatedBy == token.UserID
                    || x.SentTo == token.UserID);
                }
                List<InternalTransferTableViewModel> internalTransferTableViewModels = new List<InternalTransferTableViewModel>();

                if (internalTransfers.Count > 0)
                {
                    foreach (InternalTransfer internalTransfer in internalTransfers)
                    {
                        if (internalTransfer.ObjActionHistory.CreatedBy == token.UserID || internalTransfer.SentTo == token.UserID)
                            internalTransferTableViewModels.Add(await GetTableData(internalTransfer, token, accessToken));
                    }
                }
                if (internalTransferTableViewModels.Count > 0)
                {
                    response.ResponseObj = new { data = internalTransferTableViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Internal Transfer";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<InternalTransferTableViewModel> GetTableData(InternalTransfer internalTransfer,
            UserAuthorization token, string accessToken)
        {
            InternalTransferTableViewModel internalTransferTableViewModel = new InternalTransferTableViewModel
            {
                Id = internalTransfer.Id,
                InternalTransferNo = internalTransfer.InternalTransferNo,
                SentDateString = internalTransfer.SentDate != null ?
                    Formater.FormatDateddMMyyyy(internalTransfer.SentDate) : "N/A",
                Note = internalTransfer.Note,
                TransferDateString = Formater.FormatDateddMMyyyy(internalTransfer.TransferDate),
                TransferDate = internalTransfer.TransferDate,
                Status = internalTransfer.Status,
                Amount = internalTransfer.Amount,
                SentBy = internalTransfer.SentBy,
                SentTo = internalTransfer.SentTo,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(internalTransfer.Status),
                SentDate = internalTransfer.SentDate,
                CapturedBy = internalTransfer.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(internalTransfer.ActionHistory)
            };
            List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

            if (internalTransfer.ObjActionHistory.CreatedBy == token.UserID)
            {
                internalTransferTableViewModel.FromToUser = internalTransfer.ObjActionHistory.CreatedBy > 0 ?
                    (users.Find(x => x.Id == internalTransfer.ObjActionHistory.CreatedBy).FullName + " sent to "
                    + users.Find(x => x.Id == internalTransfer.SentTo).FullName) : "N/A";
                //internalTransferTableViewModel.FromToUser = internalTransfer.ObjActionHistory.CreatedBy > 0 ?
                //    (userRepository.Get(internalTransfer.ObjActionHistory.CreatedBy).FullName + " sent to "
                //    + userRepository.Get(internalTransfer.SentTo).FullName) : "N/A";
                internalTransferTableViewModel.Sent = internalTransfer.Amount;
                internalTransferTableViewModel.IsSent = true;
                internalTransferTableViewModel.IsReceived = false;
                internalTransferTableViewModel.Received = 0;
            }
            else if (internalTransfer.SentTo == token.UserID)
            {
                internalTransferTableViewModel.FromToUser = internalTransfer.ObjActionHistory.CreatedBy > 0 ?
                    (users.Find(x => x.Id == internalTransfer.SentTo).FullName + " Recieved form "
                    + users.Find(x => x.Id == internalTransfer.ObjActionHistory.CreatedBy).FullName) : "N/A";
                internalTransferTableViewModel.Sent = 0;
                internalTransferTableViewModel.IsSent = false;
                internalTransferTableViewModel.IsReceived = true;
                internalTransferTableViewModel.Received = internalTransfer.Amount;
            }
            //else
            //{
            //    continue;
            //}
            return internalTransferTableViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    InternalTransfer internalTransfer = await internalTransferRepository.GetAsync(id);

                    if (internalTransfer != null)
                    {
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                        InternalTransferTableViewModel internalTransferViewModel = new InternalTransferTableViewModel
                        {
                            InternalTransferNo = internalTransfer.InternalTransferNo,
                            SentByName = users.Find(x => x.Id == internalTransfer.ObjActionHistory.CreatedBy).FullName,
                            SentToName = users.Find(x => x.Id == internalTransfer.SentTo).FullName,
                            SentDateString = internalTransfer.SentDate != null ?
                                 Formater.FormatDateddMMyyyy(internalTransfer.SentDate) : "N/A",
                            Amount = internalTransfer.Amount,
                            Note = internalTransfer.Note,
                            ActionHistory = await HistoryDetector.GetHistory(internalTransfer.ActionHistory, accessToken),
                            Status = internalTransfer.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(internalTransfer.Status),
                            TransferDateString = Formater.FormatDateddMMyyyy(internalTransfer.TransferDate)
                        };
                        response.ResponseObj = internalTransferViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Internal Transfer";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Internal Transfer:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CreateInternalTransferViewModel createInternalTransferViewModel = new CreateInternalTransferViewModel();
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                users = users.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID & x.Status == (byte)Status.Active);
                List<UserViewModel> userViewModels = new List<UserViewModel>();
                foreach (var user in users)
                {
                    if (user.InstituteId == 0)
                    {
                        continue;
                    }
                    UserViewModel userViewModel = new UserViewModel
                    {
                        UserId = user.Id,
                        FullName = user.FullName
                    };
                    userViewModels.Add(userViewModel);
                }
                //if (createInternalTransferViewModel.Decision = await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    createInternalTransferViewModel.eTransferFromData = userViewModels.Where(x => x.UserId == token.UserID).ToList();
                //}
                //else
                //{
                createInternalTransferViewModel.eTransferFromData = userViewModels;
                //}
                createInternalTransferViewModel.eTransferToData = userViewModels;
                response.ResponseObj = createInternalTransferViewModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
