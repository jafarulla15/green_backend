using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryManufacturerBLL
    {
        private readonly IRepository<InventoryManufacturer> inventoryManufacturerRepository;
        public InventoryManufacturerBLL(IRepository<InventoryManufacturer> inventoryManufacturerRepository)
        {
            this.inventoryManufacturerRepository = inventoryManufacturerRepository;
        }
        public async Task<ResponseMessage> CreateInventoryManufacturer(InventoryManufacturerViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InventoryManufacturer>
                    (await inventoryManufacturerRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryManufacturer inventoryManufacturer = new InventoryManufacturer();
                inventoryManufacturer.Id = codeAndId.Id + 1;
                inventoryManufacturer.InstituteId = token.InstituteID;
                inventoryManufacturer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                inventoryManufacturer.InventoryManufacturerNo = codeAndId.No;
                inventoryManufacturer.Name = model.Name;
                inventoryManufacturer.Description = model.Description;
                inventoryManufacturer.Status = (byte)Status.Active;

                (inventoryManufacturer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryManufacturer>
                    ("Create", inventoryManufacturer, token);
                InventoryManufacturer result = await inventoryManufacturerRepository.AddAsync(inventoryManufacturer);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Inventory Manufacturer Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create  Inventory Manufacturer! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryManufacturer(InventoryManufacturerViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryManufacturer inventoryManufacturer = await inventoryManufacturerRepository.GetAsync((long)model.Id);
                InventoryManufacturer oldInventoryManufacturer = HistoryDetector.CloneObject<InventoryManufacturer>(inventoryManufacturer);
                if (inventoryManufacturer != null)
                {
                    bool isChanges = false;
                    inventoryManufacturer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    inventoryManufacturer.Name = model.Name;
                    inventoryManufacturer.Description = model.Description;
                    HistoryDetector.ObjectChangeDetector<InventoryManufacturer>
                        (oldInventoryManufacturer, inventoryManufacturer, token, out isChanges);
                    if (isChanges)
                    {
                        InventoryManufacturer result = await inventoryManufacturerRepository.UpdateAsync(inventoryManufacturer);
                        response.ResponseObj = result;
                        response.Message = "Inventory Manufacturer Updated Successfully";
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
                response.Message = "Failed To Update  Inventory Manufacturer Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteInventoryManufacturer(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryManufacturer inventoryManufacturer = await inventoryManufacturerRepository.GetAsync(id);
                    if (inventoryManufacturer != null && DataController.IsReturnable(inventoryManufacturer, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<InventoryManufacturer>(inventoryManufacturer))
                        {
                            await inventoryManufacturerRepository.DeleteAsync(inventoryManufacturer);
                            response.Message = "Inventory Manufacturer Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = inventoryManufacturer;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Manufacturer";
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
        public async Task<ResponseMessage> SearchInventoryManufacturer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryManufacturer inventoryManufacturer = await inventoryManufacturerRepository.GetAsync(id);
                    if (inventoryManufacturer != null && DataController.IsReturnable(inventoryManufacturer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryManufacturer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryManufacturer> inventoryManufacturers = await DataController.GetDataList<InventoryManufacturer>(token);
                    if (inventoryManufacturers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryManufacturers;
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Manufacturer";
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

        public async Task<ResponseMessage> SearchInventoryManufacturerForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<InventoryManufacturer> inventoryManufacturers, long count) = await TableDataProvider.GetTableData2<InventoryManufacturer>(request.Content, token);
                List<InventoryManufacturerDetailsViewModel> inventoryManufacturerDetailsViewModels = new List<InventoryManufacturerDetailsViewModel>();
                if (inventoryManufacturers.Count > 0)
                {
                    foreach (InventoryManufacturer inventoryManufacturer in inventoryManufacturers)
                    {
                        InventoryManufacturerDetailsViewModel inventoryManufacturerDetailsViewModel = new InventoryManufacturerDetailsViewModel
                        {
                            Id = inventoryManufacturer.Id,
                            InventoryManufacturerNo = inventoryManufacturer.InventoryManufacturerNo,
                            Name = inventoryManufacturer.Name,
                            Description = inventoryManufacturer.Description,
                            InstituteId = inventoryManufacturer.InstituteId,
                            CampusId = inventoryManufacturer.CampusId,
                            Status = inventoryManufacturer.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(inventoryManufacturer.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(inventoryManufacturer)
                        };
                        inventoryManufacturerDetailsViewModels.Add(inventoryManufacturerDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = inventoryManufacturerDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryManufacturer>(request.Content, "Status", token)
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
                    InventoryManufacturer inventoryManufacturer = await inventoryManufacturerRepository.GetAsync(id);

                    if (inventoryManufacturer != null)
                    {
                        InventoryManufacturerDetailsViewModel inventoryManufacturerViewModel = new InventoryManufacturerDetailsViewModel
                        {
                            InventoryManufacturerNo = inventoryManufacturer.InventoryManufacturerNo,
                            Name = inventoryManufacturer.Name,
                            Description = inventoryManufacturer.Description,
                            ActionHistory = await HistoryDetector.GetHistory(inventoryManufacturer.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(inventoryManufacturer.Status)
                        };
                        response.ResponseObj = inventoryManufacturerViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Inventory Manufacturer";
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
