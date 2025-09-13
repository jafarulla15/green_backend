using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class InventoryCustomerBLL
    {
        private readonly IRepository<InventoryCustomer> inventoryCustomerRepository;

        public InventoryCustomerBLL(IRepository<InventoryCustomer> inventoryCustomerRepository)
        {
            this.inventoryCustomerRepository = inventoryCustomerRepository;
        }
        public async Task<ResponseMessage> CreateCustomer(InventoryCustomerViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await inventoryCustomerRepository.GetAsync(),
                       model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                       model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                InventoryCustomer customer = new InventoryCustomer
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    InventoryCustomerNo = codeAndId.No,
                    Name = model.Name,
                    Mobile = model.Mobile,
                    Email = model.Email,
                    Address = model.Address,
                    Status = (byte)Status.Active
                };
                (customer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InventoryCustomer>("Create", customer, token);
                InventoryCustomer result = await inventoryCustomerRepository.AddAsync(customer);
                model.Id = result.Id;
                if (result != null)
                {
                    response.ResponseObj = assignDataToCustomerViewModel(result);
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInventoryCustomer(InventoryCustomerViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                InventoryCustomer customer = await inventoryCustomerRepository.GetAsync((long)model.Id);
                InventoryCustomer oldCustomer = HistoryDetector.CloneObject<InventoryCustomer>(customer);
                if (customer != null)
                {
                    bool isChanges = false;

                    customer.Name = model.Name;
                    customer.Mobile = model.Mobile;
                    customer.Email = model.Email;
                    customer.Address = model.Address;
                    customer.Status = (byte)Status.Active;

                    HistoryDetector.ObjectChangeDetector<InventoryCustomer>(oldCustomer, customer, token, out isChanges);
                    if (isChanges == true)
                    {
                        InventoryCustomer result = await inventoryCustomerRepository.UpdateAsync(customer);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToCustomerViewModel(result);
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchInventoryCustomer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryCustomer inventoryCustomer = await inventoryCustomerRepository.GetAsync(id);
                    if (inventoryCustomer != null && DataController.IsReturnable(inventoryCustomer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToCustomerViewModel(inventoryCustomer);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InventoryCustomer> inventoryCustomers = await DataController.GetDataList<InventoryCustomer>(token);
                    if (inventoryCustomers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryCustomers;
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Customer";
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
        public async Task<ResponseMessage> DeleteInventoryCustomer(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    InventoryCustomer inventoryCustomer = await inventoryCustomerRepository.GetAsync(id);
                    if (inventoryCustomer != null && DataController.IsReturnable(inventoryCustomer, token))
                    {
                        await inventoryCustomerRepository.DeleteAsync(inventoryCustomer);
                        response.Message = "Inventory Customer Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = inventoryCustomer;
                    }
                    else
                    {
                        response.Message = "Not found any  Inventory Customer";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage request, ResponseMessage response, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);

                InventoryCustomer customer = await inventoryCustomerRepository.GetAsync(id);
                if (customer != null)
                {
                    InventoryCustomerViewModel inventoryCustomerViewModel = new InventoryCustomerViewModel
                    {
                        Id = customer.Id,
                        InstituteId = customer.InstituteId,
                        CampusId = customer.CampusId,
                        InventoryCustomerNo = customer.InventoryCustomerNo,
                        Name = customer.Name,
                        Mobile = customer.Mobile,
                        Email = customer.Email,
                        //Address = customer.objAddress != null ? customer.objAddress.Home : null,
                        Status = customer.Status,
                        StatusName = Formater.GetEnumValueDescription<Status>(customer.Status),
                        ActionHistory = await HistoryDetector.GetHistory(customer.ActionHistory, accessToken)
                    };
                    response.ResponseObj = inventoryCustomerViewModel;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<InventoryCustomer> customers, long count) = await TableDataProvider.GetTableData2<InventoryCustomer>(request.Content, token);
                List<InventoryCustomerViewModel> inventoryCustomerViewModels = new List<InventoryCustomerViewModel>();
                foreach (InventoryCustomer customer in customers)
                {
                    inventoryCustomerViewModels.Add(assignDataToCustomerViewModel(customer));
                }
                response.ResponseObj = new
                {
                    data = inventoryCustomerViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InventoryCustomer>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public InventoryCustomerViewModel assignDataToCustomerViewModel(InventoryCustomer customer)
        {
            InventoryCustomerViewModel InventoryCustomerViewModel = new InventoryCustomerViewModel
            {
                Id = customer.Id,
                InstituteId = customer.InstituteId,
                CampusId = customer.CampusId,
                InventoryCustomerNo = customer.InventoryCustomerNo,
                Name = customer.Name,
                Mobile = customer.Mobile,
                Email = customer.Email,
                Address = customer.Address,
                Status = customer.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(customer.Status)
            };
            return InventoryCustomerViewModel;
        }
    }
}
