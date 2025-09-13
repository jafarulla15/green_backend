using Common.Models;


namespace Common.EntityModels
{
    public class VATCollection : BaseModel
    {
        public string VATCollectionNo { get; set; }
        public long SalesId { get; set; }
        //SaleItem:{itemId:1, amount:12}
        public string SaleItem { get; set; }        
        public decimal Amount { get; set; }
        public byte Status { get; set; }
    }
}
