using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using HumanResource.DAL.Models;
using HumanResource.Models;
using HumanResource.Repository;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class CommonOperationBLL
    {
        private readonly HumanResourceDbContext dbContext;
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeProvidentFund> empProvidenetFundRepository;
        private readonly IRepository<EmployeeProvidentFundSetting> empProvidenetFundSettingRepository;
        private readonly IRepository<EmployeeAllowanceName> empAllowanceNameRepository;
        private readonly IRepository<EmployeeAllowanceSetting> empAllowanceSettingRepository;
        private readonly IRepository<EmployeeSalarySetting> empSalarySettingRepository;
        private readonly IRepository<EmployeeSalaryPayable> empSalaryPaybleRepository;
        private readonly IRepository<EmployeeSalaryAllowancePayment> empSalaryAllowancePaymentRepository;
        private readonly IRepository<EmployeeAllowancePayable> empAllowancePayableRepository;
        private readonly IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository;
        private readonly IRepository<EmployeeBasicInfo> employeeBasicInfoRepository;
        private readonly HumanResourceConnectionStrings options;
        public CommonOperationBLL(HumanResourceDbContext dbContext, IOptions<HumanResourceConnectionStrings> options, IRepository<Employee> employeeRepository,
            IRepository<EmployeeProvidentFund> empProvidenetFundRepository, IRepository<EmployeeProvidentFundSetting> empProvidenetFundSettingRepository,
            IRepository<EmployeeAllowanceName> empAllowanceNameRepository, IRepository<EmployeeAllowanceSetting> empAllowanceSettingRepository,
            IRepository<EmployeeSalarySetting> empSalarySettingRepository, IRepository<EmployeeSalaryPayable> empSalaryPaybleRepository,
            IRepository<EmployeeSalaryAllowancePayment> empSalaryAllowancePaymentRepository, IRepository<EmployeeAllowancePayable> empAllowancePayableRepository,
            IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository, IRepository<EmployeeBasicInfo> employeeBasicInfoRepository)
        {
            this.dbContext = dbContext;
            this.employeeRepository = employeeRepository;
            this.empProvidenetFundRepository = empProvidenetFundRepository;
            this.empProvidenetFundSettingRepository = empProvidenetFundSettingRepository;
            this.empAllowanceNameRepository = empAllowanceNameRepository;
            this.empAllowanceSettingRepository = empAllowanceSettingRepository;
            this.empSalarySettingRepository = empSalarySettingRepository;
            this.empSalaryPaybleRepository = empSalaryPaybleRepository;
            this.empSalaryAllowancePaymentRepository = empSalaryAllowancePaymentRepository;
            this.empAllowancePayableRepository = empAllowancePayableRepository;
            this.empProvidentFundNameRepository = empProvidentFundNameRepository;
            this.employeeBasicInfoRepository = employeeBasicInfoRepository;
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

                ReportingDataFromHumanResourceViewModel model = new ReportingDataFromHumanResourceViewModel();
                model.EmployeeList = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeProvidentFundNameList = await empProvidentFundNameRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeProvidentFundList = await empProvidenetFundRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.ApplicableDate.Date >= fromDate && x.ApplicableDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.EmployeeProvidentFundSettingList = await empProvidenetFundSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeAllowanceNameList = await empAllowanceNameRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeAllowanceSettingList = await empAllowanceSettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeSalarySettingList = await empSalarySettingRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeSalaryPayableList = await empSalaryPaybleRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);
                model.EmployeeSalaryAllowancePaymentList = await empSalaryAllowancePaymentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.PaymentDate.Date >= fromDate && x.PaymentDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);
                model.EmployeeAllowancePayableList = await empAllowancePayableRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.AppliedDate.Date >= fromDate && x.AppliedDate.Date <= toDate && x.Status == (byte)Status.Active);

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

                ReportingDataFromHumanResourceViewModel model = new ReportingDataFromHumanResourceViewModel();
                model.EmployeeList = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                model.EmployeeSalaryAllowancePaymentList = await empSalaryAllowancePaymentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                && x.CampusId == token.CampusID && x.PaymentDate.Date <= toDate && x.Status == (byte)TransferStatus.Approved);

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
                    //List<UserCreateRequestViewModel> userCreateRequests = await ApiHelper.ApiPostAsync<List<UserCreateRequestViewModel>>("0", "UserCreateRequest/search", accessToken);
                    //List<UserCreateRequestViewModel> users = userCreateRequests.FindAll(x => x.InstituteId == instituteId && x.CampusId == campusId
                    //    && x.PersonTypeId == (byte)PersonType.Employee);
                    //List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == instituteId && x.Status == (byte)EmployeeStatus.Approved
                    //    && !users.Select(y => y.PersonId).Contains(x.Id));
                    List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == instituteId && x.Status == (byte)EmployeeStatus.Approved);
                    if (campusId > 0)
                        employees = employees.FindAll(x => x.CampusId == campusId).ToList();
                    userCreateRequestUserDatas.AddRange(employees
                        .Select(x => new UserCreateRequestUserData
                        {
                            Id = x.Id,
                            Name = x.EmployeeName,
                            MobileNo = x.MobileNo,
                            Email = x.Email,
                            PersonTypeId = (byte)PersonType.Employee
                        }).ToList());
                    response.ResponseObj = userCreateRequestUserDatas.OrderBy(x => x.Name).ToList();
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeBasicIinfo(ResponseMessage response, RequestMessage request)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.GetAsync(id);
                    if (employeeBasicInfo != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeBasicInfo;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeBasicInfo> employeeBasicInfos = await employeeBasicInfoRepository.GetAsync();
                    if (employeeBasicInfos.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeBasicInfos;
                    }
                    else
                    {
                        response.Message = "Not found any employee basic info!";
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
    }
}
