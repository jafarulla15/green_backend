using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class AddmissionFeeCollectionViewModel: BaseViewModel
    {
        public long StudentId { get; set; }
        public long ClassSettingId { get; set; }
        public string StudentNo { get; set; }
        public string StudentName { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public DateTime CollectedDate { get; set; }
        public string ClassName { get; set; }
        public string PaymentDate { get; set; }
        public decimal Ammount { get; set; }
        public long FeeSettingId { get; set; }
        public long FeeId { get; set; }
        public byte FeeTypeId { get; set; }
        public byte CollectionModeId { get; set; }
    }
}
