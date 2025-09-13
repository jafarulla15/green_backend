using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class WarehouseAdjustmentBLL
    {
        private readonly IRepository<WarehouseAdjustment> warehouseAdjustmentRepository;
        private readonly IRepository<Warehouse> warehouseRepository;
        public WarehouseAdjustmentBLL(IRepository<WarehouseAdjustment> warehouseAdjustmentRepository, IRepository<Warehouse> warehouseRepository)
        {
            this.warehouseAdjustmentRepository = warehouseAdjustmentRepository;
            this.warehouseRepository = warehouseRepository;
        }
        public async Task<ResponseMessage> CreateWarehouseAdjustment(WarehouseAdjustmentViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<WarehouseAdjustment>
                    (await warehouseAdjustmentRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                WarehouseAdjustment warehouseAdjustment = new WarehouseAdjustment();
                warehouseAdjustment.Id = codeAndId.Id + 1;
                warehouseAdjustment.InstituteId = token.InstituteID;
                warehouseAdjustment.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                warehouseAdjustment.WarehouseAdjustmentNo = codeAndId.No;
                warehouseAdjustment.WarehouseId = model.WarehouseId;
                warehouseAdjustment.AdjustmentDate = model.AdjustmentDate;
                warehouseAdjustment.IsIn = model.IsIn;
                warehouseAdjustment.IsApproved = model.IsApproved;
                warehouseAdjustment.IsLocked = model.IsLocked;
                warehouseAdjustment.Note = model.Note;
                warehouseAdjustment.Status = (byte)Status.Active;
                (warehouseAdjustment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<WarehouseAdjustment>("Create", warehouseAdjustment, token);
                WarehouseAdjustment result = await warehouseAdjustmentRepository.AddAsync(warehouseAdjustment);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Warehouse Adjustment Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create  Warehouse Adjustment! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateWarehouseAdjustment(WarehouseAdjustmentViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                WarehouseAdjustment warehouseAdjustment = await warehouseAdjustmentRepository.GetAsync((long)model.Id);
                WarehouseAdjustment oldWarehouse = HistoryDetector.CloneObject<WarehouseAdjustment>(warehouseAdjustment);
                if (warehouseAdjustment != null)
                {
                    bool isChanges = false;
                    warehouseAdjustment.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    warehouseAdjustment.WarehouseId = model.WarehouseId;
                    warehouseAdjustment.AdjustmentDate = model.AdjustmentDate;
                    warehouseAdjustment.IsIn = model.IsIn;
                    warehouseAdjustment.IsApproved = model.IsApproved;
                    warehouseAdjustment.IsLocked = model.IsLocked;
                    warehouseAdjustment.Note = model.Note;

                    HistoryDetector.ObjectChangeDetector<WarehouseAdjustment>(oldWarehouse, warehouseAdjustment, token, out isChanges);
                    if (isChanges)
                    {
                        WarehouseAdjustment result = await warehouseAdjustmentRepository.UpdateAsync(warehouseAdjustment);
                        response.ResponseObj = result;
                        response.Message = "Warehouse Adjustment Updated Successfully";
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
                response.Message = "Failed To Update Warehouse Adjustment Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteWarehouseAdjustment(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    WarehouseAdjustment warehouseAdjustment = await warehouseAdjustmentRepository.GetAsync(id);
                    if (warehouseAdjustment != null && DataController.IsReturnable(warehouseAdjustment, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<WarehouseAdjustment>(warehouseAdjustment))
                        {
                            await warehouseAdjustmentRepository.DeleteAsync(warehouseAdjustment);
                            response.Message = "Warehouse Adjustment Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = warehouseAdjustment;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse Adjustment";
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
        public async Task<ResponseMessage> SearchWarehouseAdjustment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    WarehouseAdjustment warehouseAdjustment = await warehouseAdjustmentRepository.GetAsync(id);
                    if (warehouseAdjustment != null && DataController.IsReturnable(warehouseAdjustment, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouseAdjustment;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<WarehouseAdjustment> warehouses = await DataController.GetDataList<WarehouseAdjustment>(token);
                    if (warehouses.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouses;
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse Adjustment";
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

        public async Task<ResponseMessage> SearchWarehouseForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<WarehouseAdjustment> warehouses, long count) = await TableDataProvider.GetTableData2<WarehouseAdjustment>(request.Content, token);
                List<WarehouseAdjustmentDetailsViewModel> warehouseAdjustmentDetailsViewModels = new List<WarehouseAdjustmentDetailsViewModel>();
                if (warehouses.Count > 0)
                {
                    foreach (WarehouseAdjustment warehouseAdjustment in warehouses)
                    {
                        WarehouseAdjustmentDetailsViewModel warehouseAdjustmentDetailsViewModel = new WarehouseAdjustmentDetailsViewModel
                        {
                            Id = warehouseAdjustment.Id,
                            InstituteId = warehouseAdjustment.InstituteId,
                            CampusId = warehouseAdjustment.CampusId,
                            WarehouseAdjustmentNo = warehouseAdjustment.WarehouseAdjustmentNo,
                            WarehouseId = warehouseAdjustment.WarehouseId,
                            IsIn = warehouseAdjustment.IsIn,
                            AdjustmentDate = warehouseAdjustment.AdjustmentDate,
                            AdjustmentDateString = Formater.FormatDateddMMyyyy(warehouseAdjustment.AdjustmentDate),
                            IsApproved = warehouseAdjustment.IsApproved,
                            IsLocked = warehouseAdjustment.IsLocked,
                            Note = warehouseAdjustment.Note,
                            Status = warehouseAdjustment.Status,
                            WarehouseName = warehouseRepository.Get(warehouseAdjustment.WarehouseId).Name,
                            InOut = warehouseAdjustment.IsIn == true ? "IN" : "Out",
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouseAdjustment.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(warehouseAdjustment)
                        };
                        warehouseAdjustmentDetailsViewModels.Add(warehouseAdjustmentDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = warehouseAdjustmentDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, WarehouseAdjustment>(request.Content, "Status", token),
                    isInVal = new Object[] { new { id = true, name = "IN" }, new { id = false, name = "Out" } },
                };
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
                if (id > 0)
                {
                    WarehouseAdjustment warehouseAdjustment = await warehouseAdjustmentRepository.GetAsync(id);

                    if (warehouseAdjustment != null)
                    {
                        WarehouseAdjustmentDetailsViewModel WarehouseAdjustmentViewModel = new WarehouseAdjustmentDetailsViewModel
                        {
                            Id = warehouseAdjustment.Id,
                            InstituteId = warehouseAdjustment.InstituteId,
                            CampusId = warehouseAdjustment.CampusId,
                            WarehouseAdjustmentNo = warehouseAdjustment.WarehouseAdjustmentNo,
                            WarehouseId = warehouseAdjustment.WarehouseId,
                            IsIn = warehouseAdjustment.IsIn,
                            AdjustmentDate = warehouseAdjustment.AdjustmentDate,
                            AdjustmentDateString = Formater.FormatDateddMMyyyy(warehouseAdjustment.AdjustmentDate),
                            IsApproved = warehouseAdjustment.IsApproved,
                            IsLocked = warehouseAdjustment.IsLocked,
                            Note = warehouseAdjustment.Note,
                            WarehouseName = warehouseRepository.Get(warehouseAdjustment.WarehouseId).Name,
                            InOut = warehouseAdjustment.IsIn == true ? "IN" : "Out",
                            IsApprovedStirng = warehouseAdjustment.IsApproved == true ? "Approved" : "Not Approved",
                            IsLockString = warehouseAdjustment.IsLocked == true ? "Locked" : "Unlocked",
                            Status = warehouseAdjustment.Status,
                            ActionHistory = await HistoryDetector.GetHistory(warehouseAdjustment.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouseAdjustment.Status)
                        };
                        response.ResponseObj = WarehouseAdjustmentViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Warehouse Adjustment";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
