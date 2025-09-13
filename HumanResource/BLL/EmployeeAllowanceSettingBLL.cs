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
    public class EmployeeAllowanceSettingBLL
    {
        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
        private readonly IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository;
        private readonly IRepository<Designation> designationRepository;

        public EmployeeAllowanceSettingBLL(IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository,
            IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository,
            IRepository<Employee> employeeRepository, IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository,
            IRepository<Designation> designationRepository)
        {
            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
            this.employeeAllowanceNameRepository = employeeAllowanceNameRepository;
            this.employeeRepository = employeeRepository;
            this.employeeAllowanceSettingDetailsRepository = employeeAllowanceSettingDetailsRepository;
            this.designationRepository = designationRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAllowanceSetting(EmployeeAllowanceSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {

                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAllowanceSetting>
                    (await employeeAllowanceSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);

                EmployeeAllowanceSetting employeeAllowanceSetting = new EmployeeAllowanceSetting();
                employeeAllowanceSetting.Id = codeAndId.Id + 1;
                employeeAllowanceSetting.InstituteId = token.InstituteID;
                employeeAllowanceSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeAllowanceSetting.EmployeeAllowanceSettingNo = codeAndId.No;
                employeeAllowanceSetting.AllowanceNameId = model.AllowanceNameId;
                employeeAllowanceSetting.ApplicableTypeId = model.ApplicableTypeId;
                employeeAllowanceSetting.Amount = model.Amount;
                employeeAllowanceSetting.ValidFrom = model.ValidFrom;
                employeeAllowanceSetting.ValidTo = model.ValidTo.HasValue ? (DateTime)model.ValidTo : model.ValidTo = null;
                employeeAllowanceSetting.Status = (byte)Status.Active;
                (employeeAllowanceSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAllowanceSetting>("Create", employeeAllowanceSetting, token);

                List<EmployeeAllowanceSettingDetails> listEmployeeAllowanceSettingDetails = new List<EmployeeAllowanceSettingDetails>();
                using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    EmployeeAllowanceSetting result = await employeeAllowanceSettingRepository.AddAsync(employeeAllowanceSetting);

                    long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<EmployeeAllowanceSettingDetails>
                        (await employeeAllowanceSettingDetailsRepository.GetAsync()));
                    foreach (EmployeeAllowanceSettingDetailsViewModel employeeAllowanceSettingDetails in model.EmployeeAllowanceSettingDetails)
                    {
                        EmployeeAllowanceSettingDetails employeeAllowanceSettingDetail = new EmployeeAllowanceSettingDetails
                        {
                            Id = detailsId + 1,
                            AllowanceSettingId = result.Id,
                            EmployeeId = employeeAllowanceSettingDetails.EmployeeId,
                            Status = (byte)Status.Active
                        };
                        detailsId++;
                        listEmployeeAllowanceSettingDetails.Add(employeeAllowanceSettingDetail);
                    }
                    var result2 = await employeeAllowanceSettingDetailsRepository.AddRangeAsync(listEmployeeAllowanceSettingDetails);
                    if (result != null && result2 != null)
                    {
                        transaction.Complete();
                        response.ResponseObj = result;
                        response.Message = "Employee Allowance Setting Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Allowance Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAllowanceSetting(EmployeeAllowanceSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync((long)model.Id);
                var oldCloneEmployeeAllowanceSetting = HistoryDetector.CloneObject<EmployeeAllowanceSetting>(employeeAllowanceSetting);
                if (employeeAllowanceSetting != null)
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        bool isChanges = false;
                        employeeAllowanceSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        employeeAllowanceSetting.AllowanceNameId = model.AllowanceNameId;
                        employeeAllowanceSetting.ApplicableTypeId = model.ApplicableTypeId;
                        employeeAllowanceSetting.Amount = model.Amount;
                        employeeAllowanceSetting.ValidFrom = model.ValidFrom;
                        employeeAllowanceSetting.ValidTo = model.ValidTo;

                        HistoryDetector.ObjectChangeDetector<EmployeeAllowanceSetting>
                            (oldCloneEmployeeAllowanceSetting, employeeAllowanceSetting, token, out isChanges);

                        EmployeeAllowanceSetting result = null;
                        if (isChanges)
                            result = await employeeAllowanceSettingRepository.UpdateAsync(employeeAllowanceSetting);

                        List<EmployeeAllowanceSettingDetails> oldEmployeeAllowanceSettings = await employeeAllowanceSettingDetailsRepository.FilterListAsync(x =>
                        x.AllowanceSettingId == employeeAllowanceSetting.Id);
                        if (oldEmployeeAllowanceSettings.Count > model.EmployeeAllowanceSettingDetails.Count)
                        {
                            foreach (var oldEmployeeAllowanceSetting in oldEmployeeAllowanceSettings)
                            {
                                var oldItem = model.EmployeeAllowanceSettingDetails.Where(x => x.Id == oldEmployeeAllowanceSetting.Id).FirstOrDefault();
                                if (oldItem == null)
                                {
                                    await employeeAllowanceSettingDetailsRepository.DeleteAsync(oldEmployeeAllowanceSetting);
                                }
                            }
                        }
                        long detailsId = Convert.ToInt64(IdGenerator.GenerateChildClassIdAsync<EmployeeAllowanceSettingDetails>
                        (await employeeAllowanceSettingDetailsRepository.GetAsync()));
                        List<EmployeeAllowanceSettingDetails> updateEmployeeAllowanceSettingDetails = new List<EmployeeAllowanceSettingDetails>();
                        List<EmployeeAllowanceSettingDetails> addEmployeeAllowanceSettingDetails = new List<EmployeeAllowanceSettingDetails>();
                        foreach (EmployeeAllowanceSettingDetailsViewModel employeeAllowanceSettingDetails in model.EmployeeAllowanceSettingDetails)
                        {
                            if (employeeAllowanceSettingDetails.Id > 0)
                            {
                                EmployeeAllowanceSettingDetails oldData =
                                await employeeAllowanceSettingDetailsRepository.GetAsync((long)employeeAllowanceSettingDetails.Id);
                                oldData.EmployeeId = employeeAllowanceSettingDetails.EmployeeId;
                                updateEmployeeAllowanceSettingDetails.Add(oldData);
                            }
                            else
                            {
                                EmployeeAllowanceSettingDetails employeeAllowanceSettingDetail = new EmployeeAllowanceSettingDetails
                                {
                                    Id = detailsId + 1,
                                    AllowanceSettingId = result.Id,
                                    EmployeeId = employeeAllowanceSettingDetails.EmployeeId,
                                    Status = (byte)Status.Active
                                };
                                detailsId++;
                                addEmployeeAllowanceSettingDetails.Add(employeeAllowanceSettingDetail);
                            }
                        }
                        if (addEmployeeAllowanceSettingDetails.Count > 0)
                        {
                            var result2 = await employeeAllowanceSettingDetailsRepository.AddRangeAsync(addEmployeeAllowanceSettingDetails);
                        }
                        if (updateEmployeeAllowanceSettingDetails.Count > 0)
                        {
                            var result3 = await employeeAllowanceSettingDetailsRepository.UpdateRangeAsync(updateEmployeeAllowanceSettingDetails);
                        }
                        transaction.Complete();
                        response.ResponseObj = result;
                        response.Message = "Employee Allowance Setting Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Employee Allowance Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAllowanceSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(id);
                    if (employeeAllowanceSetting != null && DataController.IsReturnable(employeeAllowanceSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeAllowanceSetting>(employeeAllowanceSetting, "AllowanceSettingId"))
                        {
                            await employeeAllowanceSettingRepository.DeleteAsync(employeeAllowanceSetting);
                            List<EmployeeAllowanceSettingDetails> lstEmployeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository.FilterListAsync(x => x.AllowanceSettingId == id);
                            await employeeAllowanceSettingDetailsRepository.DeleteRangeAsync(lstEmployeeAllowanceSettingDetails);
                            response.Message = "Employee Allowance Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeAllowanceSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Allowance Setting";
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
        public async Task<ResponseMessage> SearchEmployeeAllowanceSetting(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(id);
                    if (employeeAllowanceSetting != null && DataController.IsReturnable(employeeAllowanceSetting, token))
                    {
                        EmployeeAllowanceSettingViewModel model = new EmployeeAllowanceSettingViewModel
                        {
                            CampusId = employeeAllowanceSetting.CampusId,
                            AllowanceNameId = employeeAllowanceSetting.AllowanceNameId,
                            ValidTo = employeeAllowanceSetting.ValidTo,
                            ValidFrom = employeeAllowanceSetting.ValidFrom,
                            AllowanceSettingNo = employeeAllowanceSetting.EmployeeAllowanceSettingNo,
                            Amount = employeeAllowanceSetting.Amount,
                            ApplicableTypeId = employeeAllowanceSetting.ApplicableTypeId,
                            Id = employeeAllowanceSetting.Id,
                            Status = employeeAllowanceSetting.Status
                        };
                        List<EmployeeAllowanceSettingDetailsViewModel> employeeAllowanceSettingDetailsViewModels =
                            new List<EmployeeAllowanceSettingDetailsViewModel>();
                        List<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository.FilterListAsync(x =>
                        x.AllowanceSettingId == employeeAllowanceSetting.Id);
                        foreach (EmployeeAllowanceSettingDetails item in employeeAllowanceSettingDetails)
                        {
                            EmployeeAllowanceSettingDetailsViewModel employeeAllowanceSettingDetails1 = new EmployeeAllowanceSettingDetailsViewModel
                            {
                                AllowanceSettingId = item.AllowanceSettingId,
                                Id = item.Id,
                                EmployeeId = item.EmployeeId,
                                Status = item.Status
                            };
                            employeeAllowanceSettingDetailsViewModels.Add(employeeAllowanceSettingDetails1);
                        }
                        model.EmployeeAllowanceSettingDetails = employeeAllowanceSettingDetailsViewModels;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = model;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAllowanceSetting> employeeAllowanceSettings = await DataController.GetDataList<EmployeeAllowanceSetting>(token);
                    if (employeeAllowanceSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAllowanceSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Allowance Setting";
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

        public async Task<ResponseMessage> SearchEmployeeAllowanceSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<EmployeeAllowanceSetting> employeeAllowanceSettings, long count) = await TableDataProvider.GetTableData2<EmployeeAllowanceSetting>(request.Content, token);
                List<EmployeeAllowanceSettingTableViewModel> employeeAllowanceSettingDetailsViewModels =
                    new List<EmployeeAllowanceSettingTableViewModel>();

                if (employeeAllowanceSettings.Count > 0)
                {
                    foreach (EmployeeAllowanceSetting employeeAllowanceSetting in employeeAllowanceSettings)
                    {
                        EmployeeAllowanceSettingTableViewModel employeeAllowanceSettingDetailsViewModel = new EmployeeAllowanceSettingTableViewModel
                        {
                            Id = employeeAllowanceSetting.Id,
                            AllowanceSettingNo = employeeAllowanceSetting.EmployeeAllowanceSettingNo,
                            AllowanceName = employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeAllowanceSetting.ApplicableTypeId),
                            Amount = employeeAllowanceSetting.Amount,
                            InstituteId = employeeAllowanceSetting.InstituteId,
                            CampusId = employeeAllowanceSetting.CampusId,
                            Status = employeeAllowanceSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAllowanceSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeAllowanceSetting, "AllowanceSettingId")
                        };
                        employeeAllowanceSettingDetailsViewModels.Add(employeeAllowanceSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeAllowanceSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAllowanceSetting>(request.Content, "Status", token),
                    applicableTypeVal = TableDataProvider.GetAllStatusWithValue<ApplicableType, EmployeeAllowanceSetting>(request.Content, "ApplicableTypeId", token),
                    allowanceNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeAllowanceName, EmployeeAllowanceSetting>(
                            request.Content, "AllowanceNameId", "Name", token),
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(id);

                    if (employeeAllowanceSetting != null)
                    {
                        EmployeeAllowanceSettingTableViewModel employeeAllowanceSettingViewModel = new EmployeeAllowanceSettingTableViewModel
                        {
                            Id = employeeAllowanceSetting.Id,
                            AllowanceSettingNo = employeeAllowanceSetting.EmployeeAllowanceSettingNo,
                            AllowanceName = employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name,
                            ApplicableTypeName = Enum.GetName(typeof(ApplicableType), employeeAllowanceSetting.ApplicableTypeId),
                            Amount = employeeAllowanceSetting.Amount,
                            ValidFromString = Formater.FormatDateddMMyyyy(employeeAllowanceSetting.ValidFrom),
                            ValidToString = employeeAllowanceSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(employeeAllowanceSetting.ValidTo) : "Continuing",
                            ActionHistory = await HistoryDetector.GetHistory(employeeAllowanceSetting.ActionHistory, accessToken),
                            StatusName = Enum.GetName(typeof(Status), employeeAllowanceSetting.Status)
                        };
                        List<EmployeeAllowanceSettingDetails> allowanceSettingDetails = await employeeAllowanceSettingDetailsRepository
                            .FilterListAsync(x => x.AllowanceSettingId == employeeAllowanceSetting.Id);
                        List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();

                        foreach (EmployeeAllowanceSettingDetails settingDetails in allowanceSettingDetails)
                        {
                            Employee employee = await employeeRepository.GetAsync(settingDetails.EmployeeId);
                            EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                            {
                                EmployeeName = employee.EmployeeName,
                                DesignationName = designationRepository.Get(employee.DesignationId).DesignationName,
                                EmployeeNo = employee.EmployeeNo,
                                JoiningDateString = Formater.FormatDateddMMyyyy(employee.JoiningDate)
                            };
                            employeeDetailsViewModels.Add(employeeDetailsViewModel);
                        }
                        employeeAllowanceSettingViewModel.EmployeeDetails = employeeDetailsViewModels;
                        response.ResponseObj = employeeAllowanceSettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Allowance Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<EmployeeAllowanceName> allowanceNames = await employeeAllowanceNameRepository.GetAsync().ConfigureAwait(false);
                List<EmployeeAllowanceSetting> allowanceSettings = await employeeAllowanceSettingRepository.GetAsync().ConfigureAwait(false);
                List<Employee> employeesList = await DataController.GetDataList<Employee>(token);
                List<Employee> employees = employeesList.FindAll(x => x.Status == (byte)EmployeeStatus.Approved);
                List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();
                if (employees.Count > 0)
                {
                    foreach (Employee employee in employees)
                    {
                        EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                        {
                            Id = employee.Id,
                            InstituteId = employee.InstituteId,
                            CampusId = employee.CampusId,
                            EmployeeNo = employee.EmployeeNo,
                            EmployeeName = employee.EmployeeName,
                            DesignationName = designationRepository.Get(employee.DesignationId).DesignationName
                        };
                        employeeDetailsViewModels.Add(employeeDetailsViewModel);
                    };
                }
                EmployeeAllowanceSettingAddDataViewModel employeeAllowanceSettingAddDataViewModel = new EmployeeAllowanceSettingAddDataViewModel()
                {
                    EmployeeAllowanceNames = allowanceNames,
                    EmployeeAllowanceSettings = allowanceSettings,
                    Employees = employeeDetailsViewModels

                };
                response.ResponseObj = employeeAllowanceSettingAddDataViewModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
