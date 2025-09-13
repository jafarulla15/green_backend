//using GreenLeafServiceHelper.EntityModels;
//using GreenLeafServiceHelper.Models;
//using GreenLeafServiceHelper.Repository;
//using GreenLeafServiceHelper.ViewModels;
//using Newtonsoft.Json;

//namespace CommonBLL
//{
//    public class CommonDataListBLL
//    {
//        private readonly IRepository<Institute> instituteRepository;
//        private readonly IRepository<MonthlyIncome> monthlyIncomeRepository;
//        private readonly IRepository<Subject> subjectRepository;
//        private readonly IRepository<User> userRepository;
//        private readonly IRepository<Campus> campusRepository;
//        private readonly IRepository<Country> countryRepository;
//        private readonly IRepository<District> districtRepository;
//        private readonly IRepository<Division> divisionRepository;
//        private readonly IRepository<Designation> employeeDesignationRepository;
//        private readonly IRepository<DistrictPostOffice> districtPostOfficeRepository;
//        private readonly IRepository<Profession> professionRepository;
//        private readonly IRepository<EducationBoard> educationBoardRepository;
//        private readonly IRepository<AcademicInstitute> academicInstituteRepository;
//        private readonly IRepository<AcademicYear> academicYearRepository;
//        private readonly IRepository<DistrictUpazila> districtUpazilaRepository;
//        private readonly IRepository<RelationShip> relationShipRepository;

//        public CommonDataListBLL(IRepository<Institute> instituteRepository, IRepository<MonthlyIncome> monthlyIncomeRepository,
//            IRepository<Subject> subjectRepository, IRepository<User> userRepository, IRepository<Campus> campusRepository,
//            IRepository<Country> countryRepository, IRepository<District> districtRepository,
//            IRepository<Division> divisionRepository, IRepository<Designation> employeeDesignationRepository,
//            IRepository<DistrictPostOffice> districtPostOfficeRepository, IRepository<Profession> professionRepository,
//            IRepository<EducationBoard> educationBoardRepository, IRepository<AcademicInstitute> academicInstituteRepository,
//            IRepository<AcademicYear> academicYearRepository, IRepository<DistrictUpazila> districtUpazilaRepository,
//            IRepository<RelationShip> relationShipRepository)
//        {
//            this.instituteRepository = instituteRepository;
//            this.monthlyIncomeRepository = monthlyIncomeRepository;
//            this.subjectRepository = subjectRepository;
//            this.userRepository = userRepository;
//            this.campusRepository = campusRepository;
//            this.countryRepository = countryRepository;
//            this.districtRepository = districtRepository;
//            this.divisionRepository = divisionRepository;
//            this.employeeDesignationRepository = employeeDesignationRepository;
//            this.districtPostOfficeRepository = districtPostOfficeRepository;
//            this.professionRepository = professionRepository;
//            this.educationBoardRepository = educationBoardRepository;
//            this.academicInstituteRepository = academicInstituteRepository;
//            this.academicYearRepository = academicYearRepository;
//            this.districtUpazilaRepository = districtUpazilaRepository;
//            this.relationShipRepository = relationShipRepository;
//        }
//        public async Task<ResponseMessage> GetCommonDataList(RequestMessage request, ResponseMessage response, UserAuthorization token)
//        {
//            CommonDataListViewModel commonDataListViewModel = new CommonDataListViewModel();
//            try
//            {
//                if (request.Content != null && request.Content != "")
//                {
//                    var s = Enum.GetName(typeof(CommonData), 1);
//                    string message = JsonConvert.DeserializeObject<string>(request.Content);
//                    string[] tables = message.Split(',');
//                    long instituteId = token.InstituteID;
//                    long campusId = token.CampusID;
//                    foreach (string table in tables)
//                    {
//                        byte decision = Convert.ToByte(table);
//                        if (decision == (byte)CommonData.lstCountries)
//                        {
//                            commonDataListViewModel.lstCountries = await countryRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstDistricts)
//                        {
//                            commonDataListViewModel.lstDistricts = await districtRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstDivisions)
//                        {
//                            commonDataListViewModel.lstDivisions = await divisionRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstPostOffices)
//                        {
//                            commonDataListViewModel.lstPostOffices = await districtPostOfficeRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstProfessions)
//                        {
//                            commonDataListViewModel.lstProfessions = await professionRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstUpazilas)
//                        {
//                            commonDataListViewModel.lstUpazilas = await districtUpazilaRepository.GetAsync();
//                        }
//                        else if (decision == (byte)CommonData.lstRelationShips)
//                        {
//                            commonDataListViewModel.lstRelationShips = await relationShipRepository.GetAsync();
//                        }
//                        if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
//                        {
//                            if (decision == (byte)CommonData.lstCampuses)
//                            {
//                                commonDataListViewModel.lstCampuses = await campusRepository.GetAsync();
//                            }
//                            else if (decision == (byte)CommonData.lstEmployeeDesignations)
//                            {
//                                commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository.GetAsync();
//                            }
//                            else if (decision == (byte)CommonData.lstInstitute)
//                            {
//                                commonDataListViewModel.lstInstitute = await instituteRepository.GetAsync();
//                            }
//                            else if (decision == (byte)CommonData.lstMonthlyIncomes)
//                            {
//                                commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.GetAsync();
//                            }

