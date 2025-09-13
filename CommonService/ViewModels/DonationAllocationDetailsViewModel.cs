namespace Common.ViewModels
{
    public class DonationAllocationDetailsViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long? DonationAllocationId { get; set; }
        public long CandidateId { get; set; }
        public byte Status { get; set; }
        public string CandidateName { get; set; }
        public string CandidateNo { get; set; }
        public string ClassName { get; set; }
        public string EnrollmentDateString { get; set; }

    }

}
