using Common.EntityModels;
using Common.Models;
using Common.ViewModels;
using CommonService.Functions;
using Newtonsoft.Json;

namespace CommonBLL
{
    public class AddressFormater
    {

        public async Task<string> FormatAddress(AddressViewModel address, string accessToken)
        {
            string content = JsonConvert.SerializeObject((byte)CommonData.lstCountries + "," + (byte)CommonData.lstDistricts + "," + (byte)CommonData.lstUpazilas + "," + (byte)CommonData.lstPostOffices);
            CommonDataListViewModel commonDataList = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);
            Country country = null;
            District district = null;
            DistrictUpazila districtUpazila = null;
            DistrictPostOffice districtPostOffice = null;
            bool isDistrictId = long.TryParse(address.District, out long districtId);
            if (address.Country > 0)
                country = commonDataList.lstCountries.Find(x => x.Id == address.Country);
            if (isDistrictId)
                district = commonDataList.lstDistricts.Find(x => x.Id == districtId);
            else
                district = new District { DistrictName = address.District };
            if (address.Upazila > 0)
                districtUpazila = commonDataList.lstUpazilas.Find(x => x.Id == address.Upazila);
            if (address.PostOffice > 0)
                districtPostOffice = commonDataList.lstPostOffices.Find(x => x.Id == address.PostOffice);

            return $"{address.RoadBlockSector}" + ", " + $"{ address.VillageHouse}" + ", " +
                   $"{districtPostOffice.PostOfficeName}" + " - " + $"{ districtPostOffice.PostCode}" + ", " +
                   $"{districtUpazila.UpazilaName}" + ", " + district.DistrictName + 
                   $"{ (country != null ? (", " + country.CountryName) : "")}";

        }
    }
}
