using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Dining.Common;
using Newtonsoft.Json;
using System.Dynamic;
using System.Transactions;

namespace Dining.BLL
{
    public class DiningBillBLL
    {
        private readonly IRepository<DiningBill> diningBillRepository;
        private readonly IRepository<DiningMealAttendance> diningMealAttendanceRepository;
        private readonly IRepository<DiningMeal> diningMealRepository;
        private readonly IRepository<DiningExpense> diningExpenseRepository;
        private readonly IRepository<DiningStockAdjustment> diningStockAdjustmentRepository;
        private readonly IRepository<DiningStockAdjustmentDetails> diningStockAdjustmentRepositoryDetails;
        private readonly IRepository<DiningBillDetails> diningBillDetailsRepository;
        private readonly IRepository<DiningBillCollection> diningBillCollectionRepository;
        private readonly DiningBoarderBLL diningBoarderBLL;
        private readonly IRepository<DiningBoarder> diningBoarderRepository;
        public DiningBillBLL(IRepository<DiningBill> diningBillRepository,
            IRepository<DiningMealAttendance> diningMealAttendanceRepository, DiningBoarderBLL diningBoarderBLL,
            IRepository<DiningBillCollection> diningBillCollectionRepository, IRepository<DiningMeal>
            diningMealRepository, IRepository<DiningExpense> diningExpenseRepository, IRepository<DiningBoarder>
            diningBoarderRepository, IRepository<DiningStockAdjustment> diningStockAdjustmentRepository,
            IRepository<DiningStockAdjustmentDetails> diningStockAdjustmentRepositoryDetails,
            IRepository<DiningBillDetails> diningBillDetailsRepository)
        {
            this.diningBillRepository = diningBillRepository;
            this.diningMealAttendanceRepository = diningMealAttendanceRepository;
            this.diningMealRepository = diningMealRepository;
            this.diningExpenseRepository = diningExpenseRepository;
            this.diningStockAdjustmentRepository = diningStockAdjustmentRepository;
            this.diningStockAdjustmentRepositoryDetails = diningStockAdjustmentRepositoryDetails;
            this.diningBillDetailsRepository = diningBillDetailsRepository;
            this.diningBillCollectionRepository = diningBillCollectionRepository;
            this.diningBoarderBLL = diningBoarderBLL;
            this.diningBoarderRepository = diningBoarderRepository;
        }
        public async Task<ResponseMessage> CreateDiningBill(ResponseMessage response, UserAuthorization token,
            RequestMessage requestMessage, string accessToken)
        {
            try
            {
                long adjustmentId = JsonConvert.DeserializeObject<long>(requestMessage.Content);

                DiningStockAdjustment diningStockAdjustment = await diningStockAdjustmentRepository.GetAsync(adjustmentId);
                if (diningStockAdjustment != null && DataController.IsReturnable(diningStockAdjustment, token))
                {
                    DiningStockAdjustment toUpdateAdjustment = await diningStockAdjustmentRepository.FilterOneAsync(x =>
                         x.Status == (byte)DiningStockAdjustmentStatus.Running && x.CampusId == diningStockAdjustment.CampusId
                         && x.InstituteId == diningStockAdjustment.InstituteId);

                    List<DiningMealAttendance> diningMealManages = await diningMealAttendanceRepository.FilterListAsync(x =>
                       x.InstituteId == diningStockAdjustment.InstituteId && x.CampusId == diningStockAdjustment.CampusId
                       && x.MealDate.Month == diningStockAdjustment.AdjustmentForMonth.Month
                       && x.MealDate.Year == diningStockAdjustment.AdjustmentForMonth.Year && x.Status == (byte)DiningMealStatus.Taken);
                    if (diningMealManages.Count == DateTime.DaysInMonth(diningStockAdjustment.AdjustmentForMonth.Year, diningStockAdjustment.AdjustmentForMonth.Month))
                    {
                        IEnumerable<DiningMeal> diningMeals = await diningMealRepository.FilterListAsync(x =>
                            x.InstituteId == diningStockAdjustment.InstituteId && x.CampusId == diningStockAdjustment.CampusId
                            && x.Status == (byte)Status.Active);
                        List<BoarderWithTakenMealVM> boarderWithTakenMealVMs = new List<BoarderWithTakenMealVM>();

                        foreach (DiningMealAttendance diningMealManage in diningMealManages)
                        {
                            diningMealManage.Status = (byte)DiningMealStatus.Locked;
                            List<BoarderWithTakenMealVM> data = JsonConvert
                                .DeserializeObject<List<BoarderWithTakenMealVM>>(diningMealManage.BoarderWithTakenMeal);
                            boarderWithTakenMealVMs.AddRange(data);
                        }
                        List<MealCountVM> mealCountVMs = new List<MealCountVM>();
                        var groupBoarderWithTakenMealVMs = boarderWithTakenMealVMs.GroupBy(x => x.BoarderId);

                        foreach (IEnumerable<BoarderWithTakenMealVM> item in groupBoarderWithTakenMealVMs)
                        {
                            var borderMealRecord = item.ToList();
                            foreach (DiningMeal diningMeal in diningMeals)
                            {
                                mealCountVMs.Add(GetMealCount(borderMealRecord, diningMeal));
                            }
                        }
                        decimal totalMeal = mealCountVMs.Sum(x => x.TotalMeal);

                        List<DiningExpense> diningExpenses = await diningExpenseRepository.FilterListAsync(x =>
                            x.InstituteId == diningStockAdjustment.InstituteId && x.CampusId == diningStockAdjustment.CampusId
                            && x.ExpenseDate.Month == diningStockAdjustment.AdjustmentForMonth.Month
                            && x.ExpenseDate.Year == diningStockAdjustment.AdjustmentForMonth.Year
                            && x.Status == (byte)ExpenseVoucherStatus.Approved);

                        List<DiningStockAdjustmentDetails> diningStockAdjustmentDetails = await diningStockAdjustmentRepositoryDetails
                            .FilterListAsync(x => x.DiningStockAdjustmentId == adjustmentId);

                        List<DiningStockAdjustment> allData = await diningStockAdjustmentRepository.FilterListAsync(x =>
                                x.InstituteId == diningStockAdjustment.InstituteId && x.CampusId == diningStockAdjustment.CampusId
                                && x.AdjustmentForMonth.Month < diningStockAdjustment.AdjustmentForMonth.Month
                                && x.AdjustmentForMonth.Year <= diningStockAdjustment.AdjustmentForMonth.Year);
                        List<DiningStockAdjustmentDetails> prevMonthAdjustments = new List<DiningStockAdjustmentDetails>();
                        DiningStockAdjustment prevAdjust = allData.OrderBy(x => x.AdjustmentForMonth).LastOrDefault();
                        if (prevAdjust != null)
                        {
                            prevMonthAdjustments = await diningStockAdjustmentRepositoryDetails
                                .FilterListAsync(x => x.DiningStockAdjustmentId == prevAdjust.Id);
                        }
                        decimal totalCost = (diningExpenses.Sum(x => x.Amount) + prevMonthAdjustments.Sum(x => x.Price))
                            - diningStockAdjustmentDetails.Sum(x => x.Price);
                        decimal mealRate = totalCost / totalMeal;

                        CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningBill>
                            (await diningBillRepository.GetAsync(), diningStockAdjustment.CampusId > 0 ? diningStockAdjustment.CampusId : token.CampusID,
                            diningStockAdjustment.InstituteId > 0 ? diningStockAdjustment.InstituteId : token.InstituteID, accessToken);
                        DiningBill diningBill = await diningBillRepository.FilterOneAsync(x => x.BillMonth.Month == diningStockAdjustment
                            .AdjustmentForMonth.Month && x.BillMonth.Year == diningStockAdjustment.AdjustmentForMonth.Year
                            && x.CampusId == diningStockAdjustment.CampusId && x.InstituteId == diningStockAdjustment.InstituteId);
                        bool isUpdate = true;
                        if (diningBill == null)
                        {
                            string ac = "";
                            isUpdate = false;
                            diningBill = new DiningBill()
                            {
                                Id = codeAndId.Id + 1,
                                BillMonth = diningStockAdjustment.AdjustmentForMonth,
                                DiningBillNo = codeAndId.No,
                                CampusId = token.CampusID,
                                InstituteId = token.InstituteID
                            };
                            (diningBill, ac) = HistoryDetector.DetectChangesOnRowAction<DiningBill>("Create", diningBill, token);
                        }
                        diningBill.MealRate = mealRate;
                        diningBill.AppliedDate = DateTime.UtcNow;
                        diningBill.Status = (byte)DiningBillStatus.Generated;
                        List<DiningBillDetails> diningBillDetails = new List<DiningBillDetails>();

                        var mealCountsByBoarder = mealCountVMs.GroupBy(x => x.BoarderId);
                        long id = await IdGenerator.GenerateChildClassIdAsync<DiningBillDetails>(await diningBillDetailsRepository.GetAsync());

                        foreach (IEnumerable<MealCountVM> boarderMeals in mealCountsByBoarder)
                        {
                            DiningBillDetails diningBillDetail = GetBorderMealCost(boarderMeals.ToList(), mealRate, id + 1, diningBill.Id);
                            diningBillDetails.Add(diningBillDetail);
                            id++;
                        }
                        List<DiningBillDetails> diningBills = new List<DiningBillDetails>();
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            diningBills = await diningBillDetailsRepository.AddRangeAsync(diningBillDetails);
                            if (toUpdateAdjustment != null)
                            {
                                toUpdateAdjustment.Status = (byte)DiningStockAdjustmentStatus.Closed;
                                await diningStockAdjustmentRepository.UpdateAsync(toUpdateAdjustment);
                            }
                            await diningMealAttendanceRepository.UpdateRangeAsync(diningMealManages);
                            diningStockAdjustment.Status = (byte)DiningStockAdjustmentStatus.Running;
                            await diningStockAdjustmentRepository.UpdateAsync(diningStockAdjustment);
                            DiningBill result = null;
                            if (isUpdate)
                                result = await diningBillRepository.UpdateAsync(diningBill);
                            else
                                result = await diningBillRepository.AddAsync(diningBill);

                            if (result != null)
                            {
                                response.ResponseObj = await GetTableData(result);
                                transaction.Complete();
                                response.Message = $"Stock adjustment useable Successfully for month " +
                                    $"{Formater.GetMonthName(diningStockAdjustment.AdjustmentForMonth)}.";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        if (diningBills.Count > 0)
                        {
                            foreach (var item in diningBillDetails)
                            {
                                string billDetails = String.Empty;
                                IDictionary<string, string> messages = new Dictionary<string, string>();
                                DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(item.BoarderId);

                                if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
                                {
                                    Student student = await ApiHelper.ApiPostAsync<Student>(diningBoarder.PersonId.ToString(), "Student/search", accessToken);

                                    //Student student = await studentRepository.GetAsync(diningBoarder.DiningBoarderId);

                                    billDetails = " to pay as dining bill of " + diningBill.BillMonth.ToString("MMMM") + "-" + diningBill.BillMonth.Year
                                        + ". The bill amount is TK" + item.TotalBill.ToString("N2") + ". Please pay this bill" + ".\n-" + token.InstituteName;
                                    //----------await studentsBLL.SendMessage(18, student, token, billDetails);
                                }
                                else if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                                {
                                    Employee employee = await ApiHelper.ApiPostAsync<Employee>(diningBoarder.PersonId.ToString(), "Employee/search", accessToken);

                                    //Employee employee = await employeeRepository.GetAsync(diningBoarder.DiningBoarderId);

                                    billDetails = "Dear " + employee.EmployeeName + ",\nYou have to pay as dining bill of " + diningBill.BillMonth.ToString("MMMM") + "-" + diningBill.BillMonth.Year
                                        + ". The bill amount is TK" + item.TotalBill.ToString("N2") + ". Please pay this bill" + ".\n-" + token.InstituteName;
                                    await MessengerHelper.RequestToSendSMS<Employee>(14, employee, messages, (byte)MessageSendTo.Employee, accessToken);
                                    //await MessengerHelper.SendMobileMessage<Employee>(14, token, messages, employee);
                                }
                                else
                                {
                                    NonEmployee nonEmployee = await ApiHelper.ApiPostAsync<NonEmployee>(diningBoarder.PersonId.ToString(), "NonEmployee/search", accessToken);
                                    billDetails = "Dear " + nonEmployee.Name + ",\nYou have to pay as dining bill of " + diningBill.BillMonth.ToString("MMMM") + "-" + diningBill.BillMonth.Year
                                        + ". The bill amount is TK" + item.TotalBill.ToString("N2") + ". Please pay this bill" + ".\n-" + token.InstituteName;
                                    messages.Add("MobileNo", billDetails);
                                    await MessengerHelper.RequestToSendSMS<NonEmployee>(14, nonEmployee, messages, (byte)MessageSendTo.ExternalDiningBoarder, accessToken);
                                    //await MessengerHelper.SendMobileMessage<DiningBoarderExternal>(14, token, messages, boarderExternal);
                                }
                            }
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = $"Your meal attendance for month {Formater.GetMonthName(diningStockAdjustment.AdjustmentForMonth)} {diningStockAdjustment.AdjustmentForMonth.Year} not yet completed!";
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Bill! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningBill(DiningBillViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningBill diningBill = await diningBillRepository.GetAsync((long)model.Id);
                if (diningBill != null)
                {
                    //diningBill.BillMonth = model.BillMonth;
                    //diningBill.BoarderId = model.BoarderId;
                    //diningBill.MealRate = model.MealRate;
                    //diningBill.TotalMeal = model.TotalMeal;
                    //diningBill.TotalBill = model.TotalBill;
                    //diningBill.UpdatedBy = token.UserID;
                    //diningBill.UpdatedDate = DateTime.Now;

                    //DiningBill result = await diningBillRepository.UpdateAsync(diningBill);

                    //if (result != null)
                    //{
                    //    response.ResponseObj = result;
                    //    response.Message = "Dining Bill Created Successfully With ID: " + result.DiningBillNo;
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.DiningBillNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Bill! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeclareDiningBill(ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<DiningBill> diningBills1 = await diningBillRepository.GetAsync();
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningBill>(diningBills1, token.CampusID, token.InstituteID, accessToken);
                List<DiningBill> diningBills = diningBills1.FindAll(x => x.InstituteId == token.InstituteID &&
                    x.CampusId == token.CampusID);

                DateTime? dateTime = null;
                if (diningBills.Count > 0)
                {
                    dateTime = diningBills.OrderBy(x => x.BillMonth).LastOrDefault().BillMonth.AddMonths(1);
                }
                else
                {
                    dateTime = DateTime.UtcNow;
                }
                DiningBill diningBill = new DiningBill
                {
                    Id = codeAndId.Id + 1,
                    BillMonth = (DateTime)dateTime,
                    CampusId = token.CampusID,
                    InstituteId = token.InstituteID,
                    DiningBillNo = codeAndId.No,
                    Status = (byte)DiningBillStatus.Declared
                };
                string ac = "";
                (diningBill, ac) = HistoryDetector.DetectChangesOnRowAction<DiningBill>("Create", diningBill, token);
                DiningBill result = await diningBillRepository.AddAsync(diningBill);
                response.ResponseObj = await GetTableData(result);
                response.Message = "Dining Bill Declared Successfull";
            }
            catch (Exception e)
            {
                response.Message = "Failed To Declare Dining Bill! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningBill(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBill diningBill = await diningBillRepository.GetAsync(id);
                    if (diningBill != null && DataController.IsReturnable(diningBill, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DiningBill>(diningBill))
                        {
                            await diningBillRepository.DeleteAsync(diningBill);
                            response.Message = "Dining Bill Deleted Successfuly with id: " + diningBill.DiningBillNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = diningBill;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }

                    }
                    else
                    {
                        response.Message = "Not found any Dining Bill";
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
        public async Task<ResponseMessage> searchDiningBillForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<DiningBill> bills, long count) = await TableDataProvider.GetTableData2<DiningBill>(request.Content, token);
                List<DiningBillDetailsViewModel> diningBillViewModels = new List<DiningBillDetailsViewModel>();
                if (bills.Count() > 0)
                {
                    foreach (DiningBill diningBill in bills)
                    {
                        diningBillViewModels.Add(await GetTableData(diningBill));
                    }
                }
                response.ResponseObj = new
                {
                    data = diningBillViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<DiningBillStatus, DiningBill>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<DiningBillDetailsViewModel> GetTableData(DiningBill diningBill)
        {
            List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x =>
                            x.DiningBillId == diningBill.Id);
            DiningBillDetailsViewModel diningBillViewModel = new DiningBillDetailsViewModel
            {
                Id = diningBill.Id,
                BillMonth = diningBill.BillMonth,
                TotalMeal = diningBillDetails.Count > 0 ? diningBillDetails.Sum(x => x.TotalMeal) : 0,
                TotalBill = diningBillDetails.Count > 0 ? diningBillDetails.Sum(x => x.TotalBill) : 0,
                BillForMonthName = Formater.GetMonthName(diningBill.BillMonth)
                + " - " + diningBill.BillMonth.Year,
                InstituteId = diningBill.InstituteId,
                CampusId = diningBill.CampusId,
                Status = diningBill.Status,
                StatusName = Formater.GetEnumValueDescription<DiningBillStatus>(diningBill.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(diningBill),
                AppliedDate = diningBill.AppliedDate,
                AppliedDateString = Formater.FormatDateddMMyyyy(diningBill.AppliedDate),
                CreatedDate = diningBill.AppliedDate
            };
            diningBillViewModel.MealRate = diningBillViewModel.TotalMeal > 0 ?
                (diningBillViewModel.TotalBill / diningBillViewModel.TotalMeal) : diningBillViewModel.TotalBill;
            return diningBillViewModel;
        }
        public async Task<ResponseMessage> SearchDiningBill(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBill diningBill = await diningBillRepository.GetAsync(id);
                    if (diningBill != null && DataController.IsReturnable(diningBill, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBill;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningBill> diningBills = await DataController.GetDataList<DiningBill>(token);
                    if (diningBills.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBills;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Bill";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DateTime date = JsonConvert.DeserializeObject<DateTime>(requestObject.Content);
                DiningBill diningBill = await diningBillRepository.FilterOneAsync(x =>
                    x.BillMonth.Year == date.Year && x.BillMonth.Month == date.Month && x.CampusId == token.CampusID
                    && x.InstituteId == token.InstituteID);
                if (diningBill != null)
                {
                    List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x =>
                        x.DiningBillId == diningBill.Id);
                    DiningBillDetailsForDetailsViewModel diningBillDetailsForDetailsViewModel = new DiningBillDetailsForDetailsViewModel
                    {
                        MealRate = diningBill.MealRate != null ? (decimal)diningBill.MealRate : 0,
                        TotalMeal = diningBillDetails.Sum(x => x.TotalMeal),
                        TotalBill = diningBillDetails.Sum(x => x.TotalBill),
                        BillForMonthName = Formater.GetMonthName(diningBill.BillMonth)
                            + " - " + diningBill.BillMonth.Year,
                        StatusName = Formater.GetEnumValueDescription<AccountTransectionType>(diningBill.Status)
                    };
                    List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                    List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                    List<StudentGurdian> studentGurdians = await ApiHelper.ApiPostAsync<List<StudentGurdian>>("0", "EducationCommonOperation/searchStudentGuardian", accessToken);
                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                    List<EmployeeBasicInfo> employeeBasicInfos = await ApiHelper.ApiPostAsync<List<EmployeeBasicInfo>>("0", "HumanResourceCommonOperation/searchEmployeeBasicInfo", accessToken);
                    List<NonEmployee> nonEmployees = await ApiHelper.ApiPostAsync<List<NonEmployee>>("0", "NonEmployee/search", accessToken);

                    foreach (DiningBillDetails diningBillDetail in diningBillDetails)
                    {
                        DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(diningBillDetail.BoarderId);
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
                        if (diningBoarder != null)
                        {
                            diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                            diningBoarderDetailsViewModel.BoarderName = diningBoarder.BoarderName;
                            diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);
                            if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
                            {
                                Student student = students.Find(x => x.Id == diningBoarder.PersonId);
                                StudentBasicInfoJson studentBasInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                                diningBoarderDetailsViewModel.FathersName = studentBasInfo.FatherName;
                                diningBoarderDetailsViewModel.Mobile = student.MobileNo;
                            }
                            else if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                            {
                                diningBoarderDetailsViewModel.FathersName = employeeBasicInfos.Find(x => x.EmployeeId == diningBoarder.PersonId).FathersName;
                                diningBoarderDetailsViewModel.Mobile = employees.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                            }
                            else if (diningBoarder.PersonTypeId == (byte)PersonType.Guardian)
                                diningBoarderDetailsViewModel.Mobile = studentGurdians.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                            else if (diningBoarder.PersonTypeId == (byte)PersonType.NonEmployee)
                            {
                                diningBoarderDetailsViewModel.FathersName = nonEmployees.Find(x => x.Id == diningBoarder.PersonId).FathersName;
                                diningBoarderDetailsViewModel.Mobile = nonEmployees.Find(x => x.Id == diningBoarder.PersonId).MobileNo;
                            }
                        }
                        diningBoarderDetailsViewModel.TotalMeal = diningBillDetail.TotalMeal;
                        diningBoarderDetailsViewModel.TotalBill = diningBillDetail.TotalBill;
                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                    };

                    diningBillDetailsForDetailsViewModel.BoarderDetails = diningBoarderDetailsViewModels;

                    response.ResponseObj = diningBillDetailsForDetailsViewModel;
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Bill";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public MealCountVM GetMealCount(List<BoarderWithTakenMealVM> meals, DiningMeal diningMeal)
        {
            MealCountVM mealCountVM = new MealCountVM();
            var keys = Enum.GetValues(typeof(DiningMealNumber));
            foreach (var key in keys)
            {
                if (diningMeal.DiningMealNumberId == (int)key)
                {
                    List<decimal> data = meals.Where(x => (decimal)x[key.ToString()] > 0).Select(y => (decimal)y[key.ToString()]).ToList();
                    mealCountVM = new MealCountVM
                    {
                        BoarderId = meals.FirstOrDefault().BoarderId,
                        TotalMeal = data.Sum(x => x),
                        DiningMealNumberId = diningMeal.DiningMealNumberId
                    };
                    break;
                }
            }
            return mealCountVM;
        }
        public DiningBillDetails GetBorderMealCost(List<MealCountVM> mealCountVMs, decimal mealRate, long id, long diningBilId)
        {
            decimal totalMeal = mealCountVMs.Sum(x => x.TotalMeal);

            DiningBillDetails diningBillDetails = new DiningBillDetails
            {
                Id = id,
                BoarderId = mealCountVMs.First().BoarderId,
                DiningBillId = diningBilId,
                TotalMeal = totalMeal,
                TotalBill = mealRate * totalMeal,
                MealAccounts = GetCountByMealJosn(mealCountVMs)
            };
            return diningBillDetails;
        }
        public string GetCountByMealJosn(List<MealCountVM> mealCountVMs)
        {
            var returnClass = new ExpandoObject() as IDictionary<string, object>;
            returnClass.Add("boarderId", mealCountVMs.First().BoarderId);
            var keys = Enum.GetValues(typeof(DiningMealNumber));

            foreach (var key in keys)
            {
                foreach (MealCountVM mealCountVM in mealCountVMs)
                {
                    if (mealCountVM.DiningMealNumberId == (int)key && mealCountVM.TotalMeal > 0)
                    {
                        returnClass.Add(key.ToString(), mealCountVM.TotalMeal);
                    }
                }
            }
            return JsonConvert.SerializeObject(returnClass);
        }
        public async Task<ResponseMessage> GetDiningBoarderStatement(DiningBoarderStatementSearchVM model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(model.BoarderNo);
                if (diningBoarder != null && DataController.IsReturnable(diningBoarder, token))
                {
                    List<DiningBill> diningBills = await diningBillRepository.FilterListAsync(x =>
                        x.InstituteId == diningBoarder.InstituteId && x.CampusId == diningBoarder.CampusId);
                    if (diningBills.Count > 0)
                    {
                        List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x =>
                            x.BoarderId == diningBoarder.Id && diningBills.Select(y => y.Id).Contains(x.DiningBillId));
                        List<DiningBillCollection> diningBillCollections = await diningBillCollectionRepository.FilterListAsync(x =>
                        x.BoarderId == diningBoarder.Id);
                        if (diningBillDetails.Count > 0)
                        {
                            DiningBoarderStatementVM diningBoarderStatementVM = new DiningBoarderStatementVM();
                            List<Statement> statements = new List<Statement>();
                            foreach (DiningBillDetails diningBillDetail in diningBillDetails)
                            {
                                DiningBill diningBill = diningBills.Find(x => x.Id == diningBillDetail.DiningBillId);
                                Statement statement = new Statement
                                {
                                    DateTime = diningBill.BillMonth,
                                    Date = Formater.FormatDateddMMyyyy(diningBill.BillMonth),
                                    Payable = diningBillDetail.TotalBill,
                                    PersonId = diningBillDetail.BoarderId,
                                    Paid = 0,
                                    Instruments = diningBill.DiningBillNo,
                                    Particulars = "Payable as dining bill for " + Formater.GetMonthName(diningBill.BillMonth) + '-' + diningBill.BillMonth.Year,
                                };
                                statements.Add(statement);
                            }
                            foreach (DiningBillCollection diningBillCollection in diningBillCollections)
                            {
                                Statement statement = new Statement
                                {
                                    DateTime = diningBillCollection.CollectionDate,
                                    Date = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                                    Payable = 0,
                                    PersonId = diningBillCollection.BoarderId,
                                    Paid = diningBillCollection.Amount,
                                    Instruments = diningBillCollection.DiningBillCollectionNo,
                                    Particulars = "Paid as dining bill for " + Formater.GetMonthName(diningBillCollection.CollectionDate) + "-" +
                                        diningBillCollection.CollectionDate.Year
                                };
                                statements.Add(statement);
                            }
                            RequestMessage requestMessage = new RequestMessage();
                            requestMessage.Content = JsonConvert.SerializeObject(diningBoarder.Id);
                            await diningBoarderBLL.SearchDetails(requestMessage, response, token, accessToken);
                            diningBoarderStatementVM.BoarderDetails = (DiningBoarderDetailsViewModel)response.ResponseObj;
                            if (statements.Count > 0)
                            {
                                statements = statements.OrderBy(x => x.DateTime.Date).ThenBy(x => x.Type).ToList();

                                var beforRecord = statements.Where(x => x.DateTime.Date < model.FormDate.Date).ToList();

                                statements = statements.Where(x => x.DateTime.Date >= model.FormDate.Date
                                    && x.DateTime.Date <= model.ToDate.Date).ToList();
                                if (beforRecord.Count > 0)
                                {
                                    Statement beforeStatement = new Statement
                                    {
                                        Balance = beforRecord.Sum(x => x.Balance),
                                        DateTime = beforRecord.OrderBy(x => x.DateTime).LastOrDefault().DateTime,
                                        Paid = beforRecord.Sum(x => x.Paid),
                                        Payable = beforRecord.Sum(x => x.Payable),
                                        Particulars = "B/F",
                                        Instruments = "N/A"
                                    };
                                    statements.Insert(0, beforeStatement);
                                }
                                List<Statement> result = new List<Statement>();
                                foreach (var item in RunningTotal(statements))
                                {
                                    result.Add(item);
                                }
                                diningBoarderStatementVM.Statements = result;
                                diningBoarderStatementVM.TotalPaid = result.Sum(x => x.Paid);
                                diningBoarderStatementVM.TotalPayable = result.Sum(x => x.Payable);
                                diningBoarderStatementVM.TotalBalance = diningBoarderStatementVM.TotalPayable - diningBoarderStatementVM.TotalPaid;
                                response.ResponseObj = diningBoarderStatementVM;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any boarder with id " + model.BoarderNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetDiningExpenseStatement(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DiningBill diningBill1 = await diningBillRepository.GetAsync(JsonConvert.DeserializeObject<long>(requestMessage.Content));
                DateTime billOfMonth = diningBill1.BillMonth;
                List<DiningExpense> diningExpenses = await diningExpenseRepository.FilterListAsync(
                     x => x.InstituteId == diningBill1.InstituteId && x.CampusId == diningBill1.CampusId
                     && x.ExpenseDate.Month == billOfMonth.Month && x.ExpenseDate.Year == billOfMonth.Year
                     && x.Status == (byte)ExpenseVoucherStatus.Approved);
                DiningStockAdjustment diningStockAdjustment = await diningStockAdjustmentRepository.FilterOneAsync(x =>
                    x.AdjustmentForMonth.Month == diningBill1.BillMonth.Month && x.AdjustmentForMonth.Year == diningBill1.BillMonth.Year
                    && x.InstituteId == diningBill1.InstituteId && x.CampusId == diningBill1.CampusId);

                List<DiningStockAdjustmentDetails> diningStockAdjustmentDetails = await diningStockAdjustmentRepositoryDetails
                    .FilterListAsync(x => x.DiningStockAdjustmentId == diningStockAdjustment.Id);

                List<DiningStockAdjustment> allData = await diningStockAdjustmentRepository.FilterListAsync(x =>
                            x.InstituteId == diningStockAdjustment.InstituteId && x.CampusId == diningStockAdjustment.CampusId
                            && x.AdjustmentForMonth.Month < diningStockAdjustment.AdjustmentForMonth.Month
                            && x.AdjustmentForMonth.Year <= diningStockAdjustment.AdjustmentForMonth.Year);
                List<DiningStockAdjustmentDetails> prevMonthAdjustments = new List<DiningStockAdjustmentDetails>();
                DiningStockAdjustment prevAdjust = allData.OrderBy(x => x.AdjustmentForMonth).LastOrDefault();
                if (prevAdjust != null)
                {
                    prevMonthAdjustments = await diningStockAdjustmentRepositoryDetails
                        .FilterListAsync(x => x.DiningStockAdjustmentId == prevAdjust.Id);
                }
                var stockProductExpense = diningExpenses.FindAll(x => x.IsStockProduct).GroupBy(x => x.ProductName);
                var nonStockProductExpense = diningExpenses.FindAll(x => !x.IsStockProduct);
                if (diningExpenses.Count > 0 || prevMonthAdjustments.Count > 0)
                {
                    List<DiningExpenseStatementViewModel> statementViewModels = new List<DiningExpenseStatementViewModel>();
                    foreach (var diningExpense in nonStockProductExpense)
                    {
                        DiningExpenseStatementViewModel diningExpenseStatementViewModel = new DiningExpenseStatementViewModel
                        {
                            Date = diningExpense.ExpenseDate,
                            DateString = Formater.FormatDateddMMyyyy(diningExpense.ExpenseDate),
                            ProductName = diningExpense.ProductName,
                            Amount = diningExpense.Amount,
                            Qty = diningExpense.Qty,
                            Rate = diningExpense.Rate,
                            IsStockProduct = false,
                            TransactionId = diningExpense.DiningExpenseNo,
                            Unit = diningExpense.Unit,
                            ProductTypeName = "Non-Stock Product",
                        };
                        statementViewModels.Add(diningExpenseStatementViewModel);
                    }
                    List<StockProduct> stockProducts = await ApiHelper.ApiPostAsync<List<StockProduct>>("0", "StockProduct/search", accessToken);

                    foreach (var diningExpense in stockProductExpense)
                    {
                        StockProduct stockProduct = stockProducts.Find(x => x.Id == Convert.ToInt64(diningExpense.First().ProductName));
                        decimal amount = diningExpense.Sum(x => x.Amount);
                        decimal qty = diningExpense.Sum(x => x.Qty);
                        DiningExpenseStatementViewModel diningExpenseStatementViewModel = new DiningExpenseStatementViewModel
                        {
                            Date = diningExpense.First().ExpenseDate,
                            DateString = Formater.FormatDateddMMyyyy(diningExpense.First().ExpenseDate),
                            ProductName = stockProduct.ProductName,
                            Amount = amount,
                            Qty = qty,
                            IsStockProduct = true,
                            TransactionId = diningExpense.First().DiningExpenseNo,
                            Unit = diningExpense.First().Unit,
                            ProductTypeName = "Stock Product",
                        };
                        if (prevMonthAdjustments.Count == 0)
                        {
                            var adjustProduct = diningStockAdjustmentDetails.Find(x => x.ProductId == stockProduct.Id);
                            if (adjustProduct != null)
                            {
                                diningExpenseStatementViewModel.Qty = qty - adjustProduct.RemainingQty;
                                diningExpenseStatementViewModel.Amount = amount - adjustProduct.Price;
                            }
                        }
                        else
                        {
                            var previousAdjust = prevMonthAdjustments.Find(x => x.ProductId == stockProduct.Id);
                            var presentAdjust = diningStockAdjustmentDetails.Find(x => x.ProductId == stockProduct.Id);

                            diningExpenseStatementViewModel.Qty = ((previousAdjust != null ? previousAdjust.RemainingQty : 0) + qty) -
                                (presentAdjust != null ? presentAdjust.RemainingQty : 0);
                            diningExpenseStatementViewModel.Amount = ((previousAdjust != null ? previousAdjust.Price : 0) + amount) -
                                (presentAdjust != null ? presentAdjust.Price : 0);
                            prevMonthAdjustments.Remove(previousAdjust);
                        }
                        diningExpenseStatementViewModel.Rate = diningExpenseStatementViewModel.Qty > 0 ?
                            diningExpenseStatementViewModel.Amount / diningExpenseStatementViewModel.Qty : diningExpenseStatementViewModel.Amount;
                        statementViewModels.Add(diningExpenseStatementViewModel);
                    }
                    foreach (var item in prevMonthAdjustments)
                    {
                        var stockProduct = stockProducts.Find(x => x.Id == item.ProductId);
                        var stockProductForThisMonth = diningStockAdjustmentDetails.Find(x => x.ProductId == item.ProductId);
                        DiningExpenseStatementViewModel diningExpenseStatementViewModel = new DiningExpenseStatementViewModel
                        {
                            Date = diningStockAdjustment.AdjustmentForMonth,
                            DateString = Formater.FormatDateddMMyyyy(diningStockAdjustment.AdjustmentForMonth),
                            ProductName = stockProduct.ProductName,
                            Qty = item.RemainingQty - (stockProductForThisMonth != null ? stockProductForThisMonth.RemainingQty : 0),
                            IsStockProduct = true,
                            TransactionId = diningStockAdjustment.DiningStockAdjustmentNo,
                            Unit = stockProduct.Unit,
                            ProductTypeName = "Stock Product",
                            Amount = item.Price - (stockProductForThisMonth != null ? stockProductForThisMonth.Price : 0)
                        };
                        diningExpenseStatementViewModel.Rate = diningExpenseStatementViewModel.Qty > 0 ?
                            diningExpenseStatementViewModel.Amount / diningExpenseStatementViewModel.Qty : diningExpenseStatementViewModel.Amount;
                        statementViewModels.Add(diningExpenseStatementViewModel);
                    }
                    response.ResponseObj = statementViewModels.OrderBy(x => x.IsStockProduct).ThenBy(y => y.Date).ToList();
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any expenses";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetDiningBoarderBillDetails(SearchDiningBoarderBillDetails model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(model.Id);
                DateTime date = DateTime.Parse(model.Month);
                if (diningBoarder != null && DataController.IsReturnable(diningBoarder, token))
                {
                    DiningBill diningBill = await diningBillRepository.FilterOneAsync(x =>
                    x.InstituteId == diningBoarder.InstituteId && x.CampusId == diningBoarder.CampusId
                    && x.BillMonth.Month == date.Month && x.BillMonth.Year == date.Year);

                    if (diningBill != null)
                    {
                        List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x =>
                            x.DiningBillId == diningBill.Id);

                        List<DiningMeal> diningMeals = await diningMealRepository.FilterListAsync(x =>
                          x.InstituteId == diningBoarder.InstituteId && x.CampusId == diningBoarder.CampusId
                          && x.Status == (byte)Status.Active);

                        DiningBoarderBillDetailsVM diningBoarderBillDetailsVM = new DiningBoarderBillDetailsVM()
                        {
                            TotalMealInMonth = diningBillDetails.Sum(x => x.TotalMeal),
                            TotalExpenseInMonth = diningBillDetails.Sum(x => x.TotalBill),
                            BillOfMonth = Formater.GetMonthName(date) + " " + date.Year,
                            Id = diningBoarder.DiningBoarderNo,
                            DiningMeal = diningMeals.OrderBy(x => x.MealSequence).ToList()
                        };
                        if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                        {
                            diningBoarderBillDetailsVM.BoarderName = diningBoarder.BoarderName;
                        }
                        else if (diningBoarder.PersonTypeId == (byte)PersonType.NonEmployee)
                        {
                            diningBoarderBillDetailsVM.BoarderName = diningBoarder.BoarderName;
                        }
                        else
                        {
                            diningBoarderBillDetailsVM.BoarderName = diningBoarder.BoarderName;
                        };
                        List<DiningMealAttendance> diningMealManages = await diningMealAttendanceRepository.FilterListAsync(x =>
                        x.InstituteId == diningBoarder.InstituteId && x.CampusId == diningBoarder.CampusId
                        && x.MealDate.Month == date.Month && x.MealDate.Year == date.Year);

                        foreach (DiningMealAttendance diningMealManage in diningMealManages)
                        {
                            var individualBorderRecord = JsonConvert
                                .DeserializeObject<List<BoarderWithTakenMealVM>>(diningMealManage.BoarderWithTakenMeal);
                            MealWithDate mealWithDate = new MealWithDate();
                            mealWithDate.MealDate = Formater.FormatDateddMMyyyy(diningMealManage.MealDate) + " - " +
                                Formater.GetDayShortName(diningMealManage.MealDate);
                            var data = individualBorderRecord.Where(x => x.BoarderId == diningBoarder.Id).FirstOrDefault();
                            if (data != null && HasTakenMeal(data, diningMeals))
                            {
                                mealWithDate.TakenMeals.AddRange(GetBorderMealObject(data, diningMeals, true));
                                mealWithDate.TotalMeal = mealWithDate.TakenMeals.Sum(x => x.MealSize);
                                diningBoarderBillDetailsVM.MealWithDates.Add(mealWithDate);
                            }
                        }
                        DiningBillDetails diningBillDetails1 = diningBillDetails.FirstOrDefault(x => x.BoarderId == diningBoarder.Id);
                        if (diningBillDetails1 != null)
                        {
                            var data = JsonConvert
                                .DeserializeObject<BoarderWithTakenMealVM>(diningBillDetails1.MealAccounts);
                            diningBoarderBillDetailsVM.Summery.AddRange(GetBorderMealObject(data, diningMeals, true));
                            diningBoarderBillDetailsVM.SummeryTotal = diningBoarderBillDetailsVM.Summery.Sum(x => x.MealSize);
                            diningBoarderBillDetailsVM.BoarderTakenMealInMonth = diningBillDetails1.TotalMeal;
                            diningBoarderBillDetailsVM.BoarderBillInMonth = diningBillDetails1.TotalBill;
                            diningBoarderBillDetailsVM.MealRateInMonth = diningBill.MealRate != null ? (decimal)diningBill.MealRate : 0;
                        }
                        response.ResponseObj = diningBoarderBillDetailsVM;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any boarder";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public IEnumerable<Statement> RunningTotal(List<Statement> diningBoarderStatements)
        {
            decimal runningTotal = 0;
            foreach (var diningBoarderStatement in diningBoarderStatements)
            {
                runningTotal = runningTotal + Convert.ToDecimal((diningBoarderStatement.Payable - diningBoarderStatement.Paid));
                diningBoarderStatement.Balance = runningTotal;
                yield return diningBoarderStatement;
            }
        }
        public List<TakenMeal> GetBorderMealObject(BoarderWithTakenMealVM mealCountVM, List<DiningMeal> diningMeals, bool isWithMealValue)
        {
            List<TakenMeal> list = new List<TakenMeal>();
            var keys = Enum.GetValues(typeof(DiningMealNumber));

            foreach (var key in mealCountVM.GetType().GetProperties())
            {
                if (key.GetIndexParameters().Length > 0)
                {
                    continue;
                }
                decimal value = Convert.ToDecimal(key.GetValue(mealCountVM, null));
                if (value > 0)
                {
                    if (key.Name == "BoarderId")
                    {
                        continue;
                    }
                    var returnClass = new TakenMeal();
                    foreach (var key1 in keys)
                    {
                        if (key1.ToString() == key.Name)
                        {
                            returnClass.DiningMealNumberId = (byte)(int)key1;
                            break;
                        }
                    }
                    DiningMeal diningMeal = diningMeals.Find(e => e.DiningMealNumberId == returnClass.DiningMealNumberId);
                    returnClass.MealSize = isWithMealValue ? value : (int)(value / diningMeal.MealSize);
                    returnClass.MealSequence = diningMeal.MealSequence;
                    list.Add(returnClass);
                }
                else
                {
                    foreach (var key1 in keys)
                    {
                        if (key1.ToString() == key.Name)
                        {
                            foreach (var diningMeal in diningMeals)
                            {
                                if (diningMeal.DiningMealNumberId == (byte)(int)key1)
                                {
                                    var returnClass = new TakenMeal();
                                    returnClass.MealSequence = diningMeal.MealSequence;
                                    returnClass.MealSize = 0;
                                    list.Add(returnClass);
                                    break;
                                }
                            }
                            break;
                        }
                    }
                }
            }
            return list.OrderBy(x => x.MealSequence).ToList();
        }
        public bool HasTakenMeal(BoarderWithTakenMealVM boarderWithTakenMealVM, List<DiningMeal> diningMeals)
        {
            bool result = false;
            foreach (DiningMeal diningMeal in diningMeals)
            {
                result = (decimal)boarderWithTakenMealVM[Formater.GetEnumValueDescription<DiningMealNumber>(diningMeal.DiningMealNumberId)] > 0;
                if (result)
                    break;
            }
            return result;
        }
        public async Task<ResponseMessage> SearchDeclarDiningBill(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<DiningBill> diningBills = await DataController.GetDataList<DiningBill>(token);
                if (diningBills.Count > 0)
                {
                    response.StatusCode = (byte)StatusCode.Success;
                    response.ResponseObj = diningBills.Where(x => x.Status == (byte)DiningBillStatus.Declared);
                }
                else
                {
                    response.Message = "Not found any declar month of dining bill!";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningBillDetails(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.GetAsync();
                if (diningBillDetails.Count > 0)
                {
                    response.StatusCode = (byte)StatusCode.Success;
                    response.ResponseObj = diningBillDetails;
                }
                else
                {
                    response.Message = "Not found any declar month of dining bill!";
                    response.StatusCode = (byte)StatusCode.NotFound;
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
