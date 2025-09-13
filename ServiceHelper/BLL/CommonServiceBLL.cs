using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class CommonServiceBLL
    {
        private readonly IRepository<Designation> designationRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<EducationBoard> educationBoardRepository;
        private readonly IRepository<Country> countryRepository;
        private readonly IRepository<District> districtRepository;
        private readonly IRepository<DistrictPostOffice> postOfficeRepository;
        private readonly IRepository<DistrictUpazila> upazilaRepository;
        private readonly IRepository<Profession> professionRepository;
        private readonly IRepository<AcademicYear> academicYearRepository;
        private readonly IRepository<MonthlyIncome> monthlyIncomeRepository;
        private readonly IRepository<RelationShip> relationshipRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<ReportTemplate> reportTemplateRepository;

        public CommonServiceBLL(IRepository<Designation> designationRepository, IRepository<Institute> instituteRepository,
            IRepository<Campus> campusRepository, IRepository<EducationBoard> educationBoardRepository, IRepository<Country>
            countryRepository, IRepository<District> districtRepository, IRepository<DistrictPostOffice> postOfficeRepository,
            IRepository<DistrictUpazila> upazilaRepository, IRepository<Profession> professionRepository,
            IRepository<AcademicYear> academicYearRepository, IRepository<MonthlyIncome> monthlyIncomeRepository,
            IRepository<RelationShip> relationshipRepository, IRepository<User> userRepository, IRepository<ReportTemplate> reportTemplateRepository)
        {
            this.designationRepository = designationRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
            this.educationBoardRepository = educationBoardRepository;
            this.countryRepository = countryRepository;
            this.districtRepository = districtRepository;
            this.postOfficeRepository = postOfficeRepository;
            this.upazilaRepository = upazilaRepository;
            this.professionRepository = professionRepository;
            this.academicYearRepository = academicYearRepository;
            this.monthlyIncomeRepository = monthlyIncomeRepository;
            this.relationshipRepository = relationshipRepository;
            this.userRepository = userRepository;
            this.reportTemplateRepository = reportTemplateRepository;
        }
        public async Task<ResponseMessage> SearchEmployeeDetailsData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var obj = new { instituteId = 0, campusId = 0, designationId = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());

                long instituteId = (long)searchKey.instituteId;
                long campusId = (long)searchKey.campusId;
                long designationId = (long)searchKey.designationId;

                EmployeeDetailsServiceDataViewModel model = new EmployeeDetailsServiceDataViewModel()
                {
                    EmployeeTypeId = designationId > 0 ? designationRepository.Get(designationId).EmployeeTypeId : 0,
                    InstituteName = instituteId > 0 ? instituteRepository.Get(instituteId).InstituteName : null,
                    CampusName = campusId > 0 ? campusRepository.Get(campusId).CampusName : null,
                    DesignationName = designationId > 0 ? designationRepository.Get(designationId).DesignationName : null,
                    EducationBoard = await educationBoardRepository.GetAsync(),
                    Country = await countryRepository.GetAsync(),
                    District = await districtRepository.GetAsync(),
                    DistrictUpazila = await upazilaRepository.GetAsync(),
                    PostOffice = await postOfficeRepository.GetAsync(),
                    Profession = await professionRepository.GetAsync()
                };
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentDetailsData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var obj = new { instituteId = 0, campusId = 0, academicYearId = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());

                long instituteId = (long)searchKey.instituteId;
                long campusId = (long)searchKey.campusId;
                long academicYearId = (long)searchKey.academicYearId;

                GetStudentDetailsDataViewModel model = new GetStudentDetailsDataViewModel()
                {
                    InstituteName = instituteId > 0 ? instituteRepository.Get(instituteId).InstituteName : null,
                    CampusName = campusId > 0 ? campusRepository.Get(campusId).CampusName : null,
                    AcademicYearName = academicYearId > 0 ? academicYearRepository.Get(academicYearId).YearName : null,
                    EducationBoards = await educationBoardRepository.GetAsync(),
                    Countries = await countryRepository.GetAsync(),
                    Districts = await districtRepository.GetAsync(),
                    Upazilas = await upazilaRepository.GetAsync(),
                    PostOffices = await postOfficeRepository.GetAsync(),
                    Professions = await professionRepository.GetAsync(),
                    MonthlyIncomes = await monthlyIncomeRepository.GetAsync(),
                    RelationShip = await relationshipRepository.GetAsync()
                };
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentStatementData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long campusId = JsonConvert.DeserializeObject<long>(request.Content);
                ReportingDataFromServiceHelperViewModel model = new ReportingDataFromServiceHelperViewModel();
                model.UserList = await userRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == campusId);
                model.ReportTemplate = await reportTemplateRepository.FilterOneAsync(x => (x.InstituteId == token.InstituteID && x.CampusId == campusId) ||
                    (x.InstituteId == 0 && x.CampusId == 0) && x.ReportId == (byte)Reports.StudentStatement);
                Campus campus = await campusRepository.GetAsync(campusId);
                CampusesDetailsViewModel campusesViewModel = new CampusesDetailsViewModel()
                {
                    Id = campus.Id,
                    InstituteId = campus.InstituteId,
                    CampusNo = campus.CampusNo,
                    CampusWebAddress = campus.CampusWebAddress,
                    AddressCountry = campus.AddressCountry,
                    AddressDistrict = campus.AddressDistrict,
                    CampusEmail = campus.CampusEmail,
                    CampusEstablishedOn = campus.CampusEstablishedOn,
                    CampusMobileNo = campus.CampusMobileNo,
                    CampusName = campus.CampusName,
                    CampusRegistrationNo = campus.CampusRegistrationNo,
                    CampusTelephoneNo = campus.CampusTelephoneNo,
                    InstituteName = campus.InstituteId > 0 ? instituteRepository.Get(campus.InstituteId).InstituteName : null,
                    LogoImage = campus.LogoImage,
                    Status = campus.Status
                };
                model.Campus = campusesViewModel;
                model.AcademicYears = await academicYearRepository.FilterListAsync(x => (x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                    || (x.InstituteId == token.InstituteID && x.CampusId == 0));
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
