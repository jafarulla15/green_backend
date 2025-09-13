using Common.EntityModels;

namespace Common.ViewModels
{
    public class DiningBillViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string DiningBillNo { get; set; }
        public long BoarderId { get; set; }
        public DateTime BillMonth { get; set; }
        public decimal TotalMeal { get; set; }
        public decimal MealRate { get; set; }
        public decimal TotalBill { get; set; }
        public DateTime? AppliedDate { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
    public class DiningBillDetailsViewModel : DiningBillViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string BillForMonthName { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string AppliedDateString { get; set; }
        public string StatusName { get; set; }
        public decimal Amount { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class DiningBillDetailsForDetailsViewModel : DiningBillDetailsViewModel
    {
        public List<DiningBoarderDetailsViewModel> BoarderDetails { get; set; }
    }
    public class DiningBoarderStatementSearchVM
    {
        public long BoarderNo { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OutputFormat { get; set; }
    }
    public class SearchDiningBoarderBillDetails
    {
        public long Id { get; set; }
        public string Month { get; set; }
        public string OutputFormat { get; set; }
    }
    public class DiningBoarderStatementVM
    {
        public decimal TotalPayable { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public DiningBoarderDetailsViewModel BoarderDetails { get; set; }
        public List<Statement> Statements { get; set; }
    }
    public class MealWithDate
    {
        public MealWithDate()
        {
            TakenMeals = new List<TakenMeal>();
        }
        public string MealDate { get; set; }
        public List<TakenMeal> TakenMeals { get; set; }
        public decimal TotalMeal { get; set; }
    }
    public class DiningBoarderBillDetailsVM
    {
        public DiningBoarderBillDetailsVM()
        {
            MealWithDates = new List<MealWithDate>();
            Summery = new List<TakenMeal>();
        }
        public string BoarderName { get; set; }
        public string Id { get; set; }
        public List<MealWithDate> MealWithDates { get; set; }
        public List<TakenMeal> Summery { get; set; }
        public List<DiningMeal> DiningMeal { get; set; }
        public decimal SummeryTotal { get; set; }
        public decimal TotalMealInMonth { get; set; }
        public decimal TotalExpenseInMonth { get; set; }
        public decimal MealRateInMonth { get; set; }
        public decimal BoarderTakenMealInMonth { get; set; }
        public decimal BoarderBillInMonth { get; set; }
        public string BillOfMonth { get; set; }
    }
    public class Statement
    {
        public long Id { get; set; }
        public string Date { get; set; }
        public DateTime DateTime { get; set; }
        public long PersonId { get; set; }
        public decimal Payable { get; set; }
        public decimal Paid { get; set; }
        public decimal Balance { get; set; }
        public string Particulars { get; set; }
        public string Instruments { get; set; }
        public byte Type { get; set; }
    }
}
