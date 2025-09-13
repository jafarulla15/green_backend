namespace GreenLeafServiceHelper.Models
{
    public class MonthYearSelector
    {
        public List<int> Years { get; set; }
        public List<int> Months { get; set; }
        public List<int> Dates { get; set; }
        public int KeyYear { get; set; }
        public int KeyMonth { get; set; }
        public int KeyDate { get; set; }
        public bool Change { get; set; }
    }
}
