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
    public class InventoryPurchasesBLL
    {
        private readonly IRepository<InventoryPurchase> inventoryPurchaseRepository;
        private readonly IRepository<Supplier> supplierRepository;
        private readonly IRepository<Warehouse> warehouseRepository;
        private readonly InventoryProductItemBLL productItemBLL;
        private readonly IRepository<InventoryPayment> inventoryPaymentRepository;
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<InventoryProductItem> inventoryProductItemRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly IRepository<UnitConversion> unitConversionRepository;

        public InventoryPurchasesBLL(IRepository<InventoryPurchase> inventoryPurchaseRepository,
            InventoryProductItemBLL productItemBLL, IRepository<InventoryPayment> inventoryPaymentRepository,
            IRepository<PurchaseItem> purchaseItemRepository, IRepository<InventoryProductItem> inventoryProductItemRepository,
            IRepository<Unit> unitRepository, IRepository<UnitConversion> unitConversionRepository, IRepository<Supplier> supplierRepository,
            IRepository<Warehouse> warehouseRepository)
        {
            this.inventoryPurchaseRepository = inventoryPurchaseRepository;
            this.supplierRepository = supplierRepository;
            this.warehouseRepository = warehouseRepository;
            this.productItemBLL = productItemBLL;
            this.inventoryPaymentRepository = inventoryPaymentRepository;
            this.purchaseItemRepository = purchaseItemRepository;
            this.inventoryProductItemRepository = inventoryProductItemRepository;
            this.unitRepository = unitRepository;
            this.unitConversionRepository = unitConversionRepository;
        }
        public async Task<ResponseMessage> AddPurchase(InventoryPurchaseViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryPurchase>(
                    await inventoryPurchaseRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryPurchase purchase = new InventoryPurchase
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    SupplierId = model.SupplierId,
                    InventoryPurchaseNo = codeAndId.No,
                    PurchaseDate = AppHelper.GetDateWithTimeSpan(model.PurchaseDate),
                    LaborCost = model.LaborCost != null ? model.LaborCost : 0,
                    OthersCost = model.OthersCost != null ? model.OthersCost : 0,
                    TransportCost = model.TransportCost != null ? model.TransportCost : 0,
                    VATAmount = model.VATAmount != null ? model.VATAmount : 0,
                    WarehouseId = model.WarehouseId,
                    TotalAmount = model.TotalAmount,
                    DiscountAmount = model.DiscountAmount,
                    GrandTotal = model.GrandTotal,
                    PurchaseModeId = model.PaidAmount == null ? (byte)SalesMode.Due :
                        model.PaidAmount == model.TotalAmount ? (byte)SalesMode.Paid : (byte)SalesMode.Partial,
                    ItemQty = model.ItemQty,
                    ItemTotal = model.ItemTotal,
                    Note = model.Note,
                    Status = (byte)PurchaseStatus.Saved
                };
                (purchase, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPurchase>("Create", purchase, token);
                using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    InventoryPurchase result = await inventoryPurchaseRepository.AddAsync(purchase);
                    List<PurchaseItem> purchaseItems = new List<PurchaseItem>();
                    long itemId = await IdGenerator.GenerateChildClassIdAsync<PurchaseItem>(await purchaseItemRepository.GetAsync());
                    long i = 1;
                    foreach (var item in model.PurchasedItems)
                    {
                        PurchaseItem purchaseItem = new PurchaseItem()
                        {
                            Id = itemId + i,
                            PurchaseId = result.Id,
                            ProductId = item.ProductId,
                            ProductItemId = item.Id,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            VatAmount = item.VatAmount,
                            TotalPrice = (item.Qty * item.Rate) + (decimal)(item.VatAmount != null ? item.VatAmount : 0)
                                + (decimal)(item.AdditionalCost != null ? item.AdditionalCost : 0),
                            AdditionalCost = item.AdditionalCost
                        };
                        purchaseItems.Add(purchaseItem);
                        i++;
                    }
                    List<PurchaseItem> result1 = await purchaseItemRepository.AddRangeAsync(purchaseItems);
                    if (model.PaidAmount > 0)
                    {
                        CodeAndId codeAndId1 = await IdGenerator.GenerateBaseClassIdAsync<InventoryPayment>(
                        await inventoryPaymentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                        token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                        InventoryPayment payment = new InventoryPayment()
                        {
                            Id = codeAndId1.Id + 1,
                            InstituteId = token.InstituteID,
                            CampusId = token.CampusID,
                            InventoryPaymentNo = codeAndId1.No,
                            PaymentDate = AppHelper.GetDateWithTimeSpan(model.PurchaseDate),
                            PaymentModeId = model.PurchaseModeId,
                            SupplierId = (long)model.SupplierId,
                            Instrument = model.Instrument,
                            Amount = (decimal)model.PaidAmount,
                            Note = "Payment from purchased with id: " + result.InventoryPurchaseNo,
                            Status = (byte)CollectionStatus.Approved
                        };
                        (payment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Create", payment, token);
                        (payment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Request", payment, token);
                        (payment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Approve", payment, token);
                        InventoryPayment result2 = await inventoryPaymentRepository.AddAsync(payment);
                    }
                    transaction.Complete();
                    if (result != null)
                    {
                        response.Message = "Product item purchased successfull.";
                        response.ResponseObj = assignDataToPurchaseViewModel(result);
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to purchase product item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdatePurchase(InventoryPurchaseViewModel model, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                InventoryPurchase inventoryPurchase = await inventoryPurchaseRepository.GetAsync((long)model.Id);
                InventoryPurchase oldInventoryPurchase = HistoryDetector.CloneObject<InventoryPurchase>(inventoryPurchase);
                InventoryPayment inventoryPayment = null;
                if (inventoryPurchase != null)
                {
                    InventoryPurchase result = null;
                    bool isChanges = false;
                    inventoryPurchase.Status = model.Status > 0 ? (byte)model.Status : inventoryPurchase.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (inventoryPurchase, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPurchase>
                            (model.ActionName, inventoryPurchase, token);
                        result = await inventoryPurchaseRepository.UpdateAsync(inventoryPurchase);
                    }
                    else
                    {
                        if (model.Status == (byte)PurchaseStatus.Orderd)
                        {
                            InstruementViewModel instruement = JsonConvert.DeserializeObject<InstruementViewModel>
                                (inventoryPurchase.Instrument);

                            CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryPayment>
                                (await inventoryPaymentRepository.GetAsync(), inventoryPurchase.CampusId, inventoryPurchase.InstituteId, accessToken);

                            inventoryPayment = new InventoryPayment
                            {
                                Id = codeAndId.Id + 1,
                                InventoryPaymentNo = codeAndId.No,
                                //Amount = purchase.BillAmount,
                                CampusId = inventoryPurchase.CampusId,
                                InstituteId = inventoryPurchase.InstituteId,
                                Instrument = inventoryPurchase.Instrument,
                                PaymentDate = inventoryPurchase.PurchaseDate,
                                PaymentModeId = instruement.PaymentMode,
                                SupplierId = (long)inventoryPurchase.SupplierId,
                                Status = instruement.PaymentMode == (byte)PaymentMode.Cash ? (byte)TransferStatus.Approved
                                    : (byte)TransferStatus.Saved,
                                Note = "Comes from purchase with id-" + inventoryPurchase.InventoryPurchaseNo
                            };
                            (inventoryPayment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryPayment>("Create", inventoryPayment, token);
                        }
                        else
                        {
                            inventoryPurchase.TransportCost = model.TransportCost;
                            inventoryPurchase.ItemTotal = model.ItemTotal;
                            inventoryPurchase.OthersCost = model.OthersCost;
                            inventoryPurchase.VATAmount = model.VATAmount;
                            inventoryPurchase.Note = model.Note;
                            inventoryPurchase.SupplierId = model.SupplierId;
                            inventoryPurchase.PurchaseDate = model.PurchaseDate;
                            inventoryPurchase.LaborCost = model.LaborCost;
                            inventoryPurchase.WarehouseId = model.WarehouseId;
                            inventoryPurchase.DiscountAmount = model.DiscountAmount;
                            inventoryPurchase.Instrument = model.Instrument;
                            inventoryPurchase.TotalAmount = model.TotalAmount;
                        }
                    }
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        if (model.Status == (byte)PurchaseStatus.Orderd && inventoryPayment != null)
                        {
                            await inventoryPaymentRepository.AddAsync(inventoryPayment);
                        }
                        HistoryDetector.ObjectChangeDetector<InventoryPurchase>(oldInventoryPurchase, inventoryPurchase, token, out isChanges);
                        if (isChanges)
                        {
                            result = await inventoryPurchaseRepository.UpdateAsync(inventoryPurchase);
                        }
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToPurchaseViewModel(inventoryPurchase);
                            response.Message = AppHelper.GetResponseMessage<InventoryPurchase>(model.ActionName);
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        transaction.Complete();
                    };
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to update purchased item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchProduct(RequestMessage request,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryPurchase inventoryPurchase = await inventoryPurchaseRepository.GetAsync(id);
                    if (inventoryPurchase != null && DataController.IsReturnable(inventoryPurchase, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryPurchase;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryPurchase> inventoryPurchases = await DataController.GetDataList<InventoryPurchase>(token);
                    if (inventoryPurchases.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryPurchases;
                    }
                    else
                    {
                        response.Message = "Not found any product items";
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
        public async Task<ResponseMessage> DeletePurchase(RequestMessage request, UserAuthorization token,
            ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                InventoryPurchase purchase = await inventoryPurchaseRepository.GetAsync(id);
                if (purchase != null && DataController.IsReturnable(purchase, token))
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InventoryPurchase result = await inventoryPurchaseRepository.DeleteAsync(purchase);
                        List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.PurchaseId == result.Id);
                        await purchaseItemRepository.DeleteRangeAsync(purchaseItems);
                        transaction.Complete();
                        if (result != null)
                        {
                            response.Message = "Purchased item deleted successfully.";
                            response.ResponseObj = assignDataToPurchaseViewModel(result);
                        }

                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to delete purchased item! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GetDetails(RequestMessage request, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                InventoryPurchase purchase = await inventoryPurchaseRepository.GetAsync(id);
                if (purchase != null && DataController.IsReturnable(purchase, token))
                {
                    PurchaseTableDataViewModel purchaseDetailsViewModel = new PurchaseTableDataViewModel()
                    {
                        Id = purchase.Id,
                        InventoryPurchaseNo = purchase.InventoryPurchaseNo,
                        TransportCost = purchase.TransportCost,
                        OthersCost = purchase.OthersCost,
                        TotalAmount = purchase.TotalAmount,
                        PurchaseDateString = Formater.FormatDateddMMyyyy((DateTime)purchase.PurchaseDate),
                        SupplierName = supplierRepository.Get(purchase.SupplierId).BusinessName,
                        DiscountAmount = purchase.DiscountAmount,
                        GrandTotal = purchase.GrandTotal,
                        ItemQty = purchase.ItemQty,
                        ItemTotal = purchase.ItemTotal,
                        PurchaseModeName = Formater.GetEnumValueDescription<SalesMode>(purchase.PurchaseModeId),
                        WarehouseId = purchase.WarehouseId,
                        VATAmount = purchase.VATAmount,
                        Note = purchase.Note,
                        LaborCost = purchase.LaborCost,
                        WarehouseName = purchase.WarehouseId > 0 ? warehouseRepository.Get(purchase.WarehouseId).Name : null,
                        ActionHistory = await HistoryDetector.GetHistory(purchase.ActionHistory, accessToken),
                        StatusName = Enum.GetName(typeof(PurchaseStatus), purchase.Status),
                        Status = purchase.Status
                    };
                    List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.PurchaseId == purchase.Id);
                    List<PurchaseItemViewModel> purchaseItemViewModels = new List<PurchaseItemViewModel>();
                    foreach (PurchaseItem item in purchaseItems)
                    {
                        PurchaseItemViewModel purchaseItemViewModel = new PurchaseItemViewModel()
                        {
                            ItemName = inventoryProductItemRepository.Get(item.ProductItemId).ItemName,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            VatAmount = item.VatAmount,
                            AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : null,
                            TotalPrice = item.TotalPrice
                        };
                        purchaseItemViewModels.Add(purchaseItemViewModel);
                    }
                    response.ResponseObj = purchaseDetailsViewModel;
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
                (List<InventoryPurchase> inventoryPurchases, long count) =  await TableDataProvider.GetTableData2<InventoryPurchase>(request.Content, token);
                List<PurchaseTableDataViewModel> purchaseTableDataViewModels = new List<PurchaseTableDataViewModel>();
                foreach (InventoryPurchase inventoryPurchase in inventoryPurchases)
                {
                    PurchaseTableDataViewModel purchaseTableDataViewModel = new PurchaseTableDataViewModel
                    {
                        Id = inventoryPurchase.Id,
                        InventoryPurchaseNo = inventoryPurchase.InventoryPurchaseNo,
                        PurchaseDate = inventoryPurchase.PurchaseDate,
                        PurchaseDateString = Formater.FormatDateddMMyyyy(inventoryPurchase.PurchaseDate),
                        ItemTotal = inventoryPurchase.ItemTotal,
                        SupplierName = supplierRepository.Get(inventoryPurchase.SupplierId).BusinessName,
                        Status = inventoryPurchase.Status,
                        CreatedBy = inventoryPurchase.ObjActionHistory.CreatedBy,
                        StatusName = Formater.GetEnumValueDescription<PurchaseStatus>(inventoryPurchase.Status),
                        Actions = HistoryDetector.GetActionPerformer(inventoryPurchase.ActionHistory),
                        TotalAmount = inventoryPurchase.TotalAmount,
                        PurchaseModeId = inventoryPurchase.PurchaseModeId,
                        PurchaseModeName = Formater.GetEnumValueDescription<SalesMode>(inventoryPurchase.PurchaseModeId),
                    };
                    purchaseTableDataViewModels.Add(purchaseTableDataViewModel);
                }
                response.ResponseObj = new
                {
                    data = purchaseTableDataViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<PurchaseStatus, InventoryPurchase>(request.Content, "Status", token),
                    purchaseModeVal = TableDataProvider.GetAllStatusWithValue<SalesMode, InventoryPurchase>(request.Content, "PurchaseModeId", token),
                    //supplierOptions = TableDataProvider.GetReferenceTableValueAndId<SupplierCompany, InventoryPurchase>(
                    //    request.Content, "SupplierId", "CompanyName", token),
                };
            }
            catch (Exception e)
            {
                response.Message = "Something went wrong! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                InventoryPurchase purchase = null;
                if (id > 0)
                {
                    purchase = await inventoryPurchaseRepository.GetAsync(id);
                }
                List<BankAccount> bankAccounts = await DataController.GetActiveDataListAsync<BankAccount>(token);
                List<MobileBankingAccount> mobileBankingAccounts = await DataController.GetActiveDataListAsync<MobileBankingAccount>(token);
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
                List<Supplier> suppliers = await DataController.GetDataList<Supplier>(token);
                List<Warehouse> warehouses = await DataController.GetDataList<Warehouse>(token);
                IEnumerable<InventoryProductItem> productItems = await DataController.GetDataList<InventoryProductItem>(token);
                List<InventoryProductItemDetailsViewModel> productItemDetailsViewModels = new List<InventoryProductItemDetailsViewModel>();
                foreach (InventoryProductItem productItem in productItems)
                {
                    productItemDetailsViewModels.Add(await productItemBLL.assignDataToProductItemViewModel(productItem));
                }
                response.ResponseObj = new
                {
                    suppliers,
                    warehouses,
                    updateData = purchase,
                    productItems = productItemDetailsViewModels,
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
        public InventoryPurchaseViewModel assignDataToPurchaseViewModel(InventoryPurchase purchase)
        {
            InventoryPurchaseViewModel purchaseViewModel = new InventoryPurchaseViewModel
            {
                Id = purchase.Id,
                InstituteId = purchase.InstituteId,
                CampusId = purchase.CampusId,
                InventoryPurchaseNo = purchase.InventoryPurchaseNo,
                ItemTotal = purchase.ItemTotal,
                PurchaseDate = purchase.PurchaseDate,
                LaborCost = purchase.LaborCost,
                OthersCost = purchase.OthersCost,
                Note = purchase.Note,
                DiscountAmount = purchase.DiscountAmount,
                VATAmount = purchase.VATAmount,
                PurchaseModeId = purchase.PurchaseModeId,
                TotalAmount = purchase.TotalAmount,
                GrandTotal = purchase.GrandTotal,
                ItemQty = purchase.ItemQty,
                Instrument = purchase.Instrument,
                SupplierId = purchase.SupplierId,
                TransportCost = purchase.TransportCost,
                WarehouseId = purchase.WarehouseId,
                ActionHistory = purchase.ActionHistory,
                Status = purchase.Status
            };
            return purchaseViewModel;
        }
        public async Task<InventoryPurchaseViewModel> GetPurchaseUpdateData(InventoryPurchase inventoryPurchase)
        {
            List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.PurchaseId == inventoryPurchase.Id);
            List<PurchaseItemViewModel> purchaseItemViewModels = new List<PurchaseItemViewModel>();
            foreach (PurchaseItem item in purchaseItems)
            {
                InventoryProductItem productItem = await inventoryProductItemRepository.GetAsync(item.ProductItemId);
                PurchaseItemViewModel purchaseItemViewModel = new PurchaseItemViewModel()
                {
                    Id = item.ProductItemId,
                    ItemName = productItem.ItemName,
                    UnitName = unitRepository.Get(productItem.UnitId).Name,
                    UnitId = productItem.UnitId,
                    Qty = item.Qty,
                    Rate = item.Rate,
                    AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : 0,
                    VatAmount = item.VatAmount != null ? item.VatAmount : 0,
                    ProductId = item.ProductId
                };
                List<UnitViewModel> unitViewModels = new List<UnitViewModel>();
                List<UnitConversion> unitConversions = await unitConversionRepository.FilterListAsync(x => x.LeftUnitId == productItem.UnitId);
                foreach (UnitConversion con in unitConversions)
                {
                    UnitViewModel unitVM = new UnitViewModel()
                    {
                        Id = con.RightUnitId,
                        Name = unitRepository.Get(con.RightUnitId).Name
                    };
                    unitViewModels.Add(unitVM);
                }
                purchaseItemViewModel.Units = unitViewModels;
                purchaseItemViewModels.Add(purchaseItemViewModel);
            }
            InventoryPurchaseViewModel purchaseViewModel = new InventoryPurchaseViewModel
            {
                Id = inventoryPurchase.Id,
                PurchaseDate = inventoryPurchase.PurchaseDate,
                DiscountAmount = inventoryPurchase.DiscountAmount,
                GrandTotal = inventoryPurchase.GrandTotal,
                ItemQty = inventoryPurchase.ItemQty,
                ItemTotal = inventoryPurchase.ItemTotal,
                PurchaseModeId = inventoryPurchase.PurchaseModeId,
                Status = inventoryPurchase.Status,
                LaborCost = inventoryPurchase.LaborCost,
                OthersCost = inventoryPurchase.OthersCost,
                Note = inventoryPurchase.Note,
                TotalAmount = inventoryPurchase.TotalAmount,
                VATAmount = inventoryPurchase.VATAmount,
                SupplierId = (long)inventoryPurchase.SupplierId,
                TransportCost = inventoryPurchase.TransportCost,
                WarehouseId = inventoryPurchase.WarehouseId,
                PurchasedItemDetails = purchaseItemViewModels
            };
            return purchaseViewModel;
        }
    }
}
