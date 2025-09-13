using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class PurchaseGoodsViewModel: BaseViewModel
    {
        public PurchaseGoodsViewModel()
        {
            ProductInfo = new List<ProductInfo>();
        }
        public long? PurchaseGoodsId { get; set; }
        public string PurchaseGoodsNo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public long? VoucherId { get; set; }
        public decimal ProductRate { get; set; }
        public long ProductId { get; set; }
        public string Note { get; set; }
        public int Qty { get; set; }
        public string Unit { get; set; }
        public DateTime StabilityFromDate { get; set; }
        public DateTime StabilityToDate { get; set; }
        public decimal Amount { get; set; }
        public long ResponsibleId { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }
        public  List<ProductInfo> ProductInfo { get; set; }
    }
    public class PurchaseGoodsDetailsViewModel : PurchaseGoodsViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ExpenseHeadName { get; set; }
        public string PurchaseDateString { get; set; }
        public string CapturedByName { get; set; }
        public string UpdatedByName { get; set; }
        public string ExpenseNo { get; set; }
        public string VoucherNo { get; set; }
        public string PurchasedProductName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string ItemName { get; set; }
        public string ExpenseDateString { get; set; }
        public string Responsible { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class ProductInfo
    {
        public long Id { get; set; }
        public string Sku { get; set; }
        public string SerialNo { get; set; }
        public string ProductName { get; set; }
        public decimal ProductRate { get; set; }
        public string StabilityFromDateString { get; set; }
        public string StabilityToDateString { get; set; }
        public string ProductId { get; set; }
    }
}
