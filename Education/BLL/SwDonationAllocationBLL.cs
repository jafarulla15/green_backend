using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Education.BLL
{
    public class SwDonationAllocationBLL
    {
        private readonly IRepository<DonationAllocation> donationAllocationRepository;
        private readonly IRepository<DonationAllocationDetails> donationAllocationDetailsRepository;
        private readonly IRepository<DonationCandidate> donationCandidateRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly StudentBLL studentBLL;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;

        public SwDonationAllocationBLL(IRepository<DonationAllocation> donationAllocationRepository,
            IRepository<DonationAllocationDetails> donationAllocationDetailsRepository,
            IRepository<DonationCandidate> donationCandidateRepository, IRepository<Student> studentRepository,
            StudentBLL studentBLL, IRepository<ClassSetting> classSettingRepository, IRepository<ClassName> classNameRepository)
        {
            this.donationAllocationRepository = donationAllocationRepository;
            this.donationAllocationDetailsRepository = donationAllocationDetailsRepository;
            this.donationCandidateRepository = donationCandidateRepository;
            this.studentRepository = studentRepository;
            this.studentBLL = studentBLL;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
        }
        public async Task<ResponseMessage> CreateDonationAllocation(DonationAllocationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationAllocation>
                    (await donationAllocationRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.DonationAllocationDetails.Count > 0)
                {
                    DonationAllocation donationAllocation = new DonationAllocation()
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        DonationAllocationNo = codeAndId.No,
                        AllocationNote = model.AllocationNote,
                        Amount = model.Amount,
                        ApplicableTypeId = model.ApplicableTypeId,
                        ValidFromDate = model.ValidFromDate,
                        ValidToDate = model.ValidToDate,
                        Status = (byte)DonationAllocationStatus.Saved
                    };
                    (donationAllocation, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationAllocation>("Create", donationAllocation, token);
                    DonationAllocation result = await donationAllocationRepository.AddAsync(donationAllocation);

                    if (result != null)
                    {
                        List<DonationAllocationDetails> allocationDetails = new List<DonationAllocationDetails>();
                        long detailsId = await IdGenerator.GenerateChildClassIdAsync<DonationAllocationDetails>(await donationAllocationDetailsRepository.GetAsync());
                        foreach (DonationAllocationDetails data in model.DonationAllocationDetails)
                        {
                            DonationAllocationDetails donationAllocationDetails = new DonationAllocationDetails
                            {
                                Id = detailsId + 1,
                                CandidateId = data.CandidateId,
                                DonationAllocationId = result.Id
                            };
                            detailsId++;
                            allocationDetails.Add(donationAllocationDetails);
                        }
                        List<DonationAllocationDetails> detailsResult = await donationAllocationDetailsRepository.AddRangeAsync(allocationDetails);
                        if (detailsResult.Count > 0)
                        {
                            foreach (var item in detailsResult)
                            {
                                DonationCandidate candidate = await donationCandidateRepository.GetAsync(item.CandidateId);
                                StudentGurdianViewModel gurdianInfo = JsonConvert.DeserializeObject<StudentGurdianViewModel>(candidate.GurdianInformation);
                                Student student = await studentRepository.GetAsync(gurdianInfo.StudentId);
                                string candidateDetails = "primaryly selected as a donation candidate for " + donationAllocation.Amount.ToString("N2") + " from "
                                + Formater.FormatDateddMMyyyy(result.ValidFromDate) + " to " + Formater.FormatDateddMMyyyy(result.ValidToDate)
                                + ".\n- " + token.InstituteName;
                                await studentBLL.SendMessage(15, student, token, candidateDetails, accessToken);
                            };
                            response.ResponseObj = result;
                            response.Message = "Donation Allocation Created Successfully";
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Donation Allocation! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonationAllocation(DonationAllocationViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    DonationAllocation allocation = await donationAllocationRepository.GetAsync((long)model.Id);
                    DonationAllocation oldDonationAllocation = HistoryDetector.CloneObject<DonationAllocation>(allocation);
                    if (allocation != null)
                    {
                        bool isChanges = false;
                        List<DonationAllocationDetails> addableAllowcationDetails = new List<DonationAllocationDetails>();
                        List<DonationAllocationDetails> donationAllocationDetails = new List<DonationAllocationDetails>();
                        if (model.IsRowAction)
                        {
                            allocation.Status = model.Status > 0 ? (byte)model.Status : allocation.Status;
                            if (!string.IsNullOrEmpty(model.ActionName))
                            {
                                isChanges = true;
                                (allocation, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationAllocation>(model.ActionName, allocation, token);
                            }
                        }
                        else
                        {
                            allocation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                            allocation.AllocationNote = model.AllocationNote;
                            allocation.Amount = model.Amount;
                            allocation.ApplicableTypeId = model.ApplicableTypeId;
                            allocation.ValidFromDate = model.ValidFromDate;
                            allocation.ValidToDate = model.ValidToDate;
                            var allData = await donationAllocationDetailsRepository.GetAsync();
                            long detailsId = await IdGenerator.GenerateChildClassIdAsync<DonationAllocationDetails>(allData);
                            donationAllocationDetails = allData.Where(x => x.DonationAllocationId == allocation.Id).ToList();
                            foreach (var allocationDetails in model.DonationAllocationDetails)
                            {
                                if (allocationDetails.Id > 0)
                                {
                                    donationAllocationDetails.Remove(donationAllocationDetails.Find(x => x.Id == allocationDetails.Id));
                                }
                                else
                                {
                                    addableAllowcationDetails.Add(new DonationAllocationDetails
                                    {
                                        Id = detailsId + 1,
                                        CandidateId = allocationDetails.CandidateId,
                                        DonationAllocationId = allocation.Id,
                                    });
                                    detailsId++;
                                }
                            }
                            HistoryDetector.ObjectChangeDetector<DonationAllocation>(oldDonationAllocation, allocation, token, out isChanges);
                        }
                        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            if (allocation.Status == (byte)DonationAllocationStatus.Saved)
                            {
                                await donationAllocationDetailsRepository.DeleteRangeAsync(donationAllocationDetails);
                                await donationAllocationDetailsRepository.AddRangeAsync(addableAllowcationDetails);
                            }
                            if (isChanges)
                            {
                                DonationAllocation result = await donationAllocationRepository.UpdateAsync(allocation);
                                if (result != null)
                                {
                                    response.ResponseObj = await GetTableData(result);
                                    response.Message = AppHelper.GetResponseMessage<DonationAllocation>(model.ActionName);
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                                transaction.Complete();
                            }
                        };
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Donation Allocation";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Donation Allocation Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDonationAllocation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationAllocation donationAllocation = await donationAllocationRepository.GetAsync(id);
                    if (donationAllocation != null && DataController.IsReturnable(donationAllocation, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DonationAllocation>(donationAllocation, "AllocationId"))
                        {
                            await donationAllocationRepository.DeleteAsync(donationAllocation);
                            List<DonationAllocationDetails> donationAllocationDetails =
                            await donationAllocationDetailsRepository.FilterListAsync(x => x.DonationAllocationId == id);
                            if (donationAllocationDetails.Count > 0)
                            {
                                await donationAllocationDetailsRepository.DeleteRangeAsync(donationAllocationDetails);
                            }
                            response.Message = "Donation Allocation Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = donationAllocation;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Donation Allocation";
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
        public async Task<ResponseMessage> SearchDonationAllocation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DonationAllocation donationAllocation = await donationAllocationRepository.GetAsync(id);
                    if (donationAllocation != null && DataController.IsReturnable(donationAllocation, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationAllocation;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DonationAllocation> donationAllocations = await DataController.GetDataList<DonationAllocation>(token);
                    if (donationAllocations.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = donationAllocations;
                    }
                    else
                    {
                        response.Message = "Not found any donation allocation";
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

        public async Task<ResponseMessage> SearchDonationAllocationForTable(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                (List<DonationAllocation> donationAllocations, long count) = await TableDataProvider.GetTableData2<DonationAllocation>(request.Content, token);
                List<DonationAllocationTableViewModel> donationAllocationDetailsViewModels = new List<DonationAllocationTableViewModel>();

                if (donationAllocations.Count > 0)
                {
                    foreach (DonationAllocation donationAllocation in donationAllocations)
                    {
                        donationAllocationDetailsViewModels.Add(await GetTableData(donationAllocation));
                    }
                }
                response.ResponseObj = new
                {
                    data = donationAllocationDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<DonationAllocationStatus, DonationAllocation>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<DonationAllocationTableViewModel> GetTableData(DonationAllocation donationAllocation)
        {
            DonationAllocationTableViewModel donationAllocationDetailsViewModel = new DonationAllocationTableViewModel
            {
                Id = donationAllocation.Id,
                AllocationNo = donationAllocation.DonationAllocationNo,
                Amount = donationAllocation.Amount,
                ValidFromDate = donationAllocation.ValidFromDate,
                ValidToDate = donationAllocation.ValidToDate,
                ValidFromToDateString = Formater.FormatDateddMMyyyy(donationAllocation.ValidFromDate)
                              + " - " + Formater.FormatDateddMMyyyy(donationAllocation.ValidFromDate),
                ValidFromDateString = Formater.FormatDateddMMyyyy(donationAllocation.ValidFromDate),
                ValidToDateString = Formater.FormatDateddMMyyyy(donationAllocation.ValidToDate),
                AllocationNote = donationAllocation.AllocationNote,
                InstituteId = donationAllocation.InstituteId,
                CampusId = donationAllocation.CampusId,
                Status = donationAllocation.Status,
                CapturedBy = donationAllocation.ObjActionHistory.CreatedBy,
                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(donationAllocation.ApplicableTypeId),
                StatusName = Formater.GetEnumValueDescription<DonationAllocationStatus>(donationAllocation.Status),
                Actions = HistoryDetector.GetActionPerformer(donationAllocation.ActionHistory)
            };
            return donationAllocationDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDonationAllocationDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DonationAllocation donationAllocation = await donationAllocationRepository.GetAsync(id);

                    if (donationAllocation != null)
                    {
                        DonationAllocationTableViewModel donationAllocationTableViewModel = new DonationAllocationTableViewModel
                        {
                            AllocationNo = donationAllocation.DonationAllocationNo,
                            Amount = donationAllocation.Amount,
                            ValidFromDateString = Formater.FormatDateddMMyyyy(donationAllocation.ValidFromDate),
                            ValidToDateString = Formater.FormatDateddMMyyyy(donationAllocation.ValidToDate),
                            AllocationNote = donationAllocation.AllocationNote,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(donationAllocation.ApplicableTypeId),
                            Status = donationAllocation.Status,
                            ActionHistory = await HistoryDetector.GetHistory(donationAllocation.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<DonationAllocationStatus>(donationAllocation.Status)
                        };
                        List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync(x => x.DonationAllocationId == donationAllocation.Id);
                        List<DonationAllocationDetailsViewModel> donationAllocationDetailsViewModels = new List<DonationAllocationDetailsViewModel>();

                        foreach (var item in donationAllocationDetails)
                        {
                            DonationCandidate donationCandidate = await donationCandidateRepository.GetAsync(item.CandidateId);
                            DonationAllocationDetailsViewModel donationAllocationDetailsViewModel = new DonationAllocationDetailsViewModel
                            {
                                CandidateNo = donationCandidate.DonationCandidateNo,
                                CandidateName = donationCandidate.CandidateName,
                                ClassName = classNameRepository.Get(classSettingRepository.Get(donationCandidate.ClassSettingId).ClassNameId).Name,
                                EnrollmentDateString = Formater.FormatDateddMMyyyy(donationCandidate.EnrollmentDate),
                            };
                            donationAllocationDetailsViewModels.Add(donationAllocationDetailsViewModel);
                        }
                        donationAllocationTableViewModel.AllocationDetails = donationAllocationDetailsViewModels;
                        response.ResponseObj = donationAllocationTableViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation allocation";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationAllocationAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                DonationAllocation donationAllocation = null;
                List<dynamic> candidatesId = new List<dynamic>();
                if (id > 0)
                {
                    donationAllocation = await donationAllocationRepository.GetAsync(id);
                    if (donationAllocation != null && DataController.IsReturnable(donationAllocation, token))
                    {
                        List<DonationAllocationDetails> donationAllocationDetails1 = await donationAllocationDetailsRepository
                            .FilterListAsync(x => x.DonationAllocationId == donationAllocation.Id);
                        candidatesId.AddRange(donationAllocationDetails1.Select(y => new
                        {
                            candidateId = y.CandidateId,
                            detailsId =
                            y.Id
                        }).ToList());
                    }
                }
                List<DonationCandidate> donationCandidates = await DataController.GetActiveDataListAsync<DonationCandidate>(token);
                List<DonationAllocation> donationAllocations = await donationAllocationRepository
                    .FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && (x.ValidToDate != null ? ((DateTime)x.ValidToDate).Date >= DateTime.UtcNow : true));
                List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository
                    .FilterListAsync(x => donationAllocations.Select(y => y.Id).Contains(x.DonationAllocationId));
                if (donationCandidates.Count > 0)
                {
                    response.ResponseObj = new
                    {
                        candidate = donationCandidates.Where(x => !donationAllocationDetails.Select(y => y.CandidateId).Contains(x.Id)
                            || candidatesId.Select(s => s.candidateId).Contains(x.Id)).ToList(),
                        allocation = donationAllocation,
                        candidatesId = candidatesId
                    };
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
