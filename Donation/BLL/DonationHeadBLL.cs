using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Donation.Common;
using Newtonsoft.Json;

namespace Donation.BLL
{
    public class DonationHeadBLL
    {
        private readonly IRepository<DonationHead> donationHeadRepository;
        public DonationHeadBLL(IRepository<DonationHead> donationHeadRepository)
        {
            this.donationHeadRepository = donationHeadRepository;
        }
        public async Task<ResponseMessage> CreateDonationHead(DonationHeadViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationHead>
                    (await donationHeadRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                DonationHead donationHead = new DonationHead()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    DonationHeadNo = codeAndId.No,
                    DonationHeadName = model.DonationHeadName,
                    DonationParentId = model.DonationParentId,
                    DonationTypeId = (byte)DonationType.GeneralDonation,
                    Status = (byte)Status.Active
                };
                (donationHead, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationHead>("Create", donationHead, token);
                DonationHead result = await donationHeadRepository.AddAsync(donationHead);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Donation Head Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Donation Head! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonationHead(DonationHeadViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DonationHead donationHead = await donationHeadRepository.GetAsync((long)model.Id);
                DonationHead oldDonationHead = HistoryDetector.CloneObject<DonationHead>(donationHead);
                if (donationHead != null)
                {
                    bool isChanges = false;
                    if (model.IsRowAction)
                    {
                        donationHead.Status = (byte)model.Status;
                    }
                    else
                    {
                        donationHead.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        donationHead.DonationHeadName = model.DonationHeadName;
                        donationHead.DonationParentId = model.DonationParentId;
                    }

                    HistoryDetector.ObjectChangeDetector<DonationHead>(oldDonationHead, donationHead, token, out isChanges);
                    if (isChanges)
                    {
                        DonationHead result = await donationHeadRepository.UpdateAsync(donationHead);
                        if (result != null)
                        {
                            if (model.Status == (byte)Status.Active && model.IsRowAction)
                            {
                                response.Message = "Donation Head Activated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (model.Status == (byte)Status.InActive && model.IsRowAction)
                            {
                                response.Message = "Donation Head Deactivated Successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "Donation Head Updated Successfully";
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
                response.Message = "Failed To Update Donation Head Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDonationHead(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationHead donationHead = await donationHeadRepository.GetAsync(id);
                    if (donationHead != null && DataController.IsReturnable(donationHead, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DonationHead>(donationHead))
                        {
                            DonationHead donationHeads = await donationHeadRepository.FilterOneAsync(x => x.InstituteId == donationHead.InstituteId
                            && x.CampusId == donationHead.CampusId && x.DonationParentId == donationHead.Id);
                            if (donationHeads == null)
                            {
                                await donationHeadRepository.DeleteAsync(donationHead);
                                response.Message = "Donation Head Deleted Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = donationHead;
                            }
                            else
                            {
                                response.Message = "You can't delete this record. This record is referenced to another Donation Head.";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }

                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Donation Head";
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
        public async Task<ResponseMessage> SearchDonationHead(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationHead donationHead = await donationHeadRepository.GetAsync(id);
                    if (donationHead != null && DataController.IsReturnable(donationHead, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationHead;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DonationHead> donationHeads = await DataController.GetDataList<DonationHead>(token);
                    if (donationHeads.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationHeads;
                    }
                    else
                    {
                        response.Message = "Not found any donation heads";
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
        public async Task<ResponseMessage> SearchDonationHeadForTable(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                (List<DonationHead> donationHeads, long count) = await TableDataProvider.GetTableData2<DonationHead>(request.Content, token);
                List<DonationHeadDetailsViewModel> donationHeadDetailsViewModels = new List<DonationHeadDetailsViewModel>();

                if (donationHeads.Count > 0)
                {
                    foreach (DonationHead donationHead in donationHeads)
                    {
                        DonationHeadDetailsViewModel donationHeadDetailsViewModel = new DonationHeadDetailsViewModel
                        {
                            Id = donationHead.Id,
                            DonationHeadNo = donationHead.DonationHeadNo,
                            DonationHeadName = donationHead.DonationHeadName,
                            DonationParentId = donationHead.DonationParentId,
                            HeadNameWithChild = donationHead.DonationHeadName,
                            InstituteId = donationHead.InstituteId,
                            CampusId = donationHead.CampusId,
                            Status = donationHead.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(donationHead.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(donationHead)
                        };
                        if (donationHead.DonationParentId > 0)
                        {
                            List<DonationHead> allHeads = await DataController.GetDataList<DonationHead>(token);
                            donationHeadDetailsViewModel.HeadNameWithChild = allHeads
                                .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationHeadName
                                + " > " + donationHeadDetailsViewModel.HeadNameWithChild;
                            donationHead.DonationParentId = allHeads
                                .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationParentId;
                        }
                        donationHeadDetailsViewModels.Add(donationHeadDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = donationHeadDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValueForSpecificEnum<Status, DonationHead>(request.Content, "Status", token, (byte)DonationType.GeneralDonation, "DonationTypeId")
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationHeadDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DonationHead donationHead = await donationHeadRepository.GetAsync(id);

                    if (donationHead != null)
                    {
                        DonationHeadDetailsViewModel donationHeadDetailsViewModel = new DonationHeadDetailsViewModel
                        {
                            Id = donationHead.Id,
                            DonationHeadNo = donationHead.DonationHeadNo,
                            DonationHeadName = donationHead.DonationHeadName,
                            DonationParentId = donationHead.DonationParentId,
                            ActionHistory = await HistoryDetector.GetHistory(donationHead.ActionHistory, accessToken),
                            Status = donationHead.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(donationHead.Status),
                            DonationParentName = donationHead.DonationParentId > 0 ? donationHeadRepository.Get(donationHead.DonationParentId).DonationHeadName : null,
                            DonationTypeName = Formater.GetEnumValueDescription<DonationType>((byte)DonationType.GeneralDonation)
                        };
                        response.ResponseObj = donationHeadDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation head";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<DonationHead> donationHeads = await DataController.GetActiveDataListAsync<DonationHead>(token);
                    List<DonationHeadDetailsViewModel> donationHeadDetailsViewModels = new List<DonationHeadDetailsViewModel>();

                    if (donationHeads.Count > 0)
                    {
                        foreach (DonationHead donationHead in donationHeads)
                        {
                            DonationHeadDetailsViewModel donationHeadDetailsViewModel = new DonationHeadDetailsViewModel
                            {
                                Id = donationHead.Id,
                                DonationHeadNo = donationHead.DonationHeadNo,
                                DonationHeadName = donationHead.DonationHeadName,
                                DonationParentId = donationHead.DonationParentId,
                                HeadNameWithChild = donationHead.DonationHeadName,
                                InstituteId = donationHead.InstituteId,
                                CampusId = donationHead.CampusId,
                                Status = donationHead.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(donationHead.Status)
                            };
                            if (donationHead.DonationParentId > 0)
                            {
                                donationHeadDetailsViewModel.HeadNameWithChild = donationHeads
                                    .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationHeadName
                                    + " > " + donationHeadDetailsViewModel.HeadNameWithChild;
                                donationHead.DonationParentId = donationHeads
                                    .Where(x => x.Id == donationHead.DonationParentId).FirstOrDefault().DonationParentId;
                            }
                            donationHeadDetailsViewModels.Add(donationHeadDetailsViewModel);
                        }
                        if (donationHeadDetailsViewModels.Count > 0)
                        {
                            response.ResponseObj = new { lstDonationHead = donationHeadDetailsViewModels };
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.NotFound;
                            response.Message = "Not found any donation head";
                        }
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
