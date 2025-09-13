using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using System.Transactions;

namespace Education.BLL
{
    public class SWDonationAllocationPayableBLL
    {
        private readonly IRepository<DonationAllocation> donationAllocationRepository;
        private readonly IRepository<SwAllocationPayable> swAllocationPayableRepository;
        private readonly IRepository<DonationAllocationDetails> donationAllocationDetailsRepository;
        private readonly IRepository<DonationCandidate> donationCandidateRepository;
        private readonly IRepository<Student> studentRepository;
        List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();
        public SWDonationAllocationPayableBLL(IRepository<DonationAllocation> donationAllocationRepository, IRepository<SwAllocationPayable> swAllocationPayableRepository,
            IRepository<DonationAllocationDetails> donationAllocationDetailsRepository, IRepository<DonationCandidate> donationCandidateRepository,
            IRepository<Student> studentRepository)
        {
            this.donationAllocationRepository = donationAllocationRepository;
            this.swAllocationPayableRepository = swAllocationPayableRepository;
            this.donationAllocationDetailsRepository = donationAllocationDetailsRepository;
            this.donationCandidateRepository = donationCandidateRepository;
            this.studentRepository = studentRepository;
        }
        public async Task<bool> CreateSwDonationAllocationPayable(UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            try
            {
                List<DonationAllocation> donationAllocations = await donationAllocationRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                x.ValidFromDate <= DateTime.UtcNow && (x.ValidToDate >= DateTime.UtcNow || x.ValidToDate == null) &&
                x.Status == (byte)DonationAllocationStatus.Approved);
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    foreach (DonationAllocation donationAllocation in donationAllocations)
                    {
                        byte applicableTypeId = (byte)donationAllocation.ApplicableTypeId;

                        if (applicableTypeId == (byte)ApplicableType.Once)
                        {
                            await CreateOnceSwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Yearly)
                        {
                            await CreateYearlySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Halfyearly)
                        {
                            await CreateHalfYearlySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Quarterly)
                        {
                            await CreateQuarterlySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Monthly)
                        {
                            await CreateMonthlySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Weekly)
                        {
                            await CreateWeeklySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                        else if (applicableTypeId == (byte)ApplicableType.Daily)
                        {
                            await CreateDailySwAllocationPayable(token, donationAllocation, accessToken);
                        }
                    }
                    if (swAllocationPayables.Count > 0)
                    {
                        await swAllocationPayableRepository.AddRangeAsync(swAllocationPayables);
                    }
                    transaction.Complete();
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }
        private async Task CreateOnceSwAllocationPayable(UserAuthorization token, DonationAllocation donationAllocation, string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                SwAllocationPayable swAllocationPayable = await swAllocationPayableRepository.FilterOneAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.CandidateId == details.CandidateId && x.AllocationId ==
                details.DonationAllocationId);
                if (swAllocationPayable == null)
                {
                    await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, donationAllocation.ValidFromDate, accessToken);
                }
            }
        }
        private async Task CreateYearlySwAllocationPayable(UserAuthorization token, DonationAllocation donationAllocation, string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.CandidateId == details.CandidateId &&
                                x.ApplicableTypeId == (int)ApplicableType.Yearly);

                double yearCount = Math.Ceiling((DateTime.UtcNow - Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays / 365);
                if (paidSwDonation.Count() < yearCount)
                {
                    for (int i = paidSwDonation.Count(); i < yearCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddYears(i);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task CreateHalfYearlySwAllocationPayable(UserAuthorization token,
            DonationAllocation donationAllocation, string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.CandidateId == details.CandidateId &&
                                x.ApplicableTypeId == (int)ApplicableType.Halfyearly);

                double halfYearCount = Math.Ceiling(((DateTime.UtcNow - Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays / 30) / 6);
                if (paidSwDonation.Count() < halfYearCount)
                {
                    for (int i = paidSwDonation.Count(); i < halfYearCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddMonths(i * 6);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task CreateQuarterlySwAllocationPayable(UserAuthorization token,
            DonationAllocation donationAllocation, string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.CandidateId == details.CandidateId &&
                                x.ApplicableTypeId == (int)ApplicableType.Quarterly);

                double monthCount = Math.Ceiling(((DateTime.UtcNow - Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays / 30) / 3);
                if (paidSwDonation.Count() < monthCount)
                {
                    for (int i = paidSwDonation.Count(); i < monthCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddMonths(i * 4);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task CreateMonthlySwAllocationPayable(UserAuthorization token, DonationAllocation donationAllocation,
            string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.CandidateId == details.CandidateId &&
                                x.ApplicableTypeId == (int)ApplicableType.Monthly);

                var monthCount = Math.Ceiling((DateTime.UtcNow - Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays / 30);
                if (paidSwDonation.Count() < monthCount)
                {
                    for (int i = paidSwDonation.Count(); i < monthCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddMonths(i);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task CreateWeeklySwAllocationPayable(UserAuthorization token, DonationAllocation donationAllocation,
            string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.CandidateId == details.CandidateId &&
                                x.ApplicableTypeId == (int)ApplicableType.Weekly);

                double weekCount = Math.Ceiling(Convert.ToDouble((DateTime.UtcNow - Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays / 7));
                if (paidSwDonation.Count() < weekCount)
                {
                    for (int i = paidSwDonation.Count(); i < weekCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddDays(i * 7);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task CreateDailySwAllocationPayable(UserAuthorization token,
            DonationAllocation donationAllocation, string accessToken)
        {
            List<DonationAllocationDetails> donationAllocationDetails = await donationAllocationDetailsRepository.FilterListAsync
                (x => x.DonationAllocationId == donationAllocation.Id);

            List<SwAllocationPayable> swAllocationPayables = new List<SwAllocationPayable>();

            foreach (DonationAllocationDetails details in donationAllocationDetails)
            {
                List<SwAllocationPayable> paidSwDonation = await swAllocationPayableRepository.FilterListAsync
                (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.CandidateId == details.CandidateId && x.ApplicableTypeId == (int)ApplicableType.Daily);

                double daysCount = Math.Ceiling(Convert.ToDouble((DateTime.UtcNow -
                    Convert.ToDateTime(donationAllocation.ValidFromDate)).TotalDays));
                if (paidSwDonation.Count() < daysCount)
                {
                    for (int i = paidSwDonation.Count(); i < daysCount; i++)
                    {
                        var applicableDate = donationAllocation.ValidFromDate.AddDays(i);
                        await AssignDataIntoSwAllocationPayable(details, donationAllocation, token, applicableDate, accessToken);
                    }
                }
            }
        }
        private async Task AssignDataIntoSwAllocationPayable(DonationAllocationDetails details,
            DonationAllocation donationAllocation, UserAuthorization token, DateTime applicableDate, string accessToken)
        {
            CodeAndId codeAndId;
            if (swAllocationPayables.Count == 0)
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await swAllocationPayableRepository.GetAsync(),
                    donationAllocation.CampusId, donationAllocation.InstituteId, accessToken);
            }
            else
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync(swAllocationPayables,
                    donationAllocation.CampusId, donationAllocation.InstituteId, accessToken);
            }
            SwAllocationPayable swAllocationPayable = new SwAllocationPayable
            {
                Id = codeAndId.Id + 1,
                SwAllocationPayableNo = codeAndId.No,
                ApplicableTypeId = donationAllocation.ApplicableTypeId,
                Amount = donationAllocation.Amount,
                AllocationId = donationAllocation.Id,
                CandidateId = details.CandidateId,
                ApplicableDate = applicableDate,
                AppliedDate = DateTime.UtcNow,
                CaptureDate = DateTime.UtcNow,
                CampusId = token.CampusID,
                InstituteId = token.InstituteID,
                CapturedBy = token.UserID,
                Status = (byte)Status.Active
            };
            swAllocationPayables.Add(swAllocationPayable);
        }
        public async Task<ResponseMessage> SearchSWDonationPaybleForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<SwAllocationPayable> swAllocationPayables, MonthYearSelector monthYearSelector) = await DataController
                   .GetFilteredDataWithMonthAndYears<SwAllocationPayable>("ApplicableDate", request.Content, token);

                List<SwDonationPayableDetailsViewModel> swAllocationPayableDetailsViewModels = new List<SwDonationPayableDetailsViewModel>();

                if (swAllocationPayables.Count > 0)
                {
                    foreach (SwAllocationPayable swAllocationPayable in swAllocationPayables)
                    {
                        DonationCandidate donationCandidate = await donationCandidateRepository.GetAsync(swAllocationPayable.CandidateId);
                        SwDonationPayableDetailsViewModel swAllocationPayableDetailsViewModel = new SwDonationPayableDetailsViewModel
                        {
                            Id = swAllocationPayable.Id,
                            SwDonationPayableNo = swAllocationPayable.SwAllocationPayableNo,
                            CandidateName = donationCandidate.CandidateName,
                            CandidateNo = donationCandidate.DonationCandidateNo,
                            StudentNo = studentRepository.Get(donationCandidate.StudentId).StudentNo,
                            Amount = swAllocationPayable.Amount,
                            AppliedDate = swAllocationPayable.ApplicableDate,
                            AppliedDateString = Formater.FormatDateddMMyyyy(swAllocationPayable.ApplicableDate),
                            ApplicableTypeName = Enum.GetName(typeof(ApplicableType), swAllocationPayable.ApplicableTypeId),
                            InstituteId = swAllocationPayable.InstituteId,
                            CampusId = swAllocationPayable.CampusId,
                            Status = swAllocationPayable.Status,
                        };
                        swAllocationPayableDetailsViewModels.Add(swAllocationPayableDetailsViewModel);
                    }
                    if (swAllocationPayables != null)
                    {
                        response.ResponseObj = new { data = swAllocationPayableDetailsViewModels, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Donation Allocation Payble";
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
