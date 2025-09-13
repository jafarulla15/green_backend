using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Dining.Common;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace Dining.BLL
{
    public class DiningMealManageBLL
    {
        private readonly IRepository<DiningMealManage> diningMealManageRepository;
        private readonly IRepository<DiningMeal> diningMealRepository;
        private readonly DiningBoarderBLL diningBoarderBLL;
        public DiningMealManageBLL(IRepository<DiningMealManage> diningMealManageRepository,
            IRepository<DiningMeal> diningMealRepository, DiningBoarderBLL diningBoarderBLL)
        {
            this.diningMealManageRepository = diningMealManageRepository;
            this.diningMealRepository = diningMealRepository;
            this.diningBoarderBLL = diningBoarderBLL;
        }
        public async Task<ResponseMessage> CreateDiningMealManage(DiningMealManageViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningMealManage>
                    (await diningMealManageRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                DiningMealManage diningMealManage = new DiningMealManage();
                diningMealManage.Id = codeAndId.Id + 1;
                diningMealManage.InstituteId = token.InstituteID;
                diningMealManage.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                diningMealManage.DiningMealManageNo = codeAndId.No;
                diningMealManage.Meals = model.Meals;
                diningMealManage.Boarders = model.Boarders;
                diningMealManage.FromDate = AppHelper.GetDateWithTimeSpan(model.FromDate);
                diningMealManage.ToDate = model.ToDate;
                diningMealManage.Status = (byte)Status.Active;
                (diningMealManage, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningMealManage>("Create", diningMealManage, token);
                DiningMealManage result = await diningMealManageRepository.AddAsync(diningMealManage);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Dining Meal Manage Created Successfully With ID: " + result.DiningMealManageNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Meal Manage! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningMealManage(DiningMealManageViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningMealManage diningMealManage = await diningMealManageRepository.GetAsync((long)model.Id);
                DiningMealManage oldDiningMealManage = HistoryDetector.CloneObject<DiningMealManage>(diningMealManage);
                if (diningMealManage != null)
                {
                    bool isChanges = false;
                    diningMealManage.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    diningMealManage.Meals = model.Meals;
                    diningMealManage.Boarders = model.Boarders;
                    diningMealManage.FromDate = model.FromDate;
                    diningMealManage.ToDate = model.ToDate;

                    diningMealManage = HistoryDetector.ObjectChangeDetector<DiningMealManage>
                        (oldDiningMealManage, diningMealManage, token, out isChanges);
                    if (isChanges)
                    {
                        DiningMealManage result = await diningMealManageRepository.UpdateAsync(diningMealManage);
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Dining Meal Manage Updated Successfully With ID: " + result.DiningMealManageNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.DiningMealManageNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Meal Manage! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningMealManage(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningMealManage diningMealManage = await diningMealManageRepository.GetAsync(id);
                    if (diningMealManage != null && DataController.IsReturnable(diningMealManage, token))
                    {
                        await diningMealManageRepository.DeleteAsync(diningMealManage);
                        response.Message = "Dining Meal Manage Deleted Succesfuly with id: " + diningMealManage.DiningMealManageNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMealManage;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Meal Manage";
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
        public async Task<ResponseMessage> SearchDiningMealManage(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningMealManage diningMealManage = await diningMealManageRepository.GetAsync(id);
                    if (diningMealManage != null && DataController.IsReturnable(diningMealManage, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMealManage;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningBill> diningBills = await DataController.GetDataList<DiningBill>(token);
                    if (diningBills.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBills;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Meal Manage";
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
        public async Task<ResponseMessage> searchDiningMealManageForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<DiningMealManage> diningMealManages, long count) = await TableDataProvider.GetTableData2<DiningMealManage>(request.Content, token);
                List<DiningMealManageTableData> diningMealManageViewModels = new List<DiningMealManageTableData>();

                if (diningMealManages.Count > 0)
                {
                    foreach (DiningMealManage diningMealManage in diningMealManages)
                    {
                        DiningMealManageTableData diningMealManageViewModel = new DiningMealManageTableData
                        {
                            Id = diningMealManage.Id,
                            DiningMealManageNo = diningMealManage.DiningMealManageNo,
                            FromDate = diningMealManage.FromDate,
                            ToDate = diningMealManage.ToDate,
                            FromDateString = Formater.FormatDateddMMyyyy(diningMealManage.FromDate),
                            ToDateString = diningMealManage.ToDate != null ? Formater.FormatDateddMMyyyy(diningMealManage.ToDate) : "Continuing",
                            InstituteId = diningMealManage.InstituteId,
                            CampusId = diningMealManage.CampusId,
                            Status = diningMealManage.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(diningMealManage.Status),
                        };
                        List<long> boarders = JsonConvert.DeserializeObject<List<long>>(diningMealManage.Boarders);
                        diningMealManageViewModel.TotalBoarder = boarders.Count;
                        string MealName = "";
                        if (diningMealManage.ToDate == null)
                        {
                            List<long> Meals = JsonConvert.DeserializeObject<List<long>>(diningMealManage.Meals);
                            foreach (var meal in Meals)
                            {
                                DiningMeal diningMeal = await diningMealRepository.GetAsync(meal);
                                if (diningMeal != null)
                                {
                                    MealName += diningMeal.MealName + ", ";
                                }
                            }
                            MealName = MealName.Substring(0, MealName.Length - 2);
                        }
                        else
                        {
                            MealName = "As per details";
                        }
                        diningMealManageViewModel.TakenMeals = MealName;
                        diningMealManageViewModels.Add(diningMealManageViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = diningMealManageViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, DiningMealManage>(request.Content, "Status", token)
                };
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
                    DiningMealManage diningMealManage = await diningMealManageRepository.GetAsync(id);

                    if (diningMealManage != null)
                    {
                        DiningMealManageTableData diningMealManageViewModel = new DiningMealManageTableData
                        {
                            Id = diningMealManage.Id,
                            DiningMealManageNo = diningMealManage.DiningMealManageNo,
                            FromDateString = Formater.FormatDateddMMyyyy(diningMealManage.FromDate),
                            ToDateString = diningMealManage.ToDate != null ? Formater.FormatDateddMMyyyy(diningMealManage.ToDate) : "Continuing",
                            ActionHistory = await HistoryDetector.GetHistory(diningMealManage.ActionHistory, accessToken),
                            Status = diningMealManage.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(diningMealManage.Status),
                        };
                        List<long> boarders = JsonConvert.DeserializeObject<List<long>>(diningMealManage.Boarders);
                        string MealName = null;
                        diningMealManageViewModel.TotalBoarder = boarders.Count;
                        if (diningMealManage.ToDate != null)
                        {
                            MealName = "Developeing...";
                        }
                        else
                        {
                            List<long> Meals = JsonConvert.DeserializeObject<List<long>>(diningMealManage.Meals);
                            foreach (var meal in Meals)
                            {
                                string name = diningMealRepository.Get(meal).MealName;
                                MealName += name + ", ";
                            }
                        }
                        diningMealManageViewModel.TakenMeals = MealName != null ? MealName.Substring(0, MealName.Length - 2) : "N/A";
                        List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                        foreach (long boarder in boarders)
                        {
                            RequestMessage request = new RequestMessage
                            {
                                Content = boarder.ToString()
                            };
                            var boarderDetails = await diningBoarderBLL.SearchDetails(request, response, token, accessToken);
                            diningBoarderDetailsViewModels.Add((DiningBoarderDetailsViewModel)boarderDetails.ResponseObj);
                        }
                        diningMealManageViewModel.DiningBoarderDetails = diningBoarderDetailsViewModels;
                        response.ResponseObj = diningMealManageViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Meal Manage";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningMealManageAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<DiningBoarder> diningBoarders = await DataController.GetActiveDataListAsync<DiningBoarder>(token);
                if (!string.IsNullOrEmpty(requestMessage.Content))
                {
                    Expression<Func<DiningMealManage, bool>> columnFilterExpression = null;
                    var keys = JsonConvert.DeserializeObject<DiningMealManageViewModel>(requestMessage.Content);
                    columnFilterExpression = x => x.CampusId == token.CampusID && x.InstituteId == token.InstituteID &&
                    x.FromDate.Date <= keys.FromDate.Date && (x.ToDate == null || ((DateTime)x.ToDate).Date >= keys.FromDate.Date)
                    && (keys.Id == null || x.Id != keys.Id) && x.Status == (byte)Status.Active;
                    List<DiningMealManage> diningMealManages = await diningMealManageRepository.FilterListAsync(columnFilterExpression);
                    List<long> bordersId = diningMealManages.SelectMany(x => JsonConvert.DeserializeObject<List<long>>(x.Boarders)).ToList();
                    diningBoarders = diningBoarders.Where(x => !bordersId.Contains(x.Id)).ToList();
                }
                List<DiningBoarderDetailsViewModel> DiningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                foreach (var diningBoarder in diningBoarders)
                {
                    DiningBoarderDetailsViewModel diningBoarderViewModel = new DiningBoarderDetailsViewModel()
                    {
                        Id = diningBoarder.Id,
                        CampusId = diningBoarder.CampusId,
                        DiningBoarderNo = diningBoarder.DiningBoarderNo,
                        PersonId = diningBoarder.PersonId,
                        BoarderName = diningBoarder.BoarderName,
                        PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId)
                    };
                    DiningBoarderDetailsViewModels.Add(diningBoarderViewModel);
                }
                response.ResponseObj = DiningBoarderDetailsViewModels;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningMeal(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<DiningMealViewModel> diningMealViewModels = new List<DiningMealViewModel>();
                List<DiningMeal> diningMeals = await DataController.GetActiveDataListAsync<DiningMeal>(token);
                foreach (DiningMeal item in diningMeals)
                {
                    DiningMealViewModel diningMealViewModel = new DiningMealViewModel
                    {
                        Id = item.Id,
                        InstituteId = item.InstituteId,
                        CampusId = item.CampusId,
                        MealKey = item.MealKey,
                        MealName = item.MealName,
                        IsChecked = true,
                    };
                    diningMealViewModels.Add(diningMealViewModel);
                }
                response.ResponseObj = diningMealViewModels;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> ActivateDeactivateDiningMeal(DiningMealManageViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var diningMealManage = await diningMealManageRepository.GetAsync(model.Id);
                if (diningMealManage != null)
                {
                    (diningMealManage, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningMealManage>(model.ActionName, diningMealManage, token);
                    if (model.Status == (byte)Status.Active)
                    {
                        var mealManageInThisSetting = await diningMealManageRepository.FilterListAsync(x => x.CampusId == diningMealManage.CampusId
                            && x.InstituteId == diningMealManage.InstituteId && ((x.FromDate.Date <= diningMealManage.FromDate.Date && (x.ToDate == null
                            || diningMealManage.FromDate.Date <= ((DateTime)x.ToDate).Date))
                            || (x.FromDate.Date >= diningMealManage.FromDate.Date && (diningMealManage.ToDate == null
                            || ((DateTime)diningMealManage.ToDate).Date >= x.FromDate.Date)))
                            && x.Id != diningMealManage.Id && x.Status == (byte)Status.Active);
                        if (!CheckIfOneMealManageBordersExistsInAnother(mealManageInThisSetting, diningMealManage))
                        {
                            diningMealManage.Status = (byte)model.Status;
                            await diningMealManageRepository.UpdateAsync(diningMealManage);
                            response.Message = AppHelper.GetResponseMessage<DiningMealManage>(model.ActionName);
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.Failed;
                            response.Message = "Already a manage is active within this setting date. To active this please inactive the active one.";
                        }
                    }
                    else
                    {
                        diningMealManage.Status = (byte)model.Status;
                        await diningMealManageRepository.UpdateAsync(diningMealManage);
                        response.Message = AppHelper.GetResponseMessage<DiningMealManage>(model.ActionName);
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public bool CheckIfOneMealManageBordersExistsInAnother(List<DiningMealManage> diningMealManages, DiningMealManage checkingDiningMealManage)
        {
            if (diningMealManages.Count > 0)
            {
                var borderIds = diningMealManages.SelectMany(e => JsonConvert.DeserializeObject<List<long>>(e.Boarders)).ToList();
                var checingBordersId = JsonConvert.DeserializeObject<List<long>>(checkingDiningMealManage.Boarders);
                return borderIds.Intersect(checingBordersId).Count() > 0;
            }
            return false;
        }
    }
}
