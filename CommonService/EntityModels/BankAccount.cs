using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class BankAccount : BaseModel
    {
        public string BankAccountNo { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountName { get; set; }
        public string AccountNo { get; set; }
        public byte AccountType { get; set; }
        public byte TransectionType { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public BankTransfer BankTransfer { get; set; }

    }
}
