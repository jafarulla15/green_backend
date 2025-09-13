using BalanceTransfer.DAL.Models;
using BalanceTransfer.Models;
using BalanceTransfer.Repository;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class CommonOperationBLL
    {
        private readonly BalanceTransferDbContext dbContext;
        private readonly IRepository<BankAccount> bankAccountRepository;
        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        private readonly IRepository<SupplierCompany> supplierComanyRepository;
        private readonly IRepository<ExternalPerson> externalPersonRepository;
        private readonly IRepository<BankTransfer> bankTransferRepository;
        private readonly IRepository<MobileBankingTransfer> mobileBankTransferRepository;
        private readonly IRepository<InternalTransfer> internalTransferRepository;
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        private readonly BalanceTransferConnectionStrings options;
        AuditLog auditLog = new AuditLog();
        public CommonOperationBLL(BalanceTransferDbContext dbContext, IOptions<BalanceTransferConnectionStrings> options,
            IRepository<BankAccount> bankAccountRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
            IRepository<SupplierCompany> supplierComanyRepository, IRepository<ExternalPerson> externalPersonRepository,
            IRepository<BankTransfer> bankTransferRepository, IRepository<MobileBankingTransfer> mobileBankTransferRepository,
            IRepository<InternalTransfer> internalTransferRepository, IRepository<ExternalTransfer> externalTransferRepository)
        {
            this.dbContext = dbContext;
            this.bankAccountRepository = bankAccountRepository;
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
            this.supplierComanyRepository = supplierComanyRepository;
            this.externalPersonRepository = externalPersonRepository;
            this.bankTransferRepository = bankTransferRepository;
            this.mobileBankTransferRepository = mobileBankTransferRepository;
            this.internalTransferRepository = internalTransferRepository;
            this.externalTransferRepository = externalTransferRepository;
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
                ////response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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

                ReportingDataFromBalanceTransferViewModel model = new ReportingDataFromBalanceTransferViewModel();
                model.BankAccountList = await bankAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.MobileBankingAccountList = await mobileBankingAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SupplierCompanyList = await supplierComanyRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.ExternalPersonList = await externalPersonRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.BankTransferList = await bankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date >= fromDate && x.TransectionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.MobileBankingTransferList = await mobileBankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date >= fromDate && x.TransectionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.InternalTransferList = await internalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate >= fromDate && x.TransferDate <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.ExternalTransferList = await externalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate >= fromDate && x.TransferDate <= toDate && x.Status == (byte)TransferStatus.Approved);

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

                ReportingDataFromBalanceTransferViewModel model = new ReportingDataFromBalanceTransferViewModel();
                model.BankAccountList = await bankAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.MobileBankingAccountList = await mobileBankingAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SupplierCompanyList = await supplierComanyRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.ExternalPersonList = await externalPersonRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                model.BankTransferList = await bankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                model.MobileBankingTransferList = await mobileBankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                model.InternalTransferList = await internalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                model.ExternalTransferList = await externalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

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

                ReportingDataFromBalanceTransferViewModel model = new ReportingDataFromBalanceTransferViewModel();
                model.BankAccountList = await bankAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.MobileBankingAccountList = await mobileBankingAccountRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SupplierCompanyList = await supplierComanyRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.ExternalPersonList = await externalPersonRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                model.BankTransferList = await bankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested) && x.RequestBy == personId);

                model.MobileBankingTransferList = await mobileBankTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.MobileBankingTransferList = model.MobileBankingTransferList.FindAll(x => x.ObjActionHistory.RequestedBy == personId);

                model.InternalTransferList = await internalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested)
                    && (x.SentBy == personId || x.SentTo == personId));

                model.ExternalTransferList = await externalTransferRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.TransferDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.ExternalTransferList = model.ExternalTransferList.FindAll(x => x.ObjActionHistory.RequestedBy == personId);
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
