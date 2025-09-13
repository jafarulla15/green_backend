using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class ExamineCommittee : BaseModel
    {
        public string ExamineCommitteeNo { get; set; }
        public string ApplicableExamId { get; set; }
        public long AcademicYearId { get; set; }
        public string ClassGroupsId { get; set; }
        public string ClassSettingsId { get; set; }
        public string CommitteeMember { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<long> ObjApplicableExamId
        {
            get
            {
                if (ApplicableExamId != null)
                    return JsonConvert.DeserializeObject<List<long>>(ApplicableExamId);
                else
                    return new List<long>();
            }
            set => ApplicableExamId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<ExamCommitteeMemberViewModel> ObjCommitteeMember
        {
            get
            {
                if (CommitteeMember != null)
                    return JsonConvert.DeserializeObject<List<ExamCommitteeMemberViewModel>>(CommitteeMember);
                else
                    return new List<ExamCommitteeMemberViewModel>();
            }
            set => CommitteeMember = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<long> ObjClassGroupsId
        {
            get
            {
                if (ClassGroupsId != null)
                    return JsonConvert.DeserializeObject<List<long>>(ClassGroupsId);
                else
                    return new List<long>();
            }
            set => ClassGroupsId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<long> ObjClassSettingsId
        {
            get
            {
                if (ClassSettingsId != null)
                    return JsonConvert.DeserializeObject<List<long>>(ClassSettingsId);
                else
                    return new List<long>();
            }
            set => ClassSettingsId = JsonConvert.SerializeObject(value);
        }
    }
}
