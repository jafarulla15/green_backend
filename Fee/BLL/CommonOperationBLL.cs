using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Fee.DAL.Models;
using Fee.Models;
using Fee.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Fee.BLL
{
    public class CommonOperationBLL
    {
        private readonly FeeDbContext dbContext;
        private readonly IRepository<Fees> feesRepository;
        private readonly IRepository<FeeSetting> feeSettingRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly FeeConnectionStrings options;
        AuditLog auditLog = new AuditLog();
        public CommonOperationBLL(FeeDbContext dbContext, IOptions<FeeConnectionStrings> options, IRepository<Fees> feesRepository,
            IRepository<FeeSetting> feeSettingRepository, IRepository<FeeCollection> feeCollectionRepository, IRepository<FeeCollectionDetails>
            feeCollectionDetailsRepository, IRepository<FeePayable> feePayableRepository)
        {
            this.dbContext = dbContext;
            this.feesRepository = feesRepository;
            this.feeSettingRepository = feeSettingRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
            this.feePayableRepository = feePayableRepository;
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

                ReportingDataFromFeeViewModel model = new ReportingDataFromFeeViewModel();
                model.FeesList = await feesRepository.FilterListAsync(x => (x.InstituteId == 0 || x.InstituteId == token.InstituteID) && (x.CampusId == 0 || x.CampusId == token.CampusID));
                model.FeeSettingList = await feeSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date >= fromDate && x.CollectedDate.Date <= toDate && x.Status == (byte)FeeCollectionStatus.Approved);
                model.FeeCollectionDetailsList = await feeCollectionDetailsRepository.FilterListAsync(x => model.FeeCollectionList.Select(y => y.Id).Contains(x.FeeCollectionId));
                model.FeePayableList = await feePayableRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);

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

                ReportingDataFromFeeViewModel model = new ReportingDataFromFeeViewModel();
                model.FeesList = await feesRepository.FilterListAsync(x => (x.InstituteId == 0 || x.InstituteId == token.InstituteID) && (x.CampusId == 0 || x.CampusId == token.CampusID));
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date <= toDate && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.FeeCollectionDetailsList = await feeCollectionDetailsRepository.FilterListAsync(x => model.FeeCollectionList.Select(y => y.Id).Contains(x.FeeCollectionId));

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

                ReportingDataFromFeeViewModel model = new ReportingDataFromFeeViewModel();
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date <= toDate && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested) && x.CollectedBy == personId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
