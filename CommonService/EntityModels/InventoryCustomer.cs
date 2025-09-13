using Common.Models;
using Common.ViewModels;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class InventoryCustomer : BaseModel
    {
        public string InventoryCustomerNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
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
