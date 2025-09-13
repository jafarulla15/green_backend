using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class LibraryBook : BaseModel
    {
        public string LibraryBookNo { get; set; }
        public string BookISBN { get; set; }
        public string BookTitle { get; set; }
        public long BookCategoryId { get; set; }
        public string BookSubject { get; set; }
        public string BookInfo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string PurchaseSource { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public LibraryBookInfoModel BookInformation
        {
            get
            {
                if (BookInfo != null)
                {
                    return JsonConvert.DeserializeObject<LibraryBookInfoModel>(BookInfo);
                }
                return new LibraryBookInfoModel();
            }
            set => BookInfo = JsonConvert.SerializeObject(value);
        }
    }
}
