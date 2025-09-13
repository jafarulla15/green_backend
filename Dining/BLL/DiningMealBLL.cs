using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Dining.Common;
using Newtonsoft.Json;

namespace Dining.BLL
{
    public class DiningMealBLL
    {
        private readonly IRepository<DiningMeal> diningMealRepository;
        public DiningMealBLL(IRepository<DiningMeal> diningMealRepository)
        {
            this.diningMealRepository = diningMealRepository;
        }
        public async Task<ResponseMessage> CreateDiningMeal(DiningMealViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningMeal>
                    (await diningMealRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                List<DiningMeal> diningMeals = await DataController.GetDataList<DiningMeal>(token);
                byte diningMealNumberId = 0;
                var keyValue = Enum.GetValues(typeof(DiningMealNumber));

                foreach (var key in keyValue)
                {
                    DiningMeal item = diningMeals.Where(x => x.DiningMealNumberId == (int)key).FirstOrDefault();
                    if (item == null)
                    {
                        diningMealNumberId = (byte)((int)key);
                        break;
                    }
                }
                DiningMeal diningMeal = new DiningMeal();
                diningMeal.Id = codeAndId.Id + 1;
                diningMeal.InstituteId = token.InstituteID;
                diningMeal.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                diningMeal.DiningMealNo = codeAndId.No;
                diningMeal.DiningMealNumberId = diningMealNumberId;
                diningMeal.MealName = model.MealName;
                diningMeal.MealSize = model.MealSize;
                diningMeal.MealTime = model.MealTime;
                diningMeal.MealKey = model.MealKey;
                diningMeal.MealSequence = model.MealSequence;
                diningMeal.MealRate = model.MealRate;
                diningMeal.Status = (byte)Status.Active;
                (diningMeal, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningMeal>("Create", diningMeal, token);
                DiningMeal result = await diningMealRepository.AddAsync(diningMeal);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Dining Meal Created Successfully With ID: " + result.DiningMealNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Meal! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningMeal(DiningMealViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningMeal diningMeal = await diningMealRepository.GetAsync((long)model.Id);
                DiningMeal oldDiningMeal = HistoryDetector.CloneObject<DiningMeal>(diningMeal);
                if (diningMeal != null)
                {
                    bool isChanges = false;
                    diningMeal.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    diningMeal.MealName = model.MealName;
                    diningMeal.MealSize = model.MealSize;
                    diningMeal.MealTime = model.MealTime;
                    diningMeal.MealSequence = model.MealSequence;
                    diningMeal.MealKey = model.MealKey;
                    diningMeal.MealRate = model.MealRate;

                    diningMeal = HistoryDetector.ObjectChangeDetector<DiningMeal>(oldDiningMeal, diningMeal, token, out isChanges);
                    if (isChanges)
                    {
                        DiningMeal result = await diningMealRepository.UpdateAsync(diningMeal);
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Dining Meal updated Successfully With ID: " + result.DiningMealNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.MealNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Meal! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningMeal(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningMeal diningMeal = await diningMealRepository.GetAsync(id);
                    if (diningMeal != null && DataController.IsReturnable(diningMeal, token))
                    {
                        await diningMealRepository.DeleteAsync(diningMeal);
                        response.Message = "Dining Meal Deleted Succesfully with id: " + diningMeal.DiningMealNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMeal;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Meal";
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
        public async Task<ResponseMessage> searchDiningMealForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<DiningMeal> diningMeals, long count) = await TableDataProvider.GetTableData2<DiningMeal>(request.Content, token);
                List<DiningMealDetailsViewModel> diningMealDetailsViewModels = new List<DiningMealDetailsViewModel>();

                if (diningMeals.Count > 0)
                {
                    foreach (DiningMeal diningMeal in diningMeals)
                    {
                        DiningMealDetailsViewModel diningMealDetailsViewModel = new DiningMealDetailsViewModel
                        {
                            Id = diningMeal.Id,
                            MealNo = diningMeal.DiningMealNo,
                            MealName = diningMeal.MealName,
                            MealSize = diningMeal.MealSize,
                            MealTime = diningMeal.MealTime,
                            MealTimeString = Formater.FormatTime12Hour(diningMeal.MealTime),
                            InstituteId = diningMeal.InstituteId,
                            CampusId = diningMeal.CampusId,
                            Status = diningMeal.Status,
                            MealSequence = diningMeal.MealSequence,
                            MealKey = diningMeal.MealKey,
                            MealRate = diningMeal.MealRate,
                            StatusName = Formater.GetEnumValueDescription<Status>(diningMeal.Status)
                        };
                        diningMealDetailsViewModels.Add(diningMealDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = diningMealDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, DiningMeal>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningMeal(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningMeal diningMeal = await diningMealRepository.GetAsync(id);
                    if (diningMeal != null && DataController.IsReturnable(diningMeal, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMeal;
                    }

                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningMeal> diningMeals = await DataController.GetDataList<DiningMeal>(token);
                    if (diningMeals.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMeals;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Meal";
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
                    DiningMeal diningMeal = await diningMealRepository.GetAsync(id);

                    if (diningMeal != null)
                    {
                        DiningMealDetailsViewModel diningMealDetailsViewModel = new DiningMealDetailsViewModel
                        {
                            CampusId = diningMeal.CampusId,
                            InstituteId = diningMeal.InstituteId,
                            MealNo = diningMeal.DiningMealNo,
                            MealName = diningMeal.MealName,
                            MealSize = diningMeal.MealSize,
                            MealTime = diningMeal.MealTime,
                            MealTimeString = Formater.FormatTime12Hour(diningMeal.MealTime),
                            MealRate = diningMeal.MealRate != null ? diningMeal.MealRate : 0,
                            ActionHistory = await HistoryDetector.GetHistory(diningMeal.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(diningMeal.Status)
                        };
                        response.ResponseObj = diningMealDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Meal";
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
