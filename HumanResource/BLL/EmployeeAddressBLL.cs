using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAddressBLL
    {
        private readonly IRepository<EmployeeAddress> employeeAddressRepository;
        private readonly IRepository<Employee> employeeRepository;
        public EmployeeAddressBLL(IRepository<EmployeeAddress> employeeAddressRepository, IRepository<Employee> employeeRepository)
        {
            this.employeeAddressRepository = employeeAddressRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAddress(EmployeeAddressViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<EmployeeAddress>
                        (await employeeAddressRepository.GetAsync());
                    EmployeeAddress employeeAddress = new EmployeeAddress();
                    employeeAddress.Id = id + 1;
                    employeeAddress.EmployeeId = model.EmployeeId;
                    employeeAddress.PermanentDistrict = Convert.ToInt64(model.PermanentDistrict);
                    employeeAddress.PermanentPostCode = model.PermanentPostCode;
                    employeeAddress.PermanentPostOffice = Convert.ToInt64(model.PermanentPostOffice);
                    employeeAddress.PermanentRoadBlockSector = model.PermanentRoadBlockSector;
                    employeeAddress.PermanentUpazila = Convert.ToInt64(model.PermanentUpazila);
                    employeeAddress.PermanentVillageHouse = model.PermanentVillageHouse;
                    employeeAddress.PresentDistrict = Convert.ToInt64(model.PresentDistrict);
                    employeeAddress.PresentPostCode = model.PresentPostCode;
                    employeeAddress.PresentPostOffice = Convert.ToInt64(model.PresentPostOffice);
                    employeeAddress.PresentRoadBlockSector = model.PresentRoadBlockSector;
                    employeeAddress.PresentUpazila = Convert.ToInt64(model.PresentUpazila);
                    employeeAddress.PresentVillageHouse = model.PresentVillageHouse;
                    employeeAddress.Status = (byte)EmployeeStatus.Drafted;

                    EmployeeAddress result = await employeeAddressRepository.AddAsync(employeeAddress);

                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Address! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAddress(EmployeeAddressViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    EmployeeAddress employeeAddress = await employeeAddressRepository.GetAsync((long)model.EmployeeAddressId);
                    if (employeeAddress != null)
                    {
                        employeeAddress.EmployeeId = model.EmployeeId;
                        employeeAddress.PermanentDistrict = Convert.ToInt64(model.PermanentDistrict);
                        employeeAddress.PermanentPostCode = model.PermanentPostCode;
                        employeeAddress.PermanentPostOffice = Convert.ToInt64(model.PermanentPostOffice);
                        employeeAddress.PermanentRoadBlockSector = model.PermanentRoadBlockSector;
                        employeeAddress.PermanentUpazila = Convert.ToInt64(model.PermanentUpazila);
                        employeeAddress.PermanentVillageHouse = model.PermanentVillageHouse;
                        employeeAddress.PresentDistrict = Convert.ToInt64(model.PresentDistrict);
                        employeeAddress.PresentPostCode = model.PresentPostCode;
                        employeeAddress.PresentPostOffice = Convert.ToInt64(model.PresentPostOffice);
                        employeeAddress.PresentRoadBlockSector = model.PresentRoadBlockSector;
                        employeeAddress.PresentUpazila = Convert.ToInt64(model.PresentUpazila);
                        employeeAddress.PresentVillageHouse = model.PresentVillageHouse;

                        EmployeeAddress result = await employeeAddressRepository.UpdateAsync(employeeAddress);

                        if (result != null)
                        {
                            response.ResponseObj = AsignDataToEmployeeAddressViewModel(result);
                            response.Message = "Employee Address Updated Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Employee Address! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeAddress(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    EmployeeAddress employeeAddress = await employeeAddressRepository.GetAsync(id);
                    if (employeeAddress != null && DataController.IsReturnable(employeeAddress, token))
                    {
                        Employee employee = await employeeRepository.GetAsync(employeeAddress.EmployeeId);
                        if (DataController.IsReturnable(employee, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeAddress;
                        }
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
        public async Task<ResponseMessage> SearchEmployeeAddressByEmployeeId(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        var result = await employeeAddressRepository.FilterOneAsync(x => x.EmployeeId == id);
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = result != null ? AsignDataToEmployeeAddressViewModel(result) : null;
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
        public EmployeeAddressViewModel AsignDataToEmployeeAddressViewModel(EmployeeAddress employeeAddress)
        {
            EmployeeAddressViewModel employeeAddressViewModel = new EmployeeAddressViewModel
            {
                EmployeeAddressId = employeeAddress.Id,
                EmployeeId = employeeAddress.EmployeeId,
                PermanentDistrict = employeeAddress.PermanentDistrict.ToString(),
                PermanentPostCode = employeeAddress.PermanentPostCode,
                PermanentPostOffice = employeeAddress.PermanentPostOffice.ToString(),
                PermanentRoadBlockSector = employeeAddress.PermanentRoadBlockSector,
                PermanentUpazila = employeeAddress.PermanentUpazila.ToString(),
                PermanentVillageHouse = employeeAddress.PermanentVillageHouse,
                PresentDistrict = employeeAddress.PresentDistrict.ToString(),
                PresentPostCode = employeeAddress.PresentPostCode,
                PresentPostOffice = employeeAddress.PresentPostOffice.ToString(),
                PresentRoadBlockSector = employeeAddress.PresentRoadBlockSector,
                PresentUpazila = employeeAddress.PresentUpazila.ToString(),
                PresentVillageHouse = employeeAddress.PresentVillageHouse,
                Status = employeeAddress.Status
            };
            return employeeAddressViewModel;
        }
    }
}
