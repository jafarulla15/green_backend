using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Country : PrimaryKeyModel
    {
        public string Alpha2Code { get; set; }
        public string Alpha3Code { get; set; }
        public string CountryName { get; set; }
        public string NationalityName { get; set; }
        public string Isdcode { get; set; }
        public string FlagImg { get; set; }
    }
}
