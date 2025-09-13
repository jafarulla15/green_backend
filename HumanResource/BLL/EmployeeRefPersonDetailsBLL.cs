using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeRefPersonDetailsBLL
    {
        private readonly IRepository<EmployeeRefPersonDetails> empRefPersonDetailsRepository;
        private readonly IRepository<Employee> employeeRepository;
        public EmployeeRefPersonDetailsBLL(IRepository<EmployeeRefPersonDetails> empRefPersonDetailsRepository,
            IRepository<Employee> employeeRepository)
        {
            this.empRefPersonDetailsRepository = empRefPersonDetailsRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeReference(List<EmployeeRefPersonDetailsViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models.Count > 0)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<EmployeeRefPersonDetails>
                        (await empRefPersonDetailsRepository.GetAsync());
                    List<EmployeeRefPersonDetails> employeeRefPersonDetails = new List<EmployeeRefPersonDetails>();
                    foreach (EmployeeRefPersonDetailsViewModel model in models)
                    {
                        EmployeeRefPersonDetails employeeRefPersonDetail = new EmployeeRefPersonDetails()
                        {
                            Id = id + 1,
                            CountryId = model.CountryId,
                            DistictId = model.DistictId,
                            Email = model.Email,
                            HouseVillage = model.HouseVillage,
                            MobileNo = model.MobileNo,
                            ProfessionId = model.ProfessionId,
                            PoliceStationId = model.PoliceStationId,
                            PostCode = model.PostCode,
                            PostOffice = model.PostOffice,
                            RefPersonName = model.RefPersonName,
                            ReletionShipId = model.ReletionShipId,
                            RoadBlockSector = model.RoadBlockSector,
                            EmployeeId = model.EmployeeId,
                            Status = (byte)EmployeeStatus.Drafted
                        };
                        id++;
                        employeeRefPersonDetails.Add(employeeRefPersonDetail);
                    }
                    if (employeeRefPersonDetails.Count > 0)
                    {
                        List<EmployeeRefPersonDetails> result = await empRefPersonDetailsRepository.AddRangeAsync(employeeRefPersonDetails);
                        if (result.Count > 0)
                        {
                            List<EmployeeRefPersonDetailsViewModel> employeeRefPersonDetailsViewModels = new List<EmployeeRefPersonDetailsViewModel>();
                            foreach (var item in result)
                            {
                                employeeRefPersonDetailsViewModels.Add(AsignDataToEmployeeReferenceViewModel(item));
                            }
                            response.ResponseObj = employeeRefPersonDetailsViewModels;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Reference Details! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeReferenceByEmployeeId(List<EmployeeRefPersonDetailsViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models.Count > 0)
                {
                    List<EmployeeRefPersonDetails> employeeRefPersonDetailsToUpdate = new List<EmployeeRefPersonDetails>();
                    List<EmployeeRefPersonDetails> employeeRefPersonDetailsToAdd = new List<EmployeeRefPersonDetails>();
                    List<EmployeeRefPersonDetails> oldEmployeeRefPersonDetails = await empRefPersonDetailsRepository.FilterListAsync(x =>
                        x.EmployeeId == models.First().EmployeeId);

                    long id = await IdGenerator.GenerateChildClassIdAsync<EmployeeRefPersonDetails>
                        (await empRefPersonDetailsRepository.GetAsync());
                    foreach (EmployeeRefPersonDetailsViewModel model in models)
                    {
                        if (model.RefPersonId > 0)
                        {
                            EmployeeRefPersonDetails employeeRefPersonDetail = await empRefPersonDetailsRepository
                            .GetAsync(model.RefPersonId);
                            if (employeeRefPersonDetail != null)
                            {
                                oldEmployeeRefPersonDetails.Remove(employeeRefPersonDetail);
                                employeeRefPersonDetail.CountryId = model.CountryId;
                                employeeRefPersonDetail.DistictId = model.DistictId;
                                employeeRefPersonDetail.Email = model.Email;
                                employeeRefPersonDetail.HouseVillage = model.HouseVillage;
                                employeeRefPersonDetail.MobileNo = model.MobileNo;
                                employeeRefPersonDetail.ProfessionId = model.ProfessionId;
                                employeeRefPersonDetail.PoliceStationId = model.PoliceStationId;
                                employeeRefPersonDetail.PostCode = model.PostCode;
                                employeeRefPersonDetail.PostOffice = model.PostOffice;
                                employeeRefPersonDetail.RefPersonName = model.RefPersonName;
                                employeeRefPersonDetail.ReletionShipId = model.ReletionShipId;
                                employeeRefPersonDetail.RoadBlockSector = model.RoadBlockSector;
                                employeeRefPersonDetail.UpdatedBy = token.UserID;
                                employeeRefPersonDetail.UpdatedDate = DateTime.UtcNow;
                                employeeRefPersonDetail.EmployeeId = model.EmployeeId;
                                employeeRefPersonDetailsToUpdate.Add(employeeRefPersonDetail);
                            }
                        }
                        else
                        {
                            model.RefPersonId = id + 1;
                            EmployeeRefPersonDetails employeeRefPersonDetail = new EmployeeRefPersonDetails()
                            {
                                Id = id + 1,
                                CountryId = model.CountryId,
                                DistictId = model.DistictId,
                                Email = model.Email,
                                HouseVillage = model.HouseVillage,
                                MobileNo = model.MobileNo,
                                ProfessionId = model.ProfessionId,
                                PoliceStationId = model.PoliceStationId,
                                PostCode = model.PostCode,
                                PostOffice = model.PostOffice,
                                RefPersonName = model.RefPersonName,
                                ReletionShipId = model.ReletionShipId,
                                RoadBlockSector = model.RoadBlockSector,
                                EmployeeId = model.EmployeeId,
                                Status = (byte)EmployeeStatus.Drafted
                            };
                            id++;
                            employeeRefPersonDetailsToAdd.Add(employeeRefPersonDetail);
                        }
                    }
                    using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        List<EmployeeRefPersonDetails> result = await empRefPersonDetailsRepository.UpdateRangeAsync(employeeRefPersonDetailsToUpdate);
                        await empRefPersonDetailsRepository.DeleteRangeAsync(oldEmployeeRefPersonDetails);
                        result.AddRange(await empRefPersonDetailsRepository.AddRangeAsync(employeeRefPersonDetailsToAdd));
                        if (result.Count > 0)
                        {
                            List<EmployeeRefPersonDetailsViewModel> employeeRefPersonDetailsViewModels = new List<EmployeeRefPersonDetailsViewModel>();
                            foreach (var item in result)
                            {
                                employeeRefPersonDetailsViewModels.Add(AsignDataToEmployeeReferenceViewModel(item));
                            }
                            transactionScope.Complete();
                            response.ResponseObj = employeeRefPersonDetailsViewModels;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Employee Reference Details! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeReference(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeRefPersonDetails employeeRefPersonDetails = await empRefPersonDetailsRepository.GetAsync(id);
                    if (employeeRefPersonDetails != null && DataController.IsReturnable(employeeRefPersonDetails, token))
                    {
                        Employee employee = await employeeRepository.GetAsync(employeeRefPersonDetails.EmployeeId);

                        if (DataController.IsReturnable(employee, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeRefPersonDetails;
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
        public async Task<ResponseMessage> SearchEmployeeReferenceByEmployeeId(RequestMessage request,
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
                        List<EmployeeRefPersonDetails> employeeRefPersonDetails = await empRefPersonDetailsRepository
                            .FilterListAsync(x => x.EmployeeId == id);
                        List<EmployeeRefPersonDetailsViewModel> employeeRefPersonDetailsViewModels = new List<EmployeeRefPersonDetailsViewModel>();
                        foreach (EmployeeRefPersonDetails employeeRefPersonDetail in employeeRefPersonDetails)
                        {
                            employeeRefPersonDetailsViewModels.Add(AsignDataToEmployeeReferenceViewModel(employeeRefPersonDetail));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeRefPersonDetailsViewModels;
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
        public EmployeeRefPersonDetailsViewModel AsignDataToEmployeeReferenceViewModel(EmployeeRefPersonDetails refPersonDetailsViewModel)
        {
            EmployeeRefPersonDetailsViewModel employeeRefPersonDetailsViewModel = new EmployeeRefPersonDetailsViewModel
            {
                UpdatedDate = refPersonDetailsViewModel.UpdatedDate,
                UpdatedBy = refPersonDetailsViewModel.UpdatedBy,
                CountryId = refPersonDetailsViewModel.CountryId,
                DistictId = refPersonDetailsViewModel.DistictId,
                Email = refPersonDetailsViewModel.Email,
                EmployeeId = refPersonDetailsViewModel.EmployeeId,
                HouseVillage = refPersonDetailsViewModel.HouseVillage,
                MobileNo = refPersonDetailsViewModel.MobileNo,
                PoliceStationId = refPersonDetailsViewModel.PoliceStationId,
                PostCode = refPersonDetailsViewModel.PostCode,
                PostOffice = refPersonDetailsViewModel.PostOffice,
                ProfessionId = refPersonDetailsViewModel.ProfessionId,
                RefPersonId = refPersonDetailsViewModel.Id,
                RefPersonName = refPersonDetailsViewModel.RefPersonName,
                ReletionShipId = refPersonDetailsViewModel.ReletionShipId,
                RoadBlockSector = refPersonDetailsViewModel.RoadBlockSector,
                Status = refPersonDetailsViewModel.Status
            };
            return employeeRefPersonDetailsViewModel;
        }
    }
}
