using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class SupplierLedgerBLL
    {
        private readonly IRepository<Supplier> supplierRepository;
        private readonly IRepository<InventoryPurchase> inventoryPurchaseRepository;
        private readonly IRepository<InventoryPayment> paymentRepository;
        private readonly IRepository<PurchaseReturn> purchaseReturnRepository;

        public SupplierLedgerBLL(IRepository<Supplier> supplierRepository, IRepository<InventoryPurchase> inventoryPurchaseRepository,
            IRepository<InventoryPayment> paymentRepository, IRepository<PurchaseReturn> purchaseReturnRepository)
        {
            this.supplierRepository = supplierRepository;
            this.inventoryPurchaseRepository = inventoryPurchaseRepository;
            this.paymentRepository = paymentRepository;
            this.purchaseReturnRepository = purchaseReturnRepository;
        }
        public async Task<ResponseMessage> GetSupplierLedger(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<SupplierLedgerViewModel> supplierLedgerViewModels = new List<SupplierLedgerViewModel>();
                List<Supplier> suppliers = await supplierRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                if (suppliers.Count > 0)
                {
                    foreach (Supplier supplier in suppliers)
                    {
                        SupplierLedgerViewModel supplierLedgerViewModel = new SupplierLedgerViewModel()
                        {
                            PersonId = supplier.Id,
                            SupplierNo = supplier.SupplierNo,
                            Name = supplier.BusinessName,
                            Email = supplier.Email,
                            Mobile = supplier.ContactNumber,
                            Status = supplier.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(supplier.Status),
                        };
                        List<InventoryPurchase> purchases = await inventoryPurchaseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.SupplierId == supplier.Id);

                        List<PurchaseReturn> purchaseReturns = await purchaseReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.SupplierId == supplier.Id);

                        List<InventoryPayment> payments = await paymentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.SupplierId == supplier.Id);

                        supplierLedgerViewModel.Balance = purchases.Sum(x => x.TotalAmount) + (decimal)purchaseReturns.Sum(x => x.ReceivedAmount)
                            - purchaseReturns.Sum(x => x.TotalAmount) - payments.Sum(x => x.Amount);
                        supplierLedgerViewModels.Add(supplierLedgerViewModel);
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! Your are not a supplier...";
                }
                response.ResponseObj = supplierLedgerViewModels;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To et Supplier Ledger! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetSupplierStatement(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime searchKeyFromDate = searchKey.formDate.Date;
                DateTime searchKeyToDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;
                Supplier supplier = await supplierRepository.GetAsync(personId);
                if (supplier != null)
                {
                    List<CustomerStatement> statements = new List<CustomerStatement>();

                    List<InventoryPurchase> inventoryPurchases = await inventoryPurchaseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.PurchaseDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.SupplierId == personId);

                    List<PurchaseReturn> purchaseReturns = await purchaseReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.ReturnDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.SupplierId == personId);

                    List<InventoryPayment> payments = await paymentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.PaymentDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.SupplierId == personId);

                    foreach (InventoryPurchase inventoryPurchase in inventoryPurchases)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = inventoryPurchase.Id,
                            TransactionId = inventoryPurchase.InventoryPurchaseNo,
                            Date = inventoryPurchase.PurchaseDate,
                            DateString = Formater.FormatDateddMMyyyy(inventoryPurchase.PurchaseDate),
                            Paid = inventoryPurchase.TotalAmount,
                            Description = $"Paid to.. as purchase ({inventoryPurchase.Note})",
                            //Description = "Paid to.. as purchase" + $" ({inventoryPurchase.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(inventoryPurchase.Status),
                            Type = (byte)SupplierLedgerDataType.Purchase
                        };
                        statements.Add(statement);
                    }
                    foreach (PurchaseReturn purchaseReturn in purchaseReturns)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = purchaseReturn.Id,
                            TransactionId = purchaseReturn.PurchaseReturnNo,
                            Date = purchaseReturn.ReturnDate,
                            DateString = Formater.FormatDateddMMyyyy(purchaseReturn.ReturnDate),
                            Received = purchaseReturn.TotalAmount,
                            Description = "Received from .. as purchae return" + $" ({purchaseReturn.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(purchaseReturn.Status),
                            Type = (byte)SupplierLedgerDataType.PurchaeReturn
                        };
                        statements.Add(statement);
                        if (purchaseReturn.ReceivedAmount > 0)
                        {
                            CustomerStatement statement1 = new CustomerStatement
                            {
                                Id = purchaseReturn.Id,
                                TransactionId = purchaseReturn.PurchaseReturnNo,
                                Date = purchaseReturn.ReturnDate,
                                DateString = Formater.FormatDateddMMyyyy(purchaseReturn.ReturnDate),
                                Paid = purchaseReturn.ReceivedAmount != null ? (decimal)purchaseReturn.ReceivedAmount : 0,
                                Description = "Paid to .. as purchae return" + $" ({purchaseReturn.Note})",
                                Status = Formater.GetEnumValueDescription<Status>(purchaseReturn.Status),
                                Type = (byte)SupplierLedgerDataType.PurchaeReturn
                            };
                            statements.Add(statement1);
                        }
                    }
                    foreach (InventoryPayment payment in payments)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = payment.Id,
                            TransactionId = payment.InventoryPaymentNo,
                            Date = payment.PaymentDate,
                            DateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
                            Received = payment.Amount,
                            Description = "Received from ... as payment" + $" ({payment.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(payment.Status),
                            Type = (byte)SupplierLedgerDataType.Payment
                        };
                        statements.Add(statement);
                    }
                    var returnableData = statements.Where(x => x.Date.Date.AddDays(1) > searchKeyFromDate
                    && x.Date.Date <= searchKey.toDate).ToList();
                    var previousData = statements.Where(x => x.Date.Date < searchKeyFromDate)
                        .OrderBy(x => x.Date).ToList();
                    if (previousData.Count > 0)
                    {
                        decimal previousPaidTotal = previousData.Sum(x => x.Paid);
                        decimal previousReceivedTotal = previousData.Sum(x => x.Received);

                        CustomerStatement previousRecord = new CustomerStatement();
                        previousRecord.Description = "B/F";
                        previousRecord.TransactionId = "N/A";
                        previousRecord.DateString = Formater.FormatDateddMMyyyy(searchKeyFromDate.AddDays(-1));
                        previousRecord.HasPreviousRecord = true;
                        previousRecord.Date = previousData.LastOrDefault().Date.AddDays(-1);
                        if (previousPaidTotal > previousReceivedTotal)
                        {
                            previousRecord.Paid = previousPaidTotal - previousReceivedTotal;
                            previousRecord.Balance = 0;
                        }
                        else
                        {
                            previousRecord.Received = previousReceivedTotal - previousPaidTotal;
                            previousRecord.Balance = previousReceivedTotal - previousPaidTotal;
                        }
                        returnableData.Add(previousRecord);
                    }
                    List<CustomerStatement> result = new List<CustomerStatement>();
                    returnableData = returnableData.OrderBy(x => x.Date).ToList();
                    if (returnableData.Count > 0)
                    {
                        foreach (var item in RunningTotalForSupplier(returnableData))
                        {
                            result.Add(item);
                        }
                    }
                    CustomerStatement totalRecord = new CustomerStatement()
                    {
                        Description = "Total",
                        Balance = result.Sum(x => x.Paid) - result.Sum(x => x.Received),
                        Received = result.Sum(x => x.Received),
                        Paid = result.Sum(x => x.Paid),
                        TransactionId = ""
                    };
                    result.Add(totalRecord);
                    SupplierStatementViewModel supplierStatementViewModel = new SupplierStatementViewModel()
                    {
                        SupplierNo = supplier.SupplierNo,
                        BusinessName = supplier.BusinessName,
                        Email = supplier.Email,
                        ContactNumber = supplier.ContactNumber,
                        Address = supplier.Address,
                        TradeLienceNo = supplier.TradeLienceNo,
                        ContactPersonName = supplier.ContactPersonName,
                        SupplierStatement = result
                    };
                    response.ResponseObj = supplierStatementViewModel;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! Your are not a user...";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Get Supplier Ledger! Please try again...";
            }
            return response;
        }
        public IEnumerable<CustomerStatement> RunningTotal(List<CustomerStatement>
            supplierLedgerViewModels)
        {
            decimal runningTotal = 0;
            foreach (var supplierLedgerViewModel in supplierLedgerViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((supplierLedgerViewModel.Received - supplierLedgerViewModel.Paid));
                supplierLedgerViewModel.Balance = runningTotal;
                yield return supplierLedgerViewModel;
            }
        }
        public IEnumerable<CustomerStatement> RunningTotalForSupplier(List<CustomerStatement>
            supplierLedgerViewModels)
        {
            decimal runningTotal = 0;
            foreach (var supplierLedgerViewModel in supplierLedgerViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((supplierLedgerViewModel.Paid - supplierLedgerViewModel.Received));
                supplierLedgerViewModel.Balance = runningTotal;
                yield return supplierLedgerViewModel;
            }
        }
    }
}
