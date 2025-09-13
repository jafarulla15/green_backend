using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class AttributeViewModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
    public class AttributeTypeViewModel
    {
        public List<AttributeViewModel> Selectable { get; set; }
        public List<AttributeViewModel> Formated { get; set; }
        public string Plan { get; set; }
    }
    //public class AttributeUpdateDataViewModel
    //{
    //    public byte FormateType { get; set; }
    //    public List<AttributeViewModel> Selectable { get; set; }
    //    public string Formated { get; set; }
    //    public string Plan { get; set; }
    //}
}
