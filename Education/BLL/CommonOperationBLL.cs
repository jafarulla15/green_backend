using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Education.DAL.Models;
using Education.Models;
using Education.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class CommonOperationBLL
    {
        private readonly EducationDbContext dbContext;
        private readonly IRepository<StudentGurdian> studentGurdianRepository;
        private readonly IRepository<Fees> feesRepository;
        private readonly IRepository<FeeSetting> feeSettingRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<DonationCandidate> donationCandidateRepository;
        private readonly IRepository<DonationAllocation> donationAllocationRepository;
        private readonly IRepository<DonationDistribution> donationDistributionRepository;
        private readonly IRepository<SwAllocationPayable> swDonationPaybleRepository;
        private readonly IRepository<Donor> donorRepository;
        private readonly IRepository<DonationHead> donationHeadRepository;
        private readonly IRepository<DonationSetting> donationSettingRepository;
        private readonly IRepository<SwAllocationPayable> donationPaybleRepository;
        private readonly IRepository<DonationCollection> donationCollectionRepository;
        private readonly IRepository<Subject> subjectRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly EducationConnectionStrings options;
        public CommonOperationBLL(EducationDbContext dbContext, IOptions<EducationConnectionStrings> options,
            IRepository<StudentGurdian> studentGurdianRepository, IRepository<Fees> feesRepository,
            IRepository<FeeSetting> feeSettingRepository, IRepository<FeeCollection> feeCollectionRepository,
            IRepository<FeePayable> feePayableRepository, IRepository<FeeCollectionDetails> feeCollectionDetailsRepository,
            IRepository<Student> studentRepository, IRepository<FeeDeduction> feeDeductionRepository,
            IRepository<ClassSetting> classSettingRepository, IRepository<ClassName> classNameRepository,
            IRepository<DonationCandidate> donationCandidateRepository, IRepository<DonationAllocation> donationAllocationRepository,
            IRepository<DonationDistribution> donationDistributionRepository, IRepository<SwAllocationPayable> swDonationPaybleRepository,
            IRepository<Donor> donorRepository, IRepository<DonationHead> donationHeadRepository, IRepository<DonationSetting> donationSettingRepository,
            IRepository<SwAllocationPayable> donationPaybleRepository, IRepository<DonationCollection> donationCollectionRepository,
            IRepository<Subject> subjectRepository, IRepository<ClassSubject> classSubjectRepository)
        {
            this.dbContext = dbContext;
            this.studentGurdianRepository = studentGurdianRepository;
            this.feesRepository = feesRepository;
            this.feeSettingRepository = feeSettingRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feePayableRepository = feePayableRepository;
            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
            this.studentRepository = studentRepository;
            this.feeDeductionRepository = feeDeductionRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.donationCandidateRepository = donationCandidateRepository;
            this.donationAllocationRepository = donationAllocationRepository;
            this.donationDistributionRepository = donationDistributionRepository;
            this.swDonationPaybleRepository = swDonationPaybleRepository;
            this.donorRepository = donorRepository;
            this.donationHeadRepository = donationHeadRepository;
            this.donationSettingRepository = donationSettingRepository;
            this.donationPaybleRepository = donationPaybleRepository;
            this.donationCollectionRepository = donationCollectionRepository;
            this.subjectRepository = subjectRepository;
            this.classSubjectRepository = classSubjectRepository;
            this.options = options.Value;
        }
        public async Task<ResponseMessage> ChangeStatus(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var dataSetting = new { ClassName = "", id = 0, status = 0, operationName = "" };
                dynamic dynamic = JsonConvert.DeserializeObject(request.Content, dataSetting.GetType());
                Type type = Type.GetType($"Common.EntityModels.{dynamic.ClassName}, CommonService");
                if (type != null && dynamic.id > 0)
                {
                    dynamic classObject = Activator.CreateInstance(type);
                    var dataSetting2 = new { ClassName = "", classObject.Id, classObject.Status };
                    dynamic dynamic2 = JsonConvert.DeserializeObject(request.Content, dataSetting2.GetType());
                    Type genericClass = typeof(Repository<>);
                    Type constructedClass = genericClass.MakeGenericType(type);
                    dynamic created = Activator.CreateInstance(constructedClass, dbContext);
                    var data = await created.GetAsync(dynamic2.Id);
                    if (data != null)
                    {
                        data.Status = Convert.ToByte(dynamic2.Status);
                        await created.UpdateAsync(data);
                        response.Message = "Data " + dynamic.operationName + " successfully";
                    }
                    else
                    {
                        response.Message = "Not found any data";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetJournalData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime fromDate = searchKey.FromDate.Date;

                ReportingDataFromEducationViewModel model = new ReportingDataFromEducationViewModel();
                model.FeesList = await feesRepository.FilterListAsync(x => (x.InstituteId == 0 || x.InstituteId == token.InstituteID) && (x.CampusId == 0 || x.CampusId == token.CampusID));
                model.FeeSettingList = await feeSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date >= fromDate && x.CollectedDate.Date <= toDate && x.Status == (byte)FeeCollectionStatus.Approved);
                model.FeeCollectionDetailsList = await feeCollectionDetailsRepository.FilterListAsync(x => model.FeeCollectionList.Select(y => y.Id).Contains(x.FeeCollectionId));
                model.FeePayableList = await feePayableRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.StudentList = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                model.SwDonorList = await donorRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationHeadList = await donationHeadRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationSettingList = await donationSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationCandidateList = await donationCandidateRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationPayableList = await donationPaybleRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.SwDonationPayableList = await swDonationPaybleRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.ApplicableDate.Date >= fromDate && x.ApplicableDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.SwDonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectionDate.Date >= fromDate && x.CollectionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.SwDonationAllocationList = await donationAllocationRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationDistributionList = await donationDistributionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.DistributionDate.Date >= fromDate && x.DistributionDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetCashBookData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime fromDate = searchKey.FromDate.Date;

                ReportingDataFromEducationViewModel model = new ReportingDataFromEducationViewModel();
                model.FeesList = await feesRepository.FilterListAsync(x => (x.InstituteId == 0 || x.InstituteId == token.InstituteID) && (x.CampusId == 0 || x.CampusId == token.CampusID));
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date <= toDate && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.FeeCollectionDetailsList = await feeCollectionDetailsRepository.FilterListAsync(x => model.FeeCollectionList.Select(y => y.Id).Contains(x.FeeCollectionId));
                model.StudentList = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationCandidateList = await donationCandidateRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationDistributionList = await donationDistributionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.DistributionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.SwDonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                           && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.SwDonationDistributionList = await donationDistributionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.DistributionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));


                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetPersonalLedgerData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime fromDate = searchKey.formDate.Date;
                DateTime toDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;

                ReportingDataFromEducationViewModel model = new ReportingDataFromEducationViewModel();
                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.CollectedDate.Date <= toDate && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested) && x.CollectedBy == personId);
                model.StudentList = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonorList = await donorRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.SwDonationCollectionList = await donationCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                     && x.CollectionDate.Date <= toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                model.SwDonationCollectionList = model.SwDonationCollectionList.FindAll(x => x.ObjActionHistory.CreatedBy == personId);

                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetStudentLedgerData(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ReportingDataFromEducationViewModel model = new ReportingDataFromEducationViewModel();

                model.FeeCollectionList = await feeCollectionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)FeeCollectionStatus.Approved);
                model.FeePayableList = await feePayableRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)Status.Active);
                model.StudentList = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.FeeDeductionList = await feeDeductionRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)FeeCollectionStatus.Approved);
                List<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID);
                List<ClassSettingDetailsViewModel> classSettingModel = new List<ClassSettingDetailsViewModel>();
                foreach (ClassSetting item in classSettings)
                {
                    ClassSettingDetailsViewModel settingModel = new ClassSettingDetailsViewModel()
                    {
                        Id = item.Id,
                        ClassName = classNameRepository.Get(item.ClassNameId).Name
                    };
                    classSettingModel.Add(settingModel);
                }
                model.ClassSettingDetailsList = classSettingModel;
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> SearchStudentGurdian(ResponseMessage response,
            RequestMessage request, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StudentGurdian studentGurdian = await studentGurdianRepository.GetAsync(id);
                    if (studentGurdian != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentGurdian;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StudentGurdian> studentGurdians = await DataController.GetDataList<StudentGurdian>(token);
                    if (studentGurdians.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentGurdians;
                    }
                    else
                    {
                        response.Message = "Not found any student gurdian";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetExamObtainMarkData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long classSubjectId = JsonConvert.DeserializeObject<long>(request.Content);
                ReportingDataFromEducationViewModel model = new ReportingDataFromEducationViewModel();
                if (classSubjectId > 0)
                {
                    model.StudentList = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                        && x.Status == (byte)StudentStatus.Student);
                    model.SubjectList = await subjectRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                        && x.Status == (byte)Status.Active && x.Id == classSubjectRepository.Get(classSubjectId).Id);
                }
                response.ResponseObj = model;
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetPersonByUserType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { userRoleId = 0, campusId = 0, instituteId = 0 };
                dynamic keys = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long campusId = keys.campusId > 0 || token.UserRoles[0] == 1 ? keys.campusId : token.CampusID;
                long instituteId = keys.instituteId > 0 ? keys.instituteId : token.InstituteID;
                if (keys.userRoleId > 0)
                {
                    List<UserCreateRequestUserData> userCreateRequestUserDatas = new List<UserCreateRequestUserData>();
                    List<Student> students = await studentRepository.FilterListAsync(x => x.InstituteId == instituteId && x.Status == (byte)StudentStatus.Student);
                    if (campusId > 0)
                        students = students.FindAll(x => x.CampusId == campusId);
                    userCreateRequestUserDatas.AddRange(students
                        .Select(x => new UserCreateRequestUserData
                        {
                            Id = x.Id,
                            Name = x.StudentName,
                            MobileNo = x.MobileNo,
                            Email = x.Email,
                            PersonTypeId = (byte)PersonType.Student
                        }).ToList());
                    response.ResponseObj = userCreateRequestUserDatas.OrderBy(y => y.Name).ToList(); ;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetGurdianPersonByUserType(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { userRoleId = 0, campusId = 0, instituteId = 0 };
                dynamic keys = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                long campusId = keys.campusId > 0 || token.UserRoles[0] == 1 ? keys.campusId : token.CampusID;
                long instituteId = keys.instituteId > 0 ? keys.instituteId : token.InstituteID;
                if (keys.userRoleId > 0)
                {
                    List<UserCreateRequestUserData> userCreateRequestUserDatas = new List<UserCreateRequestUserData>();
                    List<Student> students = await studentRepository.FilterListAsync(x => x.InstituteId == instituteId && x.Status == (byte)StudentStatus.Student);
                    if (campusId > 0)
                        students = students.FindAll(x => x.CampusId == campusId);
                    foreach (Student student in students)
                    {
                        StudentGurdian studentGurdian = await studentGurdianRepository.FilterOneAsync(x => x.StudentId == student.Id);
                        UserCreateRequestUserData model = new UserCreateRequestUserData()
                        {
                            Id = studentGurdian.Id,
                            Name = student.StudentName,
                            MobileNo = studentGurdian.MobileNo,
                            Email = studentGurdian.Email,
                            PersonTypeId = (byte)PersonType.Guardian,
                            PersonName = studentGurdian.GuardianName
                        };
                        userCreateRequestUserDatas.Add(model);                        
                    };                    
                    response.ResponseObj = userCreateRequestUserDatas.OrderBy(y => y.Name).ToList(); ;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
