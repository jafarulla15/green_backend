using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using System.Transactions;

namespace Education.BLL
{
    public class SwDonationPayableBLL
    {
        private readonly IRepository<DonationSetting> donationSettingRepository;
        private readonly IRepository<DonationPayable> donationPayableRepository;
        private readonly IRepository<Donor> donorRepository;
        List<DonationPayable> donationPayables = new List<DonationPayable>();
        public SwDonationPayableBLL(IRepository<DonationSetting> donationSettingRepository, IRepository<DonationPayable> donationPayableRepository,
            IRepository<Donor> donorRepository)
        {
            this.donationSettingRepository = donationSettingRepository;
            this.donationPayableRepository = donationPayableRepository;
            this.donorRepository = donorRepository;
        }
        public async Task<ResponseMessage> SearchDoantionPaybleForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<DonationPayable> donationPayables, MonthYearSelector monthYearSelector) = await DataController
                    .GetFilteredDataWithMonthAndYears<DonationPayable>("AppliedDate", request.Content, token);
                List<DonationPayableDetailsViewModel> donationPayableViewModels = new List<DonationPayableDetailsViewModel>();

                if (donationPayables.Count > 0)
                {
                    foreach (DonationPayable donationPayable in donationPayables)
                    {
                        DonationPayableDetailsViewModel donationPayableViewModel = new DonationPayableDetailsViewModel
                        {
                            Id = donationPayable.Id,
                            DonationPayableNo = donationPayable.DonationPayableNo,
                            DonationTypeName = Formater.GetEnumValueDescription<DonationType>((byte)DonationType.GeneralDonation),
                            DonorName = donorRepository.Get(donationPayable.DonorId).Name,
                            Amount = donationPayable.Amount,
                            AppliedDate = donationPayable.ApplicableFor,
                            AppliedDateString = Formater.FormatDateddMMyyyy(donationPayable.ApplicableFor),
                            ApplicableTypeName = Enum.GetName(typeof(ApplicableType), donationPayable.ApplicableTypeId),
                            InstituteId = donationPayable.InstituteId,
                            CampusId = donationPayable.CampusId,
                            Status = donationPayable.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(donationPayable.Status),
                        };
                        donationPayableViewModels.Add(donationPayableViewModel);
                    }
                    if (donationPayables != null)
                    {
                        response.ResponseObj = new { data = donationPayableViewModels, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Donation Payble";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<bool> CreateDonationPayable(UserAuthorization token, string accessToken)
        {
            try
            {
                List<DonationSetting> donationSettings = await donationSettingRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                x.FromDate <= DateTime.UtcNow && x.Status == (byte)Status.Active);
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    foreach (DonationSetting donationSetting in donationSettings)
                    {
                        byte applicableTypeId = donationSetting.ApplicableTypeId;

                        List<DonationPayable> paidDonation = await donationPayableRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.DonationSettingId ==
                            donationSetting.Id && x.ApplicableTypeId == applicableTypeId);
                        await Insert(donationSetting, paidDonation, token, accessToken);
                    }
                    if (donationPayables.Count > 0)
                    {
                        await donationPayableRepository.AddRangeAsync(donationPayables);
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
        public async Task Insert(DonationSetting donationSetting, List<DonationPayable> donationPayable, UserAuthorization token, string accessToken)
        {
            List<DateTime> dateTimes = ApplicableDateCounter.GetDateTimes(donationSetting.ApplicableTypeId, await GetPayableStartDate(donationSetting));
            decimal amount = (dateTimes.Count() * donationSetting.DonationAmount) - donationPayable.Sum(x => x.Amount);
            if (donationPayable.Count() < dateTimes.Count)
            {
                for (int i = donationPayable.Count(); i < dateTimes.Count; i++)
                {
                    await AssignDataIntoDonationPayable(donationSetting, token, dateTimes[i], accessToken);
                }
            }
            else if (amount != 0)
            {
                donationPayables.Add(await AssignDataIntoDonationPayableByAmount(donationSetting, token, amount, accessToken));
            }
        }
        private async Task<DonationPayable> AssignDataIntoDonationPayableByAmount(DonationSetting donationSetting,
            UserAuthorization token, decimal amount, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = new CodeAndId();
                if (donationPayables.Count == 0)
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationPayable>(await donationPayableRepository.GetAsync()
                        , donationSetting.CampusId > 0 ? donationSetting.CampusId : token.CampusID,
                        donationSetting.InstituteId > 0 ? donationSetting.InstituteId : token.InstituteID, accessToken);
                }
                else
                {
                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DonationPayable>(donationPayables,
                        donationSetting.CampusId > 0 ? donationSetting.CampusId : token.CampusID,
                        donationSetting.InstituteId > 0 ? donationSetting.InstituteId : token.InstituteID, accessToken);
                }
                DonationPayable donationPayable = new DonationPayable
                {
                    Id = codeAndId.Id + 1,
                    DonationPayableNo = codeAndId.No,
                    ApplicableTypeId = donationSetting.ApplicableTypeId,
                    DonorId = donationSetting.DonorId,
                    DonationSettingId = donationSetting.Id,
                    Amount = donationSetting.DonationAmount,
                    ApplicableFor = DateTime.UtcNow,
                    AppliedDate = DateTime.UtcNow,
                    CampusId = token.CampusID,
                    DonationTypeId = donationSetting.DonationTypeId,
                    InstituteId = token.InstituteID,
                    Status = (byte)Status.Active
                };
                return donationPayable;
            }
            catch (Exception ex)
            {

            }
            return null;
        }
        private async Task AssignDataIntoDonationPayable(DonationSetting donationSetting, UserAuthorization token,
            DateTime applicableDate, string accessToken)
        {
            CodeAndId codeAndId;
            if (donationPayables.Count == 0)
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await donationPayableRepository.GetAsync(),
                    donationSetting.CampusId > 0 ? donationSetting.CampusId : token.CampusID,
                    donationSetting.InstituteId > 0 ? donationSetting.InstituteId : token.InstituteID, accessToken);
            }
            else
            {
                codeAndId = await IdGenerator.GenerateBaseClassIdAsync(donationPayables, donationSetting.CampusId,
                    donationSetting.InstituteId, accessToken);
            }
            DonationPayable donationPayable = new DonationPayable
            {
                Id = codeAndId.Id + 1,
                DonationPayableNo = codeAndId.No,
                ApplicableTypeId = donationSetting.ApplicableTypeId,
                DonorId = donationSetting.DonorId,
                DonationSettingId = donationSetting.Id,
                Amount = donationSetting.DonationAmount,
                ApplicableFor = applicableDate,
                AppliedDate = DateTime.UtcNow,
                CampusId = token.CampusID,
                DonationTypeId = donationSetting.DonationTypeId,
                InstituteId = token.InstituteID,
                Status = (byte)Status.Active
            };
            donationPayables.Add(donationPayable);
        }
        private async Task<DateTime> GetPayableStartDate(DonationSetting donationSetting)
        {
            Donor donor = await donorRepository.GetAsync(donationSetting.DonorId);
            if (donor.ObjActionHistory.CreatedDate > donationSetting.FromDate)
                return donor.ObjActionHistory.CreatedDate;
            return donationSetting.FromDate;
        }
    }
}
