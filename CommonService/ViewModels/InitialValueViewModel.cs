using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InitialValueViewModel: BaseViewModel
    {
        public string InitialValueNo { get; set; }
        public byte InitialValueType { get; set; }
        public DateTime Date { get; set; }
        public long ClassSettingId { get; set; }
        public string Note { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<InitialValueForDetailsViewModel> InitialValueDetails { get; set; }
    }
    public class InitialValueTableDataViewModel : InitialValueViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string InitialValueTypeName { get; set; }
        public string DateString { get; set; }
        public decimal? TotalDebitAmount { get; set; }
        public decimal? TotalCreditAmount { get; set; }
        public int? NumOfPerson { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class InitialValueAddViewModel : InitialValueViewModel
    {
        public List<InitialValueDetailsAddViewModel> InitialValueAddDetails { get; set; }
    }
    public class InitialValueDetailsAddViewModel
    {
        public long? Id { get; set; }
        public string DocumentName { get; set; }
        public string PdfDocument { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string PersonNo { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RecieveAmount { get; set; }
        public string Type { get; set; }
    }
}
