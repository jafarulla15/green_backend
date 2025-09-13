using Common.EntityModels;

namespace Common.ViewModels
{
    public class HostelBoarderViewModel : BaseViewModel
    {
        public string HostelBoarderNo { get; set; }
        public byte BoarderTypeId { get; set; }
        public long BoarderId { get; set; }
        public string BoarderName { get; set; }
        public long? HostelId { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
    public class HostelBoarderDetailsViewModel : HostelBoarderViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string BoarderTypeName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string FathersName { get; set; }
        public string Mobile { get; set; }
        public string ClassName { get; set; }
        public string DesignationName { get; set; }
        public string Address { get; set; }
        public bool? IsDeletable { get; set; }
        public List<HostelName> Hostel { get; set; }
    }
}
