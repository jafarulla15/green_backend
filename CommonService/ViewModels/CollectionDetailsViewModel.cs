using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class CollectionDetailsViewModel
    {
        public long CollectionDetailsID { get; set; }
        public long? FeeCollectionId { get; set; }
        public long StudentId { get; set; }
        public long? FeeId { get; set; }
        public decimal? FeeAmount { get; set; }
        public byte? Status { get; set; }
    }
    public class CollectionDetailsDetailsViewModel : CollectionDetailsViewModel
    {
        public string FeeName { get; set; }
    }
}
