using System;

namespace Common.ViewModels
{
  public  class ProductionExpenseViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public long ProductionId { get; set; }
        public string ProductionExpenseNo { get; set; }
        public long ExpenseTypeId { get; set; }
        public long ExpenseHeadId { get; set; }
       // public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public byte PaymentStatus { get; set; }
        public byte Status { get; set; }
    }
    public class ProductionExpenseDetailsViewModel: ProductionExpenseViewModel
    {
        public string CreatedByName { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string ModifiedDateString { get; set; }
        public string ProductionName { get; set; }
        public string ExpenseTypeName { get; set; }
        public string ExpenseHeadName { get; set; }
        public string DateString { get; set; }
    }
}
