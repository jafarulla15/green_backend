using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class SupplierBLL
    {
        private readonly IRepository<Supplier> supplierRepository;

        public SupplierBLL(IRepository<Supplier> supplierRepository)
        {
            this.supplierRepository = supplierRepository;
        }
        public async Task<ResponseMessage> CreateSupplier(SupplierViewModel model, ResponseMessage response, UserAuthorization token,
            string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Supplier>
                    (await supplierRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                Supplier supplier = new Supplier
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    SupplierNo = codeAndId.No,
                    BusinessName = model.BusinessName,
                    Email = model.Email,
                    OwnerName = model.OwnerName,
                    OwnerNumber = model.OwnerNumber,
                    OfficeNumber = model.OfficeNumber,
                    IsIMSSupplier = model.IsIMSSupplier,
                    TINNumber = model.TINNumber,
                    TradeLienceNo = model.TradeLienceNo,
                    WebAddress = model.WebAddress,
                    Address = model.Address,
                    ContactNumber = model.ContactNumber,
                    ContactPersonName = model.ContactPersonName,
                    Status = (byte)Status.Active
                };
                (supplier, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Supplier>("Create", supplier, token);
                Supplier result = await supplierRepository.AddAsync(supplier);
                if (result != null)
                {
                    response.ResponseObj = assignDataToSupplierViewModel(result);
                    response.Message = "Supplier Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create  Supplier! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSupplier(SupplierViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Supplier supplier = await supplierRepository.GetAsync((long)model.Id);
                Supplier oldSupplier = HistoryDetector.CloneObject<Supplier>(supplier);
                if (supplier != null)
                {
                    bool isChages = false;

                    supplier.BusinessName = model.BusinessName;
                    supplier.Email = model.Email;
                    supplier.OwnerName = model.OwnerName;
                    supplier.OwnerNumber = model.OwnerNumber;
                    supplier.OfficeNumber = model.OfficeNumber;
                    supplier.IsIMSSupplier = model.IsIMSSupplier;
                    supplier.TINNumber = model.TINNumber;
                    supplier.TradeLienceNo = model.TradeLienceNo;
                    supplier.WebAddress = model.WebAddress;
                    supplier.Address = model.Address;
                    supplier.ContactNumber = model.ContactNumber;
                    supplier.ContactPersonName = model.ContactPersonName;

                    HistoryDetector.ObjectChangeDetector<Supplier>(oldSupplier, supplier, token, out isChages);
                    if (isChages == true)
                    {
                        Supplier result = await supplierRepository.UpdateAsync(supplier);
                        if (result != null)
                        {
                            response.ResponseObj = assignDataToSupplierViewModel(result);
                            response.Message = "Supplier Updated Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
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
                response.Message = "Failed To Update  Supplier! Please try again...";
            }
            return response;

        }
        public async Task<ResponseMessage> SearchSupplier(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Supplier supplier = await supplierRepository.GetAsync(id);
                    if (supplier != null && DataController.IsReturnable(supplier, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToSupplierViewModel(supplier);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Supplier> suppliers = await DataController.GetDataList<Supplier>(token);
                    if (suppliers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = suppliers;
                    }
                    else
                    {
                        response.Message = "Not found any  Supplier";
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
        public async Task<ResponseMessage> DeleteSupplier(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Supplier supplier = await supplierRepository.GetAsync(id);
                    if (supplier != null && DataController.IsReturnable(supplier, token))
                    {
                        Supplier result = await supplierRepository.DeleteAsync(supplier);
                        response.Message = "Supplier Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assignDataToSupplierViewModel(result);
                    }
                    else
                    {
                        response.Message = "Not found any Supplier";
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
                if (id > 0)
                {
                    Supplier supplier = await supplierRepository.GetAsync(id);
                    if (supplier != null)
                    {
                        SupplierDetailsViewModel supplierDetailsViewModel = new SupplierDetailsViewModel
                        {
                            Id = supplier.Id,
                            InstituteId = supplier.InstituteId,
                            CampusId = supplier.CampusId,
                            SupplierNo = supplier.SupplierNo,
                            BusinessName = supplier.BusinessName,
                            Email = supplier.Email,
                            OwnerName = supplier.OwnerName,
                            OwnerNumber = supplier.OwnerNumber,
                            OfficeNumber = supplier.OfficeNumber,
                            IsIMSSupplier = supplier.IsIMSSupplier,
                            TINNumber = supplier.TINNumber,
                            TradeLienceNo = supplier.TradeLienceNo,
                            WebAddress = supplier.WebAddress,
                            ContactNumber = supplier.ContactNumber,
                            ContactPersonName = supplier.ContactPersonName,
                            Status = supplier.Status,
                            Address = supplier.Address,
                            StatusName = Formater.GetEnumValueDescription<Status>(supplier.Status),
                            ActionHistory = await HistoryDetector.GetHistory(supplier.ActionHistory, accessToken)
                        };
                        response.ResponseObj = supplierDetailsViewModel;
                    }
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
                (List<Supplier> suppliers, long count) = await TableDataProvider.GetTableData2<Supplier>(request.Content, token);
                List<SupplierDetailsViewModel> supplierDetailsViewModels = new List<SupplierDetailsViewModel>();
                foreach (Supplier supplier in suppliers)
                {
                    supplierDetailsViewModels.Add(assignDataToSupplierViewModel(supplier));
                }
                response.ResponseObj = new
                {
                    data = supplierDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Supplier>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public SupplierDetailsViewModel assignDataToSupplierViewModel(Supplier supplier)
        {
            SupplierDetailsViewModel supplierDetailsViewModel = new SupplierDetailsViewModel
            {
                Id = supplier.Id,
                InstituteId = supplier.InstituteId,
                CampusId = supplier.CampusId,
                SupplierNo = supplier.SupplierNo,
                BusinessName = supplier.BusinessName,
                Email = supplier.Email,
                OwnerName = supplier.OwnerName,
                OwnerNumber = supplier.OwnerNumber,
                OfficeNumber = supplier.OfficeNumber,
                IsIMSSupplier = supplier.IsIMSSupplier,
                TINNumber = supplier.TINNumber,
                TradeLienceNo = supplier.TradeLienceNo,
                WebAddress = supplier.WebAddress,
                ContactNumber = supplier.ContactNumber,
                ContactPersonName = supplier.ContactPersonName,
                Address = supplier.Address,
                Status = supplier.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(supplier.Status)
            };
            return supplierDetailsViewModel;
        }
    }
}
