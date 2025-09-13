using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.ViewModels;
using System.Runtime.InteropServices;

namespace CommonBLL
{
    public static class ApplicableDateCounter
    {

        public static (DateTime formDate, DateTime toDate) GetStartToEndDate(byte applicableType, DateTime countingDate)
        {
            switch (applicableType)
            {
                case (byte)ApplicableType.Yearly:
                    return (new DateTime(countingDate.Year, 1, 1), new DateTime(countingDate.Year, 12, 31));
                case (byte)ApplicableType.Halfyearly:
                    return (new DateTime(countingDate.Year, countingDate.Month >= 6 ? 7 : 1, 1),
                        new DateTime(countingDate.Year, countingDate.Month <= 6 ? 6 : 12, countingDate.Month <= 6 ? 30 : 31));
                case (byte)ApplicableType.Quarterly:
                    return (new DateTime(countingDate.Year,
                    countingDate.Month <= 3 ? 1 :
                    countingDate.Month <= 6 ? 4 :
                    countingDate.Month <= 9 ? 7 :
                    10, 1), new DateTime(countingDate.Year,
                    countingDate.Month >= 10 ? 12 :
                    countingDate.Month >= 7 ? 9 :
                    countingDate.Month >= 4 ? 6 : 3,
                    countingDate.Month >= 10 ? 31 :
                    countingDate.Month >= 7 ? 30 :
                    countingDate.Month >= 4 ? 30 : 31));
                case (byte)ApplicableType.TriAnnually:
                    return (new DateTime(countingDate.Year,
                    countingDate.Month <= 4 ? 1 :
                    countingDate.Month <= 8 ? 5 : 9, 1),
                    new DateTime(countingDate.Year,
                    countingDate.Month >= 9 ? 12 :
                    countingDate.Month >= 5 ? 8 : 4,
                    countingDate.Month >= 9 ? 31 :
                    countingDate.Month >= 5 ? 31 : 30));
                case (byte)ApplicableType.Monthly:
                    return (new DateTime(countingDate.Year, countingDate.Month, 1),
                        new DateTime(countingDate.Year, countingDate.Month, DateTime.DaysInMonth(countingDate.Year, countingDate.Month)));
                case (byte)ApplicableType.Weekly:
                    {
                        while (countingDate.DayOfWeek != DayOfWeek.Saturday)
                        {
                            countingDate = countingDate.AddDays(-1);
                        }
                        return (countingDate, countingDate.AddDays(6));
                    }
                default:
                    return (countingDate, countingDate);
            }
        }
        public static (DateTime formDate, DateTime toDate) GetExamApplicableStartToEndDate(byte applicableType, DateTime countingDate)
        {
            switch (applicableType)
            {
                case (byte)ExamApplicableType.Monthly:
                    return (new DateTime(countingDate.Year, countingDate.Month, 1),
                        new DateTime(countingDate.Year, countingDate.Month, DateTime.DaysInMonth(countingDate.Year, countingDate.Month)));
                case (byte)ExamApplicableType.Weekly:
                    {
                        while (countingDate.DayOfWeek != DayOfWeek.Saturday)
                        {
                            countingDate = countingDate.AddDays(-1);
                        }
                        return (countingDate, countingDate.AddDays(6));
                    }
                default:
                    return (countingDate, countingDate);
            }
        }
        public static List<DateTime> GetDateTimes(long applicableTypeId, DateTime dateTime, [Optional] DateTime? specificDate)
        {
            if (applicableTypeId == (byte)ApplicableType.Once)
            {
                var list = new List<DateTime>();
                list.Add(dateTime);
                return list;
            }
            else if (applicableTypeId == (byte)ApplicableType.Yearly)
            {
                return GetYearlyCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.Halfyearly)
            {
                return GetHalfYearlyCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.TriAnnually)
            {
                return GetTriAnnualCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.Quarterly)
            {
                return GetQuarterCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.Monthly)
            {
                return GetMonthCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.Weekly)
            {
                return GetWeekCount(dateTime);
            }
            else if (applicableTypeId == (byte)ApplicableType.SpecificDate)
            {
                return GetSpecificDateCount(dateTime, specificDate);
            }
            else if (applicableTypeId == (byte)ApplicableType.InSpecificMonth)
            {
                return GetInSpecificMonthCount(dateTime, specificDate);
            }
            return GetDailyCount(dateTime);
        }
        public static List<DateTime> GetSpecificDateCount(DateTime date, DateTime? specificDate)
        {
            //not implemented properly
            List<DateTime> applicableDates = new List<DateTime>();
            if (specificDate != null)
            {
                applicableDates.Add((DateTime)specificDate);
            }
            return applicableDates;
        }
        public static List<DateTime> GetInSpecificMonthCount(DateTime date, DateTime? specificDate)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            if (specificDate != null)
            {
                var dateTime = date;
                var specificDateConverted = (DateTime)specificDate;
                while (dateTime.Year <= DateTime.UtcNow.Year)
                {
                    var dateToApply = new DateTime(dateTime.Year, specificDateConverted.Month, 1);
                    applicableDates.Add(dateToApply);
                    dateTime = dateTime.AddYears(1);
                }
            }
            return applicableDates;
        }
        public static List<DateTime> GetWeekCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            int daysBeforeFirstSaturday = 0;
            while (dateTime <= DateTime.UtcNow)
            {
                if (dateTime.DayOfWeek == DayOfWeek.Saturday)
                {
                    applicableDates.Add(dateTime);
                }
                if (applicableDates.Count == 0)
                {
                    daysBeforeFirstSaturday++;
                }
                if (applicableDates.Count() == 0 && daysBeforeFirstSaturday < 7 && daysBeforeFirstSaturday != 0)
                {
                    applicableDates.Add(dateTime);
                }
                dateTime = dateTime.AddDays(1);
            }
            return applicableDates;
        }
        public static List<DateTime> GetMonthCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime <= DateTime.UtcNow)
            {
                var currentDate = dateTime;
                if (currentDate.Day > 1)
                {
                    dateTime = new DateTime(currentDate.Year, currentDate.Month, 1);
                }
                applicableDates.Add(dateTime);
                dateTime = dateTime.AddMonths(1);
            }
            return applicableDates;
        }
        public static List<DateTime> GetQuarterCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime < DateTime.UtcNow)
            {
                var currentDate = dateTime;
                int[] quarterArray = { 1, 4, 7, 10 };
                bool isQuarterMonth = quarterArray.Any(x => x == currentDate.Month);
                if (!isQuarterMonth)
                {
                    while (!quarterArray.Any(x => x == currentDate.Month))
                    {
                        currentDate = currentDate.AddMonths(1);
                    }
                    dateTime = new DateTime(currentDate.Year, currentDate.Month, 1);
                    applicableDates.Add(dateTime.AddMonths(-3));
                }
                else
                {
                    if (isQuarterMonth && currentDate.Day != 1)
                    {
                        currentDate = new DateTime(currentDate.Year, currentDate.Month, 1);
                    }
                    applicableDates.Add(currentDate);
                    dateTime = currentDate.AddMonths(3);
                    dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
                }
            }
            return applicableDates;
        }
        public static List<DateTime> GetTriAnnualCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime < DateTime.UtcNow)
            {
                var currentDate = dateTime;
                int[] triAnualArray = { 1, 5, 9 };
                bool isQuarterMonth = triAnualArray.Any(x => x == currentDate.Month);
                if (!isQuarterMonth)
                {
                    while (!triAnualArray.Any(x => x == currentDate.Month))
                    {
                        currentDate = currentDate.AddMonths(1);
                    }
                    dateTime = new DateTime(currentDate.Year, currentDate.Month, 1);
                    applicableDates.Add(dateTime.AddMonths(-4));
                }
                else
                {
                    if (isQuarterMonth && currentDate.Day != 1)
                    {
                        currentDate = new DateTime(currentDate.Year, currentDate.Month, 1);
                    }
                    applicableDates.Add(currentDate);
                    dateTime = currentDate.AddMonths(4);
                    dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
                }
            }
            return applicableDates;
        }
        public static List<DateTime> GetHalfYearlyCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime < DateTime.UtcNow)
            {
                var currentDate = dateTime;
                int[] halfYearlyArray = { 1, 7 };
                bool isQuarterMonth = halfYearlyArray.Any(x => x == currentDate.Month);
                if (!isQuarterMonth)
                {
                    while (!halfYearlyArray.Any(x => x == currentDate.Month))
                    {
                        currentDate = currentDate.AddMonths(1);
                    }
                    dateTime = new DateTime(currentDate.Year, currentDate.Month, 1);
                    applicableDates.Add(dateTime.AddMonths(-6));
                }
                else
                {
                    if (isQuarterMonth && currentDate.Day != 1)
                    {
                        currentDate = new DateTime(currentDate.Year, currentDate.Month, 1);
                    }
                    applicableDates.Add(currentDate);
                    dateTime = currentDate.AddMonths(6);
                    dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
                }
            }
            return applicableDates;
        }
        public static List<DateTime> GetYearlyCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime <= DateTime.UtcNow)
            {
                dateTime = new DateTime(dateTime.Year, 1, 1);
                applicableDates.Add(dateTime);
                dateTime = dateTime.AddYears(1);
            }
            return applicableDates;
        }
        public static List<DateTime> GetDailyCount(DateTime date)
        {
            List<DateTime> applicableDates = new List<DateTime>();
            var dateTime = date;
            while (dateTime <= DateTime.UtcNow)
            {
                applicableDates.Add(dateTime);
                dateTime = dateTime.AddDays(1);
            }
            return applicableDates;
        }
        //public static (List<ValueAndId>, List<string>) GetWeekDays(List<HolidaySetting> weekendHoliday)
        //{
        //    var keys = Enum.GetValues(typeof(DaysOfWeek));
        //    var days = new List<ValueAndId>();
        //    List<string> daysOfWeeks = new List<string>();
        //    foreach (var key in keys)
        //    {
        //        var item = new ValueAndId { Id = (int)key, Name = key.ToString() };
        //        days.Add(item);
        //    }
        //    weekendHoliday = weekendHoliday.OrderBy(x => x.LeaveFromDate).ToList();
        //    if (weekendHoliday.Count > 0)
        //    {
        //        DateTime holidayStartDate = weekendHoliday.FirstOrDefault().LeaveFromDate;
        //        List<HolidaySetting> oneWeekData = weekendHoliday.Where(x => x.LeaveFromDate.Date <= holidayStartDate.Date
        //            && x.LeaveToDate <= holidayStartDate.AddDays(7).Date).ToList();
        //        foreach (var data in oneWeekData)
        //        {
        //            string daysOfWeek = data.LeaveFromDate.DayOfWeek.ToString();
        //            if (!daysOfWeeks.Contains(daysOfWeek))
        //            {
        //                daysOfWeeks.Add(daysOfWeek);
        //            }
        //        }
        //    }
        //    return (days, daysOfWeeks);
        //}
        //public static DateTime GetFormDate(FeeSetting feeSetting)
        //{
        //    DateTime dateTime = DateTime.UtcNow;

        //    switch (feeSetting.ApplicableTypeId)
        //    {
        //        case (byte)ApplicableType.Daily:
        //            return dateTime.AddDays(1);
        //        case (byte)ApplicableType.Weekly:
        //            {
        //                while (dateTime.DayOfWeek != DayOfWeek.Saturday)
        //                    dateTime = dateTime.AddDays(1);
        //                return dateTime;
        //            }
        //        case (byte)ApplicableType.Monthly:
        //            {
        //                dateTime = dateTime.AddMonths(1);
        //                dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
        //                return dateTime;
        //            }
        //        case (byte)ApplicableType.Quarterly:
        //            {
        //                int[] quarterArray = { 1, 4, 7, 10 };
        //                if (dateTime.Month >= 10)
        //                {
        //                    dateTime = dateTime.AddYears(1);
        //                    dateTime = new DateTime(dateTime.Year, 1, 1);
        //                }
        //                else
        //                {
        //                    for (int i = 0; i < quarterArray.Length; i++)
        //                    {
        //                        if (dateTime.Month < quarterArray[i])
        //                        {
        //                            dateTime = dateTime.AddMonths(quarterArray[i] - dateTime.Month);
        //                            dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
        //                            break;
        //                        }
        //                    }
        //                }
        //                return dateTime;
        //            }
        //        case (byte)ApplicableType.TriAnnually:
        //            {
        //                int[] triAnualArray = { 1, 5, 9 };
        //                if (dateTime.Month >= 9)
        //                {
        //                    dateTime = dateTime.AddYears(1);
        //                    dateTime = new DateTime(dateTime.Year, 1, 1);
        //                }
        //                else
        //                {
        //                    for (int i = 0; i < triAnualArray.Length; i++)
        //                    {
        //                        if (dateTime.Month < triAnualArray[i])
        //                        {
        //                            dateTime = dateTime.AddMonths(triAnualArray[i] - dateTime.Month);
        //                            dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
        //                            break;
        //                        }
        //                    }
        //                }
        //                return dateTime;
        //            }
        //        case (byte)ApplicableType.Halfyearly:
        //            {
        //                int[] halfYearlyArray = { 1, 7 };
        //                if (dateTime.Month >= 7)
        //                {
        //                    dateTime = dateTime.AddYears(1);
        //                    dateTime = new DateTime(dateTime.Year, 1, 1);
        //                }
        //                else
        //                {
        //                    for (int i = 0; i < halfYearlyArray.Length; i++)
        //                    {
        //                        if (dateTime.Month < halfYearlyArray[i])
        //                        {
        //                            dateTime = dateTime.AddMonths(halfYearlyArray[i] - dateTime.Month);
        //                            dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
        //                            break;
        //                        }
        //                    }
        //                }
        //                return dateTime;
        //            }
        //        case (byte)ApplicableType.Yearly:
        //            {
        //                dateTime = dateTime.AddYears(1);
        //                dateTime = new DateTime(dateTime.Year, 1, 1);
        //                return dateTime;
        //            }
        //        default:
        //            return dateTime;
        //    }
        //}
    }
}
