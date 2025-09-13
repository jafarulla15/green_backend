using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseTransaction : BaseModel
    {
        public long TransactionType { get; set; }
        public long WarehouseId { get; set; }
        public DateTime Date { get; set; }
        public long Responsible { get; set; }
        public bool IsApproved { get; set; }
        public string Note { get; set; }
    }
}