//                            else if (decision == (byte)CommonData.lstEducationBoards)
//                            {
//                                commonDataListViewModel.lstEducationBoards = await educationBoardRepository.GetAsync();
//                            }
//                            else if (decision == (byte)CommonData.lstAcademicInstitutes)
//                            {
//                                commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository.GetAsync();
//                            }

//                            else if (decision == (byte)CommonData.lstAcademicYears)
//                            {
//                                commonDataListViewModel.lstAcademicYears = await academicYearRepository.GetAsync();
//                            }
//                            else if (decision == (byte)CommonData.lstSubjects)
//                            {
//                                commonDataListViewModel.lstSubjects = await subjectRepository.GetAsync();
//                            }
//                        }
//                        else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                        {
//                            if (decision == (byte)CommonData.lstCampuses)
//                            {
//                                commonDataListViewModel.lstCampuses = await campusRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstEmployeeDesignations)
//                            {
//                                commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstInstitute)
//                            {
//                                var s33 = await instituteRepository.GetAsync(token.InstituteID);
//                                commonDataListViewModel.lstInstitute = new[] { await instituteRepository.GetAsync(token.InstituteID) }.ToList();
//                            }
//                            else if (decision == (byte)CommonData.lstMonthlyIncomes)
//                            {
//                                commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.FilterListAsync(x =>
//                                    (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }

//                            else if (decision == (byte)CommonData.lstEducationBoards)
//                            {
//                                commonDataListViewModel.lstEducationBoards = await educationBoardRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstAcademicInstitutes)
//                            {
//                                commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }

//                            else if (decision == (byte)CommonData.lstAcademicYears)
//                            {
//                                commonDataListViewModel.lstAcademicYears = await academicYearRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstSubjects)
//                            {
//                                commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
//                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                            }
//                        }
//                        else
//                        {
//                            if (decision == (byte)CommonData.lstCampuses)
//                            {
//                                commonDataListViewModel.lstCampuses = await campusRepository.FilterListAsync(x =>
//                                x.InstituteId == token.InstituteID && x.Id == token.CampusID && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstEmployeeDesignations)
//                            {
//                                commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstInstitute)
//                            {
//                                var s33 = await instituteRepository.GetAsync(token.InstituteID);
//                                commonDataListViewModel.lstInstitute = new[] { await instituteRepository.GetAsync(token.InstituteID) }.ToList();
//                            }
//                            else if (decision == (byte)CommonData.lstMonthlyIncomes)
//                            {
//                                commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }

