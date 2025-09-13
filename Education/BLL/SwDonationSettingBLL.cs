using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class SwDonationSettingBLL
    {
        private readonly IRepository<DonationSetting> donationSettingRepository;
        private readonly IRepository<DonationHead> donationHeadRepository;
        private readonly IRepository<Donor> donorRepository;
        public SwDonationSettingBLL(IRepository<DonationSetting> donationSettingRepository,
            IRepository<DonationHead> donationHeadRepository, IRepository<Donor> donorRepository)
        {
            this.donationSettingRepository = donationSettingRepository;
            this.donationHeadRepository = donationHeadRepository;
            this.donorRepository = donorRepository;
        }
        public async Task<ResponseMessage> CreateDonationSetting(DonationSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationSetting>
                    (await donationSettingRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                DonationSetting donationSetting = new DonationSetting()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    DonationSettingNo = codeAndId.No,
                    ApplicableTypeId = model.ApplicableTypeId,
                    DonationAmount = model.DonationAmount,
                    DonationHeadId = model.DonationHeadId,
                    DonorId = model.DonorId,
                    FromDate = model.FromDate,
                    ToDate = model.ToDate,
                    DonationTypeId = (byte)DonationType.StudentWelfare,
                    Status = (byte)Status.Active
                };
                (donationSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationSetting>("Create", donationSetting, token);
                DonationSetting result = await donationSettingRepository.AddAsync(donationSetting);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Donation Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Donation Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonationSetting(DonationSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DonationSetting donationSetting = await donationSettingRepository.GetAsync((long)model.DonateSettingId);
                DonationSetting oldDonationSetting = HistoryDetector.CloneObject<DonationSetting>(donationSetting);
                if (donationSetting != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        donationSetting.Status = (byte)model.Status;
                    }
                    else
                    {
                        donationSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        donationSetting.ApplicableTypeId = model.ApplicableTypeId;
                        donationSetting.DonationAmount = model.DonationAmount;
                        donationSetting.DonationHeadId = model.DonationHeadId;
                        donationSetting.DonorId = model.DonorId;
                        donationSetting.FromDate = model.FromDate;
                        donationSetting.ToDate = model.ToDate;
                    }

                    HistoryDetector.ObjectChangeDetector<DonationSetting>(oldDonationSetting, donationSetting, token, out isChanges);
                    if (isChanges)
                    {
                        DonationSetting result = await donationSettingRepository.UpdateAsync(donationSetting);
                        if (result != null)
                        {
                            if (model.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Donation Setting Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (model.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Donation Setting Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "Donation Setting Updated Successfully";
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
                response.Message = "Failed To Update Donation Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDonationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationSetting donationSetting = await donationSettingRepository.GetAsync(id);
                    if (donationSetting != null && DataController.IsReturnable(donationSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DonationSetting>(donationSetting))
                        {
                            await donationSettingRepository.DeleteAsync(donationSetting);
                            response.Message = "Donation Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = donationSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }

                    }
                    else
                    {
                        response.Message = "Not found any Donation Setting";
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
        public async Task<ResponseMessage> SearchDonationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationSetting donationSetting = await donationSettingRepository.GetAsync(id);
                    if (donationSetting != null && DataController.IsReturnable(donationSetting, token))
                    {
                        DonationSettingDetailsViewModel donationSettingDetailsViewModel = new DonationSettingDetailsViewModel
                        {
                            ApplicableTypeId = donationSetting.ApplicableTypeId,
                            DonationAmount = donationSetting.DonationAmount,
                            DonationHeadId = donationSetting.DonationHeadId,
                            DonorId = donationSetting.DonorId,
                            FromDate = donationSetting.FromDate,
                            ToDate = donationSetting.ToDate,
                            DonateSettingId = donationSetting.Id,
                            Status = donationSetting.Status,
                            FromDateString = Formater.FormatyyyyMMdd(donationSetting.FromDate),
                            ToDateString = donationSetting.ToDate != null ?
                                Formater.FormatyyyyMMdd((DateTime)donationSetting.ToDate) : null
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationSettingDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DonationSetting> donationSettings = await DataController.GetDataList<DonationSetting>(token);
                    if (donationSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationSettings;
                    }
                    else
                    {
                        response.Message = "Not found any donation setting";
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

        public async Task<ResponseMessage> SearchDonationSettingForTable(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                (List<DonationSetting> donationSettings, long count) = await TableDataProvider.GetTableData2<DonationSetting>(request.Content, token);
                List<DonationSettingDetailsViewModel> donationSettingDetailsViewModels = new List<DonationSettingDetailsViewModel>();

                if (donationSettings.Count > 0)
                {
                    foreach (DonationSetting donationSetting in donationSettings)
                    {
                        DonationSettingDetailsViewModel donationSettingDetailsViewModel = new DonationSettingDetailsViewModel
                        {
                            Id = donationSetting.Id,
                            DonateSettingId = donationSetting.Id,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(donationSetting.ApplicableTypeId),
                            DonationAmount = donationSetting.DonationAmount,
                            DonationHeadName = donationHeadRepository.Get(donationSetting.DonationHeadId).DonationHeadName,
                            DonationSettingNo = donationSetting.DonationSettingNo,
                            DonorName = donorRepository.Get(donationSetting.DonorId).Name,
                            FromDateString = Formater.FormatDateddMMyyyy(donationSetting.FromDate),
                            FromDate = donationSetting.FromDate,
                            ToDate = donationSetting.ToDate,
                            FromToDateString = Formater.FormatDateddMMyyyy(donationSetting.FromDate) + " - " +
                                (donationSetting.ToDate != null ? Formater.FormatDateddMMyyyy(donationSetting.ToDate) : "Continuing"),
                            ToDateString = donationSetting.ToDate != null ? Formater.FormatDateddMMyyyy(donationSetting.ToDate) : "Continuing",
                            InstituteId = donationSetting.InstituteId,
                            CampusId = donationSetting.CampusId,
                            Status = donationSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(donationSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(donationSetting)
                        };
                        donationSettingDetailsViewModels.Add(donationSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = donationSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValueForSpecificEnum<Status, DonationSetting>(request.Content, "Status", token, (byte)DonationType.StudentWelfare, "DonationTypeId"),
                    donationTypeOptions = TableDataProvider.GetAllStatusWithValueForSpecificEnum<ApplicableType, DonationSetting>
                    (request.Content, "ApplicableTypeId", token, (byte)DonationType.StudentWelfare, "DonationTypeId")
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationSettingDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DonationSetting donationSetting = await donationSettingRepository.GetAsync(id);

                    if (donationSetting != null)
                    {
                        DonationSettingDetailsViewModel donationSettingDetailsViewModel = new DonationSettingDetailsViewModel
                        {
                            DonationSettingNo = donationSetting.DonationSettingNo,
                            DonorName = donorRepository.Get(donationSetting.DonorId).Name,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(donationSetting.ApplicableTypeId),
                            DonationHeadName = donationHeadRepository.Get(donationSetting.DonationHeadId).DonationHeadName,
                            DonationAmount = donationSetting.DonationAmount,
                            FromDateString = Formater.FormatDateddMMyyyy(donationSetting.FromDate),
                            ToDateString = donationSetting.ToDate != null ? Formater.FormatDateddMMyyyy(donationSetting.ToDate) : "Continuing",
                            Status = donationSetting.Status,
                            ActionHistory = await HistoryDetector.GetHistory(donationSetting.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(donationSetting.Status)
                        };
                        response.ResponseObj = donationSettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationSettingAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<Donor> donors = await DataController.GetActiveDataListAsync<Donor>(token);
                List<DonationHead> donationHeads = await DataController.GetActiveDataListAsync<DonationHead>(token);
                List<Object> donationType = new List<object>();

                foreach (DonationHead donationHead in donationHeads)
                {
                    if (donationHead.DonationParentId > 0)
                    {
                        donationHead.DonationHeadName += " > " + donationHeads
                            .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationHeadName;
                        donationHead.DonationParentId = donationHeads
                            .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationParentId;
                    }
                }

                foreach (var item in Enum.GetValues(typeof(ApplicableType)))
                {
                    var newItem = new { name = item.ToString(), id = (int)item };
                    donationType.Add(newItem);
                }

                response.ResponseObj = new { donors = donors, donationHeads = donationHeads, donationType = donationType };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
