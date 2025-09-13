using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InventoryPaymentViewModel: BaseViewModel
    {
        public string InventoryPaymentNo { get; set; }
        public long SupplierId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public byte PaymentModeId { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
    }
    public class InventoryPaymentDetailsViewModel : InventoryPaymentViewModel
    {
        public string SupplierName { get; set; }
        public string PaymentDateString { get; set; }
        public string PaymentModeName { get; set; }
        public string RequestedByName { get; set; }
        public long RequestedBy { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public InstruementDetailsViewModel InstrumentDetails { get; set; }
    }
    public class InventoryPaymentAddDataModel
    {
        public List<SupplierInfoViewModel> Suppliers { get; set; }
        public List<BankAccountDetailsViewModel> BankAccounts { get; set; }
        public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
}
