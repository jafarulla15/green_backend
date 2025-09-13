using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
  public  class StudentDocumentViewModel
    {
        public long? Id { get; set; }
        public long? DocumentId { get; set; }
        public string StudentName { get; set; }
        public long StudentId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public string File { get; set; }
        public string FileForView { get; set; }
        public string DocumentUrl { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
    public class StudentDocumentAddModel
    {
        public long? Id { get; set; }
        public long? DocumentId { get; set; }
        public string StudentName { get; set; }
        public long StudentId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public string File { get; set; }
        public byte? Status { get; set; }
    }
}
