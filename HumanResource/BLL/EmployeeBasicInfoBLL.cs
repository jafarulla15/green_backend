using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeBasicInfoBLL
    {
        private readonly IRepository<EmployeeBasicInfo> employeeBasicInfoRepository;
        private readonly IRepository<Employee> employeeRepository;
        public EmployeeBasicInfoBLL(IRepository<EmployeeBasicInfo> employeeBasicInfoRepository,
            IRepository<Employee> employeeRepository)
        {
            this.employeeBasicInfoRepository = employeeBasicInfoRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeBasicInfo(EmployeeBasicInfoViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<EmployeeBasicInfo>
                        (await employeeBasicInfoRepository.GetAsync());
                    EmployeeBasicInfo employeeBasicInfo = new EmployeeBasicInfo();
                    employeeBasicInfo.Id = id + 1;
                    employeeBasicInfo.BirthRegNo = model.BirthRegNo;
                    employeeBasicInfo.BloodGroupId = model.BloodGroupId;
                    employeeBasicInfo.CitizenShipStatusId = model.CitizenShipStatusId;
                    employeeBasicInfo.CountryOfBirthId = model.CountryOfBirthId;
                    employeeBasicInfo.DateOfBirth = model.DateOfBirth;
                    employeeBasicInfo.DistictOfBirthId = model.DistictOfBirthId;
                    employeeBasicInfo.EmployeeId = model.EmployeeId;
                    employeeBasicInfo.OtherDistricOfBirth = model.OtherDistricOfBirth;
                    employeeBasicInfo.FathersName = model.FathersName;
                    employeeBasicInfo.FathersProfession = model.FathersProfession;
                    employeeBasicInfo.GenderId = model.GenderId;
                    employeeBasicInfo.Height = model.Height;
                    employeeBasicInfo.MothersName = model.MothersName;
                    employeeBasicInfo.NationalIdno = model.NationalIdno;
                    employeeBasicInfo.NationalityId = model.NationalityId;
                    employeeBasicInfo.PassportNo = model.PassportNo;
                    employeeBasicInfo.ReligionId = model.ReligionId;
                    employeeBasicInfo.Status = (byte)EmployeeStatus.Drafted;

                    EmployeeBasicInfo result = await employeeBasicInfoRepository.AddAsync(employeeBasicInfo);

                    if (result != null)
                    {
                        response.ResponseObj = AsignDataToEmployeeBasicInfoViewModel(result);
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Basic Info! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeBasicInfo(EmployeeBasicInfoViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.GetAsync
                        ((long)model.EmployeeBasicInfoId);
                    if (employeeBasicInfo != null)
                    {
                        employeeBasicInfo.BirthRegNo = model.BirthRegNo;
                        employeeBasicInfo.BloodGroupId = model.BloodGroupId;
                        employeeBasicInfo.CitizenShipStatusId = model.CitizenShipStatusId;
                        employeeBasicInfo.CountryOfBirthId = model.CountryOfBirthId;
                        employeeBasicInfo.DateOfBirth = model.DateOfBirth;
                        employeeBasicInfo.DistictOfBirthId = model.DistictOfBirthId;
                        employeeBasicInfo.OtherDistricOfBirth = model.OtherDistricOfBirth;
                        employeeBasicInfo.EmployeeId = model.EmployeeId;
                        employeeBasicInfo.FathersName = model.FathersName;
                        employeeBasicInfo.FathersProfession = model.FathersProfession;
                        employeeBasicInfo.GenderId = model.GenderId;
                        employeeBasicInfo.Height = model.Height;
                        employeeBasicInfo.MothersName = model.MothersName;
                        employeeBasicInfo.NationalIdno = model.NationalIdno;
                        employeeBasicInfo.NationalityId = model.NationalityId;
                        employeeBasicInfo.PassportNo = model.PassportNo;
                        employeeBasicInfo.ReligionId = model.ReligionId;
                        employeeBasicInfo.UpdatedBy = token.UserID;
                        employeeBasicInfo.UpdatedDate = DateTime.UtcNow;

                        EmployeeBasicInfo result = await employeeBasicInfoRepository.UpdateAsync(employeeBasicInfo);

                        if (result != null)
                        {
                            response.ResponseObj = AsignDataToEmployeeBasicInfoViewModel(result);
                            response.Message = "Employee Basic Info Updated Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Employee Basic Info! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeBasicInfo(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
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
                        response.Message = "Not found any employee basic info";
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
        public async Task<ResponseMessage> SearchEmployeeBasicInfoByEmployeeId(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        EmployeeBasicInfo employeeBasicInfo = await employeeBasicInfoRepository.FilterOneAsync(x =>
                            x.EmployeeId == employee.Id);

                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeBasicInfo != null ? AsignDataToEmployeeBasicInfoViewModel(employeeBasicInfo) : null;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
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
        public EmployeeBasicInfoViewModel AsignDataToEmployeeBasicInfoViewModel(EmployeeBasicInfo employeeBasicInfo)
        {
            EmployeeBasicInfoViewModel employeeBasicInfoViewModel = new EmployeeBasicInfoViewModel
            {
                EmployeeId = employeeBasicInfo.EmployeeId,
                BirthRegNo = employeeBasicInfo.BirthRegNo,
                BloodGroupId = employeeBasicInfo.BloodGroupId,
                CitizenShipStatusId = employeeBasicInfo.CitizenShipStatusId,
                CountryOfBirthId = employeeBasicInfo.CountryOfBirthId,
                DateOfBirth = employeeBasicInfo.DateOfBirth,
                DistictOfBirthId = employeeBasicInfo.DistictOfBirthId,
                OtherDistricOfBirth = employeeBasicInfo.OtherDistricOfBirth,
                EmployeeBasicInfoId = employeeBasicInfo.Id,
                FathersName = employeeBasicInfo.FathersName,
                FathersProfession = employeeBasicInfo.FathersProfession,
                GenderId = employeeBasicInfo.GenderId,
                Height = employeeBasicInfo.Height,
                MothersName = employeeBasicInfo.MothersName,
                NationalIdno = employeeBasicInfo.NationalIdno,
                NationalityId = employeeBasicInfo.NationalityId,
                PassportNo = employeeBasicInfo.PassportNo,
                ReligionId = employeeBasicInfo.ReligionId,
                UpdatedBy = employeeBasicInfo.UpdatedBy,
                UpdatedDate = employeeBasicInfo.UpdatedDate,
                Status = employeeBasicInfo.Status,
            };
            return employeeBasicInfoViewModel;
        }
    }
}