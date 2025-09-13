using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class SupplierCompanyBLL
    {
        private readonly IRepository<SupplierCompany> supplierCompanyRepository;
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        AuditLog auditLog = new AuditLog();


        public SupplierCompanyBLL(IRepository<SupplierCompany> supplierCompanyRepository,
            IRepository<ExternalTransfer> externalTransferRepository)
        {
            this.supplierCompanyRepository = supplierCompanyRepository;
            this.externalTransferRepository = externalTransferRepository;
        }
        public async Task<ResponseMessage> CreateSupplierCompany(SupplierCompanyViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SupplierCompany>
                    (await supplierCompanyRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                SupplierCompany supplierCompany = new SupplierCompany()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    SupplierCompanyNo = codeAndId.No,
                    CompanyName = model.CompanyName,
                    OwnerName = model.OwnerName,
                    Phone = model.Phone,
                    ContactPersonName = model.ContactPersonName,
                    Email = model.Email,
                    ContactPersonMobile = model.ContactPersonMobile,
                    Address = model.Address,
                    TradeLicenseNo = model.TradeLicenseNo,
                    Status = (byte)Status.Active
                };
                HistoryDetector.DetectChangesOnRowAction<SupplierCompany>("Create", supplierCompany, token);
                SupplierCompany result = await supplierCompanyRepository.AddAsync(supplierCompany);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Supplier Company:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Supplier Company Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Supplier Company! Please try again...";
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateSupplierCompany(SupplierCompanyViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                SupplierCompany supplierCompany = await supplierCompanyRepository.GetAsync(model.Id);
                if (supplierCompany != null)
                {
                    bool isChanges = false;
                    var oldSupplierCompany = HistoryDetector.CloneObject<SupplierCompany>(supplierCompany);
                    supplierCompany.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    supplierCompany.CompanyName = model.CompanyName;
                    supplierCompany.OwnerName = model.OwnerName;
                    supplierCompany.Phone = model.Phone;
                    supplierCompany.ContactPersonName = model.ContactPersonName;
                    supplierCompany.Email = model.Email;
                    supplierCompany.ContactPersonMobile = model.ContactPersonMobile;
                    supplierCompany.Address = model.Address;
                    supplierCompany.TradeLicenseNo = model.TradeLicenseNo;

                    HistoryDetector.ObjectChangeDetector<SupplierCompany>
                        (oldSupplierCompany, supplierCompany, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        SupplierCompany result = await supplierCompanyRepository.UpdateAsync(supplierCompany);
                        auditLog.Result = "Success";
                        response.ResponseObj = result;
                        response.Message = AppHelper.GetResponseMessage<SupplierCompany>(model.ActionName);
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
                response.Message = "Failed To Update Supplier Company Please try again...";
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> DeleteSupplierCompany(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    SupplierCompany supplierCompany = await supplierCompanyRepository.GetAsync(id);
                    if (supplierCompany != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName(supplierCompany, "ExternalPersonId"))
                        {
                            await supplierCompanyRepository.DeleteAsync(supplierCompany);
                            response.Message = "Supplier Company Deleted Successfully";
                            auditLog.Action = "Supplier Company:Delete record with id " + supplierCompany.Id;
                            auditLog.Result = "Success";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = supplierCompany;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Supplier Company";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchSupplierCompany(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    SupplierCompany supplierCompany = await supplierCompanyRepository.GetAsync(id);
                    if (supplierCompany != null && DataController.IsReturnable(supplierCompany, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = supplierCompany;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SupplierCompany> supplierCompany = await DataController.GetDataList<SupplierCompany>(token);
                    if (supplierCompany != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = supplierCompany;
                    }
                    else
                    {
                        response.Message = "Not found any Supplier Company";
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

        public async Task<ResponseMessage> searchSupplierCompanyForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<SupplierCompany> supplierCompanys, long count) = await TableDataProvider.GetTableData2<SupplierCompany>(request.Content, token);
                List<SupplierCompanyDetailsViewModel> supplierCompanyDetailsViewModels = new List<SupplierCompanyDetailsViewModel>();

                if (supplierCompanys.Count > 0)
                {
                    List<InitialValue> initialValues = await ApiHelper.ApiPostAsync<List<InitialValue>>("0", "InitialValue/search", accessToken);

                    List<InitialValueDetails> iniDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);
                    foreach (SupplierCompany supplierCompany in supplierCompanys)
                    {
                        List<ExternalTransfer> externalTransfers = await externalTransferRepository.FilterListAsync(x =>
                            x.ExternalPersonId == supplierCompany.Id && x.ExternalTypeId == (byte)ExternalType.SuplierCompany
                            && x.Status == (byte)TransferStatus.Approved);
                        initialValues = initialValues.FindAll(x =>
                        x.InitialValueType == (byte)InitialValueType.ExternalTransfer && x.Status == (byte)Status.Active);

                        //List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x =>
                        //x.InitialValueType == (byte)InitialValueType.ExternalTransfer && x.Status == (byte)Status.Active);
                        List<InitialValueDetails> initialValueDetails = new List<InitialValueDetails>();

                        foreach (var data in initialValues)
                        {
                            initialValueDetails.AddRange(iniDetails.FindAll(x =>
                                x.PersonId == supplierCompany.Id && x.InitialValueId == data.Id && x.PersonType == "B"));

                            //initialValueDetails.AddRange(await initialValueDetailsRepository.FilterListAsync(x =>
                            //    x.PersonId == supplierCompany.Id && x.InitialValueId == data.Id && x.PersonType == "B"));
                        }

                        SupplierCompanyDetailsViewModel supplierCompanyDetailsViewModel = new SupplierCompanyDetailsViewModel
                        {
                            Id = supplierCompany.Id,
                            InstituteId = supplierCompany.InstituteId,
                            CampusId = supplierCompany.CampusId,
                            SupplierCompanyNo = supplierCompany.SupplierCompanyNo,
                            CompanyName = supplierCompany.CompanyName,
                            ContactPersonName = supplierCompany.ContactPersonName,
                            Phone = supplierCompany.Phone,
                            TradeLicenseNo = supplierCompany.TradeLicenseNo,
                            ContactPersonMobile = supplierCompany.ContactPersonMobile,
                            Status = supplierCompany.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(supplierCompany.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(supplierCompany, "ExternalPersonId"),
                            Balance = externalTransfers.Sum(x => x.Received) + initialValueDetails.Sum(x => x.PaidAmount)
                                - (externalTransfers.Sum(x => x.Paid) + initialValueDetails.Sum(x => x.RecieveAmount))
                        };
                        supplierCompanyDetailsViewModels.Add(supplierCompanyDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = supplierCompanyDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, SupplierCompany>(request.Content, "Status", token),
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
                    SupplierCompany supplierCompany = await supplierCompanyRepository.GetAsync(id);

                    if (supplierCompany != null && DataController.IsReturnable(supplierCompany, token))
                    {
                        SupplierCompanyDetailsViewModel SupplierCompanyViewModel = new SupplierCompanyDetailsViewModel
                        {
                            Id = supplierCompany.Id,
                            InstituteId = supplierCompany.InstituteId,
                            CampusId = supplierCompany.CampusId,
                            CompanyName = supplierCompany.CompanyName,
                            ContactPersonName = supplierCompany.ContactPersonName,
                            OwnerName = supplierCompany.OwnerName,
                            Phone = supplierCompany.Phone,
                            Address = supplierCompany.Address,
                            TradeLicenseNo = supplierCompany.TradeLicenseNo,
                            ContactPersonMobile = supplierCompany.ContactPersonMobile,
                            Email = supplierCompany.Email,
                            SupplierCompanyNo = supplierCompany.SupplierCompanyNo,
                            Status = supplierCompany.Status,
                            ActionHistory = await HistoryDetector.GetHistory(supplierCompany.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(supplierCompany.Status)
                        };
                        response.ResponseObj = SupplierCompanyViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Supplier Company";
                }
                auditLog.Result = "Success";
                auditLog.Action = "SupplierCompany:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
    }
}
