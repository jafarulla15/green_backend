using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class StockProduct : BaseModel
    {
        public string StockProductNo { get; set; }
        public string ProductName { get; set; }
        public string AttributeAndValue { get; set; }
        public string Brand { get; set; }
        public string Unit { get; set; }
        public byte StockProductType { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DiningStockAdjustmentDetails DiningStockAdjustmentDetails { get; set; }
        [NotMapped]
        public DiningStockManage DiningStockManage { get; set; }
        [NotMapped]
        public DiningExpense DiningExpense { get; set; }
        [NotMapped]
        public GeneralExpense GeneralExpense { get; set; }
        //PurchaseGoodDetails Table have to change
        //[NotMapped]
        //public PurchaseGood PurchaseGood { get; set; }
    }
}
