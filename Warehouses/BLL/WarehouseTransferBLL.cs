using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using Warehouses.Common;

namespace Warehouses.BLL
{
    public class WarehouseTransferBLL
    {
        private readonly IRepository<WarehouseTransfer> warehouseTransferRepository;
        private readonly IRepository<Warehouse> warehouseRepository;
        AuditLog auditLog = new AuditLog();
        public WarehouseTransferBLL(IRepository<WarehouseTransfer> warehouseTransferRepository, IRepository<Warehouse> warehouseRepository)
        {
            this.warehouseTransferRepository = warehouseTransferRepository;
            this.warehouseRepository = warehouseRepository;
        }
        public async Task<ResponseMessage> CreateWarehouseTransfer(WarehouseTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<WarehouseTransfer>
                    (await warehouseTransferRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                WarehouseTransfer warehouseTransfer = new WarehouseTransfer();
                warehouseTransfer.Id = codeAndId.Id + 1;
                warehouseTransfer.InstituteId = token.InstituteID;
                warehouseTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                warehouseTransfer.WarehouseTransferNo = codeAndId.No;
                warehouseTransfer.WarehouseIdFrom = model.WarehouseIdFrom;
                warehouseTransfer.WarehouseIdTo = model.WarehouseIdTo;
                warehouseTransfer.TransferDate = model.TransferDate;
                warehouseTransfer.IsApproved = model.IsApproved;
                warehouseTransfer.IsLocked = model.IsLocked;
                warehouseTransfer.Note = model.Note;
                warehouseTransfer.Status = (byte)Status.Active;
                (warehouseTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<WarehouseTransfer>("Create", warehouseTransfer, token);
                WarehouseTransfer result = await warehouseTransferRepository.AddAsync(warehouseTransfer);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Warehouse Transfer:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Warehouse Transfer Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create  Warehouse Transfer! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateWarehouseTransfer(WarehouseTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                WarehouseTransfer warehouseTransfer = await warehouseTransferRepository.GetAsync((long)model.Id);
                WarehouseTransfer oldWarehouse = HistoryDetector.CloneObject<WarehouseTransfer>(warehouseTransfer);
                if (warehouseTransfer != null)
                {
                    bool isChanges = false;
                    warehouseTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    warehouseTransfer.WarehouseIdFrom = model.WarehouseIdFrom;
                    warehouseTransfer.WarehouseIdTo = model.WarehouseIdTo;
                    warehouseTransfer.TransferDate = model.TransferDate;
                    warehouseTransfer.IsApproved = model.IsApproved;
                    warehouseTransfer.IsLocked = model.IsLocked;
                    warehouseTransfer.Note = model.Note;

                    HistoryDetector.ObjectChangeDetector<WarehouseTransfer>
                        (oldWarehouse, warehouseTransfer, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        WarehouseTransfer result = await warehouseTransferRepository.UpdateAsync(warehouseTransfer);
                        response.ResponseObj = result;
                        auditLog.Result = "Success";
                        response.Message = "Warehouse Transfer Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Warehouse Transfer Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteWarehouseTransfer(RequestMessage request, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    WarehouseTransfer warehouseTransfer = await warehouseTransferRepository.GetAsync(id);
                    if (warehouseTransfer != null && DataController.IsReturnable(warehouseTransfer, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<WarehouseTransfer>(warehouseTransfer))
                        {
                            await warehouseTransferRepository.DeleteAsync(warehouseTransfer);
                            auditLog.Action = "Warehouse Transfer Delete record with id " + warehouseTransfer.Id;
                            auditLog.Result = "Success";
                            response.Message = "Warehouse Transfer Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = warehouseTransfer;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse Transfer";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchWarehouseTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    WarehouseTransfer warehouseTransfer = await warehouseTransferRepository.GetAsync(id);
                    if (warehouseTransfer != null && DataController.IsReturnable(warehouseTransfer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouseTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<WarehouseTransfer> warehouses = await DataController.GetDataList<WarehouseTransfer>(token);
                    if (warehouses.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouses;
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse Transfer";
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

        public async Task<ResponseMessage> SearchWarehouseTransferForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<WarehouseTransfer> warehouses, long count) = await TableDataProvider.GetTableData2<WarehouseTransfer>(request.Content, token);
                List<WarehouseTransferDetailsViewModel> warehouseTransferDetailsViewModels = new List<WarehouseTransferDetailsViewModel>();
                if (warehouses.Count > 0)
                {
                    foreach (WarehouseTransfer warehouseTransfer in warehouses)
                    {
                        WarehouseTransferDetailsViewModel warehouseTransferDetailsViewModel = new WarehouseTransferDetailsViewModel
                        {
                            Id = warehouseTransfer.Id,
                            InstituteId = warehouseTransfer.InstituteId,
                            CampusId = warehouseTransfer.CampusId,
                            WarehouseTransferNo = warehouseTransfer.WarehouseTransferNo,
                            WarehouseIdFrom = warehouseTransfer.WarehouseIdFrom,
                            WarehouseIdTo = warehouseTransfer.WarehouseIdTo,
                            WarehouseNameFrom = warehouseRepository.Get(warehouseTransfer.WarehouseIdFrom).Name,
                            WarehouseNameTo = warehouseRepository.Get(warehouseTransfer.WarehouseIdTo).Name,
                            TransferDate = warehouseTransfer.TransferDate,
                            TransferDateString = Formater.FormatDateddMMyyyy(warehouseTransfer.TransferDate),
                            IsApproved = warehouseTransfer.IsApproved,
                            IsLocked = warehouseTransfer.IsLocked,
                            Note = warehouseTransfer.Note,
                            Status = warehouseTransfer.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouseTransfer.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(warehouseTransfer)
                        };
                        warehouseTransferDetailsViewModels.Add(warehouseTransferDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = warehouseTransferDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, WarehouseTransfer>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    WarehouseTransfer warehouseTransfer = await warehouseTransferRepository.GetAsync(id);

                    if (warehouseTransfer != null)
                    {
                        WarehouseTransferDetailsViewModel WarehouseTransferViewModel = new WarehouseTransferDetailsViewModel
                        {
                            Id = warehouseTransfer.Id,
                            InstituteId = warehouseTransfer.InstituteId,
                            CampusId = warehouseTransfer.CampusId,
                            WarehouseTransferNo = warehouseTransfer.WarehouseTransferNo,
                            WarehouseIdFrom = warehouseTransfer.WarehouseIdFrom,
                            WarehouseIdTo = warehouseTransfer.WarehouseIdTo,
                            WarehouseNameFrom = warehouseRepository.Get(warehouseTransfer.WarehouseIdFrom).Name,
                            WarehouseNameTo = warehouseRepository.Get(warehouseTransfer.WarehouseIdTo).Name,
                            TransferDate = warehouseTransfer.TransferDate,
                            TransferDateString = Formater.FormatDateddMMyyyy(warehouseTransfer.TransferDate),
                            IsApproved = warehouseTransfer.IsApproved,
                            IsLocked = warehouseTransfer.IsLocked,
                            Note = warehouseTransfer.Note,
                            Status = warehouseTransfer.Status,                            
                            ActionHistory = await HistoryDetector.GetHistory(warehouseTransfer.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouseTransfer.Status)
                        };
                        response.ResponseObj = WarehouseTransferViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Warehouse Transfer";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Warehouse Transfer:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
    }
}
