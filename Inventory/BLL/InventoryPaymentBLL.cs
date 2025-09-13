using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryPaymentBLL
    {
        private readonly IRepository<InventoryPayment> inventoryPaymentRepository;
        private readonly IRepository<Supplier> supplierRepository;
        private readonly IRepository<InventoryPurchase> purchaseRepository;

        public InventoryPaymentBLL(IRepository<InventoryPayment> inventoryPaymentRepository,
            IRepository<Supplier> supplierRepository, IRepository<InventoryPurchase> purchaseRepository)
        {
            this.inventoryPaymentRepository = inventoryPaymentRepository;
            this.supplierRepository = supplierRepository;
            this.purchaseRepository = purchaseRepository;
        }
        public async Task<ResponseMessage> SaveInventoryPayment(InventoryPaymentViewModel model,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await inventoryPaymentRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.Amount > 0)
                {
                    InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                        JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);
                    InventoryPayment inventoryPayment = new InventoryPayment()
                    {
                        Id = codeAndId.Id + 1,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        InstituteId = token.InstituteID,
                        InventoryPaymentNo = codeAndId.No,
                        Amount = model.Amount,
                        PaymentDate = model.PaymentDate,
                        SupplierId = model.SupplierId,
                        PaymentModeId = model.PaymentModeId,
                        Instrument = model.PaymentModeId == (byte)PaymentMode.Cash ? null : model.Instrument,
                        Note = instruementViewModel == null ? model.Note : instruementViewModel.Note,
                    };
                    if (model.PaymentModeId == (byte)PaymentMode.Cash)
                    {
                        inventoryPayment.Status = (byte)TransferStatus.Approved;
                    }
                    else
                    {
                        inventoryPayment.Status = (byte)TransferStatus.Requested;
                        (inventoryPayment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Request", inventoryPayment, token);
                    }
                    (inventoryPayment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Create", inventoryPayment, token);
                    InventoryPayment result = await inventoryPaymentRepository.AddAsync(inventoryPayment);
                    if (result != null)
                    {
                        if (model.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.InventoryPayment;
                            bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form inventory collection with id-" + result.Id;

                            string content = JsonConvert.SerializeObject(bankTransfer);
                            BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(content, "BankTransfer/save", accessToken);
                            if (transfer != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Inventory Collection created successfully.";
                            }
                            else
                            {
                                await inventoryPaymentRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to Create Inventory Collection.";
                            }
                        }
                        else if (model.PaymentModeId == (byte)PaymentMode.DepositeToBank)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                            bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.InventoryPayment;
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form inventory collection with id-" + result.Id;

                            string content = JsonConvert.SerializeObject(bankTransfer);
                            BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(content, "BankTransfer/save", accessToken);
                            if (transfer != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Inventory Collection successfully.";
                            }
                            else
                            {
                                await inventoryPaymentRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to donate.";
                            }
                        }
                        else if (model.PaymentModeId == (byte)PaymentMode.MobileBanking)
                        {
                            MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                            mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                            mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            mobileBankTransfer.Deposit = model.Amount;
                            mobileBankTransfer.RequestBy = token.UserID;
                            mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                            mobileBankTransfer.TransferFrom = (byte)TransferFromForm.InventoryPayment;
                            mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                            mobileBankTransfer.Note = "This transaction if form inventory collection with id-" + result.Id;

                            string content = JsonConvert.SerializeObject(mobileBankTransfer);
                            MobileBankingTransfer transfer = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(content, "MobileBankTransfer/save", accessToken);
                        }
                    }
                    if (result != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.Message = "Inventory Collection successfully.";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Inventory Collection save failed.";
                }
            }
            catch (Exception e)
            {
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryPayment(InventoryPaymentViewModel model,
        ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryPayment inventoryPayment = await inventoryPaymentRepository.GetAsync(model.Id);
                if (!string.IsNullOrEmpty(model.ActionName))
                {
                    inventoryPayment.Status = (byte)model.Status;
                    (inventoryPayment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>(model.ActionName, inventoryPayment, token);
                    InventoryPayment result = await inventoryPaymentRepository.UpdateAsync(inventoryPayment);
                    if (result != null)
                    {
                        response.ResponseObj = GetTableData(result);
                        response.Message = AppHelper.GetResponseMessage<DonationCollection>(model.ActionName);
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryPaymentForTable(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                (List<InventoryPayment> inventoryPayments, long count) = await TableDataProvider.GetTableData2<InventoryPayment>(request.Content, token);
                List<InventoryPaymentDetailsViewModel> inventoryPaymentTableViewModels = new List<InventoryPaymentDetailsViewModel>();
                if (inventoryPayments.Count > 0)
                {
                    foreach (InventoryPayment inventoryPayment in inventoryPayments)
                    {
                        inventoryPaymentTableViewModels.Add(GetTableData(inventoryPayment));
                    }
                }
                response.ResponseObj = new
                {
                    data = inventoryPaymentTableViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<TransferStatus, InventoryPayment>(request.Content, "Status", token),
                };
            }
            catch (Exception e)
            {
                response.Message = "Unable to update inventory collection.";
            }
            return response;
        }
        public InventoryPaymentDetailsViewModel GetTableData(InventoryPayment inventoryPayment)
        {
            InventoryPaymentDetailsViewModel inventoryPaymentTableViewModel = new InventoryPaymentDetailsViewModel
            {
                Id = inventoryPayment.Id,
                InventoryPaymentNo = inventoryPayment.InventoryPaymentNo,
                SupplierName = supplierRepository.Get(inventoryPayment.SupplierId).BusinessName,
                PaymentDateString = Formater.FormatDateddMMyyyy(inventoryPayment.PaymentDate),
                PaymentModeId = inventoryPayment.PaymentModeId,
                PaymentDate = inventoryPayment.PaymentDate,
                Amount = inventoryPayment.Amount,
                Note = inventoryPayment.Note,
                InstituteId = inventoryPayment.InstituteId,
                CampusId = inventoryPayment.CampusId,
                Status = inventoryPayment.Status,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(inventoryPayment.Status),
                RequestedBy = inventoryPayment.ObjActionHistory.RejectedBy != null ? (long)inventoryPayment.ObjActionHistory.RequestedBy : 0,
                Actions = HistoryDetector.GetActionPerformer(inventoryPayment.ActionHistory)
            };
            return inventoryPaymentTableViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    InventoryPayment inventoryPayment = await inventoryPaymentRepository.GetAsync(id);

                    if (inventoryPayment != null)
                    {
                        InventoryPaymentDetailsViewModel inventoryPaymentDetailsViewModel = new InventoryPaymentDetailsViewModel
                        {
                            Id = inventoryPayment.Id,
                            InventoryPaymentNo = inventoryPayment.InventoryPaymentNo,
                            PaymentDateString = Formater.FormatDateddMMyyyy(inventoryPayment.PaymentDate),
                            PaymentModeName = Formater.GetEnumValueDescription<PaymentMode>(inventoryPayment.PaymentModeId),
                            SupplierName = supplierRepository.Get(inventoryPayment.SupplierId).BusinessName,
                            Amount = inventoryPayment.Amount,
                            Note = inventoryPayment.Note,
                            InstituteId = inventoryPayment.InstituteId,
                            PaymentModeId = inventoryPayment.PaymentModeId,
                            CampusId = inventoryPayment.CampusId,
                            Status = inventoryPayment.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(inventoryPayment.Status),
                            ActionHistory = await HistoryDetector.GetHistory(inventoryPayment.ActionHistory, accessToken)
                        };
                        if (inventoryPayment.Instrument != null)
                        {
                            InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(inventoryPayment.Instrument);
                            BankAccount bankAccount = await ApiHelper.ApiPostAsync<BankAccount>(instrument.BankAccountId.ToString(), "BankAccount/search", accessToken);

                            MobileBankingAccount mobileBankingAccount = await ApiHelper.ApiPostAsync<MobileBankingAccount>(instrument.MobileBankingAccId.ToString(), "MobileBankingAccount/search", accessToken);

                            ExternalPerson externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(instrument.MobileBankingAccId.ToString(), "ExternalPerson/search", accessToken);
                            InstruementDetailsViewModel instruementDetailsViewModel = new InstruementDetailsViewModel()
                            {
                                AccountNo = instrument.AccountNo,
                                BankName = instrument.BankName,
                                Branch = instrument.Branch,
                                ChequeDateString = Formater.FormatDateddMMyyyy(instrument.ChequeDate),
                                ChequeNo = instrument.ChequeNo,
                                DepositDateString = Formater.FormatDateddMMyyyy(instrument.DepositDate),
                                ExternalName = externalPerson != null ? externalPerson.ExternalPersonName : null,
                                TransectionNo = instrument.TransectionNo,
                                Note = instrument.Note,
                                TransferDateString = Formater.FormatDateddMMyyyy(instrument.TransferDate),
                                MobileAccountName = instrument.MobileBankingAccId > 0 ? Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - " +
                                    Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + " - " + mobileBankingAccount.MobileBankingMobileNo : null,
                                AccountName = instrument.BankAccountId > 0 ? bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + " - " + bankAccount.BranchName : null,
                            };
                            inventoryPaymentDetailsViewModel.InstrumentDetails = instruementDetailsViewModel;
                        }
                        response.ResponseObj = inventoryPaymentDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Inventory Collection!";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryPaymentAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                InventoryPaymentAddDataModel inventoryPaymentAddDataModel = new InventoryPaymentAddDataModel();
                List<SupplierInfoViewModel> supplierViewModels = new List<SupplierInfoViewModel>();
                List<Supplier> suppliers = await DataController.GetActiveDataListAsync<Supplier>(token);
                foreach (Supplier supplier in suppliers)
                {
                    SupplierInfoViewModel supplierViewModel = new SupplierInfoViewModel()
                    {
                        SupplierId = supplier.Id,
                        SupplierName = supplier.BusinessName
                    };
                    supplierViewModels.Add(supplierViewModel);
                }
                List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);

                List<BankAccountDetailsViewModel> bankAccountDetailsViewModels = new List<BankAccountDetailsViewModel>();
                if (bankAccounts.Count > 0)
                {
                    foreach (BankAccount bankAccount in bankAccounts)
                    {
                        BankAccountDetailsViewModel bankAccountDetailsViewModel = new BankAccountDetailsViewModel
                        {
                            Id = bankAccount.Id,
                            AccountNo = bankAccount.AccountNo,
                            AccountName = bankAccount.AccountName,
                            BranchName = bankAccount.BranchName,
                            BankAccountNo = bankAccount.BankAccountNo,
                            BankName = bankAccount.BankName,
                            AccountTypeName = Formater.GetEnumValueDescription<BankAccountType>(bankAccount.AccountType)
                        };
                        bankAccountDetailsViewModels.Add(bankAccountDetailsViewModel);
                    }
                }
                List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
                List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();
                if (mobileBankingAccounts.Count > 0)
                {
                    foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                    {
                        MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                        {
                            Id = mobileBankingAccount.Id,
                            MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                            MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                            MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo
                        };
                        mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
                    }
                }
                supplierViewModels.Sort((x, y) => x.SupplierName.CompareTo(y.SupplierName));
                inventoryPaymentAddDataModel.BankAccounts = bankAccountDetailsViewModels;
                inventoryPaymentAddDataModel.MobileBankingAccounts = mobileBankingAccountDetailsViewModels;
                inventoryPaymentAddDataModel.Suppliers = supplierViewModels;
                response.ResponseObj = inventoryPaymentAddDataModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = request.Content.ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "ContactNumber", Name = "BusinessName", No = "SupplierNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<Supplier> suppliers = new List<Supplier>();
                if (decision != null)
                {
                    suppliers = await supplierRepository.FilterListAsync(e => e[decision].ToString().ToLower().Contains(key));
                }
                response.ResponseObj = new { suppliers };
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<CreditorDetailsViewModel> CreditorsAddData(long id)
        {
            try
            {
                CreditorDetailsViewModel creditor = new CreditorDetailsViewModel();
                Supplier supplier = await supplierRepository.GetAsync(id);
                if (supplier != null)
                {
                    List<InventoryPayment> inventoryPayment = await inventoryPaymentRepository.FilterListAsync(x => x.SupplierId == supplier.Id);
                    List<InventoryPurchase> purchases = await purchaseRepository.FilterListAsync(x => x.SupplierId == supplier.Id);
                    creditor.Id = supplier.Id;
                    creditor.CreditorNo = supplier.SupplierNo;
                    creditor.Name = supplier.BusinessName;
                    creditor.Mobile = supplier.ContactNumber;
                    creditor.Email = supplier.Email;
                    creditor.TotalPayble = purchases.Sum(x => x.TotalAmount) - inventoryPayment.Sum(x => x.Amount);
                }
                return creditor;
            }
            catch (Exception e)
            {

            }
            return null;
        }
    }
}
