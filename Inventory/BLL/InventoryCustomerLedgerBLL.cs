using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryCustomerLedgerBLL
    {
        private readonly IRepository<InventoryCustomer> customerRepository;
        private readonly IRepository<Vendor> vendorRepository;
        private readonly IRepository<InventorySales> inventorySalesRepository;
        private readonly IRepository<InventoryCollection> collectionRepository;
        private readonly IRepository<SalesReturn> salesReturnRepository;

        public InventoryCustomerLedgerBLL(IRepository<InventoryCustomer> customerRepository, IRepository<Vendor> vendorRepository, IRepository<InventorySales> inventorySalesRepository,
            IRepository<InventoryCollection> collectionRepository, IRepository<SalesReturn> salesReturnRepository)
        {
            this.customerRepository = customerRepository;
            this.vendorRepository = vendorRepository;
            this.inventorySalesRepository = inventorySalesRepository;
            this.collectionRepository = collectionRepository;
            this.salesReturnRepository = salesReturnRepository;
        }
        public async Task<ResponseMessage> GetCustomerLedger(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<CustomerLedgerViewModel> customerLedgerViewModels = new List<CustomerLedgerViewModel>();
                List<InventoryCustomer> customers = await customerRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                if (customers.Count > 0)
                {
                    foreach (InventoryCustomer customer in customers)
                    {
                        CustomerLedgerViewModel customerLedgerViewModel = new CustomerLedgerViewModel()
                        {
                            CustomerTypeId = (byte)CustomerType.Customer,
                            CustomerId = customer.Id,
                            CustomerNo = customer.InventoryCustomerNo,
                            Name = customer.Name,
                            Email = customer.Email,
                            Mobile = customer.Mobile,
                            //Address = customer.objAddress.Home,
                            Status = customer.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(customer.Status),
                        };
                        List<InventorySales> sales = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                        && x.Status == (byte)Status.Active && x.CustomerId == customer.Id && x.CustomerTypeId == (byte)CustomerType.Customer);

                        List<SalesReturn> salesReturns = await salesReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.CustomerId == customer.Id && x.CustomerTypeId == (byte)CustomerType.Customer);

                        List<InventoryCollection> collections = await collectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                       && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.CustomerId == customer.Id && x.CustomerTypeId == (byte)CustomerType.Customer);

                        customerLedgerViewModel.Balance = salesReturns.Sum(x => x.TotalBill) + collections.Sum(x => x.Amount) - sales.Sum(x => x.TotalBill) - salesReturns.Sum(x => x.PaidAmount);
                        customerLedgerViewModels.Add(customerLedgerViewModel);
                    }
                }
                List<Vendor> vendors = await vendorRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                if (vendors.Count > 0)
                {
                    foreach (Vendor vendor in vendors)
                    {
                        CustomerLedgerViewModel customerLedgerViewModel = new CustomerLedgerViewModel()
                        {
                            CustomerTypeId = (byte)CustomerType.Vendor,
                            CustomerId = vendor.Id,
                            CustomerNo = vendor.VendorNo,
                            Name = vendor.Name,
                            Email = vendor.Email,
                            Mobile = vendor.MobileNo,
                            Address = vendor.Address,
                            Status = vendor.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(vendor.Status),
                        };
                        List<InventorySales> sales = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                       && x.Status == (byte)Status.Active && x.CustomerId == vendor.Id && x.CustomerTypeId == (byte)CustomerType.Vendor);

                        List<SalesReturn> salesReturns = await salesReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.CustomerId == vendor.Id && x.CustomerTypeId == (byte)CustomerType.Vendor);

                        List<InventoryCollection> collections = await collectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                       && x.CampusId == token.CampusID && x.Status == (byte)Status.Active && x.CustomerId == vendor.Id && x.CustomerTypeId == (byte)CustomerType.Vendor);

                        customerLedgerViewModel.Balance = salesReturns.Sum(x => x.TotalBill) + collections.Sum(x => x.Amount) - sales.Sum(x => x.TotalBill) - salesReturns.Sum(x => x.PaidAmount);
                        customerLedgerViewModels.Add(customerLedgerViewModel);
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! Your are not a customer...";
                }
                response.ResponseObj = customerLedgerViewModels;
            }
            catch (Exception e)
            {
                response.Message = "Failed To et Customer Ledger! Please try again...";
            }
            return response;
        }
        public IEnumerable<CustomerStatement> RunningTotal(List<CustomerStatement>
            customerLedgerViewModels)
        {
            decimal runningTotal = 0;
            foreach (var customerLedgerViewModel in customerLedgerViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((customerLedgerViewModel.Received - customerLedgerViewModel.Paid));
                customerLedgerViewModel.Balance = runningTotal;
                yield return customerLedgerViewModel;
            }
        }
        public async Task<ResponseMessage> GetCustomerStatement(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { customerTypeId = 0, personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime searchKeyFromDate = searchKey.formDate.Date;
                DateTime searchKeyToDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;
                var cusTypeId = (byte)searchKey.customerTypeId;
                InventoryCustomer customer = await customerRepository.GetAsync(personId);
                Vendor vendor = await vendorRepository.GetAsync(personId);

                if ((cusTypeId == (byte)CustomerType.Customer && customer != null) || (cusTypeId == (byte)CustomerType.Vendor && vendor != null))
                {
                    List<CustomerStatement> statements = new List<CustomerStatement>();

                    List<InventorySales> inventorySales = await inventorySalesRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.SalesDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.CustomerId == personId && x.CustomerTypeId == cusTypeId);

                    List<SalesReturn> salesReturns = await salesReturnRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.ReturnDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.CustomerId == personId && x.CustomerTypeId == cusTypeId);

                    List<InventoryCollection> collections = await collectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.CollectionDate.Date <= searchKeyToDate && (x.Status == (byte)Status.Active)
                    && x.CustomerId == personId && x.CustomerTypeId == cusTypeId);

                    foreach (InventorySales inventorySale in inventorySales)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = inventorySale.Id,
                            TransactionId = inventorySale.InventorySalesNo,
                            Date = inventorySale.SalesDate,
                            DateString = Formater.FormatDateddMMyyyy(inventorySale.SalesDate),
                            Received = inventorySale.TotalBill,
                            Description = $"Received from .. as sales ({inventorySale.Note})",
                            //Description = "Received from .. as sales" + $" ({inventorySale.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(inventorySale.Status),
                            Type = (byte)SupplierLedgerDataType.Purchase
                        };
                        statements.Add(statement);
                    }
                    foreach (SalesReturn salesReturn in salesReturns)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = salesReturn.Id,
                            TransactionId = salesReturn.SalesReturnNo,
                            Date = salesReturn.ReturnDate,
                            DateString = Formater.FormatDateddMMyyyy(salesReturn.ReturnDate),
                            Paid = salesReturn.TotalBill,
                            Description = $"Paid to... as sales return ({salesReturn.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(salesReturn.Status),
                            Type = (byte)SupplierLedgerDataType.PurchaeReturn
                        };
                        statements.Add(statement);
                        if (salesReturn.PaidAmount > 0)
                        {
                            CustomerStatement statement1 = new CustomerStatement
                            {
                                Id = salesReturn.Id,
                                TransactionId = salesReturn.SalesReturnNo,
                                Date = salesReturn.ReturnDate,
                                DateString = Formater.FormatDateddMMyyyy(salesReturn.ReturnDate),
                                Received = salesReturn.PaidAmount != null ? (decimal)salesReturn.PaidAmount : 0,
                                Description = $"Received from .. as sales return ({salesReturn.Note})",
                                Status = Formater.GetEnumValueDescription<Status>(salesReturn.Status),
                                Type = (byte)SupplierLedgerDataType.PurchaeReturn
                            };
                            statements.Add(statement1);
                        }
                    }
                    foreach (InventoryCollection collection in collections)
                    {
                        CustomerStatement statement = new CustomerStatement
                        {
                            Id = collection.Id,
                            TransactionId = collection.InventoryCollectionNo,
                            Date = collection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(collection.CollectionDate),
                            Paid = collection.Amount,
                            Description = $"Paid to .. as collection ({collection.Note})",
                            Status = Formater.GetEnumValueDescription<Status>(collection.Status),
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
                        //previousRecord.DateString = Formater.FormatDateddMMyyyy(searchKeyFromDate.AddDays(-1));
                        previousRecord.DateString = Formater.FormatDateddMMyyyy(searchKeyFromDate);
                        previousRecord.HasPreviousRecord = true;
                        //previousRecord.Date = previousData.LastOrDefault().Date.AddDays(-1);
                        previousRecord.Date = previousData.LastOrDefault().Date;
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
                        foreach (var item in RunningTotalForCustomer(returnableData))
                        {
                            result.Add(item);
                        }
                    }
                    CustomerStatement totalRecord = new CustomerStatement()
                    {
                        TransactionId = " ",
                        Description = "Total",
                        Balance = result.Sum(x => x.Paid) - result.Sum(x => x.Received),
                        Received = result.Sum(x => x.Received),
                        Paid = result.Sum(x => x.Paid)
                    };
                    result.Add(totalRecord);
                    CustomerStatementViewModel statementViewModel = new CustomerStatementViewModel();
                    if (cusTypeId == (byte)CustomerType.Customer)
                    {
                        statementViewModel.InventoryCustomerNo = customer.InventoryCustomerNo;
                        statementViewModel.Name = customer.Name;
                        statementViewModel.Mobile = customer.Mobile;
                        statementViewModel.Email = customer.Email;
                        statementViewModel.Address = customer.Address;
                        statementViewModel.CustomerStatement = result;
                    }
                    else
                    {
                        statementViewModel.InventoryCustomerNo = vendor.VendorNo;
                        statementViewModel.Name = vendor.Name;
                        statementViewModel.Mobile = vendor.MobileNo;
                        statementViewModel.Email = vendor.Email;
                        statementViewModel.Address = vendor.Address;
                        statementViewModel.CustomerStatement = result;
                    }
                    response.ResponseObj = new { reportData = statementViewModel };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! Your are not a customer...";
                }
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public IEnumerable<CustomerStatement> RunningTotalForCustomer(List<CustomerStatement>
            customerLedgerViewModels)
        {
            decimal runningTotal = 0;
            foreach (var customerLedgerViewModel in customerLedgerViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((customerLedgerViewModel.Paid - customerLedgerViewModel.Received));
                customerLedgerViewModel.Balance = runningTotal;
                yield return customerLedgerViewModel;
            }
        }
    }
}
