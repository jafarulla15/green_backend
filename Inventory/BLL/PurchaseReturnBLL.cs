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
    public class PurchaseReturnBLL
    {
        private readonly IRepository<PurchaseReturn> purchaseReturnRepository;
        private readonly IRepository<PurchaseReturnItem> purchaseReturnItemRepository;
        private readonly IRepository<InventoryProductItem> productItemRepository;
        private readonly IRepository<UnitConversion> unitConversionRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly IRepository<Warehouse> warehouseRepository;
        private readonly IRepository<InventoryPurchase> inventoryPurchaseRepository;
        private readonly IRepository<PurchaseItem> purchaseItemRepository;
        private readonly IRepository<Supplier> supRepository;

        public PurchaseReturnBLL(IRepository<PurchaseReturn> purchaseReturnRepository, IRepository<Supplier> supRepository,
            IRepository<InventoryPurchase> inventoryPurchaseRepository, IRepository<PurchaseItem> purchaseItemRepository,
            IRepository<PurchaseReturnItem> purchaseReturnItemRepository, IRepository<InventoryProductItem> productItemRepository,
            IRepository<UnitConversion> unitConversionRepository, IRepository<Unit> unitRepository, IRepository<Warehouse> warehouseRepository)
        {
            this.purchaseReturnRepository = purchaseReturnRepository;
            this.purchaseReturnItemRepository = purchaseReturnItemRepository;
            this.productItemRepository = productItemRepository;
            this.unitConversionRepository = unitConversionRepository;
            this.unitRepository = unitRepository;
            this.warehouseRepository = warehouseRepository;
            this.inventoryPurchaseRepository = inventoryPurchaseRepository;
            this.purchaseItemRepository = purchaseItemRepository;
            this.supRepository = supRepository;
        }
        public async Task<ResponseMessage> CreatePurchaseReturn(PurchaseReturnViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<PurchaseReturn>
                    (await purchaseReturnRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                PurchaseReturn purchaseReturn = new PurchaseReturn
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    PurchaseReturnNo = codeAndId.No,
                    PurchaseId = model.PurchaseId,
                    ReturnDate = model.ReturnDate,
                    SupplierId = model.SupplierId,
                    LaborCost = model.LaborCost != null ? model.LaborCost : 0,
                    OthersCost = model.OthersCost != null ? model.OthersCost : 0,
                    TransportCost = model.TransportCost != null ? model.TransportCost : 0,
                    VATAmount = model.VATAmount != null ? model.VATAmount : 0,
                    WarehouseId = model.WarehouseId,
                    TotalAmount = model.TotalAmount,
                    ReceivedAmount = model.ReceivedAmount,
                    PurchaseReturnModeId = model.ReceivedAmount == null ? (byte)SalesMode.Due :
                        model.ReceivedAmount == model.TotalAmount ? (byte)SalesMode.Paid : (byte)SalesMode.Partial,
                    ItemQty = model.ItemQty,
                    ItemTotal = model.ItemTotal,
                    Note = model.Note,
                    Status = (byte)PurchaseReturnStatus.Requested,
                };
                (purchaseReturn, model.ActionName) = HistoryDetector.DetectChangesOnRowAction("Create", purchaseReturn, token);
                (purchaseReturn, model.ActionName) = HistoryDetector.DetectChangesOnRowAction("Request", purchaseReturn, token);
                using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    PurchaseReturn result = await purchaseReturnRepository.AddAsync(purchaseReturn);
                    List<PurchaseReturnItem> purchaseReturnItems = new List<PurchaseReturnItem>();
                    long returnItemid = await IdGenerator.GenerateChildClassIdAsync<PurchaseReturnItem>(await purchaseReturnItemRepository.GetAsync());
                    long i = 1;
                    foreach (PurchaseReturnItemViewModel item in model.PurchasedReturnItems)
                    {
                        PurchaseReturnItem purchaseItem = new PurchaseReturnItem()
                        {
                            Id = returnItemid + i,
                            PurchaseReturnId = result.Id,
                            ProductItemId = item.ProductItemId,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            VatAmount = item.VatAmount,
                            TotalPrice = (item.Qty * item.Rate) + (item.VatAmount != null ?
                                (decimal)item.VatAmount : 0) + (item.AdditionalCost != null ? (decimal)item.AdditionalCost : 0),
                            AdditionalCost = item.AdditionalCost
                        };
                        purchaseReturnItems.Add(purchaseItem);
                        i++;
                    }
                    List<PurchaseReturnItem> result1 = await purchaseReturnItemRepository.AddRangeAsync(purchaseReturnItems);
                    transaction.Complete();
                    if (result != null)
                    {
                        response.ResponseObj = assignDataToPurchaseReturnViewModel(result);
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdatePurchaseReturn(PurchaseReturnViewModel model, ResponseMessage response,
             UserAuthorization token)
        {
            try
            {
                PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(model.Id);
                PurchaseReturn oldPurchaseReturn = HistoryDetector.CloneObject<PurchaseReturn>(purchaseReturn);
                if (purchaseReturn != null)
                {
                    bool isChanges = false;
                    purchaseReturn.Status = model.Status > 0 ? (byte)model.Status : purchaseReturn.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (purchaseReturn, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<PurchaseReturn>(model.ActionName, purchaseReturn, token);
                    }
                    else
                    {
                        purchaseReturn.ReturnDate = model.ReturnDate;
                        purchaseReturn.SupplierId = model.SupplierId;
                        purchaseReturn.LaborCost = model.LaborCost != null ? model.LaborCost : 0;
                        purchaseReturn.OthersCost = (decimal)model.OthersCost;
                        purchaseReturn.TransportCost = model.TransportCost != null ? model.TransportCost : 0;
                        purchaseReturn.VATAmount = model.VATAmount != null ? model.VATAmount : 0;
                        purchaseReturn.WarehouseId = model.WarehouseId;
                        purchaseReturn.TotalAmount = model.TotalAmount;
                        purchaseReturn.Note = model.Note;

                        HistoryDetector.ObjectChangeDetector<PurchaseReturn>(oldPurchaseReturn, purchaseReturn, token, out isChanges);
                    }
                    if (isChanges == true)
                    {
                        PurchaseReturn result = await purchaseReturnRepository.UpdateAsync(purchaseReturn);
                        if (model.ActionName != null)
                            response.Message = $"Purchase Return {model.ActionName} successfully.";
                        else
                            response.Message = "Purchase Return Update Successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToPurchaseReturnViewModel(result);
                    }
                    else
                    {
                        if (model.ActionName != null)
                            response.Message = $"Purchase Return {model.ActionName} Failed.";
                        else
                            response.Message = "Purchase Return Update Failed.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                    return response;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> DeletePurchaseReturn(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(id);
                    if (purchaseReturn != null && DataController.IsReturnable(purchaseReturn, token))
                    {
                        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            PurchaseReturn result = await purchaseReturnRepository.DeleteAsync(purchaseReturn);
                            List<PurchaseReturnItem> result1 = await purchaseReturnItemRepository.FilterListAsync(x => x.PurchaseReturnId == result.Id);
                            await purchaseReturnItemRepository.DeleteRangeAsync(result1);
                            transaction.Complete();
                            if (result != null)
                            {
                                response.ResponseObj = assignDataToPurchaseReturnViewModel(result);
                                response.Message = "Purchase Return Deleted Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any Purchase Return";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchPurchaseReturn(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(id);
                    if (purchaseReturn != null && DataController.IsReturnable(purchaseReturn, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = purchaseReturn;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<PurchaseReturn> purchaseReturn = await DataController.GetDataList<PurchaseReturn>(token);
                    if (purchaseReturn.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = purchaseReturn;
                    }
                    else
                    {
                        response.Message = "Not found any  Purchase Return";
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
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<PurchaseReturn> purchases, long count) = await TableDataProvider.GetTableData2<PurchaseReturn>(request.Content, token);
                List<PurchaseReturnDetailsViewModel> purchaseDetailsViewModels = new List<PurchaseReturnDetailsViewModel>();
                foreach (PurchaseReturn purchaseReturn in purchases)
                {
                    PurchaseReturnDetailsViewModel purchaseReturnDetailsViewModel = new PurchaseReturnDetailsViewModel
                    {
                        Id = purchaseReturn.Id,
                        PurchaseReturnNo = purchaseReturn.PurchaseReturnNo,
                        ReturnDate = purchaseReturn.ReturnDate,
                        ReturnDateString = Formater.FormatDateddMMyyyy(purchaseReturn.ReturnDate),
                        SupplierId = purchaseReturn.SupplierId,
                        SupplierName = supRepository.Get(purchaseReturn.SupplierId).BusinessName,
                        TotalAmount = purchaseReturn.TotalAmount,
                        PurchaseReturnModeId = purchaseReturn.PurchaseReturnModeId,
                        PurchaseReturnModeName = Formater.GetEnumValueDescription<SalesMode>(purchaseReturn.PurchaseReturnModeId),
                        Status = purchaseReturn.Status,
                        StatusName = Formater.GetEnumValueDescription<PurchaseReturnStatus>(purchaseReturn.Status),
                        Actions = HistoryDetector.GetActionPerformer(purchaseReturn.ActionHistory),
                        CreatedBy = purchaseReturn.ObjActionHistory.CreatedBy
                    };
                    purchaseDetailsViewModels.Add(purchaseReturnDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    data = purchaseDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<PurchaseReturnStatus, PurchaseReturn>(request.Content, "Status", token),
                    purchaseReturnModeVal = TableDataProvider.GetAllStatusWithValue<SalesMode, PurchaseReturn>(request.Content, "PurchaseReturnModeId", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request, ResponseMessage response, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(id);
                    PurchaseReturnDetailsViewModel purchaseReturnDetailsViewModel = new PurchaseReturnDetailsViewModel()
                    {
                        Id = purchaseReturn.Id,
                        PurchaseReturnNo = purchaseReturn.PurchaseReturnNo,
                        ReturnDate = purchaseReturn.ReturnDate,
                        ReturnDateString = Formater.FormatDateddMMyyyy(purchaseReturn.ReturnDate),
                        SupplierId = purchaseReturn.SupplierId,
                        SupplierName = supRepository.Get(purchaseReturn.SupplierId).BusinessName,
                        TotalAmount = purchaseReturn.TotalAmount,
                        PurchaseReturnModeId = purchaseReturn.PurchaseReturnModeId,
                        PurchaseReturnModeName = Formater.GetEnumValueDescription<SalesMode>(purchaseReturn.PurchaseReturnModeId),
                        WarehouseId = purchaseReturn.WarehouseId,
                        TransportCost = purchaseReturn.TransportCost,
                        VATAmount = purchaseReturn.VATAmount,
                        OthersCost = purchaseReturn.OthersCost,
                        LaborCost = purchaseReturn.LaborCost,
                        WarehouseName = purchaseReturn.WarehouseId > 0 ? warehouseRepository.Get(purchaseReturn.WarehouseId).Name : null,
                        Note = purchaseReturn.Note,
                        Status = purchaseReturn.Status,
                        ItemQty = purchaseReturn.ItemQty,
                        ItemTotal = purchaseReturn.ItemTotal,
                        ReceivedAmount = purchaseReturn.ReceivedAmount,
                        StatusName = Formater.GetEnumValueDescription<PurchaseReturnStatus>(purchaseReturn.Status),
                        ActionHistory = await HistoryDetector.GetHistory(purchaseReturn.ActionHistory, accessToken)
                    };
                    List<PurchaseReturnItemViewModel> purchaseReturnItemViewModels = new List<PurchaseReturnItemViewModel>();
                    List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.PurchaseReturnId == id);
                    foreach (PurchaseReturnItem item in purchaseReturnItems)
                    {
                        PurchaseReturnItemViewModel purchaseReturnItemViewModel = new PurchaseReturnItemViewModel()
                        {
                            Id = item.Id,
                            ItemName = productItemRepository.Get(item.ProductItemId).ItemName,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : 0,
                            VatAmount = item.VatAmount != null ? item.VatAmount : 0,
                            TotalPrice = item.TotalPrice,
                        };
                        purchaseReturnItemViewModels.Add(purchaseReturnItemViewModel);
                    }
                    purchaseReturnDetailsViewModel.PurchasedReturnItems = purchaseReturnItemViewModels;
                    response.ResponseObj = purchaseReturnDetailsViewModel;
                }
                else
                {
                    response.Message = "Not found any Purchase Return!";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public PurchaseReturnViewModel assignDataToPurchaseReturnViewModel(PurchaseReturn purchaseReturn)
        {
            PurchaseReturnViewModel purchaseReturnViewModel = new PurchaseReturnViewModel
            {
                Id = purchaseReturn.Id,
                InstituteId = purchaseReturn.InstituteId,
                CampusId = purchaseReturn.CampusId,
                PurchaseReturnNo = purchaseReturn.PurchaseReturnNo,
                ReturnDate = purchaseReturn.ReturnDate,
                LaborCost = purchaseReturn.LaborCost,
                OthersCost = purchaseReturn.OthersCost,
                Note = purchaseReturn.Note,
                TotalAmount = purchaseReturn.TotalAmount,
                VATAmount = purchaseReturn.VATAmount,
                SupplierId = purchaseReturn.SupplierId,
                TransportCost = purchaseReturn.TransportCost,
                WarehouseId = purchaseReturn.WarehouseId,
                Status = purchaseReturn.Status,
                StatusName = Formater.GetEnumValueDescription<PurchaseReturnStatus>(purchaseReturn.Status)
            };
            return purchaseReturnViewModel;
        }
        public async Task<ResponseMessage> GetPurchaseReturnUpdateData(RequestMessage request, ResponseMessage response)
        {
            long purchaseReturnId = JsonConvert.DeserializeObject<long>(request.Content);

            if (purchaseReturnId > 0)
            {
                PurchaseReturn purchaseReturn = await purchaseReturnRepository.GetAsync(purchaseReturnId);
                List<PurchaseReturnItem> purchaseReturnItems = await purchaseReturnItemRepository.FilterListAsync(x => x.PurchaseReturnId == purchaseReturn.Id);
                List<AddSelesItemViewModel> addSelesItemViewModels = new List<AddSelesItemViewModel>();
                foreach (PurchaseReturnItem item in purchaseReturnItems)
                {
                    InventoryProductItem productItem = await productItemRepository.GetAsync(item.ProductItemId);
                    AddSelesItemViewModel addSelesItemViewModel = new AddSelesItemViewModel()
                    {
                        Id = item.Id,
                        ItemName = productItem.ItemName,
                        UnitName = unitRepository.Get(productItem.UnitId).Name,
                        UnitId = productItem.UnitId,
                        Qty = item.Qty,
                        Rate = item.Rate,
                        AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : 0,
                        VATAmount = item.VatAmount != null ? item.VatAmount : 0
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
                    addSelesItemViewModel.Units = unitViewModels;
                    addSelesItemViewModels.Add(addSelesItemViewModel);
                }
                PurchaseReturnViewModel purchaseReturnViewModel = new PurchaseReturnViewModel
                {
                    Id = purchaseReturn.Id,
                    ReturnDate = purchaseReturn.ReturnDate,
                    ItemQty = purchaseReturn.ItemQty,
                    ItemTotal = purchaseReturn.ItemTotal,
                    PurchaseReturnModeId = purchaseReturn.PurchaseReturnModeId,
                    Status = purchaseReturn.Status,
                    LaborCost = purchaseReturn.LaborCost,
                    OthersCost = purchaseReturn.OthersCost,
                    Note = purchaseReturn.Note,
                    TotalAmount = purchaseReturn.TotalAmount,
                    VATAmount = purchaseReturn.VATAmount,
                    SupplierId = purchaseReturn.SupplierId,
                    TransportCost = purchaseReturn.TransportCost,
                    WarehouseId = purchaseReturn.WarehouseId,
                };
                response.ResponseObj = purchaseReturnViewModel;
            }
            return response;
        }
        public async Task<ResponseMessage> GetPurchaseReturnAddData(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long purchaseId = JsonConvert.DeserializeObject<long>(request.Content);
                if (purchaseId > 0)
                {
                    List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    InventoryPurchase inventoryPurchase = await inventoryPurchaseRepository.GetAsync(purchaseId);
                    List<PurchaseItem> purchaseItems = await purchaseItemRepository.FilterListAsync(x => x.PurchaseId == purchaseId);
                    List<PurchaseReturnItemViewModel> purchaseReturnItemViewModels = new List<PurchaseReturnItemViewModel>();
                    foreach (PurchaseItem item in purchaseItems)
                    {
                        InventoryProductItem productItem = await productItemRepository.GetAsync(item.ProductItemId);
                        PurchaseReturnItemViewModel purchaseReturnItemViewModel = new PurchaseReturnItemViewModel()
                        {
                            Id = item.Id,
                            ItemName = productItem.ItemName,
                            ProductItemId = productItem.Id,
                            UnitName = unitRepository.Get(productItem.UnitId).Name,
                            UnitId = productItem.UnitId,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            //AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : 0,
                            VatAmount = item.VatAmount != null ? item.VatAmount : 0,
                            MaxQty = item.Qty
                        };
                        purchaseReturnItemViewModels.Add(purchaseReturnItemViewModel);
                    }
                    PurchaseReturnViewModel purchaseReturnViewModel = new PurchaseReturnViewModel
                    {
                        ItemQty = inventoryPurchase.ItemQty,
                        TotalAmount = inventoryPurchase.TotalAmount,
                        SupplierId = inventoryPurchase.SupplierId,
                        WarehouseId = inventoryPurchase.WarehouseId,
                        PurchasedReturnItems = purchaseReturnItemViewModels,
                    };
                    PurchaseReturnAddDataViewModel purchaseReturnAddDataViewModel = new PurchaseReturnAddDataViewModel
                    {
                        SupplierId = (long)inventoryPurchase.SupplierId,
                        WarehouseId = (long)inventoryPurchase.WarehouseId,
                        SupplierName = supRepository.Get(inventoryPurchase.SupplierId).BusinessName,
                        Warehouses = await warehouseRepository.FilterListAsync(x => x.InstituteId == inventoryPurchase.InstituteId && x.CampusId == inventoryPurchase.CampusId),
                        BankAccounts = bankAccounts,
                        PurchasedReturnItems = purchaseReturnItemViewModels
                    };
                    response.ResponseObj = purchaseReturnAddDataViewModel;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
