using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class VisitorViewModel: BaseViewModel
    {
        public string VisitorsNo { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MobileNo { get; set; }
        public string NidNumber { get; set; }
        public string BirthCertificateNo { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Picture { get; set; }
        public string NIDOrBCImage { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public string DocFile { get; set; }
        public string DocFileName { get; set; }
    }
    public class VisitorDetailsViewModel : VisitorViewModel
    {
        public string StatusName { get; set; }
        public string PictureView { get; set; }
        public string DocPreview { get; set; }
        public string DateOfBirthString { get; set; }
    }
}
