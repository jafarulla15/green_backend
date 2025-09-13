using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ClassSettingSelectionViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long ParentClassId { get; set; }
        public long ClassGroupId { get; set; }
        public long AcademicYearId { get; set; }

    }
}
