using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class WarehouseBLL
    {
        private readonly IRepository<Warehouse> warehouseRepository;
        public WarehouseBLL(IRepository<Warehouse> warehouseRepository)
        {
            this.warehouseRepository = warehouseRepository;
        }
        public async Task<ResponseMessage> CreateWarehouse(WarehouseViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Warehouse>
                    (await warehouseRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                Warehouse warehouse = new Warehouse();
                warehouse.Id = codeAndId.Id + 1;
                warehouse.InstituteId = token.InstituteID;
                warehouse.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                warehouse.WarehouseNo = codeAndId.No;
                warehouse.Name = model.Name;
                warehouse.Description = model.Description;
                warehouse.Address = model.Address;
                warehouse.ContactPerson = model.ContactPerson;
                warehouse.MobileNo = model.MobileNo;
                warehouse.Email = model.Email;
                warehouse.IsDefault = (bool)model.IsDefault;
                warehouse.Status = (byte)Status.Active;
                (warehouse, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Warehouse>("Create", warehouse, token);
                Warehouse result = await warehouseRepository.AddAsync(warehouse);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Warehouse Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create  Warehouse! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateWarehouse(WarehouseViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Warehouse warehouse = await warehouseRepository.GetAsync((long)model.Id);
                Warehouse oldWarehouse = HistoryDetector.CloneObject<Warehouse>(warehouse);
                if (warehouse != null)
                {
                    bool isChanges = false;
                    warehouse.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    warehouse.Name = model.Name;
                    warehouse.Description = model.Description;
                    warehouse.Address = model.Address;
                    warehouse.ContactPerson = model.ContactPerson;
                    warehouse.MobileNo = model.MobileNo;
                    warehouse.Email = model.Email;
                    warehouse.IsDefault = (bool)model.IsDefault;

                    HistoryDetector.ObjectChangeDetector<Warehouse>(oldWarehouse, warehouse, token, out isChanges);
                    if (isChanges)
                    {
                        Warehouse result = await warehouseRepository.UpdateAsync(warehouse);
                        response.ResponseObj = result;
                        response.Message = "Warehouse Updated Successfully";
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
                response.Message = "Failed To Update Warehouse Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteWarehouse(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Warehouse warehouse = await warehouseRepository.GetAsync(id);
                    if (warehouse != null && DataController.IsReturnable(warehouse, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Warehouse>(warehouse))
                        {
                            await warehouseRepository.DeleteAsync(warehouse);
                            response.Message = "Warehouse Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = warehouse;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse";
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
        public async Task<ResponseMessage> SearchWarehouse(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Warehouse warehouse = await warehouseRepository.GetAsync(id);
                    if (warehouse != null && DataController.IsReturnable(warehouse, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouse;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Warehouse> warehouses = await DataController.GetDataList<Warehouse>(token);
                    if (warehouses.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = warehouses;
                    }
                    else
                    {
                        response.Message = "Not found any Warehouse";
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
                (List<Warehouse> warehouses, long count) = await TableDataProvider.GetTableData2<Warehouse>(request.Content, token);
                List<WarehouseDetailsViewModel> warehouseDetailsViewModels = new List<WarehouseDetailsViewModel>();
                if (warehouses.Count > 0)
                {
                    foreach (Warehouse warehouse in warehouses)
                    {
                        WarehouseDetailsViewModel warehouseDetailsViewModel = new WarehouseDetailsViewModel
                        {
                            Id = warehouse.Id,
                            InstituteId = warehouse.InstituteId,
                            CampusId = warehouse.CampusId,
                            WarehouseNo = warehouse.WarehouseNo,
                            Name = warehouse.Name,
                            Description = warehouse.Description,
                            Address = warehouse.Address,
                            ContactPerson = warehouse.ContactPerson,
                            MobileNo = warehouse.MobileNo,
                            IsDefault = warehouse.IsDefault,
                            Status = warehouse.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouse.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(warehouse)
                        };
                        warehouseDetailsViewModels.Add(warehouseDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = warehouseDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Warehouse>(request.Content, "Status", token)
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
                    Warehouse warehouse = await warehouseRepository.GetAsync(id);

                    if (warehouse != null)
                    {
                        WarehouseDetailsViewModel WarehouseViewModel = new WarehouseDetailsViewModel
                        {
                            Id = warehouse.Id,
                            InstituteId = warehouse.InstituteId,
                            CampusId = warehouse.CampusId,
                            WarehouseNo = warehouse.WarehouseNo,
                            Name = warehouse.Name,
                            Description = warehouse.Description,
                            Address = warehouse.Address,
                            ContactPerson = warehouse.ContactPerson,
                            MobileNo = warehouse.MobileNo,
                            IsDefaultString = warehouse.IsDefault == true ? "Default" : "Not Default",
                            Email = warehouse.Email,
                            ActionHistory = await HistoryDetector.GetHistory(warehouse.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(warehouse.Status)
                        };
                        response.ResponseObj = WarehouseViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Warehouse";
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
