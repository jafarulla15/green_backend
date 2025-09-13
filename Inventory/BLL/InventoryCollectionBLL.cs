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
    public class InventoryCollectionBLL
    {
        private readonly IRepository<InventoryCollection> inventoryCollectionRepository;
        private readonly IRepository<InventoryCustomer> cusRepository;
        private readonly IRepository<Vendor> vendorRepository;
        private readonly IRepository<InventoryCollection> collectionRepository;
        private readonly IRepository<InventorySales> inventorySalesRepository;

        public InventoryCollectionBLL(IRepository<InventoryCollection> inventoryCollectionRepository, IRepository<InventoryCustomer> cusRepository,
            IRepository<Vendor> vendorRepository, IRepository<InventoryCollection> collectionRepository, IRepository<InventorySales> inventorySalesRepository)
        {
            this.inventoryCollectionRepository = inventoryCollectionRepository;
            this.cusRepository = cusRepository;
            this.vendorRepository = vendorRepository;
            this.collectionRepository = collectionRepository;
            this.inventorySalesRepository = inventorySalesRepository;
        }
        public async Task<ResponseMessage> SaveInventoryCollection(InventoryCollectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await inventoryCollectionRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.Amount > 0)
                {
                    InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                        JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);
                    InventoryCollection inventoryCollection = new InventoryCollection()
                    {
                        Id = codeAndId.Id + 1,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        InstituteId = token.InstituteID,
                        InventoryCollectionNo = codeAndId.No,
                        CustomerId = model.CustomerId,
                        CustomerTypeId = model.CustomerTypeId,
                        CustomerName = model.CustomerName,
                        Amount = model.Amount,
                        CollectionDate = AppHelper.GetDateWithTimeSpan(model.CollectionDate),
                        CollectionModeId = model.CollectionModeId,
                        Instrument = model.CollectionModeId == (byte)PaymentMode.Cash ? null : model.Instrument,
                        Note = instruementViewModel == null ? model.Note : instruementViewModel.Note,
                    };
                    if (model.CollectionModeId == (byte)PaymentMode.Cash)
                    {
                        inventoryCollection.Status = (byte)TransferStatus.Approved;
                    }
                    else
                    {
                        inventoryCollection.Status = (byte)TransferStatus.Requested;
                        (inventoryCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Request", inventoryCollection, token);
                    }
                    (inventoryCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Create", inventoryCollection, token);
                    InventoryCollection result = await inventoryCollectionRepository.AddAsync(inventoryCollection);
                    if (result != null)
                    {
                        if (model.CollectionModeId == (byte)PaymentMode.AccountPayeeCheque)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.InventoryCollection;
                            bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form inventory inventory Collection with id-" + result.Id;

                            string content = JsonConvert.SerializeObject(bankTransfer);
                            BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(content, "BankTransfer/save", accessToken);
                            if (transfer != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Inventory Collection created successfully.";
                            }
                            else
                            {
                                await inventoryCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to Create Inventory Collection.";
                            }
                        }
                        else if (model.CollectionModeId == (byte)PaymentMode.DepositeToBank)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                            bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.InventoryCollection;
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form inventory inventory Collection with id-" + result.Id;
                            string content = JsonConvert.SerializeObject(bankTransfer);
                            BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(content, "BankTransfer/save", accessToken);
                            if (transfer != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Inventory Collection successfully.";
                            }
                            else
                            {
                                await inventoryCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to donate.";
                            }
                        }
                        else if (model.CollectionModeId == (byte)PaymentMode.MobileBanking)
                        {
                            MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                            mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                            mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            mobileBankTransfer.Deposit = model.Amount;
                            mobileBankTransfer.RequestBy = token.UserID;
                            mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                            mobileBankTransfer.TransferFrom = (byte)TransferFromForm.InventoryCollection;
                            mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                            mobileBankTransfer.Note = "This transaction if form inventory inventory Collection with id-" + result.Id;

                            string content = JsonConvert.SerializeObject(mobileBankTransfer);
                            MobileBankingTransfer transfer = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(content, "MobileBankTransfer/save", accessToken);
                            if (transfer != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Inventory Collection created successfully.";
                            }
                            else
                            {
                                await inventoryCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to Create Inventory Collection.";
                            }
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
        public async Task<ResponseMessage> UpdateInventoryCollection(InventoryCollectionViewModel model,
       ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryCollection inventoryCollection = await inventoryCollectionRepository.GetAsync(model.Id);
                if (!string.IsNullOrEmpty(model.ActionName))
                {
                    inventoryCollection.Status = (byte)model.Status;
                    (inventoryCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>(model.ActionName, inventoryCollection, token);
                    InventoryCollection result = await inventoryCollectionRepository.UpdateAsync(inventoryCollection);
                    if (result != null)
                    {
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    InventoryCollection inventoryCollection = await inventoryCollectionRepository.GetAsync(id);

                    if (inventoryCollection != null)
                    {
                        InventoryCollectionDetailsViewModel inventoryCollectionDetailsViewModel = new InventoryCollectionDetailsViewModel
                        {
                            Id = inventoryCollection.Id,
                            InventoryCollectionNo = inventoryCollection.InventoryCollectionNo,
                            CollectionDateString = Formater.FormatDateddMMyyyy(inventoryCollection.CollectionDate),
                            CustomerName = inventoryCollection.CustomerName,
                            CustomerTypeName = Formater.GetEnumValueDescription<InventoryCustormerType>(inventoryCollection.CustomerTypeId),
                            CollectionMode = Formater.GetEnumValueDescription<CollectionMode>(inventoryCollection.CollectionModeId),
                            Amount = inventoryCollection.Amount,
                            Note = inventoryCollection.Note,
                            Status = inventoryCollection.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(inventoryCollection.Status),
                            ActionHistory = await HistoryDetector.GetHistory(inventoryCollection.ActionHistory, accessToken),
                            InstituteId = inventoryCollection.InstituteId,
                            CampusId = inventoryCollection.CampusId,
                        };
                        if (inventoryCollection.Instrument != null)
                        {
                            InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(inventoryCollection.Instrument);

                            BankAccount bankAccount = await ApiHelper.ApiPostAsync<BankAccount>(instrument.BankAccountId.ToString(), "BankAccount/search", accessToken);

                            MobileBankingAccount mobileBankingAccount = await ApiHelper.ApiPostAsync<MobileBankingAccount>(instrument.MobileBankingAccId.ToString(), "MobileBankingAccount/search", accessToken);

                            ExternalPerson externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(instrument.ExternalId.ToString(), "ExternalPerson/search", accessToken);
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
                            inventoryCollectionDetailsViewModel.InstrumentDetails = instruementDetailsViewModel;
                        }
                        response.ResponseObj = inventoryCollectionDetailsViewModel;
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
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<InventoryCollection> inventoryCollections, long count) = await TableDataProvider.GetTableData2<InventoryCollection>(request.Content, token);
                List<InventoryCollectionDetailsViewModel> inventoryCollectionDetailsViewModels = new List<InventoryCollectionDetailsViewModel>();
                foreach (InventoryCollection inventoryCollection in inventoryCollections)
                {
                    InventoryCollectionDetailsViewModel inventoryCollectionDetailsViewModel = new InventoryCollectionDetailsViewModel
                    {
                        Id = inventoryCollection.Id,
                        InventoryCollectionNo = inventoryCollection.InventoryCollectionNo,
                        CustomerName = inventoryCollection.CustomerName,
                        CollectionMode = Formater.GetEnumValueDescription<CollectionMode>(inventoryCollection.CollectionModeId),
                        Amount = inventoryCollection.Amount,
                        CollectionDate = inventoryCollection.CollectionDate,
                        CollectionDateString = Formater.FormatDateddMMyyyy(inventoryCollection.CollectionDate),
                        Status = inventoryCollection.Status,
                        Note = inventoryCollection.Note,
                        CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(inventoryCollection.CustomerTypeId),
                        StatusName = Formater.GetEnumValueDescription<TransferStatus>(inventoryCollection.Status),
                        Actions = HistoryDetector.GetActionPerformer(inventoryCollection.ActionHistory),
                        CreatedBy = inventoryCollection.ObjActionHistory.CreatedBy
                    };
                    inventoryCollectionDetailsViewModels.Add(inventoryCollectionDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    data = inventoryCollectionDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<TransferStatus, InventoryCollection>(request.Content, "Status", token),
                    collectionModeVal = TableDataProvider.GetAllStatusWithValue<CollectionMode, InventoryCollection>(request.Content, "CollectionModeId", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public InventoryCollectionViewModel assignDataToCollectionViewModel(InventoryCollection inventoryCollection)
        {
            InventoryCollectionViewModel inventoryCollectionViewModel = new InventoryCollectionViewModel
            {
                Id = inventoryCollection.Id,
                InstituteId = inventoryCollection.InstituteId,
                CampusId = inventoryCollection.CampusId,
                InventoryCollectionNo = inventoryCollection.InventoryCollectionNo,
                CollectionModeId = inventoryCollection.CollectionModeId,
                CustomerId = inventoryCollection.CustomerId,
                CustomerName = inventoryCollection.CustomerName,
                Amount = inventoryCollection.Amount,
                CollectionDate = inventoryCollection.CollectionDate,
                Note = inventoryCollection.Note,
                Status = inventoryCollection.Status,
            };
            return inventoryCollectionViewModel;
        }
        public async Task<ResponseMessage> SearchBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                var obj = new { key = "", type = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());

                if (searchKey.type == 1)
                {
                    string key = searchKey.key.ToLower();
                    var keysModel = new SearchKeyViewModel() { Mobile = "Mobile", Name = "Name", No = "CustomerNo" };
                    string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                    List<InventoryCustomer> customers = new List<InventoryCustomer>();
                    if (decision != null)
                    {
                        customers = await cusRepository.FilterListAsync(e => e[decision].ToString().ToLower().Contains(key));
                    }
                    response.ResponseObj = new { customers = customers };
                }
                else if (searchKey.type == 2)
                {
                    string key = searchKey.key.ToLower();
                    var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "Name", No = "VendorNo" };
                    string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                    List<Vendor> vendors = new List<Vendor>();
                    if (decision != null)
                    {
                        vendors = await vendorRepository.FilterListAsync(e => e[decision].ToString().ToLower().Contains(key));
                    }
                    response.ResponseObj = new { vendors = vendors };
                }
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> DebtorsAddData(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                var obj = new { id = 0, type = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());
                DebtorDetailsViewModel debtorDetailsViewModel = new DebtorDetailsViewModel();
                if (searchKey.type == 1)
                {
                    InventoryCustomer customer = await cusRepository.GetAsync((long)searchKey.id);
                    if (customer != null)
                    {
                        List<InventoryCollection> inventoryCollections = await collectionRepository.FilterListAsync(x => x.CustomerId == customer.Id && x.CustomerTypeId == (byte)CustomerType.Customer);
                        List<InventorySales> inventorySales = await inventorySalesRepository.FilterListAsync(x => x.CustomerId == customer.Id && x.CustomerTypeId == (byte)CustomerType.Customer);
                        debtorDetailsViewModel.Id = customer.Id;
                        debtorDetailsViewModel.DebtorNo = customer.InventoryCustomerNo;
                        debtorDetailsViewModel.Name = customer.Name;
                        debtorDetailsViewModel.Mobile = customer.Mobile;
                        debtorDetailsViewModel.Email = customer.Email;
                        debtorDetailsViewModel.TotalPayble = inventorySales.Sum(x => x.TotalBill) - inventoryCollections.Sum(x => x.Amount);
                    }
                }
                else if (searchKey.type == 2)
                {
                    Vendor vendor = await vendorRepository.GetAsync((long)searchKey.id);
                    if (vendor != null)
                    {
                        List<InventoryCollection> inventoryCollections = await collectionRepository.FilterListAsync(x => x.CustomerId == vendor.Id && x.CustomerTypeId == (byte)CustomerType.Vendor);
                        List<InventorySales> inventorySales = await inventorySalesRepository.FilterListAsync(x => x.CustomerId == vendor.Id && x.CustomerTypeId == (byte)CustomerType.Vendor);
                        debtorDetailsViewModel.Id = vendor.Id;
                        debtorDetailsViewModel.DebtorNo = vendor.VendorNo;
                        debtorDetailsViewModel.Name = vendor.Name;
                        debtorDetailsViewModel.Mobile = vendor.MobileNo;
                        debtorDetailsViewModel.Email = vendor.Email;
                        debtorDetailsViewModel.Address = vendor.Address;
                        debtorDetailsViewModel.TotalPayble = inventorySales.Sum(x => x.TotalBill) - inventoryCollections.Sum(x => x.Amount);
                    }
                }
                response.ResponseObj = new { vendors = debtorDetailsViewModel };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> CollectionAddData(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                byte typeId = JsonConvert.DeserializeObject<byte>(request.Content);
                if (typeId > 0)
                {
                    List<InventoryCollectionDetailsViewModel> collectionDetailsViewModels = new List<InventoryCollectionDetailsViewModel>();
                    List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
                    if (typeId == (byte)CustomerType.Customer)
                    {
                        List<InventoryCustomer> customers = await cusRepository.GetAsync();
                        foreach (InventoryCustomer item in customers)
                        {
                            InventoryCollectionDetailsViewModel model = new InventoryCollectionDetailsViewModel();
                            model.CustomerId = item.Id;
                            model.CustomerName = item.Name;

                            collectionDetailsViewModels.Add(model);
                        }
                    }
                    else if (typeId == (byte)CustomerType.Vendor)
                    {
                        List<Vendor> vendors = await vendorRepository.GetAsync();
                        foreach (Vendor item in vendors)
                        {
                            InventoryCollectionDetailsViewModel model = new InventoryCollectionDetailsViewModel();
                            model.CustomerId = item.Id;
                            model.CustomerName = item.Name;

                            collectionDetailsViewModels.Add(model);
                        }
                    }
                    else if (typeId == (byte)CustomerType.External)
                    {
                        List<NonEmployee> nonEmployees = await ApiHelper.ApiPostAsync<List<NonEmployee>>("0", "NonEmployee/search", accessToken);
                        foreach (NonEmployee item in nonEmployees)
                        {
                            InventoryCollectionDetailsViewModel model = new InventoryCollectionDetailsViewModel();
                            model.CustomerId = item.Id;
                            model.CustomerName = item.Name;

                            collectionDetailsViewModels.Add(model);
                        }
                    }
                    response.ResponseObj = new { customers = collectionDetailsViewModels, bankAccounts, mobileBankingAccounts };
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
