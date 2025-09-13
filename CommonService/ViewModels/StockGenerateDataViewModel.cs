using Common.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class StockGenerateDataViewModel
    {
        public List<InventoryManufacturer> Manufacturers { get; set; }
        public List<InventoryCategory> Categories { get; set; }
        public List<InventoryProductItem> ProductItems{ get; set; }
        public List<InventoryProduct> Products{ get; set; }
        public List<Unit> Units { get; set; }
        public List<PurchaseItem> PurchaseItems { get; set; }
        public List<PurchaseReturn> PurchaseReturns { get; set; }
        public List<PurchaseReturnItem> PurchaseReturnItems { get; set; }
        public List<SalesItem> SalesItems { get; set; }
        public List<SalesReturn> SalesReturns { get; set; }
        public List<SalesReturnItem> SalesReturnItems { get; set; }
        public List<InventoryPurchase> Purchases { get; set; }
        public List<InventorySales> Sales { get; set; }
    }
}
