using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Employee : BaseModel
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IndexNo { get; set; }
        public string MobileNo { get; set; }
        public string ResidanceMobileNo { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string ClassLevelId { get; set; }
        public string ClassGroupId { get; set; }
        public string ClassSettingId { get; set; }
        public byte SalaryTypeId { get; set; }
        public long DesignationId { get; set; }
        public string SubjectId { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<byte> objClassLevelId
        {
            get
            {
                if (ClassLevelId != null)
                    return JsonConvert.DeserializeObject<List<byte>>(ClassLevelId);
                else
                    return new List<byte>();
            }
            set => ClassLevelId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<byte> objClassGroupId
        {
            get
            {
                if (ClassGroupId != null)
                    return JsonConvert.DeserializeObject<List<byte>>(ClassGroupId);
                else
                    return new List<byte>();
            }
            set => ClassGroupId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<byte> objClassSettingId
        {
            get
            {
                if (ClassSettingId != null)
                    return JsonConvert.DeserializeObject<List<byte>>(ClassSettingId);
                else
                    return new List<byte>();
            }
            set => ClassSettingId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<byte> objSubjectId
        {
            get
            {
                if (SubjectId != null)
                    return JsonConvert.DeserializeObject<List<byte>>(SubjectId);
                else
                    return new List<byte>();
            }
            set => SubjectId = JsonConvert.SerializeObject(value);
        }
        //[NotMapped]
        //public User User { get; set; }
        [NotMapped]
        public EmployeeDocument EmployeeDocument { get; set; }
        //[NotMapped]
        //public Examiner Examiner { get; set; }
        [NotMapped]
        public EmployeeAcquiredLeave EmployeeAcquiredLeave { get; set; }
        [NotMapped]
        public EmployeeAddress EmployeeAddress { get; set; }
        [NotMapped]
        public EmployeeBasicInfo EmployeeBasicInfo { get; set; }
        [NotMapped]
        public EmployeeEduQual EmployeeEduQual { get; set; }
        [NotMapped]
        public EmployeeLeaveApplication EmployeeLeaveApplication { get; set; }
        [NotMapped]
        public EmployeeProvidentFund EmployeeProvidentFund { get; set; }
        [NotMapped]
        public EmployeeRefPersonDetails EmployeeRefPersonDetails { get; set; }
        [NotMapped]
        public EmployeeSalaryAllowancePayment EmployeeSalaryAllowancePayment { get; set; }
        [NotMapped]
        public EmployeeSalaryPayable EmployeeSalaryPayable { get; set; }
        [NotMapped]
        public EmployeeAllowancePayable EmployeeAllowancePayable { get; set; }
        [NotMapped]
        public EmployeeAllowanceSettingDetails EmployeeAllowanceSettingDetails { get; set; }
        [NotMapped]
        public EmployeeAvailedLeave EmployeeAvailedLeave { get; set; }
        [NotMapped]
        public EmployeeAttendanceDetails EmployeeAttendanceDetails { get; set; }
        //[NotMapped]
        //public ClassRoutineDetails ClassRoutineDetails { get; set; }
        //[NotMapped]
        //public InternalTransfer InternalTransfer { get; set; }
    }
}
