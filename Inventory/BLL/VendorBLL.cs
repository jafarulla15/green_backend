using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Inventory.Common;
using Newtonsoft.Json;

namespace Inventory.BLL
{
    public class VendorBLL
    {
        private readonly IRepository<Vendor> vendorRepository;

        public VendorBLL(IRepository<Vendor> vendorRepository)
        {
            this.vendorRepository = vendorRepository;
        }
        public async Task<ResponseMessage> CreateVendor(VendorViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Vendor>
                    (await vendorRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                Vendor vendor = new Vendor
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = token.CampusID,
                    VendorNo = codeAndId.No,
                    GuarantorId = model.GuarantorId,
                    Name = model.Name,
                    MobileNo = model.MobileNo,
                    Address = model.Address,
                    Email = model.Email,
                    CreditLimit = model.CreditLimit,
                    DayOfPayment = model.DayOfPayment,
                    DiscountPercent = (decimal)model.DiscountPercent,
                    RegistrationNo = model.RegistrationNo,
                    Tin = model.Tin,
                    //Picture = FileUploader.UploadFileToCDrive(model.File, "VendorImages", model.Picture),
                    Status = (byte)Status.Active
                };
                (vendor, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Vendor>("Create", vendor, token);
                Vendor result = await vendorRepository.AddAsync(vendor);
                if (result != null)
                {
                    response.ResponseObj = await assignDataToVendorViewModel(result, accessToken);
                    response.Message = "Vendor Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create  Vendor! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateVendor(VendorViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Vendor vendor = await vendorRepository.GetAsync((long)model.Id);
                Vendor oldVendor = HistoryDetector.CloneObject<Vendor>(vendor);
                if (vendor != null)
                {
                    bool isChanges = false;
                    if (model.Picture != null)
                    {
                        FileDeleter.DeleteFormCDrive(vendor.Picture, "VendorImages");
                        vendor.Picture = FileUploader.UploadFileToCDrive(model.File, "VendorImages", model.Picture);
                    }
                    vendor.GuarantorId = model.GuarantorId;
                    vendor.Name = model.Name;
                    vendor.MobileNo = model.MobileNo;
                    vendor.Address = model.Address;
                    vendor.Email = model.Email;
                    vendor.CreditLimit = model.CreditLimit;
                    vendor.DayOfPayment = model.DayOfPayment;
                    vendor.DiscountPercent = (decimal)model.DiscountPercent;
                    vendor.RegistrationNo = model.RegistrationNo;
                    vendor.Tin = model.Tin;
                    vendor.Picture = model.Picture;
                    vendor.Status = (byte)Status.Active;

                    HistoryDetector.ObjectChangeDetector<Vendor>(oldVendor, vendor, token, out isChanges);
                    if (isChanges == true)
                    {
                        Vendor result = await vendorRepository.UpdateAsync(vendor);
                        response.ResponseObj = result;
                        response.Message = "Vendor Updated Successfully";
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update  Vendor! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchVendor(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Vendor vendor = await vendorRepository.GetAsync(id);
                    if (vendor != null && DataController.IsReturnable(vendor, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = await assignDataToVendorViewModel(vendor, accessToken);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Vendor> vendors = await DataController.GetDataList<Vendor>(token);
                    if (vendors.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = vendors;
                    }
                    else
                    {
                        response.Message = "Not found any  Vendor";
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
        public async Task<ResponseMessage> DeleteVendor(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Vendor vendor = await vendorRepository.GetAsync(id);
                    if (vendor != null && DataController.IsReturnable(vendor, token))
                    {
                        await vendorRepository.DeleteAsync(vendor);
                        response.Message = "Vendor Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = vendor;
                    }
                    else
                    {
                        response.Message = "Not found any vendor";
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
                    Vendor vendor = await vendorRepository.GetAsync(id);
                    if (vendor != null)
                    {
                        ExternalPerson externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(vendor.GuarantorId.ToString(), "ExternalPerson/search", accessToken);
                        VedorDetailsViewModel vedorDetailsViewModel = new VedorDetailsViewModel
                        {
                            Id = vendor.Id,
                            InstituteId = vendor.InstituteId,
                            CampusId = vendor.CampusId,
                            VendorNo = vendor.VendorNo,
                            GuarantorId = vendor.GuarantorId,
                            Name = vendor.Name,
                            MobileNo = vendor.MobileNo,
                            Email = vendor.Email,
                            Address = vendor.Address,
                            CreditLimit = (decimal)vendor.CreditLimit,
                            DayOfPayment = (DateTime)vendor.DayOfPayment,
                            DiscountPercent = vendor.DiscountPercent,
                            RegistrationNo = vendor.RegistrationNo,
                            Tin = vendor.Tin,
                            Picture = vendor.Picture,
                            Status = vendor.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(vendor.Status),
                            GurantorName = externalPerson != null ? externalPerson.ExternalPersonName : null,
                            DayOfPaymentString = vendor.DayOfPayment != null ? Formater.FormatDateddMMyyyy((DateTime)vendor.DayOfPayment) : null,
                            //File = vendor.Picture != null ? FileUploader.ConvertToBase64FormCDrive("VendorImages", vendor.Picture) : null,
                            ActionHistory = await HistoryDetector.GetHistory(vendor.ActionHistory, accessToken)
                        };
                        response.ResponseObj = vedorDetailsViewModel;
                    }
                }

            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GetTableData(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<Vendor> vendors, long count) = await TableDataProvider.GetTableData2<Vendor>(request.Content, token);
                List<VedorDetailsViewModel> vedorDetailsViewModels = new List<VedorDetailsViewModel>();
                foreach (Vendor vendor in vendors)
                {
                    vedorDetailsViewModels.Add(await assignDataToVendorViewModel(vendor, accessToken));
                }
                response.ResponseObj = new
                {
                    data = vedorDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Vendor>(request.Content, "Status", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<VedorDetailsViewModel> assignDataToVendorViewModel(Vendor vendor, string accessToken)
        {
            VedorDetailsViewModel vedorDetailsViewModel = new VedorDetailsViewModel
            {
                Id = vendor.Id,
                InstituteId = vendor.InstituteId,
                CampusId = vendor.CampusId,
                VendorNo = vendor.VendorNo,
                GuarantorId = vendor.GuarantorId,
                Name = vendor.Name,
                MobileNo = vendor.MobileNo,
                Email = vendor.Email,
                Address = vendor.Address,
                CreditLimit = (decimal)vendor.CreditLimit,
                DayOfPayment = vendor.DayOfPayment,
                DiscountPercent = vendor.DiscountPercent,
                RegistrationNo = vendor.RegistrationNo,
                Tin = vendor.Tin,
                Picture = vendor.Picture,
                Status = vendor.Status,
                StatusName = Formater.GetEnumValueDescription<Status>(vendor.Status),
                //GurantorName = externalPerson.ExternalPersonName,
                DayOfPaymentString = vendor.DayOfPayment != null ? Formater.FormatDateddMMyyyy((DateTime)vendor.DayOfPayment) : null,
                //File = vendor.Picture != null ? FileUploader.ConvertToBase64FormCDrive("VendorImages", vendor.Picture) : null
            };
            return vedorDetailsViewModel;
        }
    }
}
