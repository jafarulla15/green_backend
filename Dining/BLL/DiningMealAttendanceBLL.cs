using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Dining.Common;
using Newtonsoft.Json;
using System.Dynamic;

namespace Dining.BLL
{
    public class DiningMealAttendanceBLL
    {
        private readonly IRepository<DiningMealAttendance> diningMealAttendanceRepository;
        private readonly IRepository<DiningBoarder> diningBoarderRepository;
        private readonly IRepository<DiningMeal> diningMealRepository;
        private readonly DiningBoarderBLL diningBoarderBLL;
        private readonly IRepository<DiningStockAdjustment> diningStockAdjustmentRepository;
        private readonly IRepository<DiningMealManage> diningMealManageRepository;
        public DiningMealAttendanceBLL(IRepository<DiningMealAttendance> diningMealAttendanceRepository,
            IRepository<DiningBoarder> diningBoarderRepository, IRepository<DiningMeal> diningMealRepository,
            DiningBoarderBLL diningBoarderBLL, IRepository<DiningStockAdjustment> diningStockAdjustmentRepository,
            IRepository<DiningMealManage> diningMealManageRepository)
        {
            this.diningMealAttendanceRepository = diningMealAttendanceRepository;
            this.diningBoarderRepository = diningBoarderRepository;
            this.diningMealRepository = diningMealRepository;
            this.diningBoarderBLL = diningBoarderBLL;
            this.diningStockAdjustmentRepository = diningStockAdjustmentRepository;
            this.diningMealManageRepository = diningMealManageRepository;
        }
        public async Task<ResponseMessage> CreateDiningMealManage(DiningMealAttendanceViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningMealAttendance>
                        (await diningMealAttendanceRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    DiningMealAttendance diningMealManage = new DiningMealAttendance
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        DiningMealAttendanceNo = codeAndId.No,
                        MealDate = AppHelper.GetDateWithTimeSpan(model.MealDate),
                        BoarderWithTakenMeal = model.BoarderWithTakenMeal,
                        Status = (byte)DiningMealStatus.Taken
                    };
                    (diningMealManage, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningMealAttendance>("Create", diningMealManage, token);
                    DiningMealAttendance result = await diningMealAttendanceRepository.AddAsync(diningMealManage);

                    if (result != null)
                    {
                        response.Message = "Dining meal attendance created successfully.";
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to Create dining meal attendance! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> CreateMealAttendanceByMealManage(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                bool decision = JsonConvert.DeserializeObject<bool>(requestMessage.Content);
                DateTime date = decision ? DateTime.Now : DateTime.UtcNow.AddDays(-1);

                DiningStockAdjustment diningStockAdjustment = await diningStockAdjustmentRepository.FilterOneAsync(
                    x => x.AdjustmentForMonth.Month == date.Month && x.AdjustmentForMonth.Year == date.Year);
                if (diningStockAdjustment == null)
                {
                    List<DiningMealAttendance> diningMealAttendances = await DataController.GetDataList<DiningMealAttendance>(token);
                    DiningMealAttendance lastAttendance = diningMealAttendances.OrderBy(x => x.MealDate).LastOrDefault();
                    DateTime lastAttendanceDate = lastAttendance != null ? lastAttendance.MealDate : DateTime.UtcNow.AddDays(1);
                    List<DiningMeal> diningMeals = await DataController.GetBothCampusAndInstituteData<DiningMeal>(x =>
                        x.Status == (byte)Status.Active, token);
                    List<DiningMealAttendance> addedDiningMealAttendances = new List<DiningMealAttendance>();

                    while (lastAttendanceDate.Date < date.Date)
                    {
                        lastAttendanceDate = lastAttendanceDate.AddDays(1);
                        List<DiningBoarder> diningBoarders = await diningBoarderRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                            && x.EnrollmentDate.Date <= lastAttendanceDate.Date && x.Status == (byte)Status.Active);
                        CodeAndId codeAndId = null;
                        if (addedDiningMealAttendances.Count > 0)
                        {
                            codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningMealAttendance>
                               (addedDiningMealAttendances, lastAttendance.CampusId, lastAttendance.InstituteId, accessToken);
                        }
                        else
                        {
                            codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningMealAttendance>
                            (await diningMealAttendanceRepository.GetAsync(), lastAttendance != null ? lastAttendance.CampusId : token.CampusID,
                            lastAttendance != null ? lastAttendance.InstituteId : token.InstituteID, accessToken);
                        }

                        DiningMealAttendance diningMealAttendance = new DiningMealAttendance
                        {
                            Id = codeAndId.Id + 1,
                            InstituteId = token.InstituteID,
                            CampusId = token.CampusID,
                            DiningMealAttendanceNo = codeAndId.No,
                            MealDate = lastAttendanceDate,
                            BoarderWithTakenMeal = await GenerateBoarderTakenMeal(diningBoarders, diningMeals, lastAttendanceDate),
                            Status = (byte)DiningMealStatus.Taken
                        };
                        addedDiningMealAttendances.Add(diningMealAttendance);
                    }

                    var result = await diningMealAttendanceRepository.AddRangeAsync(addedDiningMealAttendances);

                    if (result.Count > 0)
                    {
                        response.Message = "Dining meal attendance created successfully.";
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to Create dining meal attendance! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningMealManage(DiningMealAttendanceViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.GetAsync((long)model.Id);
                    DiningMealAttendance oldDiningMealAttendance = HistoryDetector.CloneObject<DiningMealAttendance>(diningMealManage);
                    if (diningMealManage != null)
                    {
                        bool isChanges = false;
                        diningMealManage.BoarderWithTakenMeal = model.BoarderWithTakenMeal;

                        HistoryDetector.ObjectChangeDetector<DiningMealAttendance>
                            (oldDiningMealAttendance, diningMealManage, token, out isChanges);
                        if (isChanges)
                        {
                            DiningMealAttendance result = await diningMealAttendanceRepository.UpdateAsync(diningMealManage);
                            if (result != null)
                            {
                                response.Message = "Dining meal attendance updated successfully.";
                                response.ResponseObj = result;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                    else
                    {
                        response.Message = "Not found any meal attendance.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to Update dining meal attendance! Please try again...";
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
                    DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.GetAsync(id);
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
                    List<DiningMealAttendance> diningMealManages = await DataController.GetDataList<DiningMealAttendance>(token);
                    if (diningMealManages.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMealManages;
                    }
                    else
                    {
                        response.Message = "Not found any dining meal attendance";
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
        public async Task<ResponseMessage> SearchDiningMealManageForTable(ResponseMessage response,
            RequestMessage requestObject, UserAuthorization token)
        {
            try
            {
                (List<DiningMealAttendance> diningMealAttendances, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<DiningMealAttendance>("MealDate", requestObject.Content, token);

                if (diningMealAttendances.Count > 0)
                {
                    List<DiningMeal> diningMeals = await DataController.GetDataList<DiningMeal>(token);

                    List<DiningMealManageDetailsViewModel> diningMealManageDetailsViewModels = new List<DiningMealManageDetailsViewModel>();
                    foreach (DiningMealAttendance diningMealManage in diningMealAttendances)
                    {
                        DiningMealManageDetailsViewModel diningMealManageDetailsViewModel = new DiningMealManageDetailsViewModel
                        {
                            Id = diningMealManage.Id,
                            MealDate = diningMealManage.MealDate,
                            Status = diningMealManage.Status,
                            MealDateString = Formater.FormatDateddMMyyyy(diningMealManage.MealDate),
                            InstituteId = diningMealManage.InstituteId,
                            CampusId = diningMealManage.CampusId,
                            StatusName = Formater.GetEnumValueDescription<DiningMealStatus>(diningMealManage.Status)
                        };

                        var individualBorderRecord = JsonConvert.DeserializeObject<List<BoarderWithTakenMealVM>>(diningMealManage.BoarderWithTakenMeal);

                        int count = 0;
                        for (int i = 0; i < individualBorderRecord.Count(); i++)
                        {
                            if (HasTakenMeal(individualBorderRecord[i], diningMeals))
                            {
                                count++;
                            };
                        }
                        diningMealManageDetailsViewModel.TotalBorder = count;

                        foreach (DiningMeal diningMeal in diningMeals)
                        {
                            diningMealManageDetailsViewModel.TakenMeals.Add(GetMealCount(individualBorderRecord, diningMeal));
                        }
                        diningMealManageDetailsViewModel.TakenMeals = diningMealManageDetailsViewModel.TakenMeals.OrderBy(x => x.MealSequence).ToList();
                        diningMealManageDetailsViewModels.Add(diningMealManageDetailsViewModel);
                    }
                    diningMeals = diningMeals.OrderBy(x => x.MealSequence).ToList();
                    response.ResponseObj = new
                    {
                        diningMealManage = diningMealManageDetailsViewModels,
                        diningMeals,
                        monthYearSelector
                    };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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
                    DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.GetAsync(id);
                    if (diningMealManage != null && DataController.IsReturnable(diningMealManage, token))
                    {
                        await diningMealAttendanceRepository.DeleteAsync(diningMealManage);
                        response.Message = "Dining meal attendance deleted succesfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningMealManage;
                    }
                    else
                    {
                        response.Message = "Not found any dining meal attendance.";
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
        public async Task<ResponseMessage> SearchDiningMealAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var data = new { date = DateTime.UtcNow, campusId = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(requestMessage.Content, data.GetType());
                DateTime date = searchKey.date;
                long id = (long)searchKey.campusId;
                if (date != null)
                {
                    date = date.Date.Add(new TimeSpan(23, 59, 59));
                    //if (!(date.Date > DateTime.UtcNow.Date))
                    //{
                    DiningStockAdjustment diningStockAdjustment = await diningStockAdjustmentRepository.FilterOneAsync(
                            x => x.AdjustmentForMonth.Month == date.Month && x.AdjustmentForMonth.Year == date.Year
                            && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.Status == (byte)DiningStockAdjustmentStatus.Running);
                    if (diningStockAdjustment == null)
                    {
                        DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.FilterOneAsync(x =>
                            x.InstituteId == token.InstituteID && (id > 0 ? x.CampusId == id : x.CampusId == token.CampusID)
                            && x.MealDate.Date == date.Date);
                        if (diningMealManage == null)
                        {
                            DateTime lastAttendanceDate = new DateTime();
                            List<DiningMealAttendance> diningMealAttendances = await DataController.GetDataList<DiningMealAttendance>(token);

                            DiningMealAttendance prevDayMealManage = await diningMealAttendanceRepository.FilterOneAsync(x =>
                                x.InstituteId == token.InstituteID && (id > 0 ? x.CampusId == id : x.CampusId == token.CampusID)
                                && x.MealDate.Date == date.AddDays(-1).Date);

                            if (diningMealAttendances.Count > 0)
                                lastAttendanceDate = diningMealAttendances.OrderBy(x => x.MealDate).Last().MealDate;

                            if (diningMealAttendances.Count == 0 || (prevDayMealManage == null && lastAttendanceDate.Month != date.Month)
                            || prevDayMealManage != null)
                            {


                                List<DiningBoarder> diningBoarders = await diningBoarderRepository.FilterListAsync(x =>
                                    x.InstituteId == token.InstituteID && (id > 0 ? x.CampusId == id : x.CampusId == token.CampusID)
                                    && x.EnrollmentDate <= date && x.Status == (byte)Status.Active);
                                diningBoarders = diningBoarders.OrderBy(x => x.PersonTypeId).ToList();
                                List<DiningMeal> diningMeals = await DataController.GetBothCampusAndInstituteData<DiningMeal>(x =>
                                    x.Status == (byte)Status.Active, token);
                                List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                                List<DiningMealDetailsViewModel> diningMealViewModels = GetDiningMealViewModels(diningMeals);

                                byte prevTypeId = 0;
                                int rowId = 1;
                                List<DiningMealManage> diningMealManages = await diningMealManageRepository.FilterListAsync(x =>
                                    x.FromDate.Date <= date.Date && (x.ToDate == null || x.ToDate >= date.Date)
                                    && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                                foreach (DiningBoarder diningBoarder in diningBoarders)
                                {
                                    if (prevTypeId != diningBoarder.PersonTypeId)
                                    {
                                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                                        {
                                            IsGrouping = true,
                                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId)
                                        };
                                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                                    }
                                    DiningBoarderDetailsViewModel diningBoarderViewModel = new DiningBoarderDetailsViewModel()
                                    {
                                        DiningBoarderNo = diningBoarder.DiningBoarderNo,
                                        PersonTypeId = diningBoarder.PersonTypeId,
                                        PersonId = diningBoarder.PersonId,
                                        BoarderName = diningBoarder.BoarderName,
                                        Id = diningBoarder.Id,
                                        RowId = rowId,
                                        PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId),
                                        DiningMeals = GetBoardersMeals(diningMealViewModels, diningBoarder.Id, diningMealManages, date)
                                            .OrderBy(x => x.MealSequence).ToList()
                                    };
                                    //
                                    rowId++;
                                    prevTypeId = diningBoarder.PersonTypeId;
                                    diningBoarderDetailsViewModels.Add(diningBoarderViewModel);
                                }
                                DiningMealManageAddViewModel diningMealManageAddViewModel = new DiningMealManageAddViewModel
                                {
                                    DiningBoarders = diningBoarderDetailsViewModels,
                                    MealDateString = Formater.FormatDateddMMyyyy(date) + "-" + Formater.GetDayName(date),
                                    MealDate = date,
                                    DiningMeals = diningMeals.OrderBy(x => x.MealSequence).ToList()
                                };
                                if (diningMealManageAddViewModel != null)
                                {
                                    response.ResponseObj = diningMealManageAddViewModel;
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                            }
                            else
                            {
                                response.Message = "Please first complete the attendence on " +
                                    Formater.FormatDateddMMyyyy(date.AddDays(-1));
                                response.StatusCode = (byte)StatusCode.Failed;
                            }
                        }
                        else
                        {
                            response.StatusCode = (byte)StatusCode.Failed;
                            response.Message = "The accountants of " + Formater.GetMonthName(date) + " has already been closed." +
                                "You can't add more attendance in " + Formater.GetMonthName(date) + ". Try for next month.";
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "You can't add advance meal attendence";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Date can't be null";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public List<DiningMealDetailsViewModel> GetBoardersMeals(List<DiningMealDetailsViewModel> diningMealViewModels, long borderId,
            List<DiningMealManage> diningMealManages, DateTime mealDate)
        {
            return diningMealViewModels.Select(x => new DiningMealDetailsViewModel
            {
                CampusId = x.CampusId,
                CampusName = x.CampusName,
                DiningMealNumberId = x.DiningMealNumberId,
                Id = x.Id,
                MealKey = x.MealKey,
                IsChecked = x.IsChecked,
                MealName = x.MealName,
                MealNo = x.MealNo,
                DiningMealNumberString = x.DiningMealNumberString,
                MealNumber = CheckIfMealIsOn(diningMealManages, borderId, (long)x.Id, mealDate) ? 0 : 1,
                MealSequence = x.MealSequence,
                MealSize = x.MealSize,
                MealTime = x.MealTime
            }).ToList();
        }
        public bool CheckIfMealIsOn(List<DiningMealManage> diningMealManages, long borderId, long diningMealId, DateTime mealDate)
        {
            foreach (var mealsManage in diningMealManages)
            {
                List<long> bordersId = JsonConvert.DeserializeObject<List<long>>(mealsManage.Boarders);
                if (bordersId.Contains(borderId))
                {
                    List<long> mealsId = new List<long>();
                    if (mealsManage.ToDate != null)
                    {
                        var data = JsonConvert.DeserializeObject<List<DateWithMeals>>(mealsManage.Meals);
                        var setting = data.FirstOrDefault(e => e.Date.Date == mealDate.Date);
                        mealsId = setting.Meals;
                    }
                    else
                        mealsId = JsonConvert.DeserializeObject<List<long>>(mealsManage.Meals);
                    return mealsId.Contains(diningMealId);
                }
            }
            return false;
        }
        public async Task<ResponseMessage> SearchDiningMealEditData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.FilterOneAsync(x => x.Id == id);
                if (diningMealManage != null && DataController.IsReturnable(diningMealManage, token))
                {
                    List<DiningMeal> diningMeals = await DataController.GetBothCampusAndInstituteData<DiningMeal>(x =>
                       x.Status == (byte)Status.Active, token);
                    List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                    var individualBorderRecord = JsonConvert.DeserializeObject<List<BoarderWithTakenMealVM>>(diningMealManage.BoarderWithTakenMeal);
                    List<DiningBoarder> diningBoarders = new List<DiningBoarder>();
                    List<DiningMealDetailsViewModel> diningMealViewModels = GetDiningMealViewModels(diningMeals);
                    foreach (var data in individualBorderRecord)
                    {
                        diningBoarders.Add(await diningBoarderRepository.GetAsync(data.BoarderId));
                    }
                    List<DiningBoarder> boarders = await diningBoarderRepository.FilterListAsync(x => x.EnrollmentDate <= diningMealManage.MealDate
                        && !diningBoarders.Select(x2 => x2.Id).Contains(x.Id) && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                        && x.Status == (byte)Status.Active);
                    if (boarders.Count > 0)
                        diningBoarders.AddRange(boarders);
                    diningBoarders = diningBoarders.OrderBy(x => x.PersonTypeId).ToList();
                    byte prevTypeId = 0;
                    int rowId = 1;
                    foreach (var diningBoarder in diningBoarders)
                    {
                        if (prevTypeId != diningBoarder.PersonTypeId)
                        {
                            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                            {
                                IsGrouping = true,
                                PersonTypeName = Enum.GetName(typeof(PersonType), diningBoarder.PersonTypeId)
                            };
                            diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                        }
                        var mealRecord = individualBorderRecord.Find(x => x.BoarderId == diningBoarder.Id);
                        DiningBoarderDetailsViewModel diningBoarderViewModel = new DiningBoarderDetailsViewModel()
                        {
                            RowId = rowId,
                            DiningBoarderNo = diningBoarder.DiningBoarderNo,
                            PersonTypeId = diningBoarder.PersonTypeId,
                            PersonId = diningBoarder.PersonId,
                            BoarderName = diningBoarder.BoarderName,
                            Id = diningBoarder.Id,
                            DiningMeals = mealRecord == null ? diningMealViewModels.OrderBy(x => x.MealSequence).ToList() :
                                GetBorderMealObject(mealRecord, diningMeals).OrderBy(x => x.MealSequence).ToList(),
                            PersonTypeName = Enum.GetName(typeof(PersonType), diningBoarder.PersonTypeId),
                        };
                        rowId++;
                        prevTypeId = diningBoarder.PersonTypeId;
                        diningBoarderDetailsViewModels.Add(diningBoarderViewModel);
                    }
                    DiningMealManageAddViewModel diningMealManageAddViewModel = new DiningMealManageAddViewModel
                    {
                        DiningBoarders = diningBoarderDetailsViewModels,
                        MealDateString = Formater.FormatDateddMMyyyy(diningMealManage.MealDate) + "-" + Formater.GetDayName(diningMealManage.MealDate),
                        MealDate = diningMealManage.MealDate,
                        DiningMeals = diningMeals.OrderBy(x => x.MealSequence).ToList()
                    };
                    if (diningMealManageAddViewModel != null)
                    {
                        response.ResponseObj = diningMealManageAddViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any meal attendance data";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public TakenMeals GetMealCount(List<BoarderWithTakenMealVM> meals, DiningMeal diningMeal)
        {
            TakenMeals mealCountVM = null;
            var keys = Enum.GetValues(typeof(DiningMealNumber));
            foreach (var key in keys)
            {
                if (diningMeal.DiningMealNumberId == (int)key)
                {
                    List<decimal> data = meals.Where(x => (decimal)x[key.ToString()] > 0).Select(y => (decimal)y[key.ToString()] / diningMeal.MealSize).ToList();
                    mealCountVM = new TakenMeals
                    {
                        TakenMealCount = data.Sum(x => x),
                        DiningMealNumberId = diningMeal.DiningMealNumberId,
                        MealName = diningMeal.MealName,
                        MealSequence = diningMeal.MealSequence
                    };
                    break;
                }
            }
            if (mealCountVM == null)
            {
                mealCountVM = new TakenMeals();
                mealCountVM.DiningMealNumberId = diningMeal.DiningMealNumberId;
                mealCountVM.TakenMealCount = 0;
                mealCountVM.MealSequence = diningMeal.MealSequence;
            }
            return mealCountVM;
        }
        public List<DiningMealDetailsViewModel> GetBorderMealObject(BoarderWithTakenMealVM mealCountVM, List<DiningMeal> diningMeals)
        {
            List<DiningMealDetailsViewModel> list = new List<DiningMealDetailsViewModel>();
            var keys = Enum.GetValues(typeof(DiningMealNumber));

            foreach (var key in mealCountVM.GetType().GetProperties())
            {
                if (key.GetIndexParameters().Length > 0)
                {
                    continue;
                }
                decimal value = Convert.ToDecimal(key.GetValue(mealCountVM, null));
                if (value > 0)
                {
                    if (key.Name == "BoarderId")
                    {
                        continue;
                    }
                    var returnClass = new DiningMealDetailsViewModel();
                    foreach (var key1 in keys)
                    {
                        if (key1.ToString() == key.Name)
                        {
                            returnClass.DiningMealNumberId = (byte)(int)key1;
                            break;
                        }
                    }
                    DiningMeal diningMeal = diningMeals.Find(e => e.DiningMealNumberId == returnClass.DiningMealNumberId);
                    returnClass.Id = diningMeal.Id;
                    returnClass.MealName = diningMeal.MealName;
                    returnClass.MealNo = diningMeal.DiningMealNo;
                    returnClass.MealSize = diningMeal.MealSize;
                    returnClass.MealTime = diningMeal.MealTime;
                    returnClass.MealKey = diningMeal.MealKey;
                    returnClass.MealSequence = diningMeal.MealSequence;
                    returnClass.DiningMealNumberString = Enum.GetName(typeof(DiningMealNumber), diningMeal.DiningMealNumberId);
                    returnClass.MealNumber = (int)(value / diningMeal.MealSize);
                    returnClass.IsPrevent = returnClass.MealNumber > 1 ? true : false;
                    list.Add(returnClass);
                }
                else
                {
                    foreach (var key1 in keys)
                    {
                        if (key1.ToString() == key.Name)
                        {
                            foreach (var diningMeal in diningMeals)
                            {
                                if (diningMeal.DiningMealNumberId == (byte)(int)key1)
                                {
                                    var returnClass = new DiningMealDetailsViewModel();
                                    returnClass.Id = diningMeal.Id;
                                    returnClass.MealName = diningMeal.MealName;
                                    returnClass.MealNo = diningMeal.DiningMealNo;
                                    returnClass.MealSize = diningMeal.MealSize;
                                    returnClass.MealTime = diningMeal.MealTime;
                                    returnClass.MealKey = diningMeal.MealKey;
                                    returnClass.MealSequence = diningMeal.MealSequence;
                                    returnClass.DiningMealNumberString = Enum.GetName(typeof(DiningMealNumber), diningMeal.DiningMealNumberId);
                                    returnClass.DiningMealNumberId = (byte)(int)key1;
                                    returnClass.MealNumber = 0;
                                    list.Add(returnClass);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            return list.OrderBy(x => x.MealSequence).ToList();
        }
        public bool HasTakenMeal(BoarderWithTakenMealVM boarderWithTakenMealVM, List<DiningMeal> diningMeals)
        {
            bool result = false;
            foreach (DiningMeal diningMeal in diningMeals)
            {
                result = (decimal)boarderWithTakenMealVM[Enum.GetName(typeof(DiningMealNumber), diningMeal.DiningMealNumberId)] > 0;
                if (result)
                    break;
            }
            return result;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DiningMealAttendance diningMealManage = await diningMealAttendanceRepository.GetAsync(id);
                    List<DiningMeal> diningMeals = await DataController.GetDataList<DiningMeal>(token);
                    if (diningMealManage != null)
                    {
                        List<BoarderWithTakenMealVM> takenMeals = JsonConvert.DeserializeObject<List<BoarderWithTakenMealVM>>(diningMealManage.BoarderWithTakenMeal);
                        DiningMealManageDetailsViewModel diningMealDetailsViewModel = new DiningMealManageDetailsViewModel
                        {
                            DiningMealManageNo = diningMealManage.DiningMealAttendanceNo,
                            MealDateString = Formater.FormatDateddMMyyyy(diningMealManage.MealDate) + "-" +
                            Formater.GetDayName(diningMealManage.MealDate),
                            TotalBorder = takenMeals.Count(),
                            ActionHistory = await HistoryDetector.GetHistory(diningMealManage.ActionHistory, accessToken),
                            StatusName = Enum.GetName(typeof(DiningMealStatus), diningMealManage.Status)
                        };
                        decimal totalMeal = 0;
                        List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();

                        List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                        List<StudentGurdian> studentGurdians = await ApiHelper.ApiPostAsync<List<StudentGurdian>>("0", "EducationCommonOperation/searchStudentGuardian", accessToken);
                        List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                        List<NonEmployee> nonEmployees = await ApiHelper.ApiPostAsync<List<NonEmployee>>("0", "NonEmployee/search", accessToken);

                        foreach (BoarderWithTakenMealVM takenMeal in takenMeals)
                        {
                            DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(takenMeal.BoarderId);
                            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
                            if (diningBoarder != null)
                            {
                                diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                                diningBoarderDetailsViewModel.BoarderName = diningBoarder.BoarderName;
                                diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);

                                if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
                                    diningBoarderDetailsViewModel.Mobile = students.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                                else if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                                    diningBoarderDetailsViewModel.Mobile = employees.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                                else if (diningBoarder.PersonTypeId == (byte)PersonType.Guardian)
                                    diningBoarderDetailsViewModel.Mobile = studentGurdians.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                                else if (diningBoarder.PersonTypeId == (byte)PersonType.NonEmployee)
                                    diningBoarderDetailsViewModel.Mobile = nonEmployees.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                            }
                            diningBoarderDetailsViewModel.DiningMeals = GetBorderMealObject(takenMeal, diningMeals);
                            diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                        };
                        diningMealDetailsViewModel.BoarderDetails = diningBoarderDetailsViewModels;
                        diningMealDetailsViewModel.TotalMeal = totalMeal;
                        response.ResponseObj = diningMealDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Meal Taken!";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public List<DiningMealDetailsViewModel> GetDiningMealViewModels(List<DiningMeal> diningMeals)
        {
            List<DiningMealDetailsViewModel> diningMealViewModels = new List<DiningMealDetailsViewModel>();
            foreach (DiningMeal diningMeal in diningMeals)
            {
                DiningMealDetailsViewModel diningMealViewModel = new DiningMealDetailsViewModel
                {
                    Id = diningMeal.Id,
                    MealName = diningMeal.MealName,
                    MealNo = diningMeal.DiningMealNo,
                    MealSize = diningMeal.MealSize,
                    MealTime = diningMeal.MealTime,
                    DiningMealNumberString = Formater.GetEnumValueDescription<DiningMealNumber>(diningMeal.DiningMealNumberId),
                    DiningMealNumberId = diningMeal.DiningMealNumberId,
                    MealNumber = 0,
                    MealKey = diningMeal.MealKey,
                    MealSequence = diningMeal.MealSequence
                };
                diningMealViewModels.Add(diningMealViewModel);
            }
            return diningMealViewModels;
        }
        public async Task<string> GenerateBoarderTakenMeal(List<DiningBoarder> diningBoarders, List<DiningMeal> diningMeals,
            DateTime mealDate)
        {
            List<DiningMealManage> diningMealManages = await diningMealManageRepository.FilterListAsync(x =>
               x.FromDate.Date <= mealDate.Date && (x.ToDate == null || x.ToDate >= mealDate.Date));
            IDictionary<long, List<long>> boarders = new Dictionary<long, List<long>>();
            IDictionary<long, List<long>> meals = new Dictionary<long, List<long>>();
            for (int i = 0; i < diningMealManages.Count; i++)
            {
                boarders.Add(i, JsonConvert.DeserializeObject<List<long>>(diningMealManages[i].Boarders));
                meals.Add(i, JsonConvert.DeserializeObject<List<long>>(diningMealManages[i].Meals));
            }
            List<IDictionary<string, object>> objects = new List<IDictionary<string, object>>();
            foreach (DiningBoarder diningBoarder in diningBoarders)
            {
                List<int> foundedIndexes = new List<int>();
                for (int j = 0; j < boarders.Count; j++)
                {
                    var boardersId = boarders[j];
                    if (boardersId.Contains(diningBoarder.Id))
                    {
                        foundedIndexes.Add(j);
                    }
                }
                var obj = new ExpandoObject() as IDictionary<string, object>;
                obj.Add("boarderId", diningBoarder.Id);
                foreach (DiningMeal diningMeal in diningMeals)
                {
                    decimal mealSize = diningMeal.MealSize;
                    for (int k = 0; k < foundedIndexes.Count; k++)
                    {
                        mealSize = 0;
                        List<long> mealsId = meals[foundedIndexes[k]];
                        if (mealsId.Contains(diningMeal.Id))
                        {
                            mealSize = diningMeal.MealSize;
                            break;
                        }
                    }
                    var keys = Enum.GetValues(typeof(DiningMealNumber));
                    foreach (var key in keys)
                    {
                        if ((int)key == diningMeal.DiningMealNumberId)
                        {
                            obj.Add(key.ToString(), mealSize);
                            break;
                        }
                    }
                }
                objects.Add(obj);
            }
            return JsonConvert.SerializeObject(objects);
        }
        public async Task<ResponseMessage> CheckIfMealCreated(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningMealAttendance diningMealAttendance = await diningMealAttendanceRepository.FilterOneAsync(x =>
                    x.MealDate.Date == DateTime.Now.Date && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);
                if (diningMealAttendance == null)
                {
                    response.ResponseObj = true;
                }
                else
                {
                    response.ResponseObj = false;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CheckIfAnyMealCreated(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<DiningMealAttendance> diningMealAttendances = await diningMealAttendanceRepository.FilterListAsync(x =>
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);
                if (diningMealAttendances.Count > 0)
                {
                    var lastRow = diningMealAttendances.OrderBy(x => x.MealDate).LastOrDefault();
                    if (lastRow.Status == (byte)DiningMealStatus.Taken)
                        response.ResponseObj = lastRow.MealDate.AddDays(1);
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
    public class DateWithMeals
    {
        public DateTime Date { get; set; }
        public List<long> Meals { get; set; }
    }
}
