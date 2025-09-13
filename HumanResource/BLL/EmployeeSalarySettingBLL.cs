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
    public class EmployeeSalarySettingBLL
    {
        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<Designation> designationRepository;
        private readonly IRepository<EmployeeType> employeeTypeRepository;

        public EmployeeSalarySettingBLL(IRepository<EmployeeSalarySetting> employeeSalarySettingRepository,
            IRepository<Employee> employeeRepository, IRepository<EmployeeType> employeeTypeRepository,
            IRepository<Designation> designationRepository)
        {
            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
            this.employeeRepository = employeeRepository;
            this.designationRepository = designationRepository;
            this.employeeTypeRepository = employeeTypeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeSalarySetting(EmployeeSalarySettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalarySetting>
                    (await employeeSalarySettingRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);

                EmployeeSalarySetting employeeSalarySetting = new EmployeeSalarySetting();
                employeeSalarySetting.Id = codeAndId.Id + 1;
                employeeSalarySetting.InstituteId = token.InstituteID;
                employeeSalarySetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeSalarySetting.EmployeeSalarySettingNo = codeAndId.No;
                employeeSalarySetting.ApplicableTypeId = model.ApplicableTypeId;
                employeeSalarySetting.Amount = model.Amount;
                employeeSalarySetting.ValidFrom = model.ValidFrom;
                employeeSalarySetting.ValidTo = model.ValidTo;
                employeeSalarySetting.ObjEmployeesId = model.EmployeesId;
                employeeSalarySetting.SettingType = model.SettingType;
                employeeSalarySetting.Status = (byte)SalarySettingStatus.Saved;
                HistoryDetector.DetectChangesOnRowAction<EmployeeSalarySetting>("Create", employeeSalarySetting, token);
                EmployeeSalarySetting result = await employeeSalarySettingRepository.AddAsync(employeeSalarySetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Salary Setting Created Successfully";
                }

                //using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                //{
                //    List<EmployeeSalarySettingDetails> employeeSalarySettingDetails = new List<EmployeeSalarySettingDetails>();
                //    foreach (var item in model.EmployeeSalarySettingDetails)
                //    {
                //        EmployeeSalarySettingDetails employeeSalarySettingDetail = new EmployeeSalarySettingDetails()
                //        {
                //            Id = detailsId + 1,
                //            EmployeeId = item.EmployeeId,
                //            SalarySettingId = result1.Id,
                //            Status = (byte)Status.Active,
                //        };
                //        detailsId++;
                //        employeeSalarySettingDetails.Add(employeeSalarySettingDetail);
                //    }
                //    List<EmployeeSalarySettingDetails> result2 =
                //        await employeeSalarySettingDetailsRepository.AddRangeAsync(employeeSalarySettingDetails);
                //    if (result1 != null && result2 != null)
                //    {
                //        transaction.Complete();
                //        response.ResponseObj = result1;
                //        response.Message = "Employee Salary Setting Created Successfully";
                //        response.StatusCode = (byte)StatusCode.Success;
                //    }
                //}
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Salary Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeSalarySetting(EmployeeSalarySettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync((long)model.Id);
                if (employeeSalarySetting != null)
                {
                    var oldEmployeeSalarySetting = HistoryDetector.CloneObject<EmployeeSalarySetting>(employeeSalarySetting);
                    bool isChanges = false;
                    employeeSalarySetting.Status = model.Status > 0 ? (byte)model.Status : employeeSalarySetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (employeeSalarySetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeSalarySetting>(model.ActionName, employeeSalarySetting, token);
                    }
                    else
                    {
                        employeeSalarySetting.ApplicableTypeId = model.ApplicableTypeId;
                        employeeSalarySetting.Amount = model.Amount;
                        employeeSalarySetting.ValidFrom = model.ValidFrom;
                        employeeSalarySetting.ValidTo = model.ValidTo;
                        employeeSalarySetting.ObjEmployeesId = model.EmployeesId;
                        HistoryDetector.ObjectChangeDetector<EmployeeSalarySetting>
                            (oldEmployeeSalarySetting, employeeSalarySetting, token, out isChanges);
                    }
                    //List<EmployeeSalarySettingDetails> oldEmployeeSalarySettingDetails = await employeeSalarySettingDetailsRepository
                    //    .FilterListAsync(x => x.SalarySettingId == employeeSalarySetting.Id);
                    //if (oldEmployeeSalarySettingDetails.Count > model.EmployeeSalarySettingDetails.Count)
                    //{
                    //    foreach (var oldEmployeeSalarySetting in oldEmployeeSalarySettingDetails)
                    //    {
                    //        var oldItem = model.EmployeeSalarySettingDetails.Where(x =>
                    //        x.SalarySettingDetailsId == oldEmployeeSalarySetting.Id).FirstOrDefault();
                    //        if (oldItem == null)
                    //        {
                    //            await employeeSalarySettingDetailsRepository.DeleteAsync(oldEmployeeSalarySetting);
                    //        }
                    //    }
                    //}
                    //List<EmployeeSalarySettingDetails> updateEmployeeSalarySettingDetails = new List<EmployeeSalarySettingDetails>();
                    //List<EmployeeSalarySettingDetails> addEmployeeSalarySettingDetails = new List<EmployeeSalarySettingDetails>();
                    //long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<EmployeeSalarySettingDetails>
                    //                (await employeeSalarySettingDetailsRepository.GetAsync()));
                    //foreach (EmployeeSalarySettingDetailsViewModel employeeSalarySettingDetails in model.EmployeeSalarySettingDetails)
                    //{
                    //    if (employeeSalarySettingDetails.SalarySettingDetailsId > 0)
                    //    {
                    //        EmployeeSalarySettingDetails oldData =
                    //        await employeeSalarySettingDetailsRepository.GetAsync((long)employeeSalarySettingDetails.SalarySettingDetailsId);
                    //        oldData.EmployeeId = employeeSalarySettingDetails.EmployeeId;
                    //        updateEmployeeSalarySettingDetails.Add(oldData);
                    //    }
                    //    else
                    //    {
                    //        EmployeeSalarySettingDetails employeeSalarySettingDetail = new EmployeeSalarySettingDetails
                    //        {
                    //            Id = detailsId + 1,
                    //            SalarySettingId = (long)model.Id,
                    //            EmployeeId = employeeSalarySettingDetails.EmployeeId,
                    //            Status = (byte)Status.Active
                    //        };
                    //        detailsId++;
                    //        addEmployeeSalarySettingDetails.Add(employeeSalarySettingDetail);
                    //    }
                    //}
                    //if (addEmployeeSalarySettingDetails.Count > 0)
                    //{
                    //    var result2 = await employeeSalarySettingDetailsRepository.AddRangeAsync(addEmployeeSalarySettingDetails);
                    //}
                    //if (updateEmployeeSalarySettingDetails.Count > 0)
                    //{
                    //    var result3 = await employeeSalarySettingDetailsRepository.UpdateRangeAsync(updateEmployeeSalarySettingDetails);
                    //}
                    //transaction.Complete();
                    if (isChanges)
                    {
                        EmployeeSalarySetting result = await employeeSalarySettingRepository.UpdateAsync(employeeSalarySetting);
                        response.ResponseObj = await GetTableData(result);
                        response.Message = AppHelper.GetResponseMessage<EmployeeSalarySetting>(model.ActionName);
                    }
                    //}
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Employee Salary Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeSalarySetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(id);
                    if (employeeSalarySetting != null && DataController.IsReturnable(employeeSalarySetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeSalarySetting>(employeeSalarySetting, "SalarySettingId"))
                        {
                            await employeeSalarySettingRepository.DeleteAsync(employeeSalarySetting);
                            response.Message = "Delete Employee Salary Setting Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeSalarySetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Salary Setting";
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
        public async Task<ResponseMessage> SearchEmployeeSalarySetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(id);
                    if (employeeSalarySetting != null && DataController.IsReturnable(employeeSalarySetting, token))
                    {
                        EmployeeSalarySettingViewModel model = new EmployeeSalarySettingViewModel
                        {
                            Id = employeeSalarySetting.Id,
                            InstituteId = employeeSalarySetting.InstituteId,
                            CampusId = employeeSalarySetting.CampusId,
                            ValidTo = employeeSalarySetting.ValidTo,
                            ValidFrom = employeeSalarySetting.ValidFrom,
                            SalarySettingNo = employeeSalarySetting.EmployeeSalarySettingNo,
                            Amount = employeeSalarySetting.Amount,
                            ApplicableTypeId = employeeSalarySetting.ApplicableTypeId,
                            EmployeesId = employeeSalarySetting.ObjEmployeesId,
                            Status = employeeSalarySetting.Status
                        };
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
                    List<EmployeeSalarySetting> employeeSalarySettings = await DataController.GetDataList<EmployeeSalarySetting>(token);
                    if (employeeSalarySettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeSalarySettings;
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

        public async Task<ResponseMessage> SearchEmployeeSalarySettingForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeSalarySetting> employeeSalarySettings, long count) = await TableDataProvider.GetTableData2<EmployeeSalarySetting>(request.Content, token);
                List<EmployeeSalarySettingDetailsModel> employeeSalarySettingDetailsViewModels = new List<EmployeeSalarySettingDetailsModel>();
                if (employeeSalarySettings.Count > 0)
                {
                    foreach (EmployeeSalarySetting employeeSalarySetting in employeeSalarySettings)
                    {
                        employeeSalarySettingDetailsViewModels.Add(await GetTableData(employeeSalarySetting));
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeSalarySettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<SalarySettingStatus, EmployeeSalarySetting>(request.Content, "Status", token),
                    applicableTypeVal = TableDataProvider.GetAllStatusWithValue<ApplicableType, EmployeeSalarySetting>(request.Content, "ApplicableTypeId", token),
                    settingTypeVal = TableDataProvider.GetAllStatusWithValue<SalarySettingType, EmployeeSalarySetting>(request.Content, "SettingType", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<EmployeeSalarySettingDetailsModel> GetTableData(EmployeeSalarySetting employeeSalarySetting)
        {
            EmployeeSalarySettingDetailsModel employeeSalarySettingDetailsViewModel = new EmployeeSalarySettingDetailsModel
            {
                Id = employeeSalarySetting.Id,
                SalarySettingNo = employeeSalarySetting.EmployeeSalarySettingNo,
                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeSalarySetting.ApplicableTypeId),
                Amount = employeeSalarySetting.Amount,
                EmployeeCount = employeeSalarySetting.ObjEmployeesId.Count,
                ValidFromString = Formater.FormatDateddMMyyyy(employeeSalarySetting.ValidFrom),
                ValidToString = employeeSalarySetting.ValidTo != null ? Formater.FormatDateddMMyyyy(employeeSalarySetting.ValidTo) : "Continuing",
                ValidFrom = employeeSalarySetting.ValidFrom,
                ValidTo = employeeSalarySetting.ValidTo,
                InstituteId = employeeSalarySetting.InstituteId,
                CampusId = employeeSalarySetting.CampusId,
                SettingTypeName = Formater.GetEnumValueDescription<SalarySettingType>(employeeSalarySetting.SettingType),
                Status = employeeSalarySetting.Status,
                StatusName = Formater.GetEnumValueDescription<SalarySettingStatus>(employeeSalarySetting.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeSalarySetting, "SalarySettingId", "SettingId"),
                CreatedBy = employeeSalarySetting.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(employeeSalarySetting.ActionHistory)
            };
            return employeeSalarySettingDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(id);

                    if (employeeSalarySetting != null)
                    {
                        EmployeeSalarySettingDetailsModel employeeSalarySettingDetailsViewModel = new EmployeeSalarySettingDetailsModel
                        {
                            Id = employeeSalarySetting.Id,
                            SalarySettingNo = employeeSalarySetting.EmployeeSalarySettingNo,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeSalarySetting.ApplicableTypeId),
                            Amount = employeeSalarySetting.Amount,
                            ValidFromString = Formater.FormatDateddMMyyyy(employeeSalarySetting.ValidFrom),
                            ValidToString = employeeSalarySetting.ValidTo != null ? Formater.FormatDateddMMyyyy(employeeSalarySetting.ValidTo) : "Continuing",
                            StatusName = Formater.GetEnumValueDescription<SalarySettingStatus>(employeeSalarySetting.Status),
                            ActionHistory = await HistoryDetector.GetHistory(employeeSalarySetting.ActionHistory, accessToken)
                        };
                        List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();

                        foreach (long employeeId in employeeSalarySetting.ObjEmployeesId)
                        {
                            Employee employee = await employeeRepository.GetAsync(employeeId);
                            EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                            {
                                EmployeeName = employee.EmployeeName,
                                DesignationName = designationRepository.Get(employee.DesignationId).DesignationName,
                                EmployeeNo = employee.EmployeeNo,
                                JoiningDateString = Formater.FormatDateddMMyyyy(employee.JoiningDate)
                            };
                            employeeDetailsViewModels.Add(employeeDetailsViewModel);
                        }
                        employeeSalarySettingDetailsViewModel.EmployeeDetails = employeeDetailsViewModels;
                        response.ResponseObj = employeeSalarySettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Salary Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //public async Task<ResponseMessage> GetEmployeeSalarySettingDetails(RequestMessage request, ResponseMessage response)
        //{
        //    try
        //    {
        //        int id = Convert.ToInt32(JsonConvert.DeserializeObject<string>(request.Content));
        //        if (id > 0)
        //        {
        //            List<EmployeeSalarySettingDetails> employeeSalarySettingDetails = await employeeSalarySettingDetailsRepository.GetEmployeeSalarySettingDetailsBySalarySettingID(id);
        //            if (employeeSalarySettingDetails != null && employeeSalarySettingDetails.InstituteId == token.InstituteID && employeeSalarySettingDetails.CampusId == token.CampusID)
        //            {
        //                List<EmployeeSalarySettingDetailsViewModel> employeeSalarySettingDetailsViewModels = new List<EmployeeSalarySettingDetailsViewModel>();
        //                foreach (var settingDetails in employeeSalarySettingDetails)
        //                {
        //                    long empID = settingDetails.EmployeeId;
        //                    Employees employee = employeeRepository.GetEmployee(empID);
        //                    EmployeeSalarySettingDetailsViewModel employeeSalarySettingDetailsViewModel = new EmployeeSalarySettingDetailsViewModel
        //                    {
        //                        SalarySettingDetailsId = settingDetails.SalarySettingDetailsId,
        //                        EmployeeId = settingDetails.EmployeeId,
        //                        EmployeeNo = employee.EmployeeNo,
        //                        EmployeeName = employee.EmployeeName,
        //                        DesignationName = employeeDesignationRepository.GetEmployeeDesignation((byte)employee.DesignationId).DesignationName,
        //                    };
        //                    employeeSalarySettingDetailsViewModels.Add(employeeSalarySettingDetailsViewModel);
        //                }

        //                response.ResponseObj = employeeSalarySettingDetailsViewModels;
        //                response.StatusCode = (byte)StatusCode.Success;
        //            }
        //            else
        //            {
        //                response.Message = "Not found any data with id: " + id;
        //                response.StatusCode = (byte)StatusCode.NotFound;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        response.Message = "Sorry! Something went wrong.Please try again.";
        //        response.StatusCode = (byte)StatusCode.Exception;
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> IncrementOrDecrementEmployee(EmployeeSalarySettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<EmployeeSalarySetting> employeeSalarySettings = await employeeSalarySettingRepository
                    .FilterListAsync(x => x.ObjEmployeesId.Intersect(model.EmployeesId).Count() > 0);
                List<EmployeeSalarySetting> addableData = new List<EmployeeSalarySetting>();
                List<EmployeeSalarySetting> updateableData = new List<EmployeeSalarySetting>();

                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalarySetting>
                            (await employeeSalarySettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId
                            : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeSalarySetting addData = new EmployeeSalarySetting();
                addData.Id = codeAndId.Id + 1;
                addData.InstituteId = token.InstituteID;
                addData.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                addData.EmployeeSalarySettingNo = codeAndId.No;
                addData.ApplicableTypeId = model.ApplicableTypeId;
                addData.Amount = model.Amount;
                addData.ValidFrom = model.ValidFrom;
                addData.SettingType = model.SettingType;
                addData.ValidTo = model.ValidTo;
                addData.ObjEmployeesId = model.EmployeesId;
                addData.Status = (byte)SalarySettingStatus.Saved;
                HistoryDetector.DetectChangesOnRowAction<EmployeeSalarySetting>("Create", addData, token);
                addableData.Add(addData);
                foreach (EmployeeSalarySetting employeeSalarySetting in employeeSalarySettings)
                {
                    employeeSalarySetting.Status = (byte)SalarySettingStatus.Closed;
                    employeeSalarySetting.ValidTo = model.ValidFrom.AddDays(-1);
                    updateableData.Add(employeeSalarySetting);

                    codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalarySetting>
                        (addableData, model.CampusId > 0 ? (long)model.CampusId
                        : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    List<long> employeesId = employeeSalarySetting.ObjEmployeesId.Except(model.EmployeesId).ToList();
                    if (employeesId.Count > 0)
                    {
                        EmployeeSalarySetting addDataForUpdatedRow = new EmployeeSalarySetting();
                        addDataForUpdatedRow.Id = codeAndId.Id + 1;
                        addDataForUpdatedRow.InstituteId = employeeSalarySetting.InstituteId;
                        addDataForUpdatedRow.CampusId = employeeSalarySetting.CampusId;
                        addDataForUpdatedRow.EmployeeSalarySettingNo = codeAndId.No;
                        addDataForUpdatedRow.ApplicableTypeId = employeeSalarySetting.ApplicableTypeId;
                        addDataForUpdatedRow.Amount = employeeSalarySetting.Amount;
                        addDataForUpdatedRow.ValidFrom = model.ValidFrom;
                        addDataForUpdatedRow.ValidTo = model.ValidTo;
                        addDataForUpdatedRow.SettingType = (byte)SalarySettingType.New;
                        addDataForUpdatedRow.ObjEmployeesId = employeesId;
                        addDataForUpdatedRow.Status = (byte)SalarySettingStatus.Approved;
                        HistoryDetector.DetectChangesOnRowAction<EmployeeSalarySetting>("Create", addDataForUpdatedRow, token);
                        addableData.Add(addDataForUpdatedRow);
                    }
                }
                using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    await employeeSalarySettingRepository.AddRangeAsync(addableData);
                    await employeeSalarySettingRepository.UpdateRangeAsync(updateableData);
                    transaction.Complete();
                    response.Message = "Employees are " + (model.SettingType == (byte)SalarySettingType.Increment ?
                        "incremented" : "decremented") + ". To affect this perform further process...";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Employee Salary Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<long> employeesId = new List<long>();
                byte type = 0;
                if (!string.IsNullOrEmpty(request.Content))
                {
                    type = JsonConvert.DeserializeObject<byte>(request.Content);
                    if (type == (byte)SalarySettingType.New)
                    {
                        List<EmployeeSalarySetting> employeeSalarySettings = await DataController.GetDataListWithExpression
                            <EmployeeSalarySetting>(x => (x.Status != (byte)SalarySettingStatus.Cancelled
                            && x.Status != (byte)SalarySettingStatus.Closed && x.Status != (byte)SalarySettingStatus.Rejected), token);
                        employeesId = employeeSalarySettings.SelectMany(e => e.ObjEmployeesId).ToList();
                    }
                }
                List<Employee> employeeList = await DataController.GetDataListWithExpression<Employee>(x =>
                    (type == (byte)SalarySettingType.New ? !employeesId.Contains(x.Id) : true) &&
                    x.Status == (byte)EmployeeStatus.Approved && x.SalaryTypeId == (byte)EmployeeSalaryType.ContractBased, token);
                if (employeeList.Count > 0)
                {
                    List<EmployeeDetailsViewModel> employeeDetailsViewModels = new List<EmployeeDetailsViewModel>();
                    foreach (Employee employee in employeeList)
                    {
                        Designation designation = await designationRepository.GetAsync(employee.DesignationId);
                        EmployeeDetailsViewModel employeeDetailsViewModel = new EmployeeDetailsViewModel
                        {
                            Id = employee.Id,
                            EmployeeNo = employee.EmployeeNo,
                            EmployeeName = employee.EmployeeName,
                            EmployeeTypeName = employeeTypeRepository.Get(designation.EmployeeTypeId).Name,
                            JoiningDate = employee.JoiningDate,
                            DesignationName = designation.DesignationName,
                            Email = employee.Email,
                            MobileNo = employee.MobileNo,
                            InstituteId = employee.InstituteId,
                            CampusId = employee.CampusId,
                            Status = employee.Status,
                            StatusName = Formater.GetEnumValueDescription<EmployeeStatus>(employee.Status)
                        };
                        employeeDetailsViewModels.Add(employeeDetailsViewModel);
                    }
                    response.ResponseObj = new { lstEmployee = employeeDetailsViewModels };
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
