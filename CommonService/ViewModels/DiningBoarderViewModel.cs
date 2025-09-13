using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningBoarderViewModel : BaseViewModel
    {
        public string DiningBoarderNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long? PersonId { get; set; }
        public string BoarderName { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
    public class DiningBoarderDetailsViewModel : DiningBoarderViewModel
    {
        public int RowId { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string PersonTypeName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string FathersName { get; set; }
        public string Mobile { get; set; }
        public string ClassName { get; set; }
        public string DesignationName { get; set; }
        public string Address { get; set; }
        public bool IsGrouping { get; set; }
        public List<DiningMealDetailsViewModel> DiningMeals { get; set; }
        public BoarderWithTakenMealVM TakenMeals { get; set; }
        public decimal TotalMeal { get; set; }
        public decimal TotalBill { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class DiningBoarderAddViewModel
    {
        public DiningBoarderDetailsViewModel DiningBoarderDetails { get; set; }
    }
}
