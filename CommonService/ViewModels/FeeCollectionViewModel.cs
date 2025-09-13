using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class FeeCollectionViewModel: BaseViewModel
    {
        public long FeeCollectionId { get; set; }
        public string FeeCollectionNo { get; set; }
        public string FeeCollectionNoUser { get; set; }
        public long? StudentId { get; set; }
        public long? ApplicantId { get; set; }
        public long ClassSettingId { get; set; }
        public byte? CollectionModeId { get; set; }
        public byte FeeTypeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public long CollectedBy { get; set; }
        public DateTime CollectedDate { get; set; }
        public long CapturedBy { get; set; }
        public long FeeID { get; set; }
        public long FeeSettingId { get; set; }
        public List<PayingFeeViewModel> PayingFeeList { get; set; }
    }
    public class FeeCollectionDetailsViewModel : FeeCollectionViewModel
    {
        public FeeCollectionDetailsViewModel()
        {
            CollectionDetailsDetailsViewModels = new List<CollectionDetailsDetailsViewModel>();
        }
        public string CollectionModeName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string StudentNo { get; set; }
        public string StatusName { get; set; }
        public string CollectedName { get; set; }
        public string CollectionDateString { get; set; }
        public string CapturedByName { get; set; }
        public List<CollectionDetailsDetailsViewModel> CollectionDetailsDetailsViewModels { get; set; }
        public bool IsDeletable { get; set; }
    }
}
