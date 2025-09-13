using Common.EntityModels;
using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class EmployeeViewModel: BaseViewModel
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<byte> ClassLevelId { get; set; }
        public List<byte> ClassGroupId { get; set; }
        public List<byte> ClassSettingId { get; set; }
        public string IndexNo { get; set; }
        public string MobileNo { get; set; }
        public string ResidanceMobileNo { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public byte SalaryTypeId { get; set; }
        public long DesignationId { get; set; }
        public List<byte> SubjectId { get; set; }
        public DateTime? TerminateDate { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public string TerminateReason { get; set; }
        public string SuspendReason { get; set; }
        public string ConfirmLink { get; set; }
    }
    public class EmployeeDetailsViewModel : EmployeeViewModel
    {
        public string EmployeeTypeName { get; set; }
        public string DesignationName { get; set; }
        public string JoiningDateString { get; set; }
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public string ClassLavelsName { get; set; }
        public string TerminationDateString { get; set; }
    }
    public class IdAndNameViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long CampusId { get; set; }
    }
    public class EmployeeSearchByKeyModel
    {
        public List<Employee> Employees { get; set; }
    }
}
