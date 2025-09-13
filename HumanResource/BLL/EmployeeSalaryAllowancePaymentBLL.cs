using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Reflection;

namespace HumanResource.BLL
{
    public class EmployeeSalaryAllowancePaymentBLL
    {
        private readonly IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository;
        private readonly IRepository<Employee> employeeRepository;
        private readonly EmployeeBLL employeeBLL;
        private readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
        private readonly IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository;
        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
        private readonly IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository;

        public EmployeeSalaryAllowancePaymentBLL(IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository,
            IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository,
            IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository, IRepository<Employee> employeeRepository,
            IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository,
            IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository, EmployeeBLL employeeBLL)
        {
            this.employeeSalaryAllowancePaymentRepository = employeeSalaryAllowancePaymentRepository;
            this.employeeRepository = employeeRepository;
            this.employeeBLL = employeeBLL;
            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
            this.employeeAllowancePayableRepository = employeeAllowancePayableRepository;
            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
            this.employeeAllowanceNameRepository = employeeAllowanceNameRepository;
        }
        public async Task<ResponseMessage> SaveEmployeeSalaryAllowancePayment(EmployeeSalaryAllowancePaymentVM model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = new List<EmployeeSalaryAllowancePayment>();
                foreach (var item in model.SalaryAllowancePaymentDetails)
                {
                    CodeAndId codeAndId = null;
                    if (employeeSalaryAllowancePayments.Count > 0)
                    {
                        codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalaryAllowancePayment>
                            (employeeSalaryAllowancePayments, model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    }
                    else
                    {
                        codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalaryAllowancePayment>
                            (await employeeSalaryAllowancePaymentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    }
                    if (item.Amount > 0)
                    {
                        EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = new EmployeeSalaryAllowancePayment()
                        {
                            Id = codeAndId.Id + 1,
                            Amount = item.Amount,
                            CampusId = token.CampusID,
                            InstituteId = token.InstituteID,
                            EmployeeSalaryAllowancePaymentNo = codeAndId.No,
                            PaymentDate = AppHelper.GetDateWithTimeSpan(model.PaymentDate),
                            EmployeeId = model.EmployeeId,
                            Note = model.Note,
                            Status = (byte)ExpenseVoucherStatus.Created,
                            IsSalary = item.IsSalary,
                            AllowanceSettingId = item.SalaryAlowancePayableId,
                            ExpenseHeadId = model.ExpenseHeadId
                        };
                        HistoryDetector.DetectChangesOnRowAction<EmployeeSalaryAllowancePayment>("Create", employeeSalaryAllowancePayment, token);
                        employeeSalaryAllowancePayments.Add(employeeSalaryAllowancePayment);
                    }
                }
                var result = await employeeSalaryAllowancePaymentRepository.AddRangeAsync(employeeSalaryAllowancePayments);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Salary alowance created successfully";
                }

            }
            catch (Exception e)
            {
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeSalaryAlowancePayment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(id);
                    if (employeeSalaryAllowancePayment != null && DataController.IsReturnable(employeeSalaryAllowancePayment, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeSalaryAllowancePayment;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await DataController.GetDataList<EmployeeSalaryAllowancePayment>(token);
                    if (employeeSalaryAllowancePayments.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeSalaryAllowancePayments;
                    }
                    else
                    {
                        response.Message = "Not found any Salary alowance";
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
        public async Task<ResponseMessage> SearchEmployeeSalaryAlowancePaymentToUpdate(RequestMessage request,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(id);
                    EmployeeSalaryAllowancePaymentAddViewModel addData = new EmployeeSalaryAllowancePaymentAddViewModel();
                    if (employeeSalaryAllowancePayment != null && DataController.IsReturnable(employeeSalaryAllowancePayment, token))
                    {
                        RequestMessage requestMessage1 = new RequestMessage
                        {
                            Content = JsonConvert.SerializeObject(employeeSalaryAllowancePayment.EmployeeId)
                        };
                        ResponseMessage responseMessage = new ResponseMessage();
                        await employeeBLL.SearchDetails(requestMessage1, responseMessage, token, accessToken);
                        addData.EmployeeDetailsViewModel = (EmployeeFullDetailsViewModel)responseMessage.ResponseObj;

                        List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository.
                            FilterListAsync(x => x.EmployeeId == employeeSalaryAllowancePayment.EmployeeId);

                        decimal payableAmount = 0;
                        decimal totalPaidAmount = 0;
                        if (employeeSalaryAllowancePayments.Count > 0)
                            totalPaidAmount = employeeSalaryAllowancePayments.Sum(x => x.Amount);
                        decimal dueAmount = 0;
                        long allowanceSettingId = 0;
                        if (employeeSalaryAllowancePayment.IsSalary)
                        {
                            var payables = await employeeSalaryPayableRepository.FilterListAsync(x => x.EmployeeId == employeeSalaryAllowancePayment.EmployeeId);
                            if (payables.Count > 0)
                                payableAmount = payables.Sum(x => x.PayableAmount);
                        }
                        else
                        {
                            var allowanceSetting = await employeeAllowanceSettingRepository.GetAsync(employeeSalaryAllowancePayment.AllowanceSettingId);
                            if (allowanceSetting != null)
                            {
                                payableAmount = allowanceSetting.Amount;
                                allowanceSettingId = allowanceSetting.Id;
                            }
                        }
                        dueAmount = payableAmount + employeeSalaryAllowancePayment.Amount - totalPaidAmount;
                        SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
                        {
                            SalaryAlowancePayableId = allowanceSettingId,
                            Payable = dueAmount,
                            PayingAmount = employeeSalaryAllowancePayment.Amount,
                            IsSalary = true,
                            Amount = dueAmount
                        };
                        if (employeeSalaryAllowancePayment.IsSalary)
                        {
                            slaryPayableViewModel.Name = "Payable as salary";
                        }
                        else
                        {
                            EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(employeeSalaryAllowancePayment.AllowanceSettingId);
                            slaryPayableViewModel.Name = "Payable as allowance for " + employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name;
                        }
                        addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
                        List<ExpenseHead> heads = await DataController.GetActiveDataListAsync<ExpenseHead>(token);
                        List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.SalaryPayment);
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = new
                        {
                            addData = addData,
                            note = employeeSalaryAllowancePayment.Note,
                            expenseHeads = Formater.GetFormatedExpenseHead(expenseHeads),
                            paymentDate = employeeSalaryAllowancePayment.PaymentDate,
                            expenseHeadId = employeeSalaryAllowancePayment.ExpenseHeadId
                        };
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
        public async Task<ResponseMessage> Delete(RequestMessage request,
          ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(id);
                    if (employeeSalaryAllowancePayment != null && DataController.IsReturnable(employeeSalaryAllowancePayment, token))
                    {
                        await employeeSalaryAllowancePaymentRepository.DeleteAsync(employeeSalaryAllowancePayment);
                        response.Message = "Employee salary allowance payment delete successfull";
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
        public async Task<ResponseMessage> SearchEmployeeSalaryAllowancePaymentForTable(ResponseMessage response,
           RequestMessage requestObject, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<EmployeeSalaryAllowancePayment>("PaymentDate", requestObject.Content, token);
                List<EmployeeSalaryAllowancePaymentTableDataVM> tableDataVMs = new List<EmployeeSalaryAllowancePaymentTableDataVM>();
                if (employeeSalaryAllowancePayments.Count > 0)
                {
                    List<UserViewModel> lstUsers = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    foreach (EmployeeSalaryAllowancePayment payment in employeeSalaryAllowancePayments)
                    {
                        EmployeeSalaryAllowancePaymentTableDataVM tableDataVM =
                            new EmployeeSalaryAllowancePaymentTableDataVM
                            {
                                Id = payment.Id,
                                Amount = payment.Amount,
                                Note = payment.Note,
                                PaymentDate = payment.PaymentDate,
                                PaymentNo = payment.EmployeeSalaryAllowancePaymentNo,
                                PaymentDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
                                EmployeeName = employeeRepository.Get(payment.EmployeeId).EmployeeName,
                                CollectionDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
                                InstituteId = payment.InstituteId,
                                CampusId = payment.CampusId,
                                Status = payment.Status,
                                StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(payment.Status),
                                ResponsibleName = payment.ResponsibleId > 0 ? lstUsers.Find(x => x.Id == payment.ObjActionHistory.CreatedBy).FullName :
                                    lstUsers.Find(x => x.Id == payment.ObjActionHistory.CreatedBy).FullName,
                                CreatedBy = payment.ObjActionHistory.CreatedBy
                            };
                        tableDataVMs.Add(tableDataVM);
                    }
                }
                if (tableDataVMs.Count > 0)
                {
                    response.ResponseObj = new { data = tableDataVMs, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Salary Allowance Payment";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeSalaryAllowancePayment(EmployeeSalaryAllowancePaymentUpdateViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(model.Id);
                    if (employeeSalaryAllowancePayment != null)
                    {
                        var oldEmployeeSalaryAllowancePayment = HistoryDetector.CloneObject<EmployeeSalaryAllowancePayment>(employeeSalaryAllowancePayment);

                        employeeSalaryAllowancePayment.PaymentDate = model.PaymentDate;
                        employeeSalaryAllowancePayment.Amount = model.SalaryPayableViewModel.PayingAmount;
                        employeeSalaryAllowancePayment.Note = model.Note;
                        employeeSalaryAllowancePayment.ExpenseHeadId = model.ExpenseHeadId;

                        HistoryDetector.ObjectChangeDetector<EmployeeSalaryAllowancePayment>
                            (oldEmployeeSalaryAllowancePayment, employeeSalaryAllowancePayment, token, out bool isChanges);
                        if (isChanges)
                        {
                            await employeeSalaryAllowancePaymentRepository.UpdateAsync(employeeSalaryAllowancePayment);
                            response.Message = "Employee salary allowance payment update successfull";
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Salary Allowance Payment to update";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeSalaryAllowancePaymentAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                Employee employee = await employeeRepository.GetAsync(id);

                if (employee != null && DataController.IsReturnable(employee, token))
                {
                    EmployeeSalaryAllowancePaymentAddViewModel addData = new EmployeeSalaryAllowancePaymentAddViewModel();
                    RequestMessage requestMessage1 = new RequestMessage
                    {
                        Content = JsonConvert.SerializeObject(employee.Id)
                    };
                    ResponseMessage responseMessage = new ResponseMessage();
                    await employeeBLL.SearchDetails(requestMessage1, responseMessage, token, accessToken);
                    addData.EmployeeDetailsViewModel = (EmployeeFullDetailsViewModel)responseMessage.ResponseObj;

                    var payables = await employeeSalaryPayableRepository.FilterListAsync(x => x.EmployeeId == employee.Id);
                    var allowance = await employeeAllowancePayableRepository.FilterListAsync(x => x.EmployeeId == employee.Id);
                    //foreach (EmployeeSalaryPayable salaryPayable in payables)
                    //{
                    //    List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                    //        .FilterListAsync(x => x.SalaryAlowancePayableId == salaryPayable.Id && x.IsSalary);
                    //    decimal payableAmount = salaryPayable.PayableAmount;
                    //    decimal totalPaidAmount = 0;
                    //    decimal dueAmount = 0;
                    //    if (employeeSalaryAllowancePayments.Count > 0)
                    //    {
                    //        totalPaidAmount = employeeSalaryAllowancePayments.Sum(x => x.Amount);
                    //    }
                    //    dueAmount = payableAmount - totalPaidAmount;
                    //    SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
                    //    {
                    //        SalaryAlowancePayableId = salaryPayable.Id,
                    //        Name = salaryPayable.EmployeeSalaryPayableNo + " Salary for month " + Formater
                    //            .GetMonthName(salaryPayable.ApplicableFor.AddMonths(-1)) + ", " + salaryPayable.ApplicableFor.Year,
                    //        ApplicableDate = salaryPayable.ApplicableFor,
                    //        Payable = dueAmount,
                    //        PayingAmount = dueAmount,
                    //        IsSalary = true,
                    //        ApplicableTypeId = salaryPayable.ApplicableTypeId,
                    //    };

                    //    if (slaryPayableViewModel.Payable > 0)
                    //    {
                    //        addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
                    //    }
                    //}
                    //foreach (EmployeeAllowancePayable allowancePayable in allowance)
                    //{
                    //    List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                    //        .FilterListAsync(x => x.SalaryAlowancePayableId == allowancePayable.Id && !x.IsSalary);
                    //    decimal payableAmount = allowancePayable.Amount;
                    //    decimal totalPaidAmount = 0;
                    //    decimal dueAmount = 0;
                    //    if (employeeSalaryAllowancePayments.Count > 0)
                    //    {
                    //        totalPaidAmount = employeeSalaryAllowancePayments.Sum(x => x.Amount);
                    //    }
                    //    dueAmount = payableAmount - totalPaidAmount;
                    //    EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(allowancePayable
                    //        .AllowanceSettingId);
                    //    SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
                    //    {
                    //        SalaryAlowancePayableId = allowancePayable.Id,
                    //        Name = allowancePayable.EmployeeAllowancePayableNo + ' ' +
                    //            employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name +
                    //            " for month " + Formater.GetMonthName(allowancePayable.ApplicableFor) + ", " + allowancePayable.ApplicableFor.Year,
                    //        Payable = dueAmount,
                    //        PayingAmount = dueAmount,
                    //        IsSalary = false,
                    //        ApplicableDate = allowancePayable.ApplicableFor,
                    //        ApplicableTypeId = employeeAllowanceSetting.ApplicableTypeId
                    //    };
                    //    if (slaryPayableViewModel.Payable > 0)
                    //    {
                    //        addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
                    //    }
                    //}
                    foreach (var allowancePayable in allowance.GroupBy(x => x.AllowanceSettingId))
                    {
                        List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                            .FilterListAsync(x => x.AllowanceSettingId == allowancePayable.FirstOrDefault().AllowanceSettingId
                            && x.EmployeeId == employee.Id && !x.IsSalary &&
                            (x.Status == (byte)ExpenseVoucherStatus.Approved || x.Status == (byte)ExpenseVoucherStatus.Audited
                                || x.Status == (byte)ExpenseVoucherStatus.Submitted));
                        decimal payableAmount = allowancePayable.Sum(x => x.Amount);
                        decimal totalPaidAmount = 0;
                        decimal dueAmount = 0;
                        if (employeeSalaryAllowancePayments.Count > 0)
                        {
                            totalPaidAmount = employeeSalaryAllowancePayments.Sum(x => x.Amount);
                        }
                        dueAmount = payableAmount - totalPaidAmount;
                        EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(allowancePayable.FirstOrDefault()
                            .AllowanceSettingId);
                        SalaryPayableViewModel allowancePayableRecord = new SalaryPayableViewModel()
                        {
                            SalaryAlowancePayableId = (long)allowancePayable.FirstOrDefault().AllowanceSettingId,
                            Name = "Payable as allowance for " + employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name,
                            Payable = dueAmount,
                            PayingAmount = dueAmount,
                            IsSalary = false,
                            ApplicableTypeId = employeeAllowanceSetting.ApplicableTypeId
                        };
                        if (allowancePayableRecord.Payable > 0)
                        {
                            addData.SalaryPayableViewModels.Add(allowancePayableRecord);
                        }
                    }
                    if (payables.Count > 0)
                    {
                        List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                                .FilterListAsync(x => x.EmployeeId == employee.Id && x.IsSalary
                                && (x.Status == (byte)ExpenseVoucherStatus.Approved || x.Status == (byte)ExpenseVoucherStatus.Audited
                                || x.Status == (byte)ExpenseVoucherStatus.Submitted));
                        decimal payableAmount = payables.Sum(x => x.PayableAmount);
                        decimal totalPaidAmount = 0;
                        decimal dueAmount = 0;
                        if (employeeSalaryAllowancePayments.Count > 0)
                        {
                            totalPaidAmount = employeeSalaryAllowancePayments.Sum(x => x.Amount);
                        }
                        dueAmount = payableAmount - totalPaidAmount;
                        SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
                        {
                            SalaryAlowancePayableId = null,
                            Name = "Payable as salary",
                            Payable = dueAmount,
                            PayingAmount = dueAmount,
                            IsSalary = true
                        };
                        if (slaryPayableViewModel.Payable > 0)
                        {
                            addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
                        }
                    }
                    DateTime? paymentDate = DateTime.UtcNow;
                    if (addData.SalaryPayableViewModels.Count > 0)
                    {
                        var data = addData.SalaryPayableViewModels.OrderBy(x => x.ApplicableDate)
                            .LastOrDefault(x => x.ApplicableDate != null);
                        paymentDate = data != null ? data.ApplicableDate : DateTime.UtcNow;
                    }
                    List<ExpenseHead> heads = await DataController.GetActiveDataListAsync<ExpenseHead>(token);
                    List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.SalaryPayment);

                    response.ResponseObj = new { expenseHeads = Formater.GetFormatedExpenseHead(expenseHeads), addData = addData, paymentDate = paymentDate };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<Employee> GetEmployeeBySearchKey(string searchKey, UserAuthorization token)
        {
            List<Employee> employeeList = await DataController.GetDataList<Employee>(token);
            List<Employee> employees = employeeList.FindAll(x => x.Status == (byte)Status.Active);
            searchKey = searchKey.ToLower();

            foreach (Employee employee in employees)
            {
                List<PropertyInfo> propertyInfos = employee.GetType().GetProperties().ToList();
                foreach (PropertyInfo propertyInfo in propertyInfos)
                {
                    if (propertyInfo.Name == "EmployeeName")
                    {
                        string employeeName = propertyInfo.GetValue(employee).ToString().ToLower();

                        if (employeeName == searchKey)
                        {
                            return employee;
                        }
                    }
                    else if (propertyInfo.Name == "EmployeeNo")
                    {
                        string employeeNo = propertyInfo.GetValue(employee).ToString().ToLower();
                        if (employeeNo == searchKey)
                        {
                            return employee;
                        }
                    }
                    else if (propertyInfo.Name == "MobileNo")
                    {
                        string mobile = propertyInfo.GetValue(employee).ToString().ToLower();
                        if (mobile == searchKey)
                        {
                            return employee;
                        }
                    }
                }
            }
            return null;
        }
        public async Task<ResponseMessage> SearchSalaryPaymentDeatils(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    List<UserViewModel> lstUsers = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    EmployeeSalaryAllowancePayment empSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(id);
                    if (empSalaryAllowancePayment != null)
                    {
                        EmployeeSalaryAllowancePaymentTableDataVM employeeSalaryAllowancePaymentTableDataVM = new EmployeeSalaryAllowancePaymentTableDataVM
                        {
                            PaymentNo = empSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
                            PaymentDateString = Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.PaymentDate),
                            Amount = empSalaryAllowancePayment.Amount,
                            Note = empSalaryAllowancePayment.Note,
                            EmployeeName = employeeRepository.Get(empSalaryAllowancePayment.EmployeeId).EmployeeName,
                            CampusId = empSalaryAllowancePayment.CampusId,
                            Status = empSalaryAllowancePayment.Status,
                            StatusName = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(empSalaryAllowancePayment.Status),
                            ActionHistory = await HistoryDetector.GetHistory(empSalaryAllowancePayment.ActionHistory, accessToken),
                            ResponsibleName = lstUsers.Find(x => x.Id == empSalaryAllowancePayment.ObjActionHistory.CreatedBy).FullName
                        };
                        //if (empSalaryAllowancePayment.Instrument != null)
                        //{
                        //    InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(empSalaryAllowancePayment.Instrument);
                        //    BankAccount bankAccount = await bankAccountRepository.GetAsync(instrument.BankAccountId);
                        //    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(instrument.MobileBankingAccId);
                        //    InstruementDetailsViewModel instruementDetailsViewModel = new InstruementDetailsViewModel()
                        //    {
                        //        AccountNo = instrument.AccountNo,
                        //        BankName = instrument.BankName,
                        //        Branch = instrument.Branch,
                        //        ChequeDateString = Formater.FormatDateddMMyyyy(instrument.ChequeDate),
                        //        ChequeNo = instrument.ChequeNo,
                        //        DepositDateString = Formater.FormatDateddMMyyyy(instrument.DepositDate),
                        //        ExternalName = instrument.ExternalId > 0 ? externalpersonRepository.Get(instrument.ExternalId).ExternalPersonName : null,
                        //        TransectionNo = instrument.TransectionNo,
                        //        Note = instrument.Note,
                        //        TransferDateString = Formater.FormatDateddMMyyyy(instrument.TransferDate),
                        //        MobileAccountName = instrument.MobileBankingAccId > 0 ? Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - " +
                        //            Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + " - " + mobileBankingAccount.MobileBankingMobileNo : null,
                        //        AccountName = instrument.BankAccountId > 0 ? bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + " - " + bankAccount.BranchName : null,
                        //    };
                        //    employeeSalaryAllowancePaymentTableDataVM.InstrumentDetails = instruementDetailsViewModel;
                        //}
                        //List<SalaryPayableViewModel> salaryPayableViewModels = new List<SalaryPayableViewModel>();
                        //foreach (EmployeeSalaryAllowancePaymentDetails details in empSalaryAllowancePaymentDetails)
                        //{
                        //    SalaryPayableViewModel salaryPayableViewModel = new SalaryPayableViewModel();
                        //    if (details.IsSalary)
                        //    {
                        //        EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(details.SettingId);
                        //        salaryPayableViewModel.Payable = employeeSalarySetting.Amount;
                        //        salaryPayableViewModel.PayingAmount = details.Amount;
                        //        salaryPayableViewModel.Name = employeeSalarySetting.EmployeeSalarySettingNo + "- Basic Salary ";
                        //    }
                        //    else
                        //    {
                        //        EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(details.SettingId);
                        //        salaryPayableViewModel.Payable = employeeAllowanceSetting.Amount;
                        //        salaryPayableViewModel.PayingAmount = details.Amount;
                        //        salaryPayableViewModel.Name = employeeAllowanceSetting.EmployeeAllowanceSettingNo + " - " +
                        //            (employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name) + " - Allowance";
                        //    }
                        //    salaryPayableViewModels.Add(salaryPayableViewModel);
                        //}
                        //employeeSalaryAllowancePaymentTableDataVM.SalaryPaymentDetails = salaryPayableViewModels;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeSalaryAllowancePaymentTableDataVM;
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
#region Another Payment system without voucher.
//using CommonBLL;
//using MERP.EntityFramworkDAL.Models;
//using MERP.AdminBLL;
//using MERP.EntityFramworkDAL.Repository;
//using MERP.EntityFramworkDAL.EntityModels;
//using MERP.EntityFramworkDAL.ViewModels;
//using MERP.FinanceBLL;
//using Newtonsoft.Json;
//using System.Threading.Tasks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Transactions;

//namespace MERP.HumanResourceBLL
//{
//    public class EmployeeSalaryAllowancePaymentBLL
//    {
//        private readonly IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository;
//        private readonly IRepository<EmployeeSalaryAllowancePaymentDetails> employeeSalaryAllowancePaymentDetailsRepository;
//        private readonly BankTransferBLL bankTransferBLL;
//        private readonly MobileBankTransferBLL mobileBankTransferBLL;
//        private readonly IRepository<Employee> employeeRepository;
//        private readonly IRepository<User> userRepository;
//        private readonly EmployeeBLL employeeBLL;
//        private readonly IRepository<Institute> instituteRepository;
//        private readonly IRepository<Campus> campusRepository;
//        private readonly IRepository<ExternalPerson> externalpersonRepository;
//        private readonly IRepository<BankAccount> bankAccountRepository;
//        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
//        private readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
//        private readonly IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository;
//        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
//        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
//        private readonly IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository;

//        public EmployeeSalaryAllowancePaymentBLL(IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository,
//            IRepository<EmployeeSalaryAllowancePaymentDetails> employeeSalaryAllowancePaymentDetailsRepository,
//            IRepository<User> userRepository, IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository,
//            IRepository<BankAccount> bankAccountRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
//            IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository, BankTransferBLL bankTransferBLL,
//            IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository, MobileBankTransferBLL mobileBankTransferBLL,
//            IRepository<EmployeeSalarySetting> employeeSalarySettingRepository, IRepository<Employee> employeeRepository,
//            IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository, EmployeeBLL employeeBLL,
//            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository, IRepository<ExternalPerson> externalpersonRepository)
//        {
//            this.employeeSalaryAllowancePaymentRepository = employeeSalaryAllowancePaymentRepository;
//            this.employeeSalaryAllowancePaymentDetailsRepository = employeeSalaryAllowancePaymentDetailsRepository;
//            this.bankTransferBLL = bankTransferBLL;
//            this.mobileBankTransferBLL = mobileBankTransferBLL;
//            this.employeeRepository = employeeRepository;
//            this.userRepository = userRepository;
//            this.employeeBLL = employeeBLL;
//            this.instituteRepository = instituteRepository;
//            this.campusRepository = campusRepository;
//            this.externalpersonRepository = externalpersonRepository;
//            this.bankAccountRepository = bankAccountRepository;
//            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
//            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
//            this.employeeAllowancePayableRepository = employeeAllowancePayableRepository;
//            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
//            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
//            this.employeeAllowanceNameRepository = employeeAllowanceNameRepository;
//        }
//        public async Task<ResponseMessage> SaveEmployeeSalaryAllowancePayment(EmployeeSalaryAllowancePaymentVM model,
//            ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                if (model.Amount > 0)
//                {
//                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
//                    {
//                        CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeSalaryAllowancePayment>
//                            (await employeeSalaryAllowancePaymentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
//                        long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<EmployeeSalaryAllowancePaymentDetails>
//                            (await employeeSalaryAllowancePaymentDetailsRepository.GetAsync()));
//                        List<EmployeeSalaryAllowancePaymentDetails> details = new List<EmployeeSalaryAllowancePaymentDetails>();
//                        InstruementViewModel instruementViewModel = model.Instrument == null ? null :
//                            JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);
//                        EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment = new EmployeeSalaryAllowancePayment()
//                        {
//                            Id = codeAndId.Id + 1,
//                            Amount = model.Amount,
//                            CampusId = token.CampusID,
//                            InstituteId = token.InstituteID,
//                            EmployeeSalaryAllowancePaymentNo = codeAndId.No,
//                            PaymentDate = model.PaymentDate,
//                            PaymentModeId = model.PaymentModeId,
//                            EmployeeId = model.EmployeeId,
//                            Instrument = model.Instrument,
//                            Note = instruementViewModel == null ? model.Note : instruementViewModel.Note,
//                            CapturedBy = token.UserID,
//                            CapturedDate = DateTime.UtcNow,
//                        };
//                        if (model.PaymentModeId == (byte)CollectionMode.Cash)
//                        {
//                            employeeSalaryAllowancePayment.Status = (byte)TransferStatus.Approved;
//                        }
//                        else
//                        {
//                            employeeSalaryAllowancePayment.Status = (byte)TransferStatus.Requested;
//                        }
//                        EmployeeSalaryAllowancePayment result = await employeeSalaryAllowancePaymentRepository.AddAsync(employeeSalaryAllowancePayment);
//                        if (result != null)
//                        {
//                            foreach (EmployeeSalaryAllowancePaymentDetailsVM item in model.SalaryAllowancePaymentDetails)
//                            {
//                                if (item.Amount > 0)
//                                {
//                                    EmployeeSalaryAllowancePaymentDetails paymentDetails = new EmployeeSalaryAllowancePaymentDetails()
//                                    {
//                                        Id = detailsId + 1,
//                                        InstituteId = token.InstituteID,
//                                        CampusId = token.CampusID,
//                                        Amount = item.Amount,
//                                        ApplicableTypeId = item.ApplicableTypeId,
//                                        SalaryAllowancePaymentId = result.Id,
//                                        SettingId = item.SettingId,
//                                        IsSalary = item.IsSalary,
//                                        Status = (byte)Status.Active
//                                    };
//                                    detailsId++;
//                                    details.Add(paymentDetails);
//                                }
//                            }
//                            var detailsResult = await employeeSalaryAllowancePaymentDetailsRepository.AddRangeAsync(details);
//                            if (detailsResult.Count > 0)
//                            {
//                                if (model.PaymentModeId == (byte)CollectionMode.AccountPayeeCheque)
//                                {
//                                    BankTransferViewModel bankTransfer = new BankTransferViewModel();

//                                    bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
//                                    bankTransfer.Withdraw = model.Amount;
//                                    bankTransfer.RequestBy = token.UserID;
//                                    bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
//                                    bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
//                                    bankTransfer.Status = (byte)TransferStatus.Requested;
//                                    bankTransfer.Note = "This transaction if form salary payment with id-" + result.Id;

//                                    response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token);
//                                    if (response.ResponseObj != null)
//                                    {
//                                        response.StatusCode = (byte)StatusCode.Success;
//                                        response.Message = "Salary payment successfully.";
//                                    }
//                                    else
//                                    {
//                                        await employeeSalaryAllowancePaymentRepository.DeleteAsync(result);
//                                        await employeeSalaryAllowancePaymentDetailsRepository.DeleteRangeAsync(detailsResult);
//                                        response.StatusCode = (byte)StatusCode.Failed;
//                                        response.Message = "Failed to salary payment.";
//                                    }
//                                }
//                                else if (model.PaymentModeId == (byte)CollectionMode.DepositeToBank)
//                                {
//                                    BankTransferViewModel bankTransfer = new BankTransferViewModel();

//                                    bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
//                                    bankTransfer.Withdraw = model.Amount;
//                                    bankTransfer.RequestBy = token.UserID;
//                                    bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
//                                    bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
//                                    bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
//                                    bankTransfer.Status = (byte)TransferStatus.Requested;
//                                    bankTransfer.Note = "This transaction if form salary payment with id-" + result.Id;

//                                    response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token);
//                                    if (response.ResponseObj != null)
//                                    {
//                                        response.StatusCode = (byte)StatusCode.Success;
//                                        response.Message = "salary payment successfully.";
//                                    }
//                                    else
//                                    {
//                                        await employeeSalaryAllowancePaymentRepository.DeleteAsync(result);
//                                        await employeeSalaryAllowancePaymentDetailsRepository.DeleteRangeAsync(detailsResult);
//                                        response.StatusCode = (byte)StatusCode.Failed;
//                                        response.Message = "Failed to salary payment.";
//                                    }
//                                }
//                                else if (model.PaymentModeId == (byte)CollectionMode.MobileBanking)
//                                {
//                                    MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

//                                    mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
//                                    mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
//                                    mobileBankTransfer.Withdraw = model.Amount;
//                                    mobileBankTransfer.RequestBy = token.UserID;
//                                    mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
//                                    mobileBankTransfer.TransferFrom = (byte)TransferFromForm.DonationCollection;
//                                    mobileBankTransfer.Status = (byte)TransferStatus.Requested;
//                                    mobileBankTransfer.Note = "This transaction if form salary payment with id-" + result.Id;

//                                    response = await mobileBankTransferBLL.CreateMobileBankingTransfer(mobileBankTransfer, response, token);
//                                    if (response.ResponseObj != null)
//                                    {
//                                        response.StatusCode = (byte)StatusCode.Success;
//                                        response.Message = "Salary payment successfully.";
//                                    }
//                                    else
//                                    {
//                                        await employeeSalaryAllowancePaymentRepository.DeleteAsync(result);
//                                        await employeeSalaryAllowancePaymentDetailsRepository.DeleteRangeAsync(detailsResult);
//                                        response.StatusCode = (byte)StatusCode.Failed;
//                                        response.Message = "Failed to salary payment.";
//                                    }
//                                }
//                                else
//                                {
//                                    response.StatusCode = (byte)StatusCode.Success;
//                                    response.Message = "Salary payment successfully.";
//                                }
//                                transaction.Complete();
//                            }
//                            else
//                            {
//                                await employeeSalaryAllowancePaymentRepository.DeleteAsync(result);
//                                response.StatusCode = (byte)StatusCode.Failed;
//                                response.Message = "Salary payment failed.";
//                            }
//                        }
//                        else
//                        {
//                            response.StatusCode = (byte)StatusCode.Failed;
//                            response.Message = "Salary payment failed.";
//                        }
//                    }
//                }
//                else
//                {
//                    response.StatusCode = (byte)StatusCode.Failed;
//                    response.Message = "Salary payment failed.";
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//                response.Message = "Unable to fetch data.";
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> SearchEmployeeSalaryAllowancePaymentForTable(ResponseMessage response,
//           RequestMessage requestObject, UserAuthorization token)
//        {
//            try
//            {
//                List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments =
//                    await DataController.GetDataList<EmployeeSalaryAllowancePayment>(token);
//                List<EmployeeSalaryAllowancePaymentTableDataVM> tableDataVMs =
//                    new List<EmployeeSalaryAllowancePaymentTableDataVM>();

//                if (employeeSalaryAllowancePayments.Count > 0)
//                {
//                    foreach (EmployeeSalaryAllowancePayment payment in employeeSalaryAllowancePayments)
//                    {
//                        EmployeeSalaryAllowancePaymentTableDataVM tableDataVM =
//                            new EmployeeSalaryAllowancePaymentTableDataVM
//                            {
//                                Id = payment.Id,
//                                Amount = payment.Amount,
//                                Note = payment.Note,
//                                PaymentNo = payment.EmployeeSalaryAllowancePaymentNo,
//                                PaymentDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
//                                EmployeeName = employeeRepository.Get(payment.EmployeeId).EmployeeName,
//                                CollectionDateString = Formater.FormatDateddMMyyyy(payment.PaymentDate),
//                                PaymentModeName = Formater.GetEnumValueDescription<CollectionMode>(payment.PaymentModeId),
//                                InstituteId = payment.InstituteId,
//                                InstituteName = payment.InstituteId > 0 ? instituteRepository.Get(payment.InstituteId).InstituteName : null,
//                                CampusName = payment.CampusId > 0 ? campusRepository.Get(payment.CampusId).CampusName : null,
//                                CampusId = payment.CampusId,
//                                Status = payment.Status,
//                                StatusName = Formater.GetEnumValueDescription<TransferStatus>(payment.Status)
//                            };
//                        tableDataVMs.Add(tableDataVM);
//                    }
//                }
//                if (tableDataVMs.Count > 0)
//                {
//                    response.ResponseObj = tableDataVMs;
//                    response.StatusCode = (byte)StatusCode.Success;
//                }
//                else
//                {
//                    response.StatusCode = (byte)StatusCode.NotFound;
//                    response.Message = "Not found any Salary Allowance Payment";
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        //public async Task<ResponseMessage> UpdateEmployeeSalaryAllowancePayment(DonationCollectionViewModel model, ResponseMessage response, UserAuthorization token)
//        //{
//        //    if (model != null)
//        //    {
//        //        DonationCollection donationCollection = await donationCollectionRepository.GetDonationCollection((long)model.DonationCollectionId);
//        //        if (model.IsRowAction)
//        //        {
//        //            if (donationCollection != null && donationCollection.InstituteId == token.InstituteID && donationCollection.CampusId == token.CampusID && model.Status == (byte)TransferStatus.Approved)
//        //            {
//        //                donationCollection.ApprovedBy = token.UserID;
//        //                donationCollection.ApprovedDate = DateTime.UtcNow;
//        //                donationCollection.Status = (byte)TransferStatus.Approved;
//        //                await donationCollectionRepository.UpdateDonationCollection(donationCollection);
//        //                response.Message = "Donation Collection Arrpoved Successfull.";
//        //                response.StatusCode = (byte)StatusCode.Success;
//        //            }
//        //            else if (model.Status == (byte)TransferStatus.Rejected)
//        //            {
//        //                donationCollection.RejectedBy = token.UserID;
//        //                donationCollection.RejectedDate = DateTime.UtcNow;
//        //                donationCollection.Status = (byte)TransferStatus.Rejected;
//        //                await donationCollectionRepository.UpdateDonationCollection(donationCollection);
//        //                response.Message = "Donation Collection Rejected Successfull.";
//        //                response.StatusCode = (byte)StatusCode.Success;
//        //            }
//        //        }
//        //        else
//        //        {

//        //        }
//        //    }
//        //    return response;
//        //}
//        public async Task<ResponseMessage> SearchEmployeeSalaryAllowancePaymentAddData(RequestMessage requestMessage, ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                string searchKey = JsonConvert.DeserializeObject<string>(requestMessage.Content);
//                Employee employee = await GetEmployeeBySearchKey(searchKey, token);

//                if (employee != null && DataController.IsReturnable(employee, token))
//                {
//                    EmployeeSalaryAllowancePaymentAddViewModel addData = new EmployeeSalaryAllowancePaymentAddViewModel();
//                    RequestMessage requestMessage1 = new RequestMessage
//                    {
//                        Content = JsonConvert.SerializeObject(employee.Id)
//                    };
//                    ResponseMessage responseMessage = new ResponseMessage();
//                    await employeeBLL.SearchDetails(requestMessage1, responseMessage, token);
//                    addData.EmployeeDetailsViewModel = (EmployeeFullDetailsViewModel)responseMessage.ResponseObj;

//                    List<Object> PaymentModeList = new List<object>();
//                    List<BankAccount> bankAccounts = await DataController.GetDataList<BankAccount>(token);
//                    addData.BankAccounts = bankAccounts.FindAll(x => x.Status == (byte)Status.Active);
//                    var keys = Enum.GetValues(typeof(CollectionMode));
//                    foreach (var key in keys)
//                    {
//                        Object listItem = new { name = key.ToString(), id = (int)key };
//                        PaymentModeList.Add(listItem);
//                    }
//                    addData.PaymentMode = PaymentModeList;

//                    List<MobileBankingAccount> mobileAccounts = await DataController.GetDataList<MobileBankingAccount>(token);
//                    List<MobileBankingAccount> mobileBankingAccounts = mobileAccounts.FindAll(x => x.Status == (byte)Status.Active);
//                    List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();

//                    if (mobileBankingAccounts.Count > 0)
//                    {
//                        foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
//                        {
//                            MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
//                            {
//                                Id = mobileBankingAccount.Id,
//                                MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
//                                MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
//                                MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo
//                            };
//                            mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
//                        }
//                    }
//                    addData.MobileBankingAccounts = mobileBankingAccountDetailsViewModels;
//                    var payables = await employeeSalaryPayableRepository.FilterListAsync(x => x.EmployeeId == employee.Id);
//                    var salaryPayables = payables.GroupBy(x => x.SalarySettingId).ToList();
//                    var allowance = await employeeAllowancePayableRepository.FilterListAsync(x => x.EmployeeId == employee.Id);
//                    var allowancePayables = allowance.GroupBy(x => x.AllowanceSettingId).ToList();
//                    foreach (IEnumerable<EmployeeSalaryPayable> salaryPayable in salaryPayables)
//                    {
//                        List<EmployeeSalaryAllowancePaymentDetails> details = await employeeSalaryAllowancePaymentDetailsRepository.FilterListAsync(x =>
//                        x.SettingId == salaryPayable.FirstOrDefault().SalarySettingId && x.IsSalary);
//                        decimal payableAmount = salaryPayable.Sum(x => x.PayableAmount);
//                        decimal totalPaidAmount = 0;
//                        decimal dueAmount = 0;
//                        if (details.Count > 0)
//                        {
//                            totalPaidAmount = details.Sum(x => x.Amount);
//                        }
//                        dueAmount = payableAmount - totalPaidAmount;
//                        EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(salaryPayable
//                            .FirstOrDefault().SalarySettingId);
//                        SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
//                        {
//                            PayableSettingId = employeeSalarySetting.Id,
//                            Name = employeeSalarySetting.EmployeeSalarySettingNo + " Salary",
//                            Payable = dueAmount,
//                            PayingAmount = dueAmount,
//                            IsSalary = true,
//                            ApplicableTypeId = employeeSalarySetting.ApplicableTypeId
//                        };
//                        if (slaryPayableViewModel.Payable > 0)
//                        {
//                            addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
//                        }
//                    }
//                    foreach (IEnumerable<EmployeeAllowancePayable> allowancePayable in allowancePayables)
//                    {
//                        List<EmployeeSalaryAllowancePaymentDetails> details = await employeeSalaryAllowancePaymentDetailsRepository.FilterListAsync(x =>
//                        x.SettingId == allowancePayable.FirstOrDefault().AllowanceSettingId && !x.IsSalary);
//                        decimal payableAmount = allowancePayable.Sum(x => x.Amount);
//                        decimal totalPaidAmount = 0;
//                        decimal dueAmount = 0;
//                        if (details.Count > 0)
//                        {
//                            totalPaidAmount = details.Sum(x => x.Amount);
//                        }
//                        dueAmount = payableAmount - totalPaidAmount;
//                        EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(allowancePayable
//                            .FirstOrDefault().AllowanceSettingId);
//                        SalaryPayableViewModel slaryPayableViewModel = new SalaryPayableViewModel()
//                        {
//                            PayableSettingId = employeeAllowanceSetting.Id,
//                            Name = employeeAllowanceSetting.EmployeeAllowanceSettingNo + ' ' +
//                                employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name,
//                            Payable = dueAmount,
//                            PayingAmount = dueAmount,
//                            IsSalary = false,
//                            ApplicableTypeId = employeeAllowanceSetting.ApplicableTypeId
//                        };
//                        if (slaryPayableViewModel.Payable > 0)
//                        {
//                            addData.SalaryPayableViewModels.Add(slaryPayableViewModel);
//                        }
//                    }
//                    response.ResponseObj = addData;
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> SearchSalaryPaymentDeatils(RequestMessage request, ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(request.Content);
//                if (id > 0)
//                {
//                    EmployeeSalaryAllowancePayment empSalaryAllowancePayment = await employeeSalaryAllowancePaymentRepository.GetAsync(id);
//                    if (empSalaryAllowancePayment != null && DataController.IsReturnable(empSalaryAllowancePayment, token))
//                    {
//                        List<EmployeeSalaryAllowancePaymentDetails> empSalaryAllowancePaymentDetails = await employeeSalaryAllowancePaymentDetailsRepository.FilterListAsync(x =>
//                    x.SalaryAllowancePaymentId == id);
//                        if (empSalaryAllowancePaymentDetails.Count > 0)
//                        {

//                            EmployeeSalaryAllowancePaymentTableDataVM employeeSalaryAllowancePaymentTableDataVM = new EmployeeSalaryAllowancePaymentTableDataVM
//                            {
//                                PaymentNo = empSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
//                                PaymentModeName = Formater.GetEnumValueDescription<PaymentMode>(empSalaryAllowancePayment.PaymentModeId),
//                                PaymentDateString = Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.PaymentDate),
//                                Amount = empSalaryAllowancePayment.Amount,
//                                Note = empSalaryAllowancePayment.Note,
//                                ResponsibleName = empSalaryAllowancePayment.ResponsibleId > 0 ? userRepository.Get(empSalaryAllowancePayment.ResponsibleId).FullName : null,
//                                EmployeeName = employeeRepository.Get(empSalaryAllowancePayment.EmployeeId).EmployeeName,
//                                InstituteName = instituteRepository.Get(empSalaryAllowancePayment.InstituteId).InstituteName,
//                                CampusId = empSalaryAllowancePayment.CampusId,
//                                CampusName = campusRepository.Get(empSalaryAllowancePayment.CampusId).CampusName,
//                                Status = empSalaryAllowancePayment.Status,
//                                StatusName = Formater.GetEnumValueDescription<FeeCollectionStatus>(empSalaryAllowancePayment.Status),
//                                CapturedByName = userRepository.Get(empSalaryAllowancePayment.CapturedBy).FullName,
//                                CapturedDateString = Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.CapturedDate),
//                                UpdatedByName = empSalaryAllowancePayment.UpdatedBy > 0 ? userRepository.Get(empSalaryAllowancePayment.UpdatedBy).FullName : null,
//                                UpdatedDateString = Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.UpdatedDate),
//                                ForwardedByName = empSalaryAllowancePayment.ForwardedBy > 0 ? userRepository.Get(empSalaryAllowancePayment.ForwardedBy).FullName : null,
//                                ForwardedDateString = empSalaryAllowancePayment.ForwardedDate != null ? Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.ForwardedDate) : null,
//                                ApprovedByName = empSalaryAllowancePayment.ApprovedBy > 0 ? userRepository.Get(empSalaryAllowancePayment.ApprovedBy).FullName : null,
//                                ApprovedDateString = empSalaryAllowancePayment.ApprovedDate != null ? Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.ApprovedDate) : null,
//                                RejectedByName = empSalaryAllowancePayment.RejectedBy > 0 ? userRepository.Get(empSalaryAllowancePayment.RejectedBy).FullName : null,
//                                RejectedDateString = Formater.FormatDateddMMyyyy(empSalaryAllowancePayment.RejectedDate),
//                            };
//                            if (empSalaryAllowancePayment.Instrument != null)
//                            {
//                                InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(empSalaryAllowancePayment.Instrument);
//                                BankAccount bankAccount = await bankAccountRepository.GetAsync(instrument.BankAccountId);
//                                MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(instrument.MobileBankingAccId);
//                                InstruementDetailsViewModel instruementDetailsViewModel = new InstruementDetailsViewModel()
//                                {
//                                    AccountNo = instrument.AccountNo,
//                                    BankName = instrument.BankName,
//                                    Branch = instrument.Branch,
//                                    ChequeDateString = Formater.FormatDateddMMyyyy(instrument.ChequeDate),
//                                    ChequeNo = instrument.ChequeNo,
//                                    DepositDateString = Formater.FormatDateddMMyyyy(instrument.DepositDate),
//                                    ExternalName = instrument.ExternalId > 0 ? externalpersonRepository.Get(instrument.ExternalId).ExternalPersonName : null,
//                                    TransectionNo = instrument.TransectionNo,
//                                    Note = instrument.Note,
//                                    TransferDateString = Formater.FormatDateddMMyyyy(instrument.TransferDate),
//                                    MobileAccountName = instrument.MobileBankingAccId > 0 ? Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - " +
//                                        Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + " - " + mobileBankingAccount.MobileBankingMobileNo : null,
//                                    AccountName = instrument.BankAccountId > 0 ? bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + " - " + bankAccount.BranchName : null,
//                                };
//                                employeeSalaryAllowancePaymentTableDataVM.InstrumentDetails = instruementDetailsViewModel;
//                            }
//                            List<SalaryPayableViewModel> salaryPayableViewModels = new List<SalaryPayableViewModel>();
//                            foreach (EmployeeSalaryAllowancePaymentDetails details in empSalaryAllowancePaymentDetails)
//                            {
//                                SalaryPayableViewModel salaryPayableViewModel = new SalaryPayableViewModel();
//                                if (details.IsSalary)
//                                {
//                                    EmployeeSalarySetting employeeSalarySetting = await employeeSalarySettingRepository.GetAsync(details.SettingId);
//                                    salaryPayableViewModel.Payable = employeeSalarySetting.Amount;
//                                    salaryPayableViewModel.PayingAmount = details.Amount;
//                                    salaryPayableViewModel.Name = employeeSalarySetting.EmployeeSalarySettingNo + "- Basic Salary ";
//                                }
//                                else
//                                {
//                                    EmployeeAllowanceSetting employeeAllowanceSetting = await employeeAllowanceSettingRepository.GetAsync(details.SettingId);
//                                    salaryPayableViewModel.Payable = employeeAllowanceSetting.Amount;
//                                    salaryPayableViewModel.PayingAmount = details.Amount;
//                                    salaryPayableViewModel.Name = employeeAllowanceSetting.EmployeeAllowanceSettingNo + " - " +
//                                        (employeeAllowanceNameRepository.Get(employeeAllowanceSetting.AllowanceNameId).Name) + " - Allowance";
//                                }
//                                salaryPayableViewModels.Add(salaryPayableViewModel);
//                            }
//                            employeeSalaryAllowancePaymentTableDataVM.SalaryPaymentDetails = salaryPayableViewModels;
//                            response.StatusCode = (byte)StatusCode.Success;
//                            response.ResponseObj = employeeSalaryAllowancePaymentTableDataVM;
//                        }
//                        else
//                        {
//                            response.Message = "Not found any data with id: " + id;
//                            response.StatusCode = (byte)StatusCode.NotFound;
//                        }
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//    }
//}
#endregion