//                            else if (decision == (byte)CommonData.lstEducationBoards)
//                            {
//                                commonDataListViewModel.lstEducationBoards = await educationBoardRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstAcademicInstitutes)
//                            {
//                                commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }

//                            else if (decision == (byte)CommonData.lstAcademicYears)
//                            {
//                                commonDataListViewModel.lstAcademicYears = await academicYearRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }
//                            else if (decision == (byte)CommonData.lstSubjects)
//                            {
//                                commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
//                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                            }
//                        }
//                    }
//                }
//                else
//                {
//                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
//                    {
//                        commonDataListViewModel.lstCampuses = await campusRepository.GetAsync();
//                        commonDataListViewModel.lstCountries = await countryRepository.GetAsync();
//                        commonDataListViewModel.lstDivisions = await divisionRepository.GetAsync();
//                        commonDataListViewModel.lstDistricts = await districtRepository.GetAsync();
//                        commonDataListViewModel.lstUpazilas = await districtUpazilaRepository.GetAsync();
//                        commonDataListViewModel.lstPostOffices = await districtPostOfficeRepository.GetAsync();
//                        commonDataListViewModel.lstProfessions = await professionRepository.GetAsync();
//                        commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.GetAsync();
//                        commonDataListViewModel.lstRelationShips = await relationShipRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicYears = await academicYearRepository.GetAsync();
//                        commonDataListViewModel.lstEducationBoards = await educationBoardRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository.GetAsync();
//                        commonDataListViewModel.lstInstitute = await instituteRepository.GetAsync();
//                        commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository.GetAsync();
//                        commonDataListViewModel.lstSubjects = await subjectRepository.GetAsync();
//                    }
//                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
//                    {
//                        commonDataListViewModel.lstCampuses = await campusRepository.FilterListAsync(x =>
//                        x.InstituteId == token.InstituteID && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstCountries = await countryRepository.GetAsync();
//                        commonDataListViewModel.lstDivisions = await divisionRepository.GetAsync();
//                        commonDataListViewModel.lstDistricts = await districtRepository.GetAsync();
//                        commonDataListViewModel.lstUpazilas = await districtUpazilaRepository.GetAsync();
//                        commonDataListViewModel.lstPostOffices = await districtPostOfficeRepository.GetAsync();
//                        commonDataListViewModel.lstProfessions = await professionRepository.GetAsync();
//                        commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.FilterListAsync(x =>
//                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstRelationShips = await relationShipRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicYears = await academicYearRepository.FilterListAsync(x =>
//                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstEducationBoards = await educationBoardRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository.FilterListAsync(x =>
//                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstInstitute = await instituteRepository.FilterListAsync(x => x.Id == token.InstituteID);
//                        commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository.FilterListAsync(x =>
//                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
//                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
//                    }
//                    else
//                    {                        
//                        commonDataListViewModel.lstCampuses = await campusRepository.FilterListAsync(x =>
//                        x.InstituteId == token.InstituteID && x.Id == token.CampusID && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstCountries = await countryRepository.GetAsync();
//                        commonDataListViewModel.lstDivisions = await divisionRepository.GetAsync();
//                        commonDataListViewModel.lstDistricts = await districtRepository.GetAsync();
//                        commonDataListViewModel.lstUpazilas = await districtUpazilaRepository.GetAsync();
//                        commonDataListViewModel.lstPostOffices = await districtPostOfficeRepository.GetAsync();
//                        commonDataListViewModel.lstProfessions = await professionRepository.GetAsync();
//                        commonDataListViewModel.lstMonthlyIncomes = await monthlyIncomeRepository.FilterListAsync(x =>
//                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstRelationShips = await relationShipRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicYears = await academicYearRepository.FilterListAsync(x =>
//                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstEducationBoards = await educationBoardRepository.GetAsync();
//                        commonDataListViewModel.lstAcademicInstitutes = await academicInstituteRepository
//                            .FilterListAsync(x => ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstInstitute = await instituteRepository.FilterListAsync(x =>
//                        x.Id == token.InstituteID && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstEmployeeDesignations = await employeeDesignationRepository
//                            .FilterListAsync(x => ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                        commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
//                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
//                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
//                    }
//                }

