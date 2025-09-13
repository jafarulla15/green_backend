using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamineCommitteeViewModel : BaseViewModel
    {
        public string ExamineCommitteeNo { get; set; }
        public List<long> ApplicableExamId { get; set; }
        public long AcademicYearId { get; set; }
        public List<long> ClassGroupsId { get; set; }
        public List<long> ClassSettingsId { get; set; }
        public List<ExamCommitteeMemberViewModel> CommitteeMember { get; set; }
        public string RejectReason { get; set; }
    }
    public class ExamineCommitteeTableDataViewModel : ExamineCommitteeViewModel
    {
        public string InstituteName { get; set; }
        public string ClassName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ExamName { get; set; }
        public string AcademicYearName { get; set; }
        public bool IsDeletable { get; set; }
        public List<ExamineExaminerCommitteeDetailsViewModel> ExamineCommitteeMemberDetails { get; set; }
    }
    public class ExamineExaminerCommitteeDetailsViewModel
    {
        public string ExaminerName { get; set; }
        public string Designation { get; set; }
    }
}
