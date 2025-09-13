using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Donation.DAL.Models;
using Donation.Models;
using Donation.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Donation.BLL
{
    public class CommonOperationBLL
    {
        private readonly DonationDbContext dbContext;
        private readonly IRepository<Donor> donorRepository;
        private readonly IRepository<DonationHead> donationHeadRepository;
        private readonly IRepository<DonationSetting> donationSettingRepository;
        private readonly IRepository<DonationPayable> donationPaybleRepository;
        private readonly IRepository<DonationCollection> donationCollectionRepository;
        private readonly DonationConnectionStrings options;
        public CommonOperationBLL(DonationDbContext dbContext, IOptions<DonationConnectionStrings> options,
            IRepository<Donor> donorRepository, IRepository<DonationHead> donationHeadRepository,
            IRepository<DonationSetting> donationSettingRepository, IRepository<DonationPayable> donationPaybleRepository,
            IRepository<DonationCollection> donationCollectionRepository)
        {
            this.dbContext = dbContext;
            this.donorRepository = donorRepository;
            this.donationHeadRepository = donationHeadRepository;
            this.donationSettingRepository = donationSettingRepository;
            this.donationPaybleRepository = donationPaybleRepository;
            this.donationCollectionRepository = donationCollectionRepository;
            this.options = options.Value;
        }
        public async Task<ResponseMessage> ChangeStatus(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var dataSetting = new { ClassName = "", id = 0, status = 0, operationName = "" };
                dynamic dynamic = JsonConvert.DeserializeObject(request.Content, dataSetting.GetType());
                Type type = Type.GetType($"Common.EntityModels.{dynamic.ClassName}, CommonService");
                if (type != null && dynamic.id > 0)
                {
                    dynamic classObject = Activator.CreateInstance(type);
                    var dataSetting2 = new { ClassName = "", classObject.Id, classObject.Status };
                    dynamic dynamic2 = JsonConvert.DeserializeObject(request.Content, dataSetting2.GetType());
                    Type genericClass = typeof(Repository<>);
                    Type constructedClass = genericClass.MakeGenericType(type);
                    dynamic created = Activator.CreateInstance(constructedClass, dbContext);
                    var data = await created.GetAsync(dynamic2.Id);
                    if (data != null)
                    {
                        data.Status = Convert.ToByte(dynamic2.Status);
                        await created.UpdateAsync(data);
                        response.Message = "Data " + dynamic.operationName + " successfully";
                    }
                    else
                    {
                        response.Message = "Not found any data";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetJournalData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime fromDate = searchKey.FromDate.Date;

                ReportingDataFromDonationViewModel model = new ReportingDataFromDonationViewModel();
                model.DonorList = await donorRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.DonationHeadList = await donationHeadRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.DonationSettingList = await donationSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.DonationPayableList = await donationPaybleRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.DonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date >= fromDate && x.CollectionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetCashBookData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime fromDate = searchKey.FromDate.Date;

                ReportingDataFromDonationViewModel model = new ReportingDataFromDonationViewModel();
                model.DonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetPersonalLedgerData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime fromDate = searchKey.formDate.Date;
                DateTime toDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;

                ReportingDataFromDonationViewModel model = new ReportingDataFromDonationViewModel();
                model.DonorList = await donorRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.DonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                     && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.DonationCollectionList = model.DonationCollectionList.FindAll(x => x.ObjActionHistory.CreatedBy == personId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
