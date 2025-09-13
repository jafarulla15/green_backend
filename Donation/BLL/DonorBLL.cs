using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Donation.Common;
using Newtonsoft.Json;

namespace Donation.BLL
{
    public class DonorBLL
    {
        private readonly IRepository<Donor> donorRepository;
        public DonorBLL(IRepository<Donor> donorRepository)
        {
            this.donorRepository = donorRepository;
        }
        public async Task<ResponseMessage> CreateDonor(DonorViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Donor>
                    (await donorRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                Donor donor = new Donor()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    DonorNo = codeAndId.No,
                    Name = model.Name,
                    FathersName = model.FathersName,
                    Email = model.Email,
                    MobileNo = model.MobileNo,
                    AddressDistrict = model.AddressDistrict,
                    AddressUpazila = model.AddressUpazila,
                    AddressVillageHouse = model.AddressVillageHouse,
                    AddressRoadBlockSector = model.AddressRoadBlockSector,
                    AddressPostOffice = model.AddressPostOffice,
                    AddressPostCode = model.AddressPostCode,
                    AddressCountry = model.AddressCountry,
                    Status = (byte)Status.Active
                };
                (donor, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Donor>("Create", donor, token);
                Donor result = await donorRepository.AddAsync(donor);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Donor Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Donor! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonor(DonorViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Donor donor = await donorRepository.GetAsync((long)model.Id);
                Donor oldDonor = HistoryDetector.CloneObject<Donor>(donor);
                if (donor != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        donor.Status = (byte)model.Status;
                    }
                    else
                    {
                        donor.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        donor.Name = model.Name;
                        donor.FathersName = model.FathersName;
                        donor.Email = model.Email;
                        donor.MobileNo = model.MobileNo;
                        donor.AddressDistrict = model.AddressDistrict;
                        donor.AddressUpazila = model.AddressUpazila;
                        donor.AddressVillageHouse = model.AddressVillageHouse;
                        donor.AddressRoadBlockSector = model.AddressRoadBlockSector;
                        donor.AddressPostOffice = model.AddressPostOffice;
                        donor.AddressPostCode = model.AddressPostCode;
                        donor.AddressCountry = model.AddressCountry;
                    }
                    HistoryDetector.ObjectChangeDetector<Donor>(oldDonor, donor, token, out isChanges);
                    if (isChanges)
                    {
                        Donor result = await donorRepository.UpdateAsync(donor);
                        if (result != null)
                        {
                            if (model.Status == (byte)Status.Active)
                            {
                                response.Message = "Donor Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (model.Status == (byte)Status.InActive)
                            {
                                response.Message = "Donor Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "Donor Updated Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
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
                response.Message = "Failed To Update Donor Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDonor(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Donor donor = await donorRepository.GetAsync(id);
                    if (donor != null && DataController.IsReturnable(donor, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Donor>(donor))
                        {
                            await donorRepository.DeleteAsync(donor);
                            response.Message = "Donor Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = donor;
                        }
                        else
                        {
                            response.Message = "You can't delete this data";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Donor";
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
        public async Task<ResponseMessage> SearchDonorBySearchKey(ResponseMessage response,
           RequestMessage request, UserAuthorization token)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "Name", No = "DonorNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<Donor> donors = new List<Donor>();
                if (decision != null)
                {
                    donors = await DataController.GetActiveDataListAsync<Donor>(token);
                    donors = donors.Where(e => e[decision].ToString().ToLower().Contains(key)).ToList();
                }
                response.ResponseObj = donors;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonor(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Donor donor = await donorRepository.GetAsync(id);
                    if (donor != null && DataController.IsReturnable(donor, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donor;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Donor> donor = await DataController.GetDataList<Donor>(token);
                    if (donor != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donor;
                    }
                    else
                    {
                        response.Message = "Not found any Donor";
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

        public async Task<ResponseMessage> searchDonorForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<Donor> donors, long count) = await TableDataProvider.GetTableData2<Donor>(request.Content, token);
                List<DonorDetailsViewModel> donorDetailsViewModels = new List<DonorDetailsViewModel>();

                if (donors.Count > 0)
                {
                    string content = JsonConvert.SerializeObject((byte)CommonData.lstCountries + "," + (byte)CommonData.lstDistricts);
                    CommonDataListViewModel result = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);
                    foreach (Donor donor in donors)
                    {
                        DonorDetailsViewModel donorDetailsViewModel = new DonorDetailsViewModel
                        {
                            Id = donor.Id,
                            InstituteId = donor.InstituteId,
                            CampusId = donor.CampusId,
                            Name = donor.Name,
                            Email = donor.Email,
                            DonorNo = donor.DonorNo,
                            MobileNo = donor.MobileNo,
                            Address = donor.AddressCountry > 0 && donor.AddressDistrict > 0 ?
                                result.lstDistricts.Find(x => x.Id == donor.AddressDistrict).DistrictName + ", " +
                                result.lstCountries.Find(x => x.Id == donor.AddressCountry).CountryName : null,
                            Status = donor.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(donor.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(donor)
                        };
                        donorDetailsViewModels.Add(donorDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = donorDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Donor>(request.Content, "Status", token)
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
                    Donor donor = await donorRepository.GetAsync(id);

                    if (donor != null)
                    {
                        string content = JsonConvert.SerializeObject((byte)CommonData.lstCountries + ", " + (byte)CommonData.lstDistricts + ", " + (byte)CommonData.lstUpazilas + ", " + (byte)CommonData.lstPostOffices);
                        CommonDataListViewModel result = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);

                        DonorDetailsViewModel donorViewModel = new DonorDetailsViewModel
                        {
                            Id = donor.Id,
                            CampusId = donor.CampusId,
                            DonorNo = donor.DonorNo,
                            Name = donor.Name,
                            FathersName = donor.FathersName,
                            MobileNo = donor.MobileNo,
                            Email = donor.Email,
                            AddressCountryName = donor.AddressCountry > 0 ?
                                result.lstCountries.Find(x => x.Id == donor.AddressCountry).CountryName : null,
                            AddressDistrictName = donor.AddressDistrict > 0 ?
                                result.lstDistricts.Find(x => x.Id == donor.AddressDistrict).DistrictName : null,
                            AddressPostOfficeName = donor.AddressPostOffice > 0 ?
                                result.lstPostOffices.Find(x => x.Id == donor.AddressPostOffice).PostOfficeName : null,
                            AddressPostCode = donor.AddressPostCode,
                            AddressRoadBlockSector = donor.AddressRoadBlockSector,
                            AddressUpazilaName = donor.AddressUpazila > 0 ?
                                result.lstUpazilas.Find(x => x.Id == donor.AddressUpazila).UpazilaName : null,
                            AddressVillageHouse = donor.AddressVillageHouse,
                            ActionHistory = await HistoryDetector.GetHistory(donor.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(donor.Status)
                        };
                        response.ResponseObj = donorViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Donor";
                    }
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
