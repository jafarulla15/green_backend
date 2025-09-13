using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Holiday.Common;
using Newtonsoft.Json;

namespace Holiday.BLL
{
    public class HolidaySettingBLL
    {
        private readonly IRepository<HolidaySetting> holidaySettingRepository;
        private readonly IRepository<HolidayName> holidayNameRepository;
        public HolidaySettingBLL(IRepository<HolidaySetting> holidaySettingRepository,
            IRepository<HolidayName> holidayNameRepository)
        {
            this.holidaySettingRepository = holidaySettingRepository;
            this.holidayNameRepository = holidayNameRepository;
        }
        public async Task<ResponseMessage> CreateHolidaySetting(HolidaySettingViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HolidaySetting>
                    (await holidaySettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                List<HolidaySetting> holidaySettings = new List<HolidaySetting>();
                if (model.DayTypeId == (byte)DayType.Weekend)
                {
                    List<DateTime> allWeekendDates = new List<DateTime>();
                    AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(model.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                    foreach (var data in model.WeekenedDays)
                    {
                        if (data.Keys > 0 && data.IsChecked)
                        {
                            allWeekendDates.AddRange(Formater.GetAllWeekendDate(academicYear.StartDate, academicYear.EndDate,
                                Enum.GetName(typeof(DaysOfWeek), data.Keys)));
                        }
                    }
                    if (allWeekendDates.Count > 0)
                    {
                        allWeekendDates = allWeekendDates.OrderBy(x => x).ToList();
                        DateTime formDate = DateTime.Now;
                        int j = 0;
                        for (int i = 0; i < allWeekendDates.Count; i++)
                        {
                            HolidaySetting holidaySetting = new HolidaySetting
                            {
                                CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                                InstituteId = token.InstituteID,
                                ApplicableFor = JsonConvert.SerializeObject(model.ApplicableFor),
                                AcademicYearId = model.AcademicYearId,
                                Color = model.Color,
                                DayTypeId = model.DayTypeId,
                                HolidayNameId = model.HolidayNameId,
                                Status = (byte)Status.Active
                            };
                            if (j < 1)
                            {
                                formDate = allWeekendDates[i];
                                j++;
                            }
                            //if (i != allWeekendDates.Count - 1)
                            //{
                            //    if (allWeekendDates[i].AddDays(1).Date == allWeekendDates[i + 1].Date)
                            //    {
                            //        continue;
                            //    }
                            //}
                            if (holidaySettings.Count > 0)
                            {
                                codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HolidaySetting>(holidaySettings, model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                            }
                            holidaySetting.Id = codeAndId.Id + 1;
                            holidaySetting.HolidaySettingNo = codeAndId.No;
                            holidaySetting.LeaveFromDate = formDate;
                            holidaySetting.LeaveToDate = allWeekendDates[i];
                            j = 0;
                            (holidaySetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HolidaySetting>("Create", holidaySetting, token);
                            holidaySettings.Add(holidaySetting);
                        }
                    }
                }
                else
                {
                    HolidaySetting holidaySetting = new HolidaySetting();
                    holidaySetting.Id = codeAndId.Id + 1;
                    holidaySetting.InstituteId = token.InstituteID;
                    holidaySetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    holidaySetting.HolidaySettingNo = codeAndId.No;
                    holidaySetting.AcademicYearId = model.AcademicYearId;
                    holidaySetting.DayTypeId = model.DayTypeId;
                    holidaySetting.Color = model.Color;
                    holidaySetting.HolidayNameId = model.HolidayNameId;
                    holidaySetting.LeaveFromDate = (DateTime)model.LeaveFromDate;
                    holidaySetting.LeaveToDate = (DateTime)model.LeaveToDate;
                    holidaySetting.Status = (byte)Status.Active;
                    holidaySetting.ApplicableFor = JsonConvert.SerializeObject(model.ApplicableFor);

                    (holidaySetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HolidaySetting>("Create", holidaySetting, token);
                    holidaySettings.Add(holidaySetting);
                }
                List<HolidaySetting> result = await holidaySettingRepository.AddRangeAsync(holidaySettings);
                if (result.Count > 0)
                {
                    response.ResponseObj = result;
                    response.Message = "Holiday Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Holiday Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHolidaySetting(HolidaySettingViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                HolidaySetting holidaySetting = await holidaySettingRepository.GetAsync((long)model.Id);
                HolidaySetting oldHolidaySetting = HistoryDetector.CloneObject<HolidaySetting>(holidaySetting);
                bool isChanges = false;
                if (holidaySetting.DayTypeId == (byte)DayType.Weekend)
                {
                    List<HolidaySetting> aheadholidaySettings = await holidaySettingRepository.FilterListAsync(x => x.DayTypeId == (byte)DayType.Weekend
                        && x.LeaveFromDate.Year == holidaySetting.LeaveFromDate.Year && x.LeaveToDate <= model.LeaveToDate);
                    List<HolidaySetting> deletedSetting = await holidaySettingRepository.DeleteRangeAsync(aheadholidaySettings);
                    var result = await CreateHolidaySetting(model, response, token, accessToken);
                    response.StatusCode = (byte)StatusCode.Success;
                    response.Message = "Holiday Setting Updated successfully.";
                }
                else
                {
                    holidaySetting.LeaveFromDate = (DateTime)model.LeaveFromDate;
                    holidaySetting.LeaveToDate = (DateTime)model.LeaveToDate;
                    holidaySetting.ApplicableFor = JsonConvert.SerializeObject(model.ApplicableFor);

                    holidaySetting = HistoryDetector.ObjectChangeDetector<HolidaySetting>(oldHolidaySetting, holidaySetting, token, out isChanges);
                    if (isChanges)
                    {
                        HolidaySetting result = await holidaySettingRepository.UpdateAsync(holidaySetting);
                        response.ResponseObj = result;
                        response.Message = "Holiday Setting Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                if (holidaySetting == null)
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Holiday Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHolidaySetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    HolidaySetting holidaySetting = await holidaySettingRepository.GetAsync(id);
                    if (holidaySetting != null)
                    {
                        await holidaySettingRepository.DeleteAsync(holidaySetting);
                        response.Message = "Holiday Setting Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidaySetting;
                    }
                    else
                    {
                        response.Message = "Not found any Holiday Setting";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchHolidaySetting(RequestMessage request, ResponseMessage
            response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    HolidaySetting holidaySetting = await holidaySettingRepository.GetAsync(id);
                    if (holidaySetting != null && DataController.IsReturnable(holidaySetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidaySetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HolidaySetting> holidaySettings = await DataController.GetDataList<HolidaySetting>(token);
                    if (holidaySettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = holidaySettings;
                    }
                    else
                    {
                        response.Message = "Not found any Holiday Setting";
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

        public async Task<ResponseMessage> searchHolidaySettingForTable(ResponseMessage response, UserAuthorization token,
            RequestMessage requestObject, string accessToken)
        {
            try
            {
                (List<HolidaySetting> holidaySettings, List<AcademicYear> academicYears, long selectedAcademicYear) =
                    await DataController.GetFilteredDataWithAcademicYears<HolidaySetting>(requestObject, token, accessToken);

                List<HolidaySettingDetailsViewModel> holidaySettingDetailsViewModels = new List<HolidaySettingDetailsViewModel>();
                double totalWeekentDaysCount = 0;
                List<AcademicYear> academicYearList = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                foreach (HolidaySetting holidaySetting in holidaySettings)
                {
                    bool isWeekendHoliday = false;
                    if (holidaySetting.DayTypeId == (byte)DayType.Weekend)
                    {
                        isWeekendHoliday = holidaySetting.DayTypeId == (byte)DayType.Weekend;
                        if (isWeekendHoliday)
                        {
                            totalWeekentDaysCount += ((holidaySetting.LeaveToDate).AddDays(1).Date -
                                (holidaySetting.LeaveFromDate).Date).TotalDays;
                        }
                        var data = holidaySettingDetailsViewModels.FirstOrDefault(x => x.DayTypeId == (byte)DayType.Weekend);
                        if (data != null)
                        {
                            continue;
                        }
                    }
                    HolidaySettingDetailsViewModel holidaySettingDetailsViewModel = new HolidaySettingDetailsViewModel
                    {
                        Id = holidaySetting.Id,
                        HolidaySettingNo = holidaySetting.HolidaySettingNo,
                        AcademicYearName = academicYearList.Find(x => x.Id == holidaySetting.AcademicYearId).YearName,
                        DayTypeName = Formater.GetEnumValueDescription<DayType>(holidaySetting.DayTypeId),
                        HolidayName = holidayNameRepository.Get(holidaySetting.HolidayNameId).Name,
                        LeaveFromDateString = isWeekendHoliday ? "-" : Formater.FormatDateddMMyyyy(holidaySetting.LeaveFromDate) + " - "
                        + Formater.GetDayShortName(holidaySetting.LeaveFromDate),
                        LeaveToDateString = isWeekendHoliday ? "-" : Formater.FormatDateddMMyyyy(holidaySetting.LeaveToDate) + " - "
                        + Formater.GetDayShortName(holidaySetting.LeaveToDate),
                        HolidayCount = ((holidaySetting.LeaveToDate).AddDays(1).Date -
                            (holidaySetting.LeaveFromDate).Date).TotalDays,
                        InstituteId = holidaySetting.InstituteId,
                        CampusId = holidaySetting.CampusId,
                        Status = holidaySetting.Status,
                        StatusName = Formater.GetEnumValueDescription<Status>(holidaySetting.Status),
                        LeaveFromDate = holidaySetting.LeaveFromDate,
                        LeaveToDate = holidaySetting.LeaveToDate,
                        DayTypeId = holidaySetting.DayTypeId
                    };
                    double holidayCount = await getHolidayCount(holidaySetting, token);
                    holidaySettingDetailsViewModel.HolidayCount = isWeekendHoliday ? 0 : holidayCount;
                    holidaySettingDetailsViewModels.Add(holidaySettingDetailsViewModel);
                }
                double totalHoliday = holidaySettingDetailsViewModels.Sum(x => x.HolidayCount) + totalWeekentDaysCount;
                if (holidaySettingDetailsViewModels.FirstOrDefault(x => x.DayTypeId == (byte)DayType.Weekend) != null)
                    holidaySettingDetailsViewModels.FirstOrDefault(x => x.DayTypeId == (byte)DayType.Weekend).HolidayCount = totalWeekentDaysCount;

                response.ResponseObj = new
                {
                    tableData = holidaySettingDetailsViewModels.OrderBy(x => x.LeaveFromDate).ToList(),
                    academicYears,
                    selectedAcademicYear,
                    totalHolidays = totalHoliday
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    HolidaySetting holidaySetting = await holidaySettingRepository.GetAsync(id);

                    if (holidaySetting != null)
                    {
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(holidaySetting.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                        HolidaySettingDetailsViewModel holidaySettingViewModel = new HolidaySettingDetailsViewModel
                        {
                            Id = holidaySetting.Id,
                            AcademicYearName = academicYear.YearName,
                            Color = holidaySetting.Color,
                            DayTypeId = holidaySetting.DayTypeId,
                            HolidayCount = ((holidaySetting.LeaveToDate).AddDays(1).Date - (holidaySetting.LeaveFromDate).Date).TotalDays,
                            DayTypeName = Formater.GetEnumValueDescription<DayType>(holidaySetting.DayTypeId),
                            HolidayName = holidayNameRepository.Get(holidaySetting.HolidayNameId).Name,
                            LeaveFromDateString = Formater.FormatDateddMMyyyy(holidaySetting.LeaveFromDate),
                            LeaveToDateString = Formater.FormatDateddMMyyyy(holidaySetting.LeaveToDate),
                            YearFromDateString = holidaySetting.DayTypeId == 2 ? Formater.FormatDateddMMyyyy(academicYear.StartDate) : null,
                            YearToDateString = holidaySetting.DayTypeId == 2 ? Formater.FormatDateddMMyyyy(academicYear.EndDate) : null,
                            ActionHistory = await HistoryDetector.GetHistory(holidaySetting.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<DayType>(holidaySetting.Status)
                        };
                        if (holidaySetting.DayTypeId == 2)
                        {
                            List<HolidaySetting> holidaySettings = await holidaySettingRepository.FilterListAsync(x =>
                            x.DayTypeId == 2 && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.AcademicYearId == holidaySetting.AcademicYearId);
                            List<WeekendViewModel> weekendViewModels = new List<WeekendViewModel>();
                            foreach (HolidaySetting item in holidaySettings)
                            {
                                WeekendViewModel weekendViewModel = new WeekendViewModel
                                {
                                    DayName = item.LeaveFromDate.DayOfWeek.ToString(),
                                    DateString = Formater.FormatDateddMMyyyy(item.LeaveFromDate)
                                };
                                weekendViewModels.Add(weekendViewModel);
                            }
                            holidaySettingViewModel.WeekendViewModels = weekendViewModels;
                        };
                        response.ResponseObj = holidaySettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Holiday Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<double> getHolidayCount(HolidaySetting holidaySetting, UserAuthorization token)
        {
            List<HolidaySetting> holidaySettings = await holidaySettingRepository.FilterListAsync(x =>
                        x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Id != holidaySetting.Id &&
                        ((x.LeaveFromDate.Date >= holidaySetting.LeaveFromDate.Date
                        && x.LeaveToDate.Date <= holidaySetting.LeaveToDate.Date) ||
                        (x.LeaveFromDate.Date <= holidaySetting.LeaveFromDate.Date
                        && x.LeaveToDate.Date >= holidaySetting.LeaveFromDate.Date))
                        && x.AcademicYearId == holidaySetting.AcademicYearId && x.Status == (byte)Status.Active);
            holidaySettings = holidaySettings.OrderBy(x => x.DayTypeId).ToList();
            double totalDaysCount = 0;
            for (int i = 0; i < holidaySettings.Count; i++)
            {
                var setting = holidaySettings[i];
                var data = holidaySettings.Where(x => x.LeaveFromDate.Date >= setting.LeaveFromDate.Date
                    && x.LeaveToDate <= setting.LeaveToDate.Date && x.DayTypeId > setting.DayTypeId).ToList();
                foreach (var item in data)
                {
                    holidaySettings.Remove(item);
                }
                if (setting.DayTypeId < holidaySetting.DayTypeId)
                    totalDaysCount += ((setting.LeaveToDate).AddDays(1).Date - (setting.LeaveFromDate).Date).TotalDays;
            }
            double holidaysDiff = ((holidaySetting.LeaveToDate).AddDays(1).Date - (holidaySetting.LeaveFromDate).Date).TotalDays;
            if (holidaysDiff > totalDaysCount)
                return ((holidaySetting.LeaveToDate).AddDays(1).Date - (holidaySetting.LeaveFromDate).Date).TotalDays - totalDaysCount;
            else
                return 0;
        }
        public async Task<ResponseMessage> GetHolidaySettingUpdateData(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
            HolidaySetting holidaySetting = await holidaySettingRepository.GetAsync(id);
            if (holidaySetting.DayTypeId == (byte)DayType.Weekend)
            {
                AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(holidaySetting.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                holidaySetting.LeaveFromDate = academicYear.StartDate;
                List<HolidaySetting> holidaySettings = await holidaySettingRepository.FilterListAsync(x => x.DayTypeId == (byte)DayType.Weekend
                && x.LeaveFromDate.Year == holidaySetting.LeaveFromDate.Year);
                List<HolidaySetting> holidays = holidaySettings.Where(x => x.LeaveFromDate.Year == holidaySetting.LeaveFromDate.Year).OrderByDescending(y => y.LeaveFromDate).Take(4).ToList();
                List<string> days = new List<string>();
                foreach (HolidaySetting setting in holidays)
                {
                    DateTime leaveDay = setting.LeaveFromDate;
                    do
                    {
                        days.Add(Enum.Parse(typeof(DayOfWeek), leaveDay.DayOfWeek.ToString()).ToString());
                        leaveDay = leaveDay.AddDays(1);
                    } while ((leaveDay - setting.LeaveToDate).Days != 1);
                }
                days = days.Distinct().ToList();
                List<WeekenedDays> weekenedDays = new List<WeekenedDays>();
                foreach (var day in days)
                {
                    WeekenedDays weekenedDay = new WeekenedDays()
                    {
                        Keys = (int)Enum.Parse(typeof(DaysOfWeek), day),
                        IsChecked = true
                    };
                    weekenedDays.Add(weekenedDay);
                }
                response.ResponseObj = new { holidaySetting, weekenedDays };
            }
            else
            {
                response.ResponseObj = new { holidaySetting };
            }
            return response;
        }
    }
}
