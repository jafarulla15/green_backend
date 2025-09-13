using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
 public  class SpecificationAttributeViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string Name { get; set; }
        public string AttributeNo { get; set; }
        public int Sequence { get; set; }
        public byte Status { get; set; }
        public string StatusName { get; set; }
    }
    public class SpecificationAttrValueViewModel
    {
        public long? Id { get; set; }
        public long SpecificationAttrId { get; set; }
        public string AttributeValueNo { get; set; }
        public string AttrValue { get; set; }
        public byte Status { get; set; }
    }
    public class ExtraSpAttrValueViewModel
    {
        public ExtraSpAttrValueViewModel()
        {
            specificationAttrValueViewModels = new List<SpecificationAttrValueViewModel>();
        }
        public List<SpecificationAttrValueViewModel> specificationAttrValueViewModels { get; set; }
    }
    public class SpecificationAttributeDetailsViewModel : SpecificationAttributeViewModel
    {
        public List<SpecificationAttrValueViewModel> SpecificationAttrValues { get; set; }        
    }

}
