using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class CreateInternalTransferViewModel
    {
        public CreateInternalTransferViewModel()
        {
            eTransferToData = new List<UserViewModel>();
            eTransferFromData = new List<UserViewModel>();
        }
        public bool Decision { get; set; }
        public List<UserViewModel> eTransferToData { get; set; }
        public List<UserViewModel> eTransferFromData { get; set; }
    }
    public class CreateExternalTransferViewModel
    {
        public CreateExternalTransferViewModel()
        {
            eTransferToData = new List<UserViewModel>();
            eTransferFromData = new List<SupplierCompanyOrExternalPerson>();
        }
        public bool Decision { get; set; }
        public List<UserViewModel> eTransferToData { get; set; }
        public List<SupplierCompanyOrExternalPerson> eTransferFromData { get; set; }
    }
    public class SupplierCompanyOrExternalPerson
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public byte ExternalType { get; set; }
        public DateTime FormDate { get; set; } = new DateTime();
        public DateTime ToDate { get; set; } = new DateTime();
    }
}
