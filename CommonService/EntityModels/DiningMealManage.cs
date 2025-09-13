using Common.Models;

namespace Common.EntityModels
{
    public class DiningMealManage : BaseModel
    {
        public string DiningMealManageNo { get; set; }
        public string Boarders { get; set; }
        public string Meals { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public byte Status { get; set; }
    }
}
