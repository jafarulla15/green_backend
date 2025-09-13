using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class InventoryCollectionViewModel : BaseViewModel
    {
        public string InventoryCollectionNo { get; set; }
        public DateTime CollectionDate { get; set; }
        public byte CollectionModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
        public bool IsRowAction { get; set; }
        public InstruementDetailsViewModel InstrumentDetails { get; set; }
    }
    //public class InventoryCollectionDetailsViewModel : InventoryCollectionViewModel
    //{
    //    public string CustomerName { get; set; }
    //    public string CustomerTypeName { get; set; }
    //    public string CollectionDateString { get; set; }
    //    public string CollectionModeName { get; set; }
    //    public string CreatedByName { get; set; }
    //    public string StatusName { get; set; }
    //    public bool IsDeletable { get; set; }
    //    public InstruementDetailsViewModel InstrumentDetails { get; set; }
    //}
    public class InventoryCollectionAddDataModel
    {
        public List<CustomerViewModel> Customers { get; set; }
        public List<BankAccountDetailsViewModel> BankAccounts { get; set; }
        public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
    public class CustomerViewModel
    {
        public long CampusId { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public byte CustomerType { get; set; }
    }
}
