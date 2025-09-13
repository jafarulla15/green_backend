using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class DonationCandidateViewModel: BaseViewModel
    {
        public string CandidateNo { get; set; }
        public string StudentNo { get; set; }
        public string CandidateName { get; set; }
        public string CandidatePhoto { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public long? ClassId { get; set; }
        public string GurdianInformation { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Address { get; set; }
        public string FinancialStatus { get; set; }
        public string AppliedBy { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string Recomend { get; set; }
        public string SignedApplicaitonCopy { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string FileName { get; set; }
    }
    public class DonationCandidateBasicInfo
    {
        public string FathersName { get; set; }
        public string MothersName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public byte GenderId { get; set; }
        public string FathersMobile { get; set; }
        public string FathersEmail { get; set; }
        public string MothersMobile { get; set; }
        public string MothersEmail { get; set; }
        public long? FathersProfessionId { get; set; }
        public long? MothersProfessionId { get; set; }
    }
    public class DonationCandidateBasicInfoDetails: DonationCandidateBasicInfo
    {
        public string GenderName { get; set; }
        public string FathersProfessionName { get; set; }
        public string MothersProfessionName { get; set; }
    }
    public class FinancialStatus
    {
        public long? Father { get; set; }
        public int? Brother { get; set; }
        public long? Mother{ get; set; }
        public int? Sister { get; set; }
    }
    public class Recommand
    {
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Designation { get; set; }
        public DateTime? RecommendedDate { get; set; }
        public string Note { get; set; }
        public string Address { get; set; }
    }
    public class RecommandDetails
    {
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Designation { get; set; }
        public string RecommendedDateString { get; set; }
        public string Note { get; set; }
        public string Address { get; set; }
    }
    public class FinancialStatusDetails : FinancialStatus
    {
        public string FatherIncome { get; set; }
        public string MotherIncome{ get; set; }
    }
    public class DonationCandidateDetailsViewModel: DonationCandidateViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string ClassName { get; set; }
        public StudentGurdianDetailsViewModel GurdianInformationDetails { get; set; }
        public FinancialStatusDetails FinancialStatusDetails { get; set; }
        public List<RecommandDetails> RecommandDetails { get; set; }
        public string DateOfBirthString { get; set; }
        public string AdmissionDateString { get; set; }
        public string AppliedDateString { get; set; }
        public DonationCandidateBasicInfoDetails CandidateBasicInfo { get; set; }
        public StudentAddressDetailsViewModel AddressDetails { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public bool IsDeletable { get; set; }
        public string FileForView { get; set; }
    }
    public class DonationCandidateAddViewModel
    {
        public StudentBasicInfoDetailsViewModel StudentBasicInfo { get; set; }
        public StudentGurdianDetailsViewModel GurdianInfo { get; set; }
        public StudentDetailsViewModel StudentDetails { get; set; }
        public StudentAddressDetailsViewModel AddressDetails { get; set; }
        public StudentDocumentViewModel StudentDocument { get; set; }
    }
}
