using Common.EntityModels;
using Common.ViewModels;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Globalization;

namespace CommonBLL
{
    public static class Formater
    {
        public static string FormatTime12Hour(TimeSpan timeSpan)
        {
            if (timeSpan != null)
            {
                int minute = timeSpan.Minutes;
                string minutePart = "";
                if (minute < 10)
                {
                    minutePart = "0" + minute.ToString();
                }
                else
                {
                    minutePart = minute.ToString();
                }
                if (timeSpan.Hours >= 12)
                {
                    if (timeSpan.Hours == 12)
                    {
                        return timeSpan.Hours.ToString() + ':' + minutePart + " PM";
                    }
                    else
                    {
                        return timeSpan.Hours - 12 < 10 ? '0' + (timeSpan.Hours - 12).ToString() + ":" + minutePart + " PM" :
                            (timeSpan.Hours - 12).ToString() + ":" + minutePart + " PM";
                    }
                }
                else
                {
                    if (timeSpan.Hours < 10)
                    {
                        return '0' + timeSpan.Hours.ToString() + ":" + minutePart + " AM";
                    }
                    return timeSpan.Hours.ToString() + ":" + minutePart + " AM";
                }
            }
            else
            {
                return null;
            }
        }
        public static string FormatDateddMMyyyy(DateTime? dateTime)
        {
            if (dateTime != null)
            {
                DateTime date = (DateTime)dateTime;
                string yearPart = date.Year.ToString();
                string monthPart = date.Month.ToString();
                string daysPart = date.Day.ToString();
                if (Convert.ToInt32(daysPart) < 10)
                {
                    daysPart = '0' + daysPart;
                }
                if (Convert.ToInt32(monthPart) < 10)
                {
                    monthPart = '0' + monthPart;
                }
                if (Convert.ToInt32(yearPart) < 10)
                {
                    yearPart = '0' + yearPart;
                }
                return daysPart + '/' + monthPart + '/' + yearPart;
            }
            else
            {
                return "N/A";
            }
        }
        public static string FormatyyyyMMdd(DateTime dateTime)
        {
            if (dateTime != null)
            {
                string yearPart = dateTime.Year.ToString();
                string monthPart = dateTime.Month.ToString();
                string daysPart = dateTime.Day.ToString();
                if (Convert.ToInt32(daysPart) < 10)
                {
                    daysPart = '0' + daysPart;
                }
                if (Convert.ToInt32(monthPart) < 10)
                {
                    monthPart = '0' + monthPart;
                }
                if (Convert.ToInt32(yearPart) < 10)
                {
                    yearPart = '0' + yearPart;
                }
                return yearPart + '-' + monthPart + '-' + daysPart;
            }
            else
            {
                return null;
            }
        }
        public static string FormatDateTimeddMMyyyyHHMMSSmm(DateTime dateTime)
        {
            if (dateTime != null)
            {
                dateTime = dateTime.ToLocalTime();
                string datePart = FormatDateddMMyyyy(dateTime);
                TimeSpan timeSpan = dateTime.TimeOfDay;
                string timePart = FormatTime12Hour(timeSpan);
                return datePart + " " + timePart;
            }
            else
            {
                return null;
            }
        }
        public static string FormatDateTimeToString(DateTime dateTime)
        {
            if (dateTime != null)
            {
                string datePart = FormatDateddMMyyyy(dateTime);
                TimeSpan timeSpan = dateTime.TimeOfDay;
                string timePart = FormatTime12Hour(timeSpan);
                return datePart + " " + timePart;
            }
            else
            {
                return null;
            }
        }
        public static string GetMonthName(DateTime dateTime)
        {
            if (dateTime != null)
            {
                int month = dateTime.Month;
                return Enum.GetName(typeof(Months), month);
            }
            else
            {
                return null;
            }
        }
        public static string GetDayName(DateTime dateTime)
        {
            if (dateTime != null)
            {
                return dateTime.ToString("dddd");
            }
            else
            {
                return null;
            }
        }
        public static string GetDayShortName(DateTime dateTime)
        {
            if (dateTime != null)
            {
                return dateTime.ToString("ddd");
            }
            else
            {
                return null;
            }
        }
        public static string GetShortMonthName(DateTime dateTime)
        {
            if (dateTime != null)
            {
                int month = dateTime.Month;
                return Enum.GetName(typeof(ShorthMonths), month);
            }
            else
            {
                return null;
            }
        }
        public static List<DateTime> GetAllWeekendDate(DateTime formDate, DateTime toDate, string weekendDay)
        {
            DateTime startDate = formDate;
            DateTime endDate = toDate;
            List<DateTime> dates = new List<DateTime>();
            while (startDate.DayOfWeek.ToString() != weekendDay)
                startDate = startDate.AddDays(1);

            while (startDate <= endDate)
            {
                dates.Add(startDate);
                startDate = startDate.AddDays(7);
            }
            return dates;
        }
        public static string GetEnumValueDescription<EnumType>(int enumValue) where EnumType : Enum
        {
            if (enumValue > 0)
            {
                var memberInfo = typeof(EnumType).GetMember(typeof(EnumType).GetEnumName(enumValue));
                var descriptionAttribute = memberInfo[0]
                            .GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;
                if (descriptionAttribute != null)
                {
                    return descriptionAttribute.Description;
                }
                else
                {
                    return typeof(EnumType).GetEnumName(enumValue);
                }
            }
            return "";
        }
        public static string GetEnumValueDescriptionIncludeZero<EnumType>(int enumValue) where EnumType : Enum
        {
            if (enumValue >= 0)
            {
                var memberInfo = typeof(EnumType).GetMember(typeof(EnumType).GetEnumName(enumValue));
                var descriptionAttribute = memberInfo[0]
                            .GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;
                if (descriptionAttribute != null)
                {
                    return descriptionAttribute.Description;
                }
                else
                {
                    return typeof(EnumType).GetEnumName(enumValue);
                }
            }
            return "";
        }
        public static string GetEnumValueDescriptionByArrayOfVlaue<EnumType>(List<byte> enumValues) where EnumType : Enum
        {
            string name = "";
            if (enumValues.Count > 0)
            {
                for (int i = 0; i < enumValues.Count; i++)
                {
                    string comma = enumValues.Count - 1 == i ? "" : ", ";
                    var memberInfo = typeof(EnumType).GetMember(typeof(EnumType).GetEnumName(enumValues[i]));
                    var descriptionAttribute = memberInfo[0]
                                .GetCustomAttributes(typeof(DescriptionAttribute), false)
                                .FirstOrDefault() as DescriptionAttribute;
                    if (descriptionAttribute != null)
                    {
                        name += descriptionAttribute.Description + comma;
                    }
                    else
                    {
                        name += typeof(EnumType).GetEnumName(enumValues[i]) + comma;
                    }

                }
            }
            return name;
        }
        //Received from solimullah. It may enum description purpose
        public static string ToDescription<TEnum>(this TEnum EnumValue) where TEnum : IConvertible
        {
            if (EnumValue is Enum)
            {
                Type type = EnumValue.GetType();
                Array values = System.Enum.GetValues(type);

                foreach (int val in values)
                {
                    if (val == EnumValue.ToInt32(CultureInfo.InvariantCulture))
                    {
                        var memInfo = type.GetMember(type.GetEnumName(val));
                        var descriptionAttribute = memInfo[0]
                            .GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;

                        if (descriptionAttribute != null)
                        {
                            return descriptionAttribute.Description;
                        }
                    }
                }
            }
            return "";
        }
        public static List<ExpenseHead> GetFormatedExpenseHead(List<ExpenseHead> expenseHeads)
        {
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
            }
            return expenseHeads;
        }
        public static string GetFormatedExpenseHeadName(List<ExpenseHead> expenseHeads, long expenseHeadId)
        {
            string formatedHeadName = "";
            if (expenseHeads.Count > 0)
            {
                ExpenseHead expenseHead = expenseHeads.Where(x => x.Id == expenseHeadId).FirstOrDefault();
                if (expenseHead.ParentId > 0)
                {
                    while (expenseHead.ParentId > 0)
                    {
                        ExpenseHead expenseHeadParent = expenseHeads
                           .Where(x => x.Id == expenseHead.ParentId).FirstOrDefault();
                        formatedHeadName = expenseHeadParent.Name
                            + " > " + expenseHead.Name;
                        expenseHead.ParentId = expenseHeadParent.ParentId;
                    }
                }
                else
                {
                    formatedHeadName = expenseHead.Name;
                }
            }
            return formatedHeadName;
        }
        public static string GetStockProductNameWithAttrValue(StockProduct stockProduct)
        {
            var attrValue = JsonConvert.DeserializeObject<List<AttributeAndValue>>(stockProduct.AttributeAndValue);
            string attrValueString = "";
            foreach (AttributeAndValue attributeAndValue in attrValue)
            {
                attrValueString += " ," + attributeAndValue.attribute + ": " + attributeAndValue.value;
            }
            return stockProduct.ProductName + ", " + stockProduct.Brand + attrValueString;
        }
    }
}
