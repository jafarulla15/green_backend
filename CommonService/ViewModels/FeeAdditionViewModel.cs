using System.Collections.Generic;

namespace Common.ViewModels
{
    public class FeeAdditionViewModel: BaseViewModel
    {
        public FeeAdditon FeeAdditon { get; set; }
        public List<StudentDetailsViewModel> Students { get; set; }
    }
    public class FeeAdditon
    {
        public long ClassId { get; set; }
        public long FeeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
    }
}
