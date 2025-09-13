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
    public class ExternalTransferBLL
    {
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        private readonly IRepository<SupplierCompany> supplierCompanyRepository;
        private readonly BalanceCheckerBLL balanceChecker;
        private readonly IRepository<ExternalPerson> externalPersonRepository;
        AuditLog auditLog = new AuditLog();

        public ExternalTransferBLL(IRepository<ExternalTransfer> externalTransferRepository,
            IRepository<ExternalPerson> externalPersonRepository,
            IRepository<SupplierCompany> supplierCompanyRepository, BalanceCheckerBLL balanceChecker)
        {
            this.externalTransferRepository = externalTransferRepository;
            this.supplierCompanyRepository = supplierCompanyRepository;
            this.balanceChecker = balanceChecker;
            this.externalPersonRepository = externalPersonRepository;
        }
        public async Task<ResponseMessage> CreateExternalTransfer(ExternalTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExternalTransfer>
                    (await externalTransferRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.Paid == 0 && model.Received == 0)
                {
                    throw new InvalidOperationException();
                }
                ExternalTransfer externalTransfer = new ExternalTransfer();
                externalTransfer.Id = codeAndId.Id + 1;
                externalTransfer.PaymentDocument = model.IsFormVoucher ? model.PaymentDocumentName :
                    model.PaymentDocument != null ?
                     FileUploader.UploadFileToCDrive(model.PaymentDocument, "PaymentDocument", model.PaymentDocumentName) : null;
                externalTransfer.InstituteId = token.InstituteID;
                externalTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                externalTransfer.ExternalTransferNo = codeAndId.No;
                externalTransfer.TransferDate = AppHelper.GetDateWithTimeSpan(model.TransferDate);
                externalTransfer.TransferFrom = model.TransferFrom;
                externalTransfer.Status = model.Status > 0 ? (byte)model.Status : (byte)TransferStatus.Saved;
                externalTransfer.ExternalTypeId = model.ExternalTypeId;
                externalTransfer.ExternalPersonId = model.ExternalPersonId;
                externalTransfer.Note = model.Note;
                if (model.Received > 0)
                {
                    externalTransfer.Received = model.Received;
                }
                else
                {
                    externalTransfer.Paid = model.Paid;
                }
                if (model.RequestBy > 0)
                {
                    externalTransfer.ObjActionHistory.RejectedBy = model.RequestBy;
                    externalTransfer.ObjActionHistory.RejectedDate = model.TransferDate;
                }
                (externalTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExternalTransfer>("Create", externalTransfer, token);
                if (model.IsFormVoucher == true)
                {
                    (externalTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExternalTransfer>("Request", externalTransfer, token);
                }
                ExternalTransfer result = await externalTransferRepository.AddAsync(externalTransfer);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "External Transfer:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "External Transfer Created Successfully With ID: " +
                        result.ExternalTransferNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create External Transfer! Please try again...";
            }
            ////response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateExternalTransfer(ExternalTransferDetailsViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                ExternalTransfer externalTransfer = await externalTransferRepository.GetAsync((long)model.Id);
                ExternalTransfer oldExternalTransfer = HistoryDetector.CloneObject<ExternalTransfer>(externalTransfer);
                if (externalTransfer != null)
                {
                    bool isChanges = false;
                    externalTransfer.Status = model.Status > 0 ? (byte)model.Status : externalTransfer.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (externalTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExternalTransfer>(model.ActionName, externalTransfer, token);
                    }
                    else
                    {
                        externalTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        if (model.PaymentDocument != null && model.PaymentDocumentName != null)
                        {
                            if (externalTransfer.PaymentDocument != null)
                            {
                                FileDeleter.DeleteFormCDrive(externalTransfer.PaymentDocument, "PaymentDocument");
                            }
                            externalTransfer.PaymentDocument = FileUploader.UploadFileToCDrive(model.File, "PaymentDocument", model.FileName);

                        }
                        externalTransfer.Note = model.Note;
                        if (model.Received > 0 && !(externalTransfer.Paid > 0))
                        {
                            externalTransfer.Received = model.Received;
                        }
                        else
                        {
                            externalTransfer.Paid = model.Paid;
                        }
                        externalTransfer.ExternalPersonId = model.ExternalPersonId;
                        externalTransfer.TransferDate = model.TransferDate;
                        HistoryDetector.ObjectChangeDetector<ExternalTransfer>(oldExternalTransfer, externalTransfer, token, out isChanges, auditLog);
                    }
                    ExternalTransfer result = null;
                    decimal balance = 0;
                    if (model.Status == (byte)TransferStatus.Requested)
                        balance = await balanceChecker.CheckBalance((byte)PaymentMode.Cash, externalTransfer.ObjActionHistory.CreatedBy, token, accessToken);
                    if (model.Status != (byte)TransferStatus.Requested || externalTransfer.Received > 0 ||
                        balance - externalTransfer.Paid > 0 || externalTransfer.Status == (byte)TransferStatus.Saved)
                    {
                        if (isChanges)
                        {
                            result = await externalTransferRepository.UpdateAsync(externalTransfer);
                            response.ResponseObj = await GetTableData(result, accessToken);
                            response.Message = AppHelper.GetResponseMessage<InternalTransfer>(model.ActionName) + " With ID: " + result.ExternalTransferNo;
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
                    response.Message = "Not found any External Transfer With ID: " + model.ExternalTransferNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create External Transfer! Please try again...";
            }
            // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchExternalTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExternalTransfer exnternalTransfer = await externalTransferRepository.GetAsync(id);
                    if (exnternalTransfer != null && DataController.IsReturnable(exnternalTransfer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = exnternalTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExternalTransfer> externalTransfers = await DataController.GetDataList<ExternalTransfer>(token);
                    if (externalTransfers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = externalTransfers;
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
        public async Task<ResponseMessage> SearchExternalTransferStatement(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                SupplierCompanyOrExternalPerson companyOrExternalPerson = JsonConvert
                    .DeserializeObject<SupplierCompanyOrExternalPerson>(request.Content);
                if (companyOrExternalPerson != null)
                {
                    List<ExternalTransfer> exnternalTransfers = await externalTransferRepository.FilterListAsync(x =>
                        x.ExternalPersonId == companyOrExternalPerson.Id && x.ExternalTypeId == companyOrExternalPerson.ExternalType
                        && x.Status == (byte)TransferStatus.Approved);
                    string name = "";

                    List<InitialValue> initialValues = await ApiHelper.ApiPostAsync<List<InitialValue>>("0", "InitialValue/search", accessToken);

                    initialValues = initialValues.FindAll(x =>
                        x.InitialValueType == (byte)InitialValueType.ExternalTransfer && x.Status == (byte)Status.Active);

                    //List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x =>
                    //    x.InitialValueType == (byte)InitialValueType.ExternalTransfer && x.Status == (byte)Status.Active);
                    List<InitialValueDetails> initialValueDetails = new List<InitialValueDetails>();
                    List<InitialValueDetails> initialVDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);

                    if (companyOrExternalPerson.ExternalType == (byte)ExternalType.ExternalPerson)
                    {
                        ExternalPerson externalPerson = await externalPersonRepository.GetAsync(companyOrExternalPerson.Id);
                        name = externalPerson.ExternalPersonName;
                        foreach (var data in initialValues)
                        {
                            initialValueDetails.AddRange(initialVDetails.FindAll(x =>
                                x.PersonId == externalPerson.Id && x.InitialValueId == data.Id && x.PersonType == "A"));
                            //initialValueDetails.AddRange(await initialValueDetailsRepository.FilterListAsync(x =>
                            //    x.PersonId == externalPerson.Id && x.InitialValueId == data.Id && x.PersonType == "A"));
                        }
                    }
                    else
                    {
                        SupplierCompany supplierCompany = await supplierCompanyRepository.GetAsync(companyOrExternalPerson.Id);
                        name = supplierCompany.CompanyName;
                        foreach (var data in initialValues)
                        {
                            initialValueDetails.AddRange(initialVDetails.FindAll(x =>
                                x.PersonId == supplierCompany.Id && x.InitialValueId == data.Id && x.PersonType == "B"));
                        }
                    }
                    List<StatementViewModel> statementViewModels = new List<StatementViewModel>();
                    foreach (var initialValueDetail in initialValueDetails)
                    {
                        InitialValue initialValue = initialValues.Find(x => x.Id == initialValueDetail.InitialValueId);
                        StatementViewModel statementViewModel = new StatementViewModel
                        {
                            Description = "He/She" + (initialValueDetail.PaidAmount > 0 ? " paid " : " receive ") + "as initial value "
                            + "( " + initialValue.Note + " )",
                            Date = initialValue.Date,
                            DateString = Formater.FormatDateddMMyyyy(initialValue.Date),
                            Recieve = initialValueDetail.RecieveAmount > 0 ? initialValueDetail.RecieveAmount : (decimal)0.00,
                            Paid = initialValueDetail.PaidAmount > 0 ? initialValueDetail.PaidAmount : (decimal)0.00,
                            TransactionId = initialValue.InitialValueNo
                        };
                        statementViewModels.Add(statementViewModel);
                    }
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                    foreach (var externalTransfer in exnternalTransfers)
                    {
                        UserViewModel user = users.Find(x => x.Id == externalTransfer.ObjActionHistory.CreatedBy);
                        //User user = await userRepository.GetAsync(externalTransfer.ObjActionHistory.CreatedBy);
                        StatementViewModel statementViewModel = new StatementViewModel
                        {
                            Description = "He/She" + (externalTransfer.Paid > 0 ? " receive form " : " paid to ") + user.FullName
                                + " ( " + externalTransfer.Note + " )",
                            Date = externalTransfer.TransferDate,
                            DateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
                            Recieve = externalTransfer.Paid > 0 ? externalTransfer.Paid : (decimal)0.00,
                            Paid = externalTransfer.Received > 0 ? externalTransfer.Received : (decimal)0.00,
                            TransactionId = externalTransfer.ExternalTransferNo
                        };
                        statementViewModels.Add(statementViewModel);
                    }

                    var returnableData = statementViewModels.Where(x => x.Date.Date.AddDays(1) > companyOrExternalPerson.FormDate.Date
                        && x.Date.Date <= companyOrExternalPerson.ToDate.Date).ToList();
                    var previousData = statementViewModels.Where(x => x.Date.Date < companyOrExternalPerson.FormDate.Date)
                        .OrderBy(x => x.Date).ToList();
                    if (previousData.Count > 0)
                    {
                        decimal previousPaidTotal = (decimal)previousData.Sum(x => x.Paid);
                        decimal previousReceivedTotal = (decimal)previousData.Sum(x => x.Recieve);
                        StatementViewModel previousRecord = new StatementViewModel();
                        previousRecord.Description = "B/F";
                        previousRecord.TransactionId = "N/A";
                        previousRecord.DateString = Formater.FormatDateddMMyyyy(companyOrExternalPerson.FormDate.AddDays(-1));
                        previousRecord.Date = previousData.LastOrDefault().Date.AddDays(-1);
                        if (previousPaidTotal > previousReceivedTotal)
                        {
                            previousRecord.Paid = previousPaidTotal - previousReceivedTotal;
                            previousRecord.Balance = 0;
                            previousRecord.Recieve = 0;
                        }
                        else
                        {
                            previousRecord.Recieve = previousReceivedTotal - previousPaidTotal;
                            previousRecord.Balance = previousReceivedTotal - previousPaidTotal;
                            previousRecord.Paid = 0;
                        }
                        returnableData.Add(previousRecord);
                    }
                    List<StatementViewModel> result = new List<StatementViewModel>();
                    returnableData = returnableData.OrderBy(x => x.Date).ToList();

                    returnableData = returnableData.OrderBy(x => x.Date).ToList();
                    if (returnableData.Count > 0)
                    {
                        foreach (var item in RunningTotal(returnableData))
                        {
                            result.Add(item);
                        }
                    }
                    StatementViewModel totalRecord = new StatementViewModel()
                    {
                        Description = "Total",
                        Balance = result.Sum(x => x.Paid) - returnableData.Sum(x => x.Recieve),
                        Recieve = result.Sum(x => x.Recieve),
                        Paid = result.Sum(x => x.Paid)
                    };
                    result.Add(totalRecord);

                    if (result.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = new { statement = result, name = name };
                    }
                    else
                    {
                        response.Message = "Not found any data";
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
        public IEnumerable<StatementViewModel> RunningTotal(List<StatementViewModel>
            externalTransfers)
        {
            decimal runningTotal = 0;
            foreach (var externalTransfer in externalTransfers)
            {
                runningTotal = runningTotal + Convert.ToDecimal((externalTransfer.Paid - externalTransfer.Recieve));
                externalTransfer.Balance = runningTotal;
                yield return externalTransfer;
            }
        }
        public async Task<ResponseMessage> DeleteExternalTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ExternalTransfer externalTransfer = await externalTransferRepository.GetAsync(id);
                    if (externalTransfer != null)
                    {
                        await externalTransferRepository.DeleteAsync(externalTransfer);
                        response.Message = "Internal Transfer Deleted Succesfully with id: " + externalTransfer.ExternalTransferNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = externalTransfer;
                        auditLog.Action = "External Transfer:Delete record with id " + externalTransfer.Id;
                        auditLog.Result = "Success";
                    }
                    else
                    {
                        response.Message = "Not found any External Transfer";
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
        public async Task<ResponseMessage> searchExternalTransferForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExternalTransfer> externalTransfers, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<ExternalTransfer>("TransferDate", request.Content, token);
                List<ExternalTransferDetailsViewModel> externalTransferDetailsViewModels = new List<ExternalTransferDetailsViewModel>();

                if (externalTransfers != null)
                {
                    foreach (ExternalTransfer externalTransfer in externalTransfers)
                    {
                        if (externalTransfer.Received > 0 || externalTransfer.Paid > 0)
                            externalTransferDetailsViewModels.Add(await GetTableData(externalTransfer, accessToken));
                    }
                }
                if (externalTransferDetailsViewModels != null)
                {
                    response.ResponseObj = new { data = externalTransferDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any External Transfer";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ExternalTransferDetailsViewModel> GetTableData(ExternalTransfer externalTransfer, string accessToken)
        {
            List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
            ExternalTransferDetailsViewModel externalTransferDetailsViewModel = new ExternalTransferDetailsViewModel
            {
                Id = externalTransfer.Id,
                ExternalTransferNo = externalTransfer.ExternalTransferNo,
                Note = externalTransfer.Note,
                Status = externalTransfer.Status,
                RequestDate = externalTransfer.ObjActionHistory.RequestedDate,
                Received = externalTransfer.Received > 0 ? externalTransfer.Received : 0,
                Paid = externalTransfer.Paid > 0 ? externalTransfer.Paid : 0,
                RequestBy = externalTransfer.ObjActionHistory.RequestedBy,
                ExternalPersonId = externalTransfer.ExternalPersonId,
                InstituteId = externalTransfer.InstituteId,
                PaymentDocument = externalTransfer.PaymentDocument,
                CampusId = externalTransfer.CampusId,
                IsFormVoucher = externalTransfer.TransferFrom == (byte)TransferFromForm.ExpenseVoucher,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(externalTransfer.Status),
                Actions = new long?[] { externalTransfer.ObjActionHistory.RejectedBy, externalTransfer.ObjActionHistory.RejectedBy, externalTransfer.ObjActionHistory.ApprovedBy },
                CapturedBy = externalTransfer.ObjActionHistory.CreatedBy,
                TransferDate = externalTransfer.TransferDate,
                TransferDateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
            };
            if (externalTransfer.Received > 0)
            {
                externalTransferDetailsViewModel.FromToUser = externalTransfer.ObjActionHistory.RequestedBy > 0 ? (users.Find(x => x.Id ==
                    externalTransfer.ObjActionHistory.RequestedBy).FullName + " Received form "
                    + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                    externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                    supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName)) :
                    externalTransfer.ObjActionHistory.CreatedBy > 0 ? (users.Find(x => x.Id ==
                    externalTransfer.ObjActionHistory.CreatedBy).FullName + " Received form "
                    + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                    externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                    supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName)) : "N/A";
                externalTransferDetailsViewModel.IsSent = false;
                externalTransferDetailsViewModel.IsReceived = true;
            }
            else if (externalTransfer.Paid > 0)
            {
                externalTransferDetailsViewModel.FromToUser = externalTransfer.ObjActionHistory.RequestedBy > 0 ? (users.Find(x => x.Id ==
                externalTransfer.ObjActionHistory.RequestedBy).FullName + " Paid to "
                    + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                    externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                    supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName)) :
                    externalTransfer.ObjActionHistory.CreatedBy > 0 ? (users.Find(x => x.Id ==
                    externalTransfer.ObjActionHistory.CreatedBy).FullName + " Paid to "
                    + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                    externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                    supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName)) : "N/A";
                externalTransferDetailsViewModel.IsSent = true;
                externalTransferDetailsViewModel.IsReceived = false;
            }
            //else
            //{
            //    continue;
            //}
            return externalTransferDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExternalTransfer externalTransfer = await externalTransferRepository.GetAsync(id);

                    if (externalTransfer != null && DataController.IsReturnable(externalTransfer, token))
                    {
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                        ExternalTransferDetailsViewModel externalTransferTableViewModel = new ExternalTransferDetailsViewModel
                        {
                            Id = externalTransfer.Id,
                            ExternalTransferNo = externalTransfer.ExternalTransferNo,
                            ExternalPersonId = externalTransfer.ExternalPersonId,
                            Note = externalTransfer.Note,
                            Received = externalTransfer.Received,
                            Paid = externalTransfer.Paid,
                            PaymentDocumentName = externalTransfer.PaymentDocument,
                            PaymentDocument = externalTransfer.PaymentDocument,
                            ExternalPersonName = (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                                externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                                supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName),
                            ExternalTypeName = Formater.GetEnumValueDescription<ExternalType>(externalTransfer.ExternalTypeId),
                            ActionHistory = await HistoryDetector.GetHistory(externalTransfer.ActionHistory, accessToken),
                            Status = externalTransfer.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(externalTransfer.Status),
                            TransferDateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
                            PaymentDocumentView = ImageConverter.ConvertToBase64FormCDrive("PaymentDocument", externalTransfer.PaymentDocument)
                        };
                        if (externalTransfer.Received > 0)
                        {
                            externalTransferTableViewModel.FromToUser = externalTransfer.ObjActionHistory.RequestedBy > 0 ?
                                users.Find(x => x.Id == externalTransfer.ObjActionHistory.RequestedBy).FullName : "" + " Received form "
                                + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                                externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                                supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                        }
                        else if (externalTransfer.Paid > 0)
                        {
                            externalTransferTableViewModel.FromToUser = externalTransfer.ObjActionHistory.RequestedBy > 0 ?
                                users.Find(x => x.Id == externalTransfer.ObjActionHistory.RequestedBy).FullName : "" + " Sent to "
                                + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                                externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                                supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                        }
                        response.ResponseObj = externalTransferTableViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any External Transfer";
                    }
                    auditLog.Result = "Success";
                    auditLog.Action = "External Transfer:Search Details for id " + id;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchExternalPersonOrSupplierCompany(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<SupplierCompany> supplierCompanies = await DataController.GetDataList<SupplierCompany>(token);
                supplierCompanies = supplierCompanies.FindAll(x => x.Status == (byte)Status.Active);
                List<ExternalPerson> externalPeople = await DataController.GetDataList<ExternalPerson>(token);
                externalPeople = externalPeople.FindAll(x => x.Status == (byte)Status.Active);

                List<SupplierCompanyOrExternalPerson> supplierCompanyOrExternalPeople = new List<SupplierCompanyOrExternalPerson>();

                foreach (SupplierCompany supplierCompany in supplierCompanies)
                {
                    SupplierCompanyOrExternalPerson supplierCompanyOrExternalPerson = new SupplierCompanyOrExternalPerson
                    {
                        Id = supplierCompany.Id,
                        Name = supplierCompany.CompanyName,
                        ExternalType = (byte)ExternalType.SuplierCompany
                    };
                    supplierCompanyOrExternalPeople.Add(supplierCompanyOrExternalPerson);
                }
                foreach (ExternalPerson externalPerson in externalPeople)
                {
                    SupplierCompanyOrExternalPerson supplierCompanyOrExternalPerson = new SupplierCompanyOrExternalPerson
                    {
                        Id = externalPerson.Id,
                        Name = externalPerson.ExternalPersonName,
                        ExternalType = (byte)ExternalType.ExternalPerson
                    };
                    supplierCompanyOrExternalPeople.Add(supplierCompanyOrExternalPerson);
                }
                response.ResponseObj = supplierCompanyOrExternalPeople;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CreateExternalTransferViewModel createInternalTransferViewModel = new CreateExternalTransferViewModel();
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                users = users.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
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
                //    createInternalTransferViewModel.eTransferToData = userViewModels.Where(x => x.UserId == token.UserID).ToList();
                //}
                //else
                //{
                createInternalTransferViewModel.eTransferToData = userViewModels;
                //}
                List<SupplierCompany> supplierCompanies = await DataController.GetDataList<SupplierCompany>(token);
                supplierCompanies = supplierCompanies.FindAll(x => x.Status == (byte)Status.Active);
                List<ExternalPerson> externalPeople = await DataController.GetDataList<ExternalPerson>(token);
                externalPeople = externalPeople.FindAll(x => x.Status == (byte)Status.Active);

                List<SupplierCompanyOrExternalPerson> supplierCompanyOrExternalPeople = new List<SupplierCompanyOrExternalPerson>();

                foreach (SupplierCompany supplierCompany in supplierCompanies)
                {
                    SupplierCompanyOrExternalPerson supplierCompanyOrExternalPerson = new SupplierCompanyOrExternalPerson
                    {
                        Id = supplierCompany.Id,
                        Name = supplierCompany.CompanyName,
                        ExternalType = (byte)ExternalType.SuplierCompany
                    };
                    supplierCompanyOrExternalPeople.Add(supplierCompanyOrExternalPerson);
                }
                foreach (ExternalPerson externalPerson in externalPeople)
                {
                    SupplierCompanyOrExternalPerson supplierCompanyOrExternalPerson = new SupplierCompanyOrExternalPerson
                    {
                        Id = externalPerson.Id,
                        Name = externalPerson.ExternalPersonName,
                        ExternalType = (byte)ExternalType.ExternalPerson
                    };
                    supplierCompanyOrExternalPeople.Add(supplierCompanyOrExternalPerson);
                }
                createInternalTransferViewModel.eTransferFromData = supplierCompanyOrExternalPeople;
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