//                if (commonDataListViewModel != null)
//                {
//                    response.StatusCode = (byte)StatusCode.Success;
//                    response.ResponseObj = OrderDataList(commonDataListViewModel);
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public CommonDataListViewModel OrderDataList(CommonDataListViewModel commonDataListViewModel)
//        {
//            commonDataListViewModel.lstAcademicInstitutes = commonDataListViewModel.lstAcademicInstitutes != null ?
//                commonDataListViewModel.lstAcademicInstitutes.OrderBy(x => x.AcademicInstituteName).ToList() : null;
//            commonDataListViewModel.lstAcademicYears = commonDataListViewModel.lstAcademicYears != null ?
//                commonDataListViewModel.lstAcademicYears.OrderBy(x => x.YearName).ToList() : null;
//            commonDataListViewModel.lstCampuses = commonDataListViewModel.lstCampuses != null ?
//                commonDataListViewModel.lstCampuses.OrderBy(x => x.CampusName).ToList() : null;
//            commonDataListViewModel.lstCountries = commonDataListViewModel.lstCountries != null ?
//                commonDataListViewModel.lstCountries.OrderBy(x => x.CountryName).ToList() : null;
//            commonDataListViewModel.lstDistricts = commonDataListViewModel.lstDistricts != null ?
//                commonDataListViewModel.lstDistricts.OrderBy(x => x.DistrictName).ToList() : null;
//            commonDataListViewModel.lstDivisions = commonDataListViewModel.lstDivisions != null ?
//                commonDataListViewModel.lstDivisions.OrderBy(x => x.DivisionName).ToList() : null;
//            commonDataListViewModel.lstEducationBoards = commonDataListViewModel.lstEducationBoards != null ?
//                commonDataListViewModel.lstEducationBoards.OrderBy(x => x.PrevBoardUniversityName).ToList() : null;
//            commonDataListViewModel.lstEmployeeDesignations = commonDataListViewModel.lstEmployeeDesignations != null ?
//                commonDataListViewModel.lstEmployeeDesignations.OrderBy(x => x.DesignationName).ToList() : null;
//            commonDataListViewModel.lstInstitute = commonDataListViewModel.lstInstitute != null ?
//                commonDataListViewModel.lstInstitute.OrderBy(x => x.InstituteName).ToList() : null;
//            commonDataListViewModel.lstMonthlyIncomes = commonDataListViewModel.lstMonthlyIncomes != null ?
//                commonDataListViewModel.lstMonthlyIncomes.OrderBy(x => x.IncomeToRange).ToList() : null;
//            commonDataListViewModel.lstPostOffices = commonDataListViewModel.lstPostOffices != null ?
//                commonDataListViewModel.lstPostOffices.OrderBy(x => x.PostOfficeName).ToList() : null;
//            commonDataListViewModel.lstProfessions = commonDataListViewModel.lstProfessions != null ?
//                commonDataListViewModel.lstProfessions.OrderBy(x => x.ProfessionName).ToList() : null;
//            commonDataListViewModel.lstRelationShips = commonDataListViewModel.lstRelationShips != null ?
//                commonDataListViewModel.lstRelationShips.OrderBy(x => x.RelationShipName).ToList() : null;
//            commonDataListViewModel.lstSubjects = commonDataListViewModel.lstSubjects != null ?
//                commonDataListViewModel.lstSubjects.OrderBy(x => x.SubjectName).ToList() : null;
//            commonDataListViewModel.lstUpazilas = commonDataListViewModel.lstUpazilas != null ?
//                commonDataListViewModel.lstUpazilas.OrderBy(x => x.UpazilaName).ToList() : null;
//            return commonDataListViewModel;
//        }
//    }
//}
