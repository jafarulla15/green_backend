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
    public class SalesReturnBLL
    {
        private readonly IRepository<SalesReturn> salesReturnRepository;
        private readonly IRepository<InventoryCustomer> cusRepository;
        private readonly IRepository<SalesItem> salesItemRepository;
        private readonly IRepository<InventorySales> inventorySalesRepository;
        private readonly IRepository<InventoryProductItem> productItemRepository;
        private readonly IRepository<Unit> unitRepository;
        private readonly IRepository<Vendor> vendorRepository;
        private readonly IRepository<SalesReturnItem> salesReturnItemRepository;
        private readonly IRepository<Warehouse> warhouseRepository;

        public SalesReturnBLL(IRepository<SalesReturn> salesReturnRepository, IRepository<InventoryCustomer> cusRepository,
            IRepository<SalesItem> salesItemRepository, IRepository<InventorySales> inventorySalesRepository, IRepository<Unit> unitRepository,
            IRepository<InventoryProductItem> productItemRepository, IRepository<Vendor> vendorRepository,
            IRepository<SalesReturnItem> salesReturnItemRepository, IRepository<Warehouse> warhouseRepository)
        {
            this.salesReturnRepository = salesReturnRepository;
            this.cusRepository = cusRepository;
            this.salesItemRepository = salesItemRepository;
            this.inventorySalesRepository = inventorySalesRepository;
            this.productItemRepository = productItemRepository;
            this.unitRepository = unitRepository;
            this.vendorRepository = vendorRepository;
            this.salesReturnItemRepository = salesReturnItemRepository;
            this.warhouseRepository = warhouseRepository;
        }
        public async Task<ResponseMessage> AddSalesReturn(SalesReturnViewModel model, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SalesReturn>(
                          await salesReturnRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                          token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    SalesReturn salesReturn = new SalesReturn
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        SalesReturnNo = codeAndId.No,
                        CampusId = token.CampusID,
                        ReturnDate = AppHelper.GetDateWithTimeSpan(model.ReturnDate),
                        OthersCost = model.OthersCost,
                        WarehouseId = model.WarehouseId,
                        CustomerId = model.CustomerId,
                        CustomerTypeId = model.CustomerTypeId,
                        ItemTotal = model.ItemTotal,
                        ItemQty = model.ItemQty,
                        LaborCost = model.LaborCost,
                        VATAmount = model.VATAmount,
                        TransportCost = model.TransportCost,
                        TotalBill = model.TotalBill,
                        PaidAmount = model.PaidAmount,
                        SalesId = model.SalesId,
                        Note = model.Note,
                        Status = (byte)SalesReturnStatus.Created,
                        SalesReturnModeId = model.PaidAmount == null ? (byte)SalesMode.Due :
                        model.PaidAmount == model.TotalBill ? (byte)SalesMode.Paid : (byte)SalesMode.Partial
                    };
                    (salesReturn, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SalesReturn>("Create", salesReturn, token);
                    SalesReturn result1 = await salesReturnRepository.AddAsync(salesReturn);
                    List<SalesReturnItem> salesReturnItems = new List<SalesReturnItem>();
                    foreach (var item in model.SalesReturnItems)
                    {
                        SalesReturnItem salesReturnItem = new SalesReturnItem
                        {
                            ProductItemId = item.ProductItemId,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            SalesReturnId = result1.Id,
                            TotalPrice = item.Qty * item.Rate,
                            AdditionalCost = item.AdditionalCost,
                            VatAmount = item.VatAmount
                        };
                        salesReturnItems.Add(salesReturnItem);
                    };
                    List<SalesReturnItem> result2 = await salesReturnItemRepository.AddRangeAsync(salesReturnItems);
                    //if (model.CollectionModeId > 0)
                    //{
                    //    Collection collection = new Collection()
                    //    {
                    //        OrganizationId = token.OrganizationId,
                    //        ShopId = token.ShopId,
                    //        CollectionNo = DateTime.Now.ToString("ddMMyyhhmmssmmm"),
                    //        CollectionDate = AppHelper.GetDateWithTimeSpan(model.ReturnDate),
                    //        CollectionModeId = (byte)model.CollectionModeId,
                    //        Instrument = model.Instrument,
                    //        CustomerId = model.CustomerId,
                    //        Amount = (decimal)model.PaidAmount,
                    //        Note = "Collection from salesReturn with id: " + result1.SalesReturnNo,
                    //        Status = (byte)Status.Active
                    //    };
                    //    Collection result3 = await collecionRepository.AddAsync(collection);
                    //}
                    //if (model.VATAmount > 0)
                    //{
                    //    List<ItemWiseVATViewModel> vatItemDetails = new List<ItemWiseVATViewModel>();
                    //    foreach (var item in model.SalesReturnItems)
                    //    {
                    //        ItemWiseVATViewModel itemWiseVATViewModel = new ItemWiseVATViewModel()
                    //        {
                    //            ItemId = item.Id,
                    //            Amount = (decimal)item.VatAmount
                    //        };
                    //        vatItemDetails.Add(itemWiseVATViewModel);
                    //    }
                    //    VATCollection vATCollection = new VATCollection()
                    //    {
                    //        OrganizationId = token.OrganizationId,
                    //        ShopId = token.ShopId,
                    //        VATCollectionNo = DateTime.Now.ToString("ddMMyyhhmmssmmm"),
                    //        SalesId = result1.Id,
                    //        Amount = (decimal)model.VATAmount,
                    //        Status = (byte)Status.Active,
                    //        SaleItem = JsonConvert.SerializeObject(vatItemDetails)
                    //    };
                    //    VATCollection result4 = await vatCollectionRepository.AddAsync(vATCollection);
                    //}
                    scope.Complete();
                    response.ResponseObj = model;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSalesReturn(SalesReturnViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                SalesReturn salesReturn = await salesReturnRepository.GetAsync(model.Id);
                SalesReturn oldSalesReturn = HistoryDetector.CloneObject<SalesReturn>(salesReturn);
                if (salesReturn != null)
                {
                    bool isChanges = false;
                    salesReturn.Status = model.Status > 0 ? (byte)model.Status : salesReturn.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (salesReturn, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SalesReturn>(model.ActionName, salesReturn, token);
                    }
                    else
                    {
                        salesReturn.ReturnDate = model.ReturnDate;
                        salesReturn.CustomerTypeId = model.CustomerTypeId;
                        salesReturn.CustomerId = model.CustomerId;
                        salesReturn.LaborCost = model.LaborCost != null ? model.LaborCost : 0;
                        salesReturn.OthersCost = (decimal)model.OthersCost;
                        salesReturn.TransportCost = model.TransportCost != null ? model.TransportCost : 0;
                        salesReturn.VATAmount = model.VATAmount != null ? model.VATAmount : 0;
                        salesReturn.WarehouseId = model.WarehouseId;
                        salesReturn.TotalBill = model.TotalBill;
                        salesReturn.Note = model.Note;

                        HistoryDetector.ObjectChangeDetector<SalesReturn>(oldSalesReturn, salesReturn, token, out isChanges);
                    }
                    if (isChanges == true)
                    {
                        SalesReturn result = await salesReturnRepository.UpdateAsync(salesReturn);
                        if (model.ActionName != null)
                            response.Message = $"Sales Return {model.ActionName} successfully.";
                        else
                            response.Message = "Sales Return Update Successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = result;
                    }
                    else
                    {
                        if (model.ActionName != null)
                            response.Message = $"Sales Return {model.ActionName} Failed.";
                        else
                            response.Message = "Sales Return Update Failed.";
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
        public async Task<ResponseMessage> DeleteSalesReturn(RequestMessage request, ResponseMessage response)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);

                if (id > 0)
                {
                    SalesReturn salesReturn = await salesReturnRepository.GetAsync(id);
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        SalesReturn result = await salesReturnRepository.DeleteAsync(salesReturn);
                        List<SalesReturnItem> result1 = await salesReturnItemRepository.FilterListAsync(x => x.SalesReturnId == result.Id);
                        await salesReturnItemRepository.DeleteRangeAsync(result1);
                        transaction.Complete();
                        if (result != null)
                        {
                            SalesReturnViewModel salesReturnViewModel = new SalesReturnViewModel()
                            {
                                InstituteId = result.InstituteId,
                                SalesReturnNo = result.SalesReturnNo,
                                CampusId = result.CampusId,
                                ReturnDate = result.ReturnDate,
                                OthersCost = result.OthersCost,
                                WarehouseId = result.WarehouseId,
                                CustomerId = result.CustomerId,
                                CustomerTypeId = result.CustomerTypeId,
                                ItemTotal = result.ItemTotal,
                                ItemQty = result.ItemQty,
                                LaborCost = result.LaborCost,
                                VATAmount = result.VATAmount,
                                TransportCost = result.TransportCost,
                                TotalBill = result.TotalBill,
                                PaidAmount = result.PaidAmount,
                                SalesId = result.SalesId,
                                Note = result.Note,
                            };
                            response.ResponseObj = salesReturnViewModel;
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchSalesReturn(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SalesReturn salesReturn = await salesReturnRepository.GetAsync(id);
                    if (salesReturn != null && DataController.IsReturnable(salesReturn, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = salesReturn;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SalesReturn> salesReturns = await DataController.GetDataList<SalesReturn>(token);
                    if (salesReturns.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = salesReturns;
                    }
                    else
                    {
                        response.Message = "Not found any Sales Return";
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
                (List<SalesReturn> salesReturns, long count) = await TableDataProvider.GetTableData2<SalesReturn>(request.Content, token);
                List<SalesReturnDetailsViewModel> salesDetailsViewModels = new List<SalesReturnDetailsViewModel>();
                foreach (SalesReturn salesReturn in salesReturns)
                {
                    SalesReturnDetailsViewModel salesReturnDetailsViewModel = new SalesReturnDetailsViewModel
                    {
                        Id = salesReturn.Id,
                        SalesReturnNo = salesReturn.SalesReturnNo,
                        ReturnDate = salesReturn.ReturnDate,
                        ReturnDateString = Formater.FormatDateddMMyyyy(salesReturn.ReturnDate),
                        CustomerName = salesReturn.CustomerTypeId == (byte)CustomerType.Customer ?
                            cusRepository.Get(salesReturn.CustomerId).Name :
                            vendorRepository.Get(salesReturn.CustomerId).Name,
                        TotalBill = salesReturn.TotalBill,
                        CustomerTypeId = salesReturn.CustomerTypeId,
                        SalesReturnModeId = salesReturn.SalesReturnModeId,
                        CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(salesReturn.CustomerTypeId),
                        SalesReturnModeName = Formater.GetEnumValueDescription<SalesMode>(salesReturn.SalesReturnModeId),
                        Status = salesReturn.Status,
                        StatusName = Formater.GetEnumValueDescription<SalesReturnStatus>(salesReturn.Status),
                        Actions = HistoryDetector.GetActionPerformer(salesReturn.ActionHistory),
                        CreatedBy = salesReturn.ObjActionHistory.CreatedBy
                    };
                    salesDetailsViewModels.Add(salesReturnDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    data = salesDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<SalesReturnStatus, SalesReturn>(request.Content, "Status", token),
                    salesReturnModeVal = TableDataProvider.GetAllStatusWithValue<SalesMode, SalesReturn>(request.Content, "SalesReturnModeId", token),
                    customerTypeVal = TableDataProvider.GetAllStatusWithValue<CustomerType, SalesReturn>(request.Content, "CustomerTypeId", token)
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
                SalesReturn salesReturn = await salesReturnRepository.GetAsync(id);
                if (salesReturn != null)
                {
                    SalesReturnDetailsViewModel salesReturnDetailsViewModel = new SalesReturnDetailsViewModel
                    {
                        Id = salesReturn.Id,
                        SalesReturnNo = salesReturn.SalesReturnNo,
                        ReturnDateString = Formater.FormatDateddMMyyyy(salesReturn.ReturnDate),
                        CustomerName = salesReturn.CustomerTypeId == (byte)CustomerType.Customer ?
                            cusRepository.Get(salesReturn.CustomerId).Name :
                            vendorRepository.Get(salesReturn.CustomerId).Name,
                        TotalBill = salesReturn.TotalBill,
                        ItemQty = salesReturn.ItemQty,
                        ItemTotal = salesReturn.ItemTotal,
                        TransportCost = salesReturn.TransportCost,
                        LaborCost = salesReturn.LaborCost,
                        OthersCost = salesReturn.OthersCost,
                        VATAmount = salesReturn.VATAmount,
                        PaidAmount = salesReturn.PaidAmount,
                        Note = salesReturn.Note,
                        CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(salesReturn.CustomerTypeId),
                        SalesReturnModeName = Formater.GetEnumValueDescription<SalesMode>(salesReturn.SalesReturnModeId),
                        WarehouseName = salesReturn.WarehouseId > 0 ? warhouseRepository.Get(salesReturn.WarehouseId).Name : null,
                        StatusName = Formater.GetEnumValueDescription<SalesReturnStatus>(salesReturn.Status),
                        ActionHistory = await HistoryDetector.GetHistory(salesReturn.ActionHistory, accessToken)
                    };
                    List<SalesReturnItemViewModel> salesReturnItemViewModels = new List<SalesReturnItemViewModel>();
                    List<SalesReturnItem> salesReturnItems = await salesReturnItemRepository.FilterListAsync(x => x.SalesReturnId == salesReturn.Id);
                    foreach (SalesReturnItem item in salesReturnItems)
                    {
                        InventoryProductItem productItem = await productItemRepository.GetAsync(item.ProductItemId);
                        SalesReturnItemViewModel salesReturnItemViewModel = new SalesReturnItemViewModel()
                        {
                            Id = item.Id,
                            ItemName = productItem.ItemName,
                            ProductItemId = productItem.Id,
                            Qty = item.Qty,
                            Rate = item.Rate,
                            AdditionalCost = item.AdditionalCost != null ? item.AdditionalCost : 0,
                            VatAmount = item.VatAmount != null ? item.VatAmount : 0,
                            TotalPrice = item.TotalPrice
                        };
                        salesReturnItemViewModels.Add(salesReturnItemViewModel);
                    }
                    salesReturnDetailsViewModel.SalesReturnItems = salesReturnItemViewModels;
                    response.ResponseObj = salesReturnDetailsViewModel;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public AddSalesViewModel assignDataToAddSalesReturnViewModel(AddSalesModel addSales)
        {
            List<SalesItemViewModel> salesItemViewModels = new List<SalesItemViewModel>();
            foreach (var item in addSales.SalesItems)
            {
                SalesItemViewModel salesItemViewModel = new SalesItemViewModel()
                {
                    ProductItemId = item.ProductItemId,
                    SalesId = item.SalesId,
                    ProductId = item.ProductId,
                    Qty = item.Qty
                };
                salesItemViewModels.Add(salesItemViewModel);
            }

            AddSalesViewModel addSalesViewModel = new AddSalesViewModel
            {
                //LaborCost = addSales.LaborCost.LaborCostAmount,
                VATAmount = addSales.VATCollection.Amount,
                //PurchaseId = addSales.WarehouseManagement.PurchaseId,
                //PurchaseItemId = addSales.WarehouseManagement.PurchaseItemId,
                //Qty = addSales.WarehouseManagement.Qty,
                SalesItems = salesItemViewModels,
            };
            return addSalesViewModel;
        }
        public async Task<ResponseMessage> GetSalesReturnAddData(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long salesId = JsonConvert.DeserializeObject<long>(request.Content);
                if (salesId > 0)
                {
                    List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);

                    InventorySales inventorySales = await inventorySalesRepository.GetAsync(salesId);
                    List<SalesItem> salesItem = await salesItemRepository.FilterListAsync(x => x.SalesId == salesId);
                    List<SalesReturnItemViewModel> salesReturnItemViewModels = new List<SalesReturnItemViewModel>();
                    foreach (SalesItem item in salesItem)
                    {
                        InventoryProductItem productItem = await productItemRepository.GetAsync(item.ProductItemId);
                        SalesReturnItemViewModel salesReturnItemViewModel = new SalesReturnItemViewModel()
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
                        salesReturnItemViewModels.Add(salesReturnItemViewModel);
                    }
                    SalesReturnViewModel salesReturnViewModel = new SalesReturnViewModel
                    {
                        ItemQty = inventorySales.ItemQty,
                        TotalBill = inventorySales.TotalBill,
                        CustomerId = inventorySales.CustomerId,
                        WarehouseId = (long)inventorySales.WarehouseId,
                        SalesReturnItems = salesReturnItemViewModels,
                    };
                    List<Warehouse> warehouses = await warhouseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID &&
                        (x.CampusId == 0 || x.CampusId == token.CampusID) && x.Status == (byte)Status.Active);
                    SalesReturnAddDataViewModel salesReturnAddDataViewModel = new SalesReturnAddDataViewModel
                    {
                        CustomerId = inventorySales.CustomerId,
                        CustomerTypeId = inventorySales.CustomerTypeId,
                        CustomerTypeName = Formater.GetEnumValueDescription<CustomerType>(inventorySales.CustomerTypeId),
                        WarehouseId = (long)inventorySales.WarehouseId,
                        CustomerName = inventorySales.CustomerTypeId == (byte)CustomerType.Customer ? cusRepository.Get(inventorySales.CustomerId).Name :
                            vendorRepository.Get(inventorySales.CustomerId).Name,
                        Warehouses = warehouses,
                        BankAccounts = bankAccounts,
                        SalesReturnItems = salesReturnItemViewModels
                    };
                    response.ResponseObj = salesReturnAddDataViewModel;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
