using Common.Models;

namespace Common.EntityModels
{
    public class InventoryProductItem : BaseModel
    {
        public string InventoryProductItemNo { get; set; }
        public string BarCode { get; set; }
        public long ProductId { get; set; }
        public long ManufacturerId { get; set; }
        public string Sku { get; set; }
        public bool IsSerialProduct { get; set; }
        public string SerialNo { get; set; }
        public decimal Measure { get; set; }
        public string AttributeAndValue { get; set; }
        public long CategoryId { get; set; }
        public bool IsDecimel { get; set; }
        public byte ProductType { get; set; }
        public long UnitId { get; set; }
        public string UnitConversionId { get; set; }
        public string Description { get; set; }
        public string ProductImage { get; set; }
        public string ItemName { get; set; }
        public byte Status { get; set; }
    }
}
