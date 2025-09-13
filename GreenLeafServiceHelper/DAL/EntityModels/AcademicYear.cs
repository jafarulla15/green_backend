using GreenLeafServiceHelper.Attributes;
using GreenLeafServiceHelper.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class AcademicYear : BaseModel
    {
        public string YearName { get; set; }
        public string AcademicYearNo { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Admissible { get; set; }
        public byte Status { get; set; }

        //[NotMapped]
        //public HolidaySetting HolidaySetting { get; set; }
        ////[NotMapped]
        ////public Applicant Applicant { get; set; }
        //[NotMapped]
        //public Student Student { get; set; }
        //[NotMapped]
        //public ExamApplicable ExamApplicable { get; set; }
        //[NotMapped]
        //public ExamineSetting ExamineSetting { get; set; }
        //[NotMapped]
        //public ExamObtainedMark ExamObtainedMark { get; set; }
        //[NotMapped]
        //public EmployeeAttendance EmployeeAttendance { get; set; }
        //[NotMapped]
        //public ClassRoutine ClassRoutine { get; set; }
        [NotMapped]
        [JsonData("false:Student:ApplyingInfo:AcademicYearId")]
        public long RefIdInJson { get; set; }
    }
}
