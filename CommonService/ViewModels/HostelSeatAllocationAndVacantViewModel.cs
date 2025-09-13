using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class HostelSeatAllocationAndVacantViewModel: BaseViewModel
    {
        public string HostelSeatAllocationAndVacantNo { get; set; }
        public bool IsAllowcation { get; set; }
        public long HostelId { get; set; }
        public DateTime AllocationAndVacantDate { get; set; }
        public List<SeatDistributionViewModel> AllocationAndVacanDetails { get; set; }
        public string Note { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? DraftedBy { get; set; }
        public DateTime DraftedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? CancelledBy { get; set; }
        public DateTime? CancelledDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
    }
    public class SeatDistributionViewModel
    {
        public long BoarderId { get; set; }
        public int SeatId { get; set; }
    }
    public class HostelSeatAllocationAndVacantDetailsViewModel : HostelSeatAllocationAndVacantViewModel
    {
        public string HostelName { get; set; }
        public string AllocationOrVacantDatestring { get; set; }       
        public int TotalBoarder { get; set; }        
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
        public string StatusName { get; set; }
        public List<HostelBoarderDetailsModel> hostelBoarderDetails { get; set; }
    }
    public class HostelBoarderDetailsModel
    {
        public string BoarderNo { get; set; }
        public string BoarderTypeName { get; set; }
        public string BoarderName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string SeatNo { get; set; }
    }
}
