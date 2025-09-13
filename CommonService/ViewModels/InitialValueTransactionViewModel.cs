using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InitialValueTransactionViewModel : BaseViewModel
    {
        public string InitialValueTransactionNo { get; set; }
        public string TransactionNoUser { get; set; }
        public byte InitialValueType { get; set; }
        public DateTime TransactionDate { get; set; }
        public long PersonId { get; set; }
        public string PersonType { get; set; }
        public long? ClassSettingId { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RecieveAmount { get; set; }
        public byte CollectionModeId { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
    }
    public class InitialValueTransactionDetailsViewModel : InitialValueTransactionViewModel
    {
        public string InitialValueTypeName { get; set; }
        public string TransactionDateString { get; set; }
        public string PersonName { get; set; }
        public string PersonTypeName { get; set; }
        public string ClassName { get; set; }
        public string CollectionModeName { get; set; }
        public string StatusName { get; set; }
    }
    public class PersonDetailsForInivialValueTransaction
    {
        public long Id { get; set; }
        public byte PersonType { get; set; }
        public string Name { get; set; }
        public string FathersName { get; set; }
        public string Mobile { get; set; }
        public string PersonNo { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RecieveAmount { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public long? ClassSettingId { get; set; }
        public decimal? PayingAmount { get; set; }
        public decimal? RecievingAmount { get; set; }
        public byte InitialValueType { get; set; }
    }
}
