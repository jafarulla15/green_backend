using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DonationCandidate : BaseModel
    {
        public string DonationCandidateNo { get; set; }
        public long StudentId { get; set; }
        public string CandidateName { get; set; }
        public string CandidateBasicInfo { get; set; }
        public string CandidatePhoto { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public long ClassSettingId { get; set; }
        public string GurdianInformation { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string Address { get; set; }
        public string FinancialStatus { get; set; }
        public string AppliedBy { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Recomend { get; set; }
        public string SignedApplicaitonCopy { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DonationDistribution DonationDistribution { get; set; }
        [NotMapped]
        public SwAllocationPayable SwDonationPayable { get; set; }
        [NotMapped]
        public DonationAllocationDetails DonationAllocationDetails { get; set; }
    }
}
