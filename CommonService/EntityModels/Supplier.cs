using Common.Models;
using Common.ViewModels;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class Supplier : BaseModel
    {
        public string SupplierNo { get; set; }
        public bool IsIMSSupplier { get; set; }
        public string BusinessName { get; set; }
        public string OwnerName { get; set; }
        public string OwnerNumber { get; set; }
        public string OfficeNumber { get; set; }
        public string TradeLienceNo { get; set; }
        public string TINNumber { get; set; }
        public string Address { get; set; }
        public string WebAddress { get; set; }
        public string Email { get; set; }
        //public string Description { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactNumber { get; set; }
        public byte Status { get; set; }

        //[NotMapped]
        //public AddressModel objAddress
        //{
        //    get
        //    {
        //        if (Address != null)
        //            return JsonConvert.DeserializeObject<AddressModel>(Address);
        //        else
        //            return new AddressModel();
        //    }
        //    set => Address = JsonConvert.SerializeObject(value);
        //}
    }
}
