using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.DAL.Models;
using Expense.Models;
using Expense.Repository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class CommonOperationBLL
    {
        private readonly ExpenseDbContext dbContext;
        private readonly IRepository<FixedExpensePayable> fixedExpensePaybleRepository;
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly ExpenseConnectionStrings options;
        AuditLog auditLog = new AuditLog();
        public CommonOperationBLL(ExpenseDbContext dbContext, IOptions<ExpenseConnectionStrings> options,
            IRepository<FixedExpensePayable> fixedExpensePaybleRepository, IRepository<FixedExpense> fixedExpenseRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<ExpenseHead> expenseHeadRepository)
        {
            this.dbContext = dbContext;
            this.fixedExpensePaybleRepository = fixedExpensePaybleRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.expenseHeadRepository = expenseHeadRepository;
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

                ReportingDataFromExpenseViewModel model = new ReportingDataFromExpenseViewModel();
                model.FixedExpensePayableList = await fixedExpensePaybleRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.FixedExpenseList = await fixedExpenseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.FixedExpenseDate.Date >= fromDate && x.FixedExpenseDate.Date <= toDate && x.Status == (byte)ExpenseVoucherStatus.Approved);
                model.ExpenseVoucherList = await expenseVoucherRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.ExpenseDate != null && ((DateTime)x.ExpenseDate).Date >= fromDate && ((DateTime)x.ExpenseDate).Date <= toDate && x.Status == (byte)ExpenseVoucherStatus.Approved);
                model.ExpenseHeadList = await expenseHeadRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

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

                ReportingDataFromExpenseViewModel model = new ReportingDataFromExpenseViewModel();
                model.FixedExpenseList = await fixedExpenseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.FixedExpenseDate.Date <= toDate && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.ExpenseVoucherList = await expenseVoucherRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && (x.Status == (byte)ExpenseVoucherStatus.Approved || x.Status == (byte)ExpenseVoucherStatus.Submitted || x.Status == (byte)ExpenseVoucherStatus.Audited));
                model.ExpenseVoucherList = model.ExpenseVoucherList.FindAll(x => x.ObjActionHistory.SubmittedDate != null && ((DateTime)x.ObjActionHistory.SubmittedDate).Date <= toDate);
                model.ExpenseHeadList = await expenseHeadRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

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

                ReportingDataFromExpenseViewModel model = new ReportingDataFromExpenseViewModel();
                model.ExpenseVoucherList = await expenseVoucherRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                     && (x.Status == (byte)ExpenseVoucherStatus.Approved || x.Status == (byte)ExpenseVoucherStatus.Submitted || x.Status == (byte)ExpenseVoucherStatus.Audited));
                model.ExpenseVoucherList = model.ExpenseVoucherList.FindAll(x => x.ObjActionHistory.SubmittedDate != null
                && ((DateTime)x.ObjActionHistory.SubmittedDate).Date <= toDate && x.ObjActionHistory.SubmittedBy == personId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
    }
}
