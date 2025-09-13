using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class CodeGenerate : BaseModel
    {
        public string CodeGenerateNo { get; set; }
        public int CodeGenerateNameId { get; set; }
        public string CodePrefix { get; set; }
        public bool? IsRandomPrefix { get; set; }
        public string CodeNumberSufix { get; set; }
        public bool? IsRandomSufix { get; set; }
        public long CodeNumberFrom { get; set; }
        public long CodeNumberTo { get; set; }
        public byte Status { get; set; }
    }
}
