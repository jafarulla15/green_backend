using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class BookCategory : BaseModel
    {
        public string BookCategoryNo { get; set; }
        public string CategoryName { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public LibraryBook LibraryBook { get; set; }
    }
}
