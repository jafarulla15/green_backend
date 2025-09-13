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
    public class SwDonationDistributionBLL
    {
        private readonly IRepository<DonationDistribution> donationDistributionRepository;
        private readonly IRepository<DonationCandidate> donationCandidateRepository;
        private readonly IRepository<DonationAllocation> donationAllocationRepository;
        private readonly IRepository<DonationDistributionDetails> donationDistributionDetailsRepository;
        private readonly SwDonationCandidateBLL donationCandidateBLL;
        public SwDonationDistributionBLL(IRepository<DonationDistribution> donationDistributionRepository,
            IRepository<DonationAllocation> donationAllocationRepository,
            IRepository<DonationDistributionDetails> donationDistributionDetailsRepository,
            SwDonationCandidateBLL donationCandidateBLL, IRepository<DonationCandidate> donationCandidateRepository)
        {
            this.donationDistributionRepository = donationDistributionRepository;
            this.donationCandidateRepository = donationCandidateRepository;
            this.donationAllocationRepository = donationAllocationRepository;
            this.donationDistributionDetailsRepository = donationDistributionDetailsRepository;
            this.donationCandidateBLL = donationCandidateBLL;
        }
        public async Task<ResponseMessage> SaveDonationDistribution(DonationDistributionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model.Amount > 0)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationDistribution>
                        (await donationDistributionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                        token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    long detailsId = await IdGenerator.GenerateChildClassIdAsync<DonationDistributionDetails>
                        (await donationDistributionDetailsRepository.GetAsync());
                    List<DonationDistributionDetails> donationDistributionDetails = new List<DonationDistributionDetails>();
                    DonationDistribution donationDistribution = new DonationDistribution()
                    {
                        Id = codeAndId.Id + 1,
                        Amount = model.Amount,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        InstituteId = token.InstituteID,
                        DonationDistributionNo = codeAndId.No,
                        CandidateId = model.CandidateId,
                        ExpenseHeadId = model.ExpenseHeadId,
                        DistributionDate = AppHelper.GetDateWithTimeSpan(model.DistributionDate),
                        Note = model.Note,
                        Status = (byte)ExpenseVoucherStatus.Created
                    };
                    (donationDistribution, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationDistribution>("Create",
                        donationDistribution, token);
                    foreach (DonationDistributionDetailsViewModel item in model.DonationDistributionDetails)
                    {
                        if (item.Amount > 0)
                        {
                            DonationDistributionDetails donationDistributionDetail = new DonationDistributionDetails()
                            {
                                Id = detailsId + 1,
                                Amount = item.Amount,
                                ApplicableTypeId = item.ApplicableTypeId,
                                DonationDistributionId = donationDistribution.Id,
                                AllocationId = item.AllocationId
                            };
                            donationDistributionDetails.Add(donationDistributionDetail);
                        }
                        detailsId++;
                    }
                    using (var transcation = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        DonationDistribution result = await donationDistributionRepository.AddAsync(donationDistribution);
                        List<DonationDistributionDetails> distributionDetailsResult = await donationDistributionDetailsRepository.AddRangeAsync(donationDistributionDetails);
                        transcation.Complete();
                        response.StatusCode = (byte)StatusCode.Success;
                        response.Message = "Donation distribution successfully.";
                    }
                    #region
                    //if (donationDistributionDetails.Count > 0)
                    //{
                    //    List<DonationDistributionDetails> distributionDetailsResult = await donationDistributionDetailsRepository.AddRangeAsync(donationDistributionDetails);
                    //    if (distributionDetailsResult.Count > 0)
                    //    {
                    //        if (model.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque)
                    //        {
                    //            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                    //            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                    //            bankTransfer.Deposit = model.Amount;
                    //            bankTransfer.RequestBy = token.UserID;
                    //            bankTransfer.TransferFromForm = (byte)TransferFromForm.SwDonationDistribution;
                    //            bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                    //            bankTransfer.Status = (byte)TransferStatus.Requested;
                    //            bankTransfer.Note = "This transaction if form donation distribution with id-" + result.Id;

                    //            response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token);
                    //            if (response.ResponseObj != null)
                    //            {
                    //                response.StatusCode = (byte)StatusCode.Success;
                    //                response.Message = "Donation distribution successfully.";
                    //            }
                    //            else
                    //            {
                    //                await donationDistributionRepository.DeleteAsync(result);
                    //                await donationDistributionDetailsRepository.DeleteRangeAsync(distributionDetailsResult);
                    //                response.StatusCode = (byte)StatusCode.Failed;
                    //                response.Message = "Failed to donate.";
                    //            }
                    //        }
                    //        else if (model.PaymentModeId == (byte)PaymentMode.DepositeToBank)
                    //        {
                    //            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                    //            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                    //            bankTransfer.Deposit = model.Amount;
                    //            bankTransfer.RequestBy = token.UserID;
                    //            bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                    //            bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                    //            bankTransfer.TransferFromForm = (byte)TransferFromForm.SwDonationDistribution;
                    //            bankTransfer.Status = (byte)TransferStatus.Requested;
                    //            bankTransfer.Note = "This transaction if form donation distribution with id-" + result.Id;

                    //            response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token);
                    //            if (response.ResponseObj != null)
                    //            {
                    //                response.StatusCode = (byte)StatusCode.Success;
                    //                response.Message = "Donation distribution successfully.";
                    //            }
                    //            else
                    //            {
                    //                await donationDistributionRepository.DeleteAsync(result);
                    //                await donationDistributionDetailsRepository.DeleteRangeAsync(distributionDetailsResult);
                    //                response.StatusCode = (byte)StatusCode.Failed;
                    //                response.Message = "Failed to donate.";
                    //            }
                    //        }
                    //        else if (model.PaymentModeId == (byte)PaymentMode.MobileBanking)
                    //        {
                    //            MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                    //            mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                    //            mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                    //            mobileBankTransfer.Deposit = model.Amount;
                    //            mobileBankTransfer.RequestBy = token.UserID;
                    //            mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                    //            mobileBankTransfer.TransferFrom = (byte)TransferFromForm.SwDonationDistribution;
                    //            mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                    //            mobileBankTransfer.Note = "This transaction if form donation distribution with id-" + result.Id;

                    //            response = await mobileBankTransferBLL.CreateMobileBankingTransfer(mobileBankTransfer, response, token);
                    //            if (response.ResponseObj != null)
                    //            {
                    //                response.StatusCode = (byte)StatusCode.Success;
                    //                response.Message = "Donation distribution successfully.";
                    //            }
                    //            else
                    //            {
                    //                await donationDistributionRepository.DeleteAsync(result);
                    //                await donationDistributionDetailsRepository.DeleteRangeAsync(distributionDetailsResult);
                    //                response.StatusCode = (byte)StatusCode.Failed;
                    //                response.Message = "Failed to donate.";
                    //            }
                    //        }
                    //        else
                    //        {
                    //            foreach (var item in distributionDetailsResult)
                    //            {
                    //                DonationCandidate candidate = await donationCandidateRepository.GetAsync(donationDistribution.CandidateId);
                    //                StudentGurdianViewModel gurdianInfo = JsonConvert.DeserializeObject<StudentGurdianViewModel>(candidate.GurdianInformation);
                    //                Student student = await studentRepository.GetAsync(gurdianInfo.StudentId);
                    //                Campus campus = await campusRepository.GetAsync(student.CampusId);
                    //                Institute institute = await instituteRepository.GetAsync(student.InstituteId);
                    //                string candidateDetails = " received amount " + donationDistribution.Amount.ToString("N2") + " from donation fund on "
                    //                    + Formater.FormatDateddMMyyyy(donationDistribution.DistributionDate)
                    //                + ".\n-" + institute.InstituteName;
                    //                await studentsBLL.SendMessage(16, student, token, candidateDetails);
                    //            }
                    //            response.StatusCode = (byte)StatusCode.Success;
                    //            response.Message = "Donation distribution successfully.";
                    //        }

                    //    }
                    //    else
                    //    {
                    //        await donationDistributionRepository.DeleteAsync(result);
                    //        response.StatusCode = (byte)StatusCode.Failed;
                    //        response.Message = "Donation distribution failed.";
                    //    }
                    //}
                    #endregion

                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Minimum amount is needed for donation distribution.";
                }
            }
            catch (Exception e)
            {
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonationDistribution(DonationDistributionViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DonationDistribution donationDistribution = await donationDistributionRepository.GetAsync(model.Id);
                DonationDistribution oldDonationDistribution = HistoryDetector.CloneObject<DonationDistribution>(donationDistribution);
                long detailsId = await IdGenerator.GenerateChildClassIdAsync<DonationDistributionDetails>
                        (await donationDistributionDetailsRepository.GetAsync());
                if (donationDistribution != null)
                {
                    List<DonationDistributionDetails> addAbleDonationDistributionDetails = new List<DonationDistributionDetails>();
                    List<DonationDistributionDetails> updateAbleDonationDistributionDetails = new List<DonationDistributionDetails>();
                    donationDistribution.Amount = model.Amount;
                    donationDistribution.DistributionDate = model.DistributionDate;
                    donationDistribution.Note = model.Note;
                    donationDistribution.ExpenseHeadId = model.ExpenseHeadId;
                    HistoryDetector.ObjectChangeDetector<DonationDistribution>(oldDonationDistribution, donationDistribution, token, out bool sse);
                    foreach (DonationDistributionDetailsViewModel item in model.DonationDistributionDetails)
                    {
                        if (item.Id > 0)
                        {
                            DonationDistributionDetails donationDistributionDetails = await donationDistributionDetailsRepository
                                .GetAsync(item.Id);
                            donationDistributionDetails.Amount = item.Amount;
                            updateAbleDonationDistributionDetails.Add(donationDistributionDetails);
                        }
                        else
                        {
                            if (item.Amount > 0)
                            {
                                DonationDistributionDetails donationDistributionDetail = new DonationDistributionDetails()
                                {
                                    Id = detailsId + 1,
                                    Amount = item.Amount,
                                    ApplicableTypeId = item.ApplicableTypeId,
                                    DonationDistributionId = donationDistribution.Id,
                                    AllocationId = item.AllocationId
                                };
                                addAbleDonationDistributionDetails.Add(donationDistributionDetail);
                            }
                            detailsId++;
                        }
                    }
                    using (var transcation = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        DonationDistribution result = await donationDistributionRepository.UpdateAsync(donationDistribution);
                        List<DonationDistributionDetails> distributionDetailsResult = await donationDistributionDetailsRepository
                            .UpdateRangeAsync(updateAbleDonationDistributionDetails);
                        await donationDistributionDetailsRepository.AddRangeAsync(addAbleDonationDistributionDetails);
                        transcation.Complete();
                        response.StatusCode = (byte)StatusCode.Success;
                        response.Message = "Donation distribution updated successfully.";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Minimum amount is needed for donation distribution.";
                }
            }
            catch (Exception e)
            {
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationDistributionForTable(ResponseMessage response,
            RequestMessage requestObject, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<DonationDistribution> donationDistributions, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<DonationDistribution>("DistributionDate", requestObject.Content, token);
                List<DonationDistributionTableViewModel> donationDistributionTableViewModels = new List<DonationDistributionTableViewModel>();

                if (donationDistributions.Count > 0)
                {
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    foreach (DonationDistribution donationDistribution in donationDistributions)
                    {
                        DonationDistributionTableViewModel donationDistributionTableViewModel = new DonationDistributionTableViewModel
                        {
                            Id = donationDistribution.Id,
                            Amount = donationDistribution.Amount,
                            DistributionNo = donationDistribution.DonationDistributionNo,
                            CandidateName = donationCandidateRepository.Get(donationDistribution.CandidateId).CandidateName,
                            DistributionDate = donationDistribution.DistributionDate,
                            DistributionDateString = Formater.FormatDateddMMyyyy(donationDistribution.DistributionDate),
                            Note = donationDistribution.Note,
                            InstituteId = donationDistribution.InstituteId,
                            CampusId = donationDistribution.CampusId,
                            Status = donationDistribution.Status,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(donationDistribution.Status),
                            Responsible = users.Find(x => x.Id == donationDistribution.ObjActionHistory.CreatedBy).FullName,
                            CreatedBy = donationDistribution.ObjActionHistory.CreatedBy,
                            Actions = HistoryDetector.GetActionPerformer(donationDistribution.ActionHistory)
                        };
                        donationDistributionTableViewModels.Add(donationDistributionTableViewModel);
                    }
                }
                if (donationDistributionTableViewModels.Count > 0)
                {
                    response.ResponseObj = new { data = donationDistributionTableViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation distribution";
                }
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
                    DonationDistribution donationDistribution = await donationDistributionRepository.GetAsync(id);

                    if (donationDistribution != null)
                    {
                        UserViewModel user = new UserViewModel();
                        if (donationDistribution.ResponsibleId > 0)
                            user = await ApiHelper.ApiPostAsync<UserViewModel>(donationDistribution.ResponsibleId.ToString(), "User/search", accessToken);

                        Student student = await ApiHelper.ApiPostAsync<Student>(donationCandidateRepository.Get(donationDistribution.CandidateId).StudentId.ToString(), "Student/search", accessToken);

                        DonationDistributionTableViewModel donationDistributionTableViewModel = new DonationDistributionTableViewModel
                        {
                            Id = donationDistribution.Id,
                            DistributionNo = donationDistribution.DonationDistributionNo,
                            StudentNo = student.StudentNo,
                            CandidateName = donationCandidateRepository.Get(donationDistribution.CandidateId).CandidateName,
                            DistributionDateString = Formater.FormatDateddMMyyyy(donationDistribution.DistributionDate),
                            Amount = donationDistribution.Amount,
                            Note = donationDistribution.Note,
                            InstituteId = donationDistribution.InstituteId,
                            CampusId = donationDistribution.CampusId,
                            ActionHistory = await HistoryDetector.GetHistory(donationDistribution.ActionHistory, accessToken),
                            Responsible = user != null ? user.FullName : null,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(donationDistribution.Status)
                        };
                        response.ResponseObj = donationDistributionTableViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any donation Distribution";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationDistributionAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                List<DonationCandidate> donationCandidates = await DataController.GetActiveDataListAsync<DonationCandidate>(token);
                DonationCandidate donationCandidate = donationCandidates.Find(x => x.Id == id);
                if (donationCandidate != null)
                {
                    DonationDistributionAddViewModel donationDistributionAddViewModel = new DonationDistributionAddViewModel();
                    RequestMessage requestMessage1 = new RequestMessage
                    {
                        Content = JsonConvert.SerializeObject(donationCandidate.Id)
                    };
                    ResponseMessage responseMessage = new ResponseMessage();
                    await donationCandidateBLL.SearchCandidateDetails(requestMessage1, responseMessage, token, accessToken);
                    donationDistributionAddViewModel.CandidateDetailsViewModel =
                        (DonationCandidateDetailsViewModel)responseMessage.ResponseObj;

                    List<DonationDistribution> donationDistributions = await donationDistributionRepository.FilterListAsync(x =>
                        x.CandidateId == id);
                    List<DonationDistributionDetails> donationDistributionDetails1 = await donationDistributionDetailsRepository.FilterListAsync(x =>
                     donationDistributions.Select(y => y.Id).Contains(x.DonationDistributionId));

                    var paybles = await DataController.GetDataList<SwAllocationPayable>(token);
                    var swPayables = paybles.FindAll(x => x.CandidateId == donationCandidate.Id);
                    var swDonationPayables = swPayables.GroupBy(x => x.AllocationId).ToList();
                    foreach (IEnumerable<SwAllocationPayable> swDonationPayable in swDonationPayables)
                    {
                        List<DonationDistributionDetails> donationDistributionDetails = donationDistributionDetails1.Where(x =>
                            x.AllocationId == swDonationPayable.FirstOrDefault().AllocationId).ToList();
                        decimal payableAmount = swDonationPayable.Sum(x => x.Amount);
                        decimal totalPaidAmount = 0;
                        decimal dueAmount = 0;
                        if (donationDistributionDetails.Count > 0)
                        {
                            totalPaidAmount = donationDistributionDetails.Sum(x => x.Amount);
                        }
                        dueAmount = payableAmount - totalPaidAmount;
                        DonationAllocation donationAllocation = await donationAllocationRepository.GetAsync(swDonationPayable
                            .FirstOrDefault().AllocationId);
                        SwDonationPayableViewModel swDonationPayableViewModel = new SwDonationPayableViewModel()
                        {
                            AllocationId = donationAllocation.Id,
                            CandidateId = swDonationPayable.FirstOrDefault().CandidateId,
                            DistributionName = donationAllocation.DonationAllocationNo
                            + ' ' + donationAllocation.AllocationNote,
                            Amount = dueAmount,
                            PayingAmount = 0,
                            PayableAmount = dueAmount,
                            ApplicableTypeId = donationAllocation.ApplicableTypeId
                        };
                        donationDistributionAddViewModel.swDonationPayableViewModels.Add(swDonationPayableViewModel);
                    }
                    List<ExpenseHead> heads = await ApiHelper.ApiPostAsync<List<ExpenseHead>>("0", "ExpenseHead/search", accessToken);
                    List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.DonationDistribution && x.Status == (byte)Status.Active);

                    response.ResponseObj = new
                    {
                        data = donationDistributionAddViewModel,
                        expenseHeads = Formater.GetFormatedExpenseHead(expenseHeads)
                    };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationDistributionToUpdate(RequestMessage request,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                DonationDistribution donationDistribution = await donationDistributionRepository.GetAsync(id);
                if (donationDistribution != null && DataController.IsReturnable(donationDistribution, token))
                {
                    List<DonationDistributionDetails> addedDonationDistributionDetails = await donationDistributionDetailsRepository
                        .FilterListAsync(x => x.DonationDistributionId == id);
                    DonationCandidate donationCandidate = await donationCandidateRepository.GetAsync(donationDistribution.CandidateId);

                    DonationDistributionAddViewModel donationDistributionAddViewModel = new DonationDistributionAddViewModel();
                    RequestMessage requestMessage1 = new RequestMessage
                    {
                        Content = JsonConvert.SerializeObject(donationCandidate.Id)
                    };
                    ResponseMessage responseMessage = new ResponseMessage();
                    await donationCandidateBLL.SearchCandidateDetails(requestMessage1, responseMessage, token, accessToken);
                    donationDistributionAddViewModel.CandidateDetailsViewModel =
                        (DonationCandidateDetailsViewModel)responseMessage.ResponseObj;

                    List<DonationDistribution> donationDistributions = await donationDistributionRepository.FilterListAsync(x =>
                        x.CandidateId == id);
                    List<DonationDistributionDetails> donationDistributionDetails1 = await donationDistributionDetailsRepository.FilterListAsync(x =>
                     donationDistributions.Select(y => y.Id).Contains(x.DonationDistributionId));

                    var paybles = await DataController.GetDataList<SwAllocationPayable>(token);
                    var swPayables = paybles.FindAll(x => x.CandidateId == donationCandidate.Id);
                    var swDonationPayables = swPayables.GroupBy(x => x.AllocationId).ToList();
                    foreach (IEnumerable<SwAllocationPayable> swDonationPayable in swDonationPayables)
                    {
                        List<DonationDistributionDetails> donationDistributionDetails = donationDistributionDetails1.Where(x =>
                         x.AllocationId == swDonationPayable.FirstOrDefault().AllocationId).ToList();
                        decimal payableAmount = swDonationPayable.Sum(x => x.Amount);
                        decimal totalPaidAmount = 0;
                        decimal totalPaidInThisDistribution = 0;
                        decimal dueAmount = 0;
                        var distibutionDetails = addedDonationDistributionDetails
                            .Where(x => x.AllocationId == swDonationPayable.FirstOrDefault().AllocationId).FirstOrDefault();
                        if (distibutionDetails != null)
                            totalPaidInThisDistribution = distibutionDetails.Amount;
                        if (donationDistributionDetails.Count > 0)
                        {
                            totalPaidAmount += donationDistributionDetails.Sum(x => x.Amount);
                        }
                        dueAmount = payableAmount - totalPaidAmount;
                        DonationAllocation donationAllocation = await donationAllocationRepository.GetAsync(swDonationPayable
                            .FirstOrDefault().AllocationId);
                        SwDonationPayableViewModel swDonationPayableViewModel = new SwDonationPayableViewModel()
                        {
                            Id = distibutionDetails.Id,
                            AllocationId = donationAllocation.Id,
                            CandidateId = swDonationPayable.FirstOrDefault().CandidateId,
                            DistributionName = donationAllocation.DonationAllocationNo
                            + ' ' + donationAllocation.AllocationNote,
                            Amount = dueAmount + totalPaidInThisDistribution,
                            PayingAmount = totalPaidInThisDistribution,
                            ApplicableTypeId = donationAllocation.ApplicableTypeId,
                            PayableAmount = dueAmount
                        };
                        donationDistributionAddViewModel.swDonationPayableViewModels.Add(swDonationPayableViewModel);
                    }
                    List<ExpenseHead> heads = await ApiHelper.ApiPostAsync<List<ExpenseHead>>("0", "ExpenseHead/search", accessToken);
                    List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.DonationDistribution && x.Status == (byte)Status.Active);

                    response.ResponseObj = new
                    {
                        data = donationDistributionAddViewModel,
                        updata = donationDistribution,
                        expenseHeads = Formater.GetFormatedExpenseHead(expenseHeads)
                    };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<Object> GetDonationDistributionForVoucher(UserAuthorization token)
        {
            List<DonationDistributionForVoucher> tableDataVMs = new List<DonationDistributionForVoucher>();
            try
            {
                List<DonationDistribution> donationDistributions = await donationDistributionRepository.FilterListAsync(x =>
                    x.ObjActionHistory.CreatedBy == token.UserID);

                List<ExpenseHead> heads = await DataController.GetDataList<ExpenseHead>(token);
                List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.DonationDistribution);
                if (donationDistributions.Count > 0)
                {
                    foreach (DonationDistribution item in donationDistributions)
                    {
                        DonationDistributionForVoucher tableDataVM = new DonationDistributionForVoucher
                        {
                            Id = item.Id,
                            Amount = item.Amount,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(item.DistributionDate),
                            ExpenseDate = item.DistributionDate,
                            ExpenseNo = item.DonationDistributionNo,
                            ExpenseHeadName = Formater.GetFormatedExpenseHeadName(expenseHeads, item.ExpenseHeadId),
                            CandidateId = item.CandidateId,
                            InstituteId = item.InstituteId,
                            CampusId = item.CampusId,
                            Status = item.Status,
                            VoucherId = item.VoucherId,
                            ItemName = "Donation distribution of " + donationCandidateRepository.Get(item.CandidateId).CandidateName
                        };
                        tableDataVMs.Add(tableDataVM);
                    }
                }
            }
            catch (Exception e)
            {

            }
            return new { data = tableDataVMs };
        }
    }
}
