using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeDocumentsViewModel
    {
        public long? EmployeeDocumentId { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long EmployeeId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public string File { get; set; }
        public string FileForView { get; set; }
        public string DocumentUrl { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
}
