using Common.Models;

namespace Common.EntityModels
{
    public partial class HolidaySetting : BaseModel
    {
        public string HolidaySettingNo { get; set; }
        public long AcademicYearId { get; set; }
        public byte DayTypeId { get; set; }
        public long HolidayNameId { get; set; }
        public string ApplicableFor { get; set; }
        public DateTime LeaveFromDate { get; set; }
        public DateTime LeaveToDate { get; set; }
        public string Color { get; set; }
        public byte Status { get; set; }

    }
}
