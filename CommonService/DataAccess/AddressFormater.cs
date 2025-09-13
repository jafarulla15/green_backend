//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Repository;
//using GreenLeafServiceHelper.ViewModels;

//namespace CommonBLL
//{
//    public class AddressFormater
//    {
//        private readonly IRepository<District> districtsRepository;
//        private readonly IRepository<DistrictUpazila> districtUpazilasRepository;
//        private readonly IRepository<Country> countryRepository;
//        private readonly IRepository<DistrictPostOffice> districtPostOfficeRepository;

//        public AddressFormater(IRepository<District> districtsRepository, IRepository<DistrictUpazila> districtUpazilasRepository,
//            IRepository<Country> countryRepository, IRepository<DistrictPostOffice> districtPostOfficeRepository)
//        {
//            this.districtsRepository = districtsRepository;
//            this.districtUpazilasRepository = districtUpazilasRepository;
//            this.countryRepository = countryRepository;
//            this.districtPostOfficeRepository = districtPostOfficeRepository;
//        }
//        public async Task<string> FormatAddress(AddressViewModel address)
//        {
//            Country country = null;
//            District district = null;
//            DistrictUpazila districtUpazila = null;
//            DistrictPostOffice districtPostOffice = null;
//            bool isDistrictId = long.TryParse(address.District, out long districtId);
//            if (address.Country > 0)
//                country = await countryRepository.GetAsync(address.Country);
//            if (isDistrictId)
//                district = await districtsRepository.GetAsync(districtId);
//            else
//                district = new District { DistrictName = address.District };
//            if (address.Upazila > 0)
//                districtUpazila = await districtUpazilasRepository.GetAsync(address.Upazila);
//            if (address.PostOffice > 0)
//                districtPostOffice = await districtPostOfficeRepository.GetAsync(address.PostOffice);

//            return $"{(country != null ? (country.CountryName + ", ") : "") + district.DistrictName}, " +
//                $"{districtUpazila.UpazilaName}, {districtPostOffice.PostOfficeName} - " +
//                $"{districtPostOffice.PostCode} {address.VillageHouse} - " +
//                $"{address.RoadBlockSector}";
//        }
//    }
//}
