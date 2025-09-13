using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class LibraryBookIssue : BaseModel
    {
        public string LibraryBookIssueNo { get; set; }
        public long IssuedTo { get; set; }
        public DateTime IssuedDate { get; set; }
        public string IssuedBookInfo { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<IssueBookInfoModel> IssuedBookInformation
        {
            get
            {
                if (IssuedBookInfo != null)
                    return JsonConvert.DeserializeObject<List<IssueBookInfoModel>>(IssuedBookInfo);
                else
                    return new List<IssueBookInfoModel>();
            }
            set => IssuedBookInfo = JsonConvert.SerializeObject(value);
        }
    }
}
