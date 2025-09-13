using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Inventory.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Inventory.BLL
{
    public class InventorySalesBLL
    {
        private readonly IRepository<InventorySales> inventorySalesRepository;
        private readonly IRepository<InventoryCollection> inventoryCollectionRepository;
        private readonly IRepository<SalesItem> salesItemRepository;
        private readonly IRepository<InventoryCustomer> inventoryCustomerRepository;
        private readonly IRepository<Vendor> vendorRepository;
        private readonly IRepository<InventoryProductItem> inventoryProductItemRepository;
        private readonly IRepository<Warehouse> warhouseRepository;

        public InventorySalesBLL(IRepository<InventorySales> inventorySalesRepository,
            IRepository<InventoryCollection> inventoryCollectionRepository, IRepository<SalesItem> salesItemRepository,
            IRepository<InventoryCustomer> inventoryCustomerRepository, IRepository<Vendor> vendorRepository,
            IRepository<InventoryProductItem> inventoryProductItemRepository, IRepository<Warehouse> warhouseRepository)
        {
            this.inventorySalesRepository = inventorySalesRepository;
            this.inventoryCollectionRepository = inventoryCollectionRepository;
            this.salesItemRepository = salesItemRepository;
            this.inventoryCustomerRepository = inventoryCustomerRepository;
            this.vendorRepository = vendorRepository;
            this.inventoryProductItemRepository = inventoryProductItemRepository;
            this.warhouseRepository = warhouseRepository;
        }
        public async Task<ResponseMessage> AddInventorySales(InventorySalesViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventorySales>(await inventorySalesRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);

                InventorySales inventorySales = new InventorySales
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    InventorySalesNo = codeAndId.No,
                    CampusId = token.CampusID,
                    SalesDate = AppHelper.GetDateWithTimeSpan(model.SalesDate),
                    OthersCost = model.OthersCost,
                    GrandTotal = model.GrandTotal,
                    WarehouseId = model.WarehouseId,
                    CustomerId = model.CustomerId,
                    CustomerTypeId = model.CustomerTypeId,
                    ItemTotal = model.ItemTotal,
                    ItemQty = model.ItemQty,
                    LaborCost = model.LaborCost,
                    VATAmount = model.VATAmount,
                    TransportCost = model.TransportCost,
                    TotalBill = model.TotalBill,
                    DiscountAmount = model.DiscountAmount,
                    Note = model.Note,
                    Status = (byte)SalesStatus.Drafted,
                    SalesModeId = model.ReceivedAmount == null ? (byte)SalesMode.Due :
                        model.ReceivedAmount == model.TotalBill ? (byte)SalesMode.Paid : (byte)SalesMode.Partial,
                    Instrument = model.Instrument
                };
                (inventorySales, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventorySales>("Create", inventorySales, token);

                using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    InventorySales result1 = await inventorySalesRepository.AddAsync(inventorySales);
                    List<SalesItem> salesItems = new List<SalesItem>();
                    long itemid = await IdGenerator.GenerateChildClassIdAsync<SalesItem>(await salesItemRepository.GetAsync());
                    long i = 1;
                    foreach (var item in model.SalesItems)
                    {
                        SalesItem salesItem = new SalesItem
                        {
                            Id = itemid + i,
                            ProductId = item.ProductId,
                            ProductItemId = (long)item.Id,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            SalesId = result1.Id,
                            VatAmount = item.VatAmount,
                            AdditionalCost = item.AdditionalCost,
                            TotalPrice = (item.Qty * item.Rate) + (decimal)(item.VatAmount != null ? item.VatAmount : 0)
                                + (decimal)(item.AdditionalCost != null ? item.AdditionalCost : 0)
                        };
                        salesItems.Add(salesItem);
                        i++;
                    };
                    List<SalesItem> result2 = await salesItemRepository.AddRangeAsync(salesItems);
                    if (model.ReceivedAmount > 0)
                    {
                        CodeAndId codeAndId1 = await IdGenerator.GenerateBaseClassIdAsync<InventoryCollection>
                            (await inventoryCollectionRepository.GetAsync(),
                        result1.CampusId, result1.InstituteId, accessToken);
                        InventoryCollection collection = new InventoryCollection()
                        {
                            Id = codeAndId1.Id + 1,
                            InstituteId = token.InstituteID,
                            CampusId = token.CampusID,
                            InventoryCollectionNo = codeAndId1.No,
                            CollectionDate = AppHelper.GetDateWithTimeSpan(model.SalesDate),
                            CollectionModeId = (byte)model.CollectionModeId,
                            CustomerTypeId = model.CustomerTypeId,
                            Instrument = model.Instrument,
                            CustomerId = model.CustomerId,
                            Amount = (decimal)model.ReceivedAmount,
                            Note = "InventoryCollection from sales with id: " + result1.InventorySalesNo,
                            Status = (byte)CollectionStatus.Approved
                        };
                        (collection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Create", collection, token);
                        (collection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Request", collection, token);
                        (collection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Approve", collection, token);
                        InventoryCollection result3 = await inventoryCollectionRepository.AddAsync(collection);
                    }
                    if (model.VATAmount > 0)
                    {
                        List<ItemWiseVATViewModel> vatItemDetails = new List<ItemWiseVATViewModel>();
                        foreach (var item in model.SalesItems)
                        {
                            ItemWiseVATViewModel itemWiseVATViewModel = new ItemWiseVATViewModel()
                            {
                                ItemId = (long)item.Id,
                                Amount = (decimal)item.VatAmount
                            };
                            vatItemDetails.Add(itemWiseVATViewModel);
                        }
                        //CodeAndId codeAndId2 = await IdGenerator.GenerateBaseClassIdAsync<VATCollection>(await vatCollectionRepository.GetAsync(),
                        //result1.CampusId, result1.InstituteId, accessToken);
                        //VATCollection vATCollection = new VATCollection()
                        //{
                        //    Id = codeAndId2.Id +1,
                        //    InstituteId = token.InstituteID,
                        //    CampusId = token.CampusID,
                        //    VATCollectionNo = codeAndId2.No,
                        //    SalesId = result1.Id,
                        //    Amount = (decimal)model.VATAmount,
                        //    Status = (byte)Status.Active,
                        //    SaleItem = JsonConvert.SerializeObject(vatItemDetails)
                        //};
                        //(vATCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<VATCollection>("Create", vATCollection, token);
                        //VATCollection result4 = await vatCollectionRepository.AddAsync(vATCollection);
                    }
                    scope.Complete();
                    if (result1 != null)
                    {
                        response.ResponseObj = model;
                        response.Message = "Class Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                //DiscountAmount discount = new DiscountAmount()
                //{
                //    OrganizationId = token.OrganizationId,
                //    ShopId = token.ShopId,
                //    Amount = discountAmount,
                //    Status = (byte)Status.Active
                //};
                //Transportation transportation = new Transportation()
                //{
                //    OrganizationId = token.OrganizationId,
                //    ShopId = token.ShopId,
                //    TansportationNo = DateTime.Now.ToString("ddMMyyhhmmssmmm"),
                //    PurchaseId = model.PurchaseId,
                //    Status = (byte)Status.Active
                //};
                //LaborCost laborCost = new LaborCost()
                //{
                //    OrganizationId = token.OrganizationId,
                //    ShopId = token.ShopId,
                //    LaborCostNo = DateTime.Now.ToString("ddMMyyhhmmssmmm"),
                //    LaborCostAmount = (decimal)model.LaborCost,
                //    PurchaseId = model.PurchaseId,
                //    Status = (byte)Status.Active
                //};

                //WarehouseManagement warehouseManagement = new WarehouseManagement()
                //{
                //    OrganizationId = token.OrganizationId,
                //    ShopId = token.ShopId,
                //    WarehouseId = (int)model.WarehouseId,
                //    //PurchaseId = model.PurchaseId,
                //    //PurchaseItemId = model.PurchaseItemId,
                //    Status = (byte)Status.Active
                //};
                //AddSalesModel addSaleModel = new AddSalesModel()
                //{
                //    Sales = sale,
                //    SalesItems = salesItems,
                //    Transportation = transportation,
                //    LaborCost = laborCost,
                //    VATCollection = vATCollection,
                //    Discount = discount,
                //    WarehouseManagement = warehouseManagement
                //};
                //AddSalesModel result = await transactionDAL.AddSalesAsync(addSaleModel);
                //if (result != null)
                //{
                //    return assignDataToAddSalesViewModel(addSaleModel);
                //}

                InventorySales result = await inventorySalesRepository.AddAsync(inventorySales);
                if (result != null)
                {
                    response.Message = "Inventory Sales created successfull.";
                    response.ResponseObj = result;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Inventory Sales! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventorySales(InventorySalesViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                InventorySales inventorySales = await inventorySalesRepository.GetAsync(model.Id);
                InventorySales oldInventorySales = HistoryDetector.CloneObject<InventorySales>(inventorySales);
                InventoryCollection inventoryCollection = null;
                if (inventorySales != null)
                {
                    InventorySales result = null;
                    inventorySales.Status = model.Status > 0 ? (byte)model.Status : inventorySales.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (inventorySales, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                            <InventorySales>(model.ActionName, inventorySales, token);
                        result = await inventorySalesRepository.UpdateAsync(inventorySales);
                    }
                    else
                    {
                        if (model.Status == (byte)SalesStatus.Orderd)
                        {
                            InstruementViewModel instruement = JsonConvert.DeserializeObject<InstruementViewModel>(inventorySales.Instrument);

                            CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryCollection>
                                (await inventoryCollectionRepository.GetAsync(), inventorySales.CampusId, inventorySales.InstituteId, accessToken);

                            inventoryCollection = new InventoryCollection
                            {
                                Id = codeAndId.Id + 1,
                                InventoryCollectionNo = codeAndId.No,
                                Amount = inventorySales.TotalBill,
                                CampusId = inventorySales.CampusId,
                                InstituteId = inventorySales.InstituteId,
                                Instrument = inventorySales.Instrument,
                                CollectionDate = inventorySales.SalesDate,
                                CollectionModeId = instruement.PaymentMode,
                                CustomerId = inventorySales.CustomerId,
                                CustomerTypeId = inventorySales.CustomerTypeId,
                                Status = instruement.PaymentMode == (byte)PaymentMode.Cash ? (byte)TransferStatus.Approved
                                    : (byte)TransferStatus.Saved,
                                Note = "Comes from sales with id-" + inventorySales.InventorySalesNo
                            };
                            (inventoryCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCollection>("Create", inventoryCollection, token);
                        }
                        else
                        {
                            inventorySales.LaborCost = model.LaborCost;
                            inventorySales.Note = model.Note;
                            inventorySales.TotalBill = model.TotalBill;
                            inventorySales.CustomerId = model.CustomerId;
                            inventorySales.CustomerTypeId = model.CustomerTypeId;
                            inventorySales.DiscountAmount = model.DiscountAmount;
                            inventorySales.SalesDate = model.SalesDate;
                            inventorySales.TransportCost = model.TransportCost;
                            inventorySales.GrandTotal = model.GrandTotal;
                            inventorySales.VATAmount = model.VATAmount;
                            inventorySales.WarehouseId = model.WarehouseId;
                            inventorySales.Instrument = model.Instrument;
                        }
                    }
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        bool isChanges = false;
                        if (model.Status == (byte)SalesStatus.Orderd && inventoryCollection != null)
                        {
                            await inventoryCollectionRepository.AddAsync(inventoryCollection);
                        }
                        HistoryDetector.ObjectChangeDetector<InventorySales>(oldInventorySales, inventorySales, token, out isChanges);
                        if (isChanges)
                        {
                            result = await inventorySalesRepository.UpdateAsync(inventorySales);
                        }
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = AppHelper.GetResponseMessage<InventoryPurchase>(model.ActionName);
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        transaction.Complete();
                    };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not fount any inventory sales";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Inventory Sales! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventorySales(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventorySales inventorySales = await inventorySalesRepository.GetAsync(id);
                    if (inventorySales != null && DataController.IsReturnable(inventorySales, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventorySales;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventorySales> inventorySales = await DataController.GetDataList<InventorySales>(token);
                    if (inventorySales.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventorySales;
                    }
                    else
                    {
                        response.Message = "Not found any Inventory Sales";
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
        public async Task<ResponseMessage> DeleteSales(RequestMessage requestMessage,
            UserAuthorization token, ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                InventorySales inventorySales = await inventorySalesRepository.GetAsync(id);
                if (inventorySales != null && DataController.IsReturnable(inventorySales, token))
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InventorySales result = await inventorySalesRepository.DeleteAsync(inventorySales);
                        List<SalesItem> result2 = await salesItemRepository.FilterListAsync(x => x.SalesId == result.Id);
                        await salesItemRepository.DeleteRangeAsync(result2);
                        transaction.Complete();
                        if (result != null && result2 != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Inventory Sales deleted successfull.";
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Delete Inventory Sales! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetDetails(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (id > 0)
                {
                    InventorySales inventorySales = await inventorySalesRepository.GetAsync(id);
                    SalesDetailsViewModel salesDetailsViewModel = new SalesDetailsViewModel
                    {
                        Id = inventorySales.Id,
                        InventorySalesNo = inventorySales.InventorySalesNo,
                        DateString = Formater.FormatDateddMMyyyy(inventorySales.SalesDate),
                        CustomerName = inventorySales.CustomerTypeId == (byte)CustomerType.Customer ?
                            inventoryCustomerRepository.Get(inventorySales.CustomerId).Name :
                            vendorRepository.Get(inventorySales.CustomerId).Name,
                        DiscountAmount = inventorySales.DiscountAmount,
                        GrandTotal = inventorySales.GrandTotal,
                        ItemQty = inventorySales.ItemQty,
                        ItemTotal = inventorySales.ItemTotal,
                        TransportCost = inventorySales.TransportCost,
                        LaborCost = inventorySales.LaborCost,
                        OthersCost = inventorySales.OthersCost,
                        Note = inventorySales.Note,
                        VATAmount = inventorySales.VATAmount,
                        WarehouseName = inventorySales.WarehouseId > 0 ? warhouseRepository.Get(inventorySales.WarehouseId).Name : null,
                        TotalBill = inventorySales.TotalBill,
                        CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(inventorySales.CustomerTypeId),
                        SalesModeName = Formater.GetEnumValueDescription<SalesMode>(inventorySales.SalesModeId),
                        Status = inventorySales.Status,
                        StatusName = Formater.GetEnumValueDescription<SalesStatus>(inventorySales.Status),
                        ActionHistory = await HistoryDetector.GetHistory(inventorySales.ActionHistory, accessToken)
                    };
                    List<SalesItem> salesItems = await salesItemRepository.FilterListAsync(x => x.SalesId == inventorySales.Id);
                    List<SalesItemViewModel> salesItemViewModels = new List<SalesItemViewModel>();
                    foreach (SalesItem item in salesItems)
                    {
                        SalesItemViewModel salesItemViewModel = new SalesItemViewModel()
                        {
                            ItemName = inventoryProductItemRepository.Get(item.ProductItemId).ItemName,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            VatAmount = item.VatAmount,
                            AdditionalCost = item.AdditionalCost,
                            TotalPrice = item.TotalPrice
                        };
                        salesItemViewModels.Add(salesItemViewModel);
                    }
                    salesDetailsViewModel.SalesItems = salesItemViewModels;

                    response.ResponseObj = salesDetailsViewModel;
                }
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, UserAuthorization token, ResponseMessage response)
        {
            try
            {
                (List<InventorySales> inventorySales, long count) = await TableDataProvider.GetTableData2<InventorySales>(request.Content, token);
                List<InventorySalesTableViewModel> inventorySalesTableViewModels = new List<InventorySalesTableViewModel>();
                if (inventorySales.Count > 0)
                {
                    foreach (InventorySales sale in inventorySales)
                    {
                        InventorySalesTableViewModel inventorySalesTableViewModel = new InventorySalesTableViewModel
                        {
                            Id = sale.Id,
                            InventorySalesNo = sale.InventorySalesNo,
                            SalesDateString = Formater.FormatDateddMMyyyy(sale.SalesDate),
                            SalesDate = sale.SalesDate,
                            Total = sale.TotalBill,
                            CustomerName = sale.CustomerTypeId == (byte)CustomerType.Customer ? inventoryCustomerRepository.Get(sale.CustomerId).Name :
                                vendorRepository.Get(sale.CustomerId).Name,
                            CreatedBy = sale.ObjActionHistory.CreatedBy,
                            Status = sale.Status,
                            StatusName = Formater.GetEnumValueDescription<SalesStatus>(sale.Status),
                            Actions = HistoryDetector.GetActionPerformer(sale.ActionHistory),
                            TotalBill = sale.TotalBill,
                            CustomerTypeId = sale.CustomerTypeId,
                            SalesModeId = sale.SalesModeId,
                            CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(sale.CustomerTypeId),
                            SalesModeName = Formater.GetEnumValueDescription<SalesMode>(sale.SalesModeId)
                        };
                        inventorySalesTableViewModels.Add(inventorySalesTableViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = inventorySalesTableViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<SalesStatus, InventorySales>(request.Content, "Status", token),
                    salesModeVal = TableDataProvider.GetAllStatusWithValue<SalesMode, InventorySales>(request.Content, "SalesModeId", token),
                    cusTypeVal = TableDataProvider.GetAllStatusWithValue<CustomerType, InventorySales>(request.Content, "CustomerTypeId", token)
                };
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<string> GetCustomerName(byte customerType, long customerId, string accessToken)
        {
            if (customerType == (byte)InventoryCustormerType.Employee)
            {
                Employee employee = await ApiHelper.ApiPostAsync<Employee>(customerId.ToString(), "Employee/search", accessToken);
                return employee.EmployeeName;
            }
            else if (customerType == (byte)InventoryCustormerType.Student)
            {
                Student student = await ApiHelper.ApiPostAsync<Student>(customerId.ToString(), "Student/search", accessToken);
                return student.StudentName;
            }
            return null;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                InventorySales inventorySales = null;
                List<ValueAndId> valueAndIds = new List<ValueAndId>();
                if (id > 0)
                {
                    inventorySales = await inventorySalesRepository.GetAsync(id);
                    if (inventorySales.CustomerTypeId != (byte)InventoryCustormerType.External)
                        valueAndIds = await GetValueAndIds(inventorySales.CustomerTypeId, token, accessToken);
                }
                List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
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
                List<Warehouse> warehouses = await DataController.GetDataList<Warehouse>(token);
                IEnumerable<InventoryProductItem> productItems = await DataController.GetDataList<InventoryProductItem>(token);
                //List<InventoryProductItemDetailsViewModel> productItemDetailsViewModels = new List<InventoryProductItemDetailsViewModel>();
                //foreach (InventoryProductItem productItem in productItems)
                //{
                //    //productItemDetailsViewModels.Add(await productItemBLL.GetTableData(productItem));
                //}
                //ResponseMessage res = await productItemBLL.GetTableData(requestObject, token, response);
                response.ResponseObj = new
                {
                    warehouses,
                    updateData = inventorySales,
                    //productItems = productItemDetailsViewModels,
                    valueAndIds,
                    bankAccounts,
                    mobileBankingAccounts = mobileBankingAccountDetailsViewModels
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchCustomer(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                byte type = JsonConvert.DeserializeObject<byte>(requestObject.Content);

                response.ResponseObj = await GetValueAndIds(type, token, accessToken);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<List<ValueAndId>> GetValueAndIds(byte customerType, UserAuthorization token, string accessToken)
        {
            List<ValueAndId> valueAndIds = new List<ValueAndId>();
            if (customerType == (byte)InventoryCustormerType.Employee)
            {
                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                valueAndIds.AddRange(employees.Where(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved).Select(x => new ValueAndId { Id = x.Id, Name = x.EmployeeName }));
            }
            else
            {
                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                valueAndIds.AddRange(students.Where(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.Status == (byte)StudentStatus.Student).Select(x => new ValueAndId { Id = x.Id, Name = x.StudentName }));
            }
            return valueAndIds;
        }
    }
}
