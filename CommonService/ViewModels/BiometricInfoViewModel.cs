using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class BiometricInfoViewModel : BaseViewModel
    {
        public string BiometricInfoNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string Password { get; set; }
        public string CardNumber { get; set; }
        public List<BiometricIinfoDetailsModel> InfoDetails { get; set; }
    }
    public class BiometricInfoDetailsViewModel : BiometricInfoViewModel
    {
        public string PersonTypeName { get; set; }
        public string StatusName { get; set; }
    }
    public class BiometricIinfoDetailsModel
    {
        public long? Id { get; set; }
        public long BiometricInfoId { get; set; }
        public byte FingerIndex { get; set; }
        public string TempData { get; set; }
    }
    public class PersonViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }
}
