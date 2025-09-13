using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class FeeDeductionViewModel : BaseViewModel
    {
        public string FeeDeductionNo { get; set; }
        public string FeeDeductionNoUser { get; set; }
        public long? StudentId { get; set; }
        public long? ApplicantId { get; set; }
        public long ClassSettingId { get; set; }
        //public byte? CollectionModeId { get; set; }
        //public byte FeeTypeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public long DeductedBy { get; set; }
        public DateTime DeductedDate { get; set; }
        public long CapturedBy { get; set; }
        public List<PayingFeeViewModel> PayingFeeList { get; set; }
    }
    public class FeeDeductionDetailsViewModel : FeeDeductionViewModel
    {
        public FeeDeductionDetailsViewModel()
        {
            CollectionDetailsDetailsViewModels = new List<CollectionDetailsDetailsViewModel>();
        }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string StudentNo { get; set; }
        public string StatusName { get; set; }
        public string DeductedByName { get; set; }
        public string DeductedDateString { get; set; }
        public List<CollectionDetailsDetailsViewModel> CollectionDetailsDetailsViewModels { get; set; }
        public bool IsDeletable { get; set; }
    }
}
