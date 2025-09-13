namespace Common.ViewModels
{
    public class InventoryProductItemViewModel : BaseViewModel
    {
        public string InventoryProductItemNo { get; set; }
        public string BarCode { get; set; }
        public long ProductId { get; set; }
        public long ManufacturerId { get; set; }
        public string Sku { get; set; }
        public bool IsSerialProduct { get; set; }
        public string SerialNo { get; set; }
        public decimal Measure { get; set; }
        public string Attributes { get; set; }
        public long CategoryId { get; set; }
        public bool IsDecimel { get; set; }
        public byte ProductType { get; set; }
        public long UnitId { get; set; }
        public string UnitConversionId { get; set; }
        public string Description { get; set; }
        public string ProductImage { get; set; }
        public string ItemName { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public string ItemImage { get; set; }
    }
    public class InventoryProductItemDetailsViewModel : InventoryProductItemViewModel
    {
        public string ProductTypeName { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string UnitName { get; set; }
        public string ManufacturerName { get; set; }
        public string IsSerialProductString { get; set; }
        public string ItemImageView { get; set; }
        public string StatusName { get; set; }
        public List<AttributeViewModel> SearchableAttributes { get; set; }
        public string AttributeString { get; set; }
        public byte AttributeFormatType { get; set; }
        public string MeasureWithUnit { get; set; }
        public bool IsIntegerUnit { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class CategoryWiseProductModel
    {
        public long? Id { get; set; }
        public string CategoryName { get; set; }
        public List<InventoryProductItemDetailsViewModel> ItemDetials { get; set; }
        public int TotalSubPage { get; set; }
    }
    public class CategoryWiseProductViewModel
    {
        public long CategoryId { get; set; }
        public int TotalPage { get; set; }
        public List<CategoryDetailsViewModel> Categories { get; set; }
        public List<CategoryWiseProductModel> CategoryDetails { get; set; }
    }
    public class HomeDataModel
    {
        public long? CustomerId { get; set; }
        public long CategoryId { get; set; }
        public int SelectedPage { get; set; }
        public SubCategoryModel SubCategory { get; set; }
    }
    public class SubCategoryModel
    {
        public long? SubCategoryId { get; set; }
        public int SelectedSubPage { get; set; }
    }
    public class ProductItemAddDataViewModel
    {
        public List<UnitViewModel> Unit { get; set; }
        public List<InventoryCategoryViewModel> Category { get; set; }
        public List<InventoryProductViewModel> Product { get; set; }
        public List<InventoryManufacturerViewModel> Manufacturer { get; set; }
        public List<string> Attributes { get; set; }
        public List<UnitConversionDetailsViewModel> lstUnitConversion { get; set; }
    }
}
