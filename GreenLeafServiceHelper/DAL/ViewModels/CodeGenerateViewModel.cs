using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class CodeGenerateViewModel: BaseViewModel
    {
        public string CodeGenerateNo { get; set; }
        public int CodeGenerateNameId { get; set; }
        public string CodePrefix { get; set; }
        public bool? IsRandomPrefix { get; set; }
        public string CodeNumberSufix { get; set; }
        public bool? IsRandomSufix { get; set; }
        public long CodeNumberFrom { get; set; }
        public long CodeNumberTo { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class CodeGenerateDetailsViewModel: CodeGenerateViewModel
    {
        public string CodeRange { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CodeGenerateName { get; set; }
        public string IsRandomPrefixString { get; set; }
        public string IsRandomSufixString { get; set; }
        public string StatusName { get; set; }
    }
}
