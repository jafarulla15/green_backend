using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ApplicantDocumentViewModel
    {
        public long? Id { get; set; }
        public long StudentId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public string DocumentImage { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
}
