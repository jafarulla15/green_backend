using Common.Models;

namespace Common.ViewModels
{
    public class EmployeeAttendanceViewModel : BaseViewModel
    {
        public long AcademicYearId { get; set; }
        public DateTime Date { get; set; }
        public byte DayTypeId { get; set; }
        public long EmployeeId { get; set; }
        public byte TypeId { get; set; }
        public byte StatusId { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
    }
    public class EmpployeeWithAttendanceStatus : EmployeeViewModel
    {
        public string DesignationName { get; set; }
        public long EmployeeAttendanceDetailsId { get; set; }
        public bool Attendance { get; set; }
        public bool IsInLeave { get; set; }
        public string LeaveName { get; set; }
        public long? LeaveNameId { get; set; }
        public string LeaveSequence { get; set; }
        public string EmployeeTypeName { get; set; }
        public long EmployeeTypeId { get; set; }
        public string AttendanceStatus { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        public string InTimeString { get; set; }
        public string OutTimeString { get; set; }
        public byte StatusId { get; set; }
        public byte DayTypeId { get; set; }
        public bool IsHoliday { get; set; }
        public byte TypeId { get; set; }
    }
    public class EmpployeeAttendanceDetailsViewModel : EmployeeAttendanceViewModel
    {
        public string DayTypeName { get; set; }
        public int EmployeeCount { get; set; }
        public string DateString { get; set; }
        public string StatusName { get; set; }
        public string TypeName { get; set; }
        public AttendanceSummery AttendanceSummery { get; set; }
    }
    public class EmpployeeAttendanceSummeryViewModel
    {
        public EmpployeeAttendanceSummeryViewModel()
        {
            Empployees = new List<EmpployeeDetailsAttendanceViewModel>();
        }
        public double TotalDays { get; set; }
        public double WorkingDay { get; set; }
        public double Weekend { get; set; }
        public double GovernmentHoliday { get; set; }
        public double NationalHoliday { get; set; }
        public double InternalHoliday { get; set; }
        public List<EmpployeeDetailsAttendanceViewModel> Empployees { get; set; }
    }
    public class EmpployeeAttendanceStatementViewModel
    {
        public EmpployeeAttendanceStatementViewModel()
        {
            Attendances = new List<EmpployeeAttendanceDetailsViewModel>();
            WorkingDayAttendanceSummery = new AttendanceSummery();
            WeekendAttendanceSummery = new AttendanceSummery();
            GovtHolidayAttendanceSummery = new AttendanceSummery();
            NationalHolidayAttendanceSummery = new AttendanceSummery();
            InternalHolidayAttendanceSummery = new AttendanceSummery();
            OverdayAttendanceSummery = new AttendanceSummery();
        }
        public string EmployeeName { get; set; }
        public string MonthName { get; set; }
        public double TotalDays { get; set; }
        public double TotalAbsent { get; set; }
        public double TotalPresent { get; set; }
        public double WorkingDay { get; set; }
        public AttendanceSummery WorkingDayAttendanceSummery { get; set; }
        public double Weekend { get; set; }
        public AttendanceSummery WeekendAttendanceSummery { get; set; }
        public double GovernmentHoliday { get; set; }
        public AttendanceSummery GovtHolidayAttendanceSummery { get; set; }
        public double NationalHoliday { get; set; }
        public AttendanceSummery NationalHolidayAttendanceSummery { get; set; }
        public double InternalHoliday { get; set; }
        public AttendanceSummery InternalHolidayAttendanceSummery { get; set; }
        public double NonPayableLeaveDay { get; set; }
        public double Overday { get; set; }
        public AttendanceSummery OverdayAttendanceSummery { get; set; }
        public double TotalPayableDay { get; set; }
        public List<EmpployeeAttendanceDetailsViewModel> Attendances { get; set; }
        public EmployeeSalaryDetails SalaryDetails { get; set; }
        public string Message { get; set; }
    }
    public class EmpployeeDetailsAttendanceViewModel
    {
        public long EmployeeId { get; set; }
        public string EmployeeNo { get; set; }
        public string EmployeeDesignation { get; set; }
        public string EmployeeName { get; set; }
        public AttendanceSummery AttendanceSummery { get; set; }
    }
    public class AttendanceSummery
    {
        public int Present { get; set; } = 0;
        public int Absent { get; set; } = 0;
        public int Leave { get; set; } = 0;
        public bool IsWeekend { get; set; }
        public double Overday { get; set; }

    }
    public class EmployeeAttendenceSheet : EmployeeAttendanceViewModel
    {
        public string AttendenceDateString { get; set; }
        public DateTime AttendenceDate { get; set; }
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public List<EmpployeeWithAttendanceStatus> Employees { get; set; }
    }
}
