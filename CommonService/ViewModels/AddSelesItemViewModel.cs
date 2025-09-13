using Common.EntityModels;

namespace Common.ViewModels
{
    public class AddSelesItemViewModel
    {
        public long Id { get; set; }
        public string ItemName { get; set; }
        public List<UnitViewModel> Units { get; set; }
        public long UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Stock { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public long ProductId { get; set; }
    }
    public class SalesAddDataModel
    {
        public List<Warehouse> LstWarehouse { get; set; }
        public List<InventoryProduct> LstProduct { get; set; }
        public List<InventoryCustomer> LstCustomer { get; set; }
        //public List<Vehicle> LstVehicle { get; set; }
        public List<InventoryPriceSetting> LstPrice { get; set; }
        public List<InventoryProductItem> LstProductItem { get; set; }
        public List<SalesItem> LstSalesItemData { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
    }
}
