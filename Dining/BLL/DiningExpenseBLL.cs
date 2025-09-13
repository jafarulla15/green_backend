using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Dining.Common;
using Newtonsoft.Json;

namespace Dining.BLL
{
    public class DiningExpenseBLL
    {
        private readonly IRepository<DiningExpense> diningExpenseRepository;
        public DiningExpenseBLL(IRepository<DiningExpense> diningExpenseRepository)
        {
            this.diningExpenseRepository = diningExpenseRepository;
        }
        public async Task<ResponseMessage> CreateDiningExpense(DiningExpenseViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningExpense>
                    (await diningExpenseRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                DiningExpense diningExpense = new DiningExpense();
                diningExpense.Id = codeAndId.Id + 1;
                diningExpense.InstituteId = token.InstituteID;
                diningExpense.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                diningExpense.DiningExpenseNo = codeAndId.No;
                diningExpense.ExpenseDate = AppHelper.GetDateWithTimeSpan(model.ExpenseDate);
                diningExpense.ExpenseHeadId = model.ExpenseHeadId;
                diningExpense.IsStockProduct = model.IsStockProduct;
                diningExpense.ProductName = model.ProductName;
                diningExpense.Qty = model.Qty;
                diningExpense.Unit = model.Unit;
                diningExpense.Rate = model.Rate;
                diningExpense.VoucherId = model.VoucherId;
                diningExpense.Note = model.Note;
                diningExpense.Amount = model.Amount;
                diningExpense.Status = (byte)ExpenseVoucherStatus.Created;
                (diningExpense, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningExpense>("Create", diningExpense, token);
                DiningExpense result = await diningExpenseRepository.AddAsync(diningExpense);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Dining Expense Created Successfully With ID: " + result.DiningExpenseNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Expense! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningExpense(DiningExpenseViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningExpense diningExpense = await diningExpenseRepository.GetAsync((long)model.Id);
                DiningExpense oldDiningExpense = HistoryDetector.CloneObject<DiningExpense>(diningExpense);
                if (diningExpense != null)
                {
                    bool isChanges = false;
                    diningExpense.Status = model.Status > 0 ? (byte)model.Status : diningExpense.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (diningExpense, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningExpense>(model.ActionName, diningExpense, token);
                    }
                    else
                    {
                        diningExpense.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        diningExpense.ExpenseDate = model.ExpenseDate;
                        diningExpense.ExpenseHeadId = model.ExpenseHeadId;
                        diningExpense.IsStockProduct = model.IsStockProduct;
                        diningExpense.ProductName = model.ProductName;
                        diningExpense.Qty = model.Qty;
                        diningExpense.Unit = model.Unit;
                        diningExpense.Rate = model.Rate;
                        diningExpense.VoucherId = model.VoucherId;
                        diningExpense.Note = model.Note;
                        diningExpense.Amount = model.Amount;

                        diningExpense = HistoryDetector.ObjectChangeDetector<DiningExpense>(oldDiningExpense, diningExpense, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        DiningExpense result = await diningExpenseRepository.UpdateAsync(diningExpense);
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Dining Expense Updated Successfully With ID: " + result.DiningExpenseNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.ExpenseNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Expense! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningExpense(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningExpense diningExpense = await diningExpenseRepository.GetAsync(id);
                    if (diningExpense != null && DataController.IsReturnable(diningExpense, token) && diningExpense.VoucherId == null)
                    {
                        await diningExpenseRepository.DeleteAsync(diningExpense);
                        response.Message = "Dining Expense Deleted Successfully with id: " + diningExpense.DiningExpenseNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningExpense;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Expense";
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
        public async Task<ResponseMessage> searchDiningExpenseForTable(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<DiningExpense> diningExpenses, MonthYearSelector monthYearSelector) = (new List<DiningExpense>(), new MonthYearSelector());
                var setting = new { searchKey = new { data = new Object(), obj = new Object() }, isVoucherId = false };
                dynamic searchKey = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                bool isForVoucher = searchKey.isVoucherId;
                var s = searchKey.searchKey;
                if (isForVoucher)
                {
                    diningExpenses = await DataController.GetDataList<DiningExpense>(token);
                    diningExpenses = diningExpenses.FindAll(x => x.ObjActionHistory.CreatedBy == token.UserID);
                }
                else
                {
                    string data = JsonConvert.SerializeObject(searchKey.searchKey);
                    (diningExpenses, monthYearSelector) = await DataController.GetFilteredDataWithMonthAndYears<DiningExpense>("ExpenseDate", data, token);
                }
                List<DiningExpenseDetailsViewModel> diningExpenseDetailsViewModels = new List<DiningExpenseDetailsViewModel>();

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                List<ExpenseHead> expenseHeads = await ApiHelper.ApiPostAsync<List<ExpenseHead>>("0", "ExpenseHead/search", accessToken);
                expenseHeads = expenseHeads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.DiningExpense);

                List<ExpenseVoucher> expenseVouchers = await ApiHelper.ApiPostAsync<List<ExpenseVoucher>>("0", "ExpenseVoucher/search", accessToken);

                List<StockProduct> stockProducts = await ApiHelper.ApiPostAsync<List<StockProduct>>("0", "StockProduct/search", accessToken);

                if (diningExpenses != null)
                {
                    foreach (DiningExpense diningExpense in diningExpenses)
                    {
                        DiningExpenseDetailsViewModel diningExpenseDetailsViewModel = new DiningExpenseDetailsViewModel
                        {
                            Id = diningExpense.Id,
                            ExpenseNo = diningExpense.DiningExpenseNo,
                            ExpenseHeadName = expenseHeads.Find(x => x.Id == diningExpense.ExpenseHeadId).Name,
                            Amount = diningExpense.Amount,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(diningExpense.ExpenseDate),
                            CreatedByName = users.Find(x => x.Id == diningExpense.ObjActionHistory.CreatedBy).FullName,
                            CreatedDate = diningExpense.ObjActionHistory.CreatedDate,
                            Note = diningExpense.Note,
                            Qty = diningExpense.Qty,
                            Unit = diningExpense.Unit,
                            Rate = diningExpense.Rate,
                            VoucherIdString = diningExpense.VoucherId > 0 ? expenseVouchers.Find(x => x.Id == diningExpense.VoucherId).ExpenseVoucherNo : null,
                            InstituteId = diningExpense.InstituteId,
                            CampusId = diningExpense.CampusId,
                            Status = diningExpense.Status,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(diningExpense.Status),
                            ExpenseDate = diningExpense.ExpenseDate,
                            VoucherId = diningExpense.VoucherId,
                            CreatedBy = diningExpense.ObjActionHistory.CreatedBy,
                            Responsible = diningExpense.ResponsibleId > 0 ? users.Find(x => x.Id == diningExpense.ResponsibleId).FullName :
                                users.Find(x => x.Id == diningExpense.ObjActionHistory.CreatedBy).FullName
                        };
                        if (expenseHeads.Count > 0)
                        {
                            ExpenseHead expenseHead = expenseHeads
                                .Where(x => x.Id == diningExpense.ExpenseHeadId).FirstOrDefault();
                            if (expenseHead.ParentId == 0)
                            {
                                diningExpenseDetailsViewModel.ExpenseHeadName = expenseHead.Name;
                            }
                            else
                            {
                                while (expenseHead.ParentId > 0)
                                {
                                    ExpenseHead expenseHeadParent = expenseHeads.Where(x => x.Id == expenseHead.ParentId).FirstOrDefault();
                                    diningExpenseDetailsViewModel.ExpenseHeadName = expenseHeadParent.Name
                                        + " > " + expenseHead.Name;
                                    expenseHead.ParentId = expenseHeadParent.ParentId;
                                }
                            }
                        }
                        int result = 0;
                        if (int.TryParse(diningExpense.ProductName, out result))
                        {
                            var product = stockProducts.Find(x => x.Id == (long)result);
                            if (product != null)
                                diningExpenseDetailsViewModel.ProductName = product != null ? Formater.GetStockProductNameWithAttrValue(product) : null;
                            diningExpenseDetailsViewModel.ItemName = diningExpenseDetailsViewModel.ProductName;
                        }
                        else
                        {
                            diningExpenseDetailsViewModel.ProductName = diningExpense.ProductName;
                            diningExpenseDetailsViewModel.ItemName = diningExpense.ProductName;
                        };

                        diningExpenseDetailsViewModels.Add(diningExpenseDetailsViewModel);
                    }
                    if (diningExpenses != null)
                    {
                        response.ResponseObj = new { data = diningExpenseDetailsViewModels, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Dining Expense";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningExpense(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningExpense diningExpense = await diningExpenseRepository.GetAsync(id);
                    if (diningExpense != null && DataController.IsReturnable(diningExpense, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningExpense;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningExpense> diningExpenses = await DataController.GetDataList<DiningExpense>(token);
                    if (diningExpenses != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningExpenses;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Expense";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DiningExpense diningExpense = await diningExpenseRepository.GetAsync(id);
                    if (diningExpense != null)
                    {
                        long productId;

                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                        ExpenseHead expenseHead = await ApiHelper.ApiPostAsync<ExpenseHead>(diningExpense.ExpenseHeadId.ToString(), "ExpenseHead/search", accessToken);

                        ExpenseVoucher expenseVoucher = await ApiHelper.ApiPostAsync<ExpenseVoucher>(diningExpense.VoucherId.ToString(), "ExpenseVoucher/search", accessToken);

                        List<StockProduct> stockProducts = await ApiHelper.ApiPostAsync<List<StockProduct>>("0", "StockProduct/search", accessToken);

                        DiningExpenseDetailsViewModel diningExpenseDetailsViewModel = new DiningExpenseDetailsViewModel
                        {
                            Id = diningExpense.Id,
                            ExpenseNo = diningExpense.DiningExpenseNo,
                            ExpenseDateString = Formater.FormatDateddMMyyyy(diningExpense.ExpenseDate),
                            ExpenseHeadName = expenseHead.Name,
                            IsStockProductStatus = diningExpense.IsStockProduct == true ? "Stock Product" : "Non-Stock Product",
                            ProductName = Int64.TryParse(diningExpense.ProductName, out productId) == true ? stockProducts.Find(x => x.Id == productId).ProductName : diningExpense.ProductName,
                            Qty = diningExpense.Qty,
                            Rate = diningExpense.Rate,
                            VoucherNo = diningExpense.VoucherId != null ? expenseVoucher.ExpenseVoucherNo : null,
                            Note = diningExpense.Note,
                            Amount = diningExpense.Amount,
                            ActionHistory = await HistoryDetector.GetHistory(diningExpense.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(diningExpense.Status),
                            Responsible = diningExpense.ResponsibleId > 0 ? users.Find(x => x.Id == diningExpense.ResponsibleId).FullName :
                                users.Find(x => x.Id == diningExpense.ObjActionHistory.CreatedBy).FullName
                        };
                        response.ResponseObj = diningExpenseDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Expense";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningExpenseAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<DiningExpense> diningExpenses = await DataController.GetDataList<DiningExpense>(token);
                string[] units = diningExpenses.Where(x => x.Unit != null).Select(x => x.Unit).Distinct().ToArray();
                List<ExpenseHead> expenseHeads = await ApiHelper.ApiPostAsync<List<ExpenseHead>>("0", "ExpenseHead/search", accessToken);
                List<StockProduct> diningStockProducts = await ApiHelper.ApiPostAsync<List<StockProduct>>("0", "StockProduct/search", accessToken);
                expenseHeads = expenseHeads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.DiningExpense);
                diningStockProducts = diningStockProducts.FindAll(x => x.StockProductType == (byte)StockProductType.DiningStockProduct);
                if (expenseHeads.Count > 0)
                {
                    foreach (ExpenseHead expenseHead in expenseHeads)
                    {
                        while (expenseHead.ParentId > 0)
                        {
                            expenseHead.Name = expenseHeads
                                .Where(x => x.Id == expenseHead.ParentId).FirstOrDefault().Name + " > " + expenseHead.Name;
                            expenseHead.ParentId = expenseHeads
                                .Where(x => x.Id == expenseHead.ParentId).FirstOrDefault().ParentId;
                        }
                    }
                    response.ResponseObj = new { expenseHeads = expenseHeads, diningStockProducts = diningStockProducts, units = units };
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
