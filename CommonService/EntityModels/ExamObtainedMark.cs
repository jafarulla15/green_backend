using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExamObtainedMark : BaseModel
    {
        public string ExamObtainedMarkNo { get; set; }
        public long ExamApplicableId { get; set; }
        //for filter data in list
        public long AcademicYearId { get; set; }
        public string ObtainedMarkDetails { get; set; }
        //public long? RejectedBy { get; set; }
        //public DateTime? RejectedDate { get; set; }
        //public string RejectReason { get; set; }
        //public string ForwardedBy { get; set; }
        //public string ForwardedDate { get; set; }
        //public long? PublishedBy { get; set; }
        //public DateTime? PublishedDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<ExamObtainedMarkDetailsViewModel> ObjObtainedMarkDetails
        {
            get
            {
                if (ObtainedMarkDetails != null)
                    return JsonConvert.DeserializeObject<List<ExamObtainedMarkDetailsViewModel>>(ObtainedMarkDetails);
                else
                    return new List<ExamObtainedMarkDetailsViewModel>();
            }
            set => ObtainedMarkDetails = JsonConvert.SerializeObject(value);
        }
    }
}
