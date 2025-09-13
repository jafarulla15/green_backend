using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Dining.DAL.Models;
using Dining.Models;
using Dining.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Dining.BLL
{
    public class CommonOperationBLL
    {
        private readonly DiningDbContext dbContext;
        private readonly IRepository<DiningBill> diningBillRepository;
        private readonly IRepository<DiningBillDetails> diningBillDetailsRepository;
        private readonly IRepository<DiningBoarder> diningBoarderRepository;
        private readonly IRepository<DiningBillCollection> diningBillCollectionRepository;
        private readonly DiningConnectionStrings options;
        public CommonOperationBLL(DiningDbContext dbContext, IOptions<DiningConnectionStrings> options, IRepository<DiningBill> diningBillRepository,
            IRepository<DiningBillDetails> diningBillDetailsRepository, IRepository<DiningBoarder> diningBoarderRepository,
            IRepository<DiningBillCollection> diningBillCollectionRepository)
        {
            this.dbContext = dbContext;
            this.diningBillRepository = diningBillRepository;
            this.diningBillDetailsRepository = diningBillDetailsRepository;
            this.diningBoarderRepository = diningBoarderRepository;
            this.diningBillCollectionRepository = diningBillCollectionRepository;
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

                ReportingDataFromDiningViewModel model = new ReportingDataFromDiningViewModel();
                model.DiningBillList = await diningBillRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.BillMonth.Date >= fromDate && x.BillMonth.Date <= toDate && x.Status == (byte)Status.Active);
                model.DiningBillDetailsList = await diningBillDetailsRepository.FilterListAsync(x => model.DiningBillList.Select(y => y.Id).Contains(x.DiningBillId));
                model.DiningBillCollectionList = await diningBillCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date >= fromDate && x.CollectionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.DiningBoarderList = await diningBoarderRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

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

                DateTime fromDate = searchKey.FromDate.Date;
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;

                ReportingDataFromDiningViewModel model = new ReportingDataFromDiningViewModel();
                model.DiningBillCollectionList = await diningBillCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.DiningBoarderList = await diningBoarderRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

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

                ReportingDataFromDiningViewModel model = new ReportingDataFromDiningViewModel();
                model.DiningBoarderList = await diningBoarderRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                model.DiningBillCollectionList = await diningBillCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.DiningBillCollectionList = model.DiningBillCollectionList.FindAll(x => x.ObjActionHistory.CreatedBy == personId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetStudentLedgerData(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ReportingDataFromDiningViewModel model = new ReportingDataFromDiningViewModel();
                model.DiningBillList = await diningBillRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                model.DiningBillDetailsList = await diningBillDetailsRepository.FilterListAsync(x => model.DiningBillList.Select(y => y.Id).Contains(x.DiningBillId));
                model.DiningBillCollectionList = await diningBillCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)TransferStatus.Approved);
                model.DiningBoarderList = await diningBoarderRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.PersonTypeId == (byte)PersonType.Student);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetStudentStatementData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long studentId = JsonConvert.DeserializeObject<long>(request.Content);
                ReportingDataFromDiningViewModel model = new ReportingDataFromDiningViewModel();

                model.DiningBoarder = await diningBoarderRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.PersonId == studentId && x.PersonTypeId == (byte)PersonType.Student);
                model.DiningBillList = await diningBillRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.DiningBillDetailsList = await diningBillDetailsRepository.FilterListAsync(x => model.DiningBillList.Select(y => y.Id).Contains(x.DiningBillId) 
                    && x.BoarderId == model.DiningBoarder.Id);
                model.DiningBillCollectionList = await diningBillCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.BoarderId == model.DiningBoarder.Id && x.Status == (byte)TransferStatus.Approved);
                
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
