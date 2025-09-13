using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.ViewModels;

namespace CommonBLL
{
    public static class AppHelper
    {
        public static DateTime GetDateWithTimeSpan(DateTime date)
        {
            var onlyDate = date.Date;
            return onlyDate.Add(new TimeSpan(0, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second,
                DateTime.Now.Millisecond));
        }
        //public static DateTime? GetStudentDate(Student student)
        //{
        //    var actionHistory = JsonConvert.DeserializeObject<ActionHistory>(student.ActionHistory);
        //    if (actionHistory.StudentDate != null)
        //        return (DateTime)actionHistory.StudentDate;
        //    else
        //        return null;
        //}
        //public static string GetExamApplicableTypeName(DateTime ApplicableDate, ExamSetting examSetting)
        //{
        //    switch (examSetting.ApplicableTypeId)
        //    {
        //        case (byte)ExamApplicableType.Daily:
        //        case (byte)ExamApplicableType.Weekly:
        //            return Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId)
        //                + $"({Formater.GetDayShortName(ApplicableDate) + " -" + Formater.GetShortMonthName(ApplicableDate) + '-' + ApplicableDate.Year})";
        //        case (byte)ExamApplicableType.InSpecificMonth:
        //        case (byte)ExamApplicableType.Monthly:
        //            return Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId)
        //                        + $"({Formater.GetEnumValueDescription<MonthsOfYear>((examSetting.ApplicableMonthId != null ? (int)examSetting.ApplicableMonthId : ApplicableDate.Month)) + ' ' + ApplicableDate.Year})";
        //        default:
        //            return "";
        //    }
        //}
        public static List<ObjectType> SortDataByCreatedDate<ObjectType>(List<ObjectType> objectTypes) where ObjectType : BaseViewModel
        {
            return objectTypes.OrderBy(x => x.CreatedDate).ToList();
        }
        public static string GetResponseMessage<ObjectType>(string actionName) where ObjectType : BaseModel
        {
            var type = typeof(ObjectType).Name.ToString();
            if (!string.IsNullOrEmpty(actionName))
                return $"{SplitCamelCase(type) + ' ' + actionName} successfully.";
            else
                return $"{SplitCamelCase(type)} Update Successfully.";
        }
        public static string SplitCamelCase(string input)
        {
            return System.Text.RegularExpressions.Regex.Replace(input, "([A-Z])", " $1",
                System.Text.RegularExpressions.RegexOptions.Compiled).Trim();
        }
        public static bool IsAdmissionApplicationAdmissionTestFee(long feeId)
        {
            long[] vs = new long[] { 1, 2, 3 };
            if (vs.Contains(feeId))
                return true;
            return false;
        }
        public static bool IsValidSetting(DateTime formDate, DateTime? toDate, DateTime comaparedDate)
        {
            if (toDate == null)
                return formDate.Date <= comaparedDate.Date;
            else
                return formDate.Date <= comaparedDate.Date && ((DateTime)toDate).Date >= comaparedDate.Date;
        }
    }
}
