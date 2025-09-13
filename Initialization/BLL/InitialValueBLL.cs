using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Initialization.Common;
using Newtonsoft.Json;
using System.Dynamic;
using System.Transactions;

namespace Initialization.BLL
{
    public class InitialValueBLL
    {
        private readonly IRepository<InitialValue> initialValueRepository;
        private readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
        AuditLog auditLog = new AuditLog();

        public InitialValueBLL(IRepository<InitialValue> initialValueRepository, IRepository<InitialValueDetails> initialValueDetailsRepository)
        {
            this.initialValueRepository = initialValueRepository;
            this.initialValueDetailsRepository = initialValueDetailsRepository;
        }
        public async Task<ResponseMessage> CreateInitialValue(InitialValueAddViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InitialValue>
                    (await initialValueRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<InitialValueDetails>
                    (await initialValueDetailsRepository.GetAsync()));
                if (model.InitialValueAddDetails.Count > 0)
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InitialValue initialValue = new InitialValue()
                        {
                            Id = codeAndId.Id + 1,
                            CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            InstituteId = token.InstituteID,
                            InitialValueNo = codeAndId.No,
                            InitialValueType = model.InitialValueType,
                            Date = AppHelper.GetDateWithTimeSpan(model.Date),
                            Note = model.Note,
                            ClassSettingId = model.ClassSettingId,
                            Status = (byte)Status.InActive
                        };
                        (initialValue, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InitialValue>
                            ("Create", initialValue, token);
                        InitialValue result = await initialValueRepository.AddAsync(initialValue);
                        List<InitialValueDetails> initialValueDetails = new List<InitialValueDetails>();
                        foreach (InitialValueDetailsAddViewModel item in model.InitialValueAddDetails)
                        {
                            if (item.PaidAmount > 0 || item.RecieveAmount > 0)
                            {
                                InitialValueDetails initialValueDetail = new InitialValueDetails
                                {
                                    Id = detailsId + 1,
                                    RecieveAmount = item.RecieveAmount,
                                    PaidAmount = item.PaidAmount,
                                    InitialValueId = result.Id,
                                    PersonId = item.PersonId,
                                    PersonType = item.Type
                                };
                                detailsId++;
                                if (item.PdfDocument != null)
                                {
                                    initialValueDetail.DocumentName = FileUploader.UploadPdf
                                        (item.PdfDocument, "InitialVlauesPdf");
                                }
                                initialValueDetails.Add(initialValueDetail);
                            }
                        }
                        List<InitialValueDetails> result2 = await initialValueDetailsRepository.AddRangeAsync(initialValueDetails);

                        if (result2.Count > 0)
                        {
                            transaction.Complete();
                            response.ResponseObj = result;
                            auditLog.Action = "Initial Value:Create record with id " + result.Id;
                            auditLog.Result = "Success";
                            response.Message = "Initial Values Created Successfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Initial Value! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateInitialValue(InitialValueAddViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model.InitialValueAddDetails.Count > 0)
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InitialValue initialValue = await initialValueRepository.GetAsync((long)model.Id);
                        InitialValue oldInitialValue = HistoryDetector.CloneObject<InitialValue>(initialValue);
                        if (initialValue != null && DataController.IsReturnable(initialValue, token))
                        {
                            initialValue.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                            initialValue.Date = model.Date;
                            initialValue.InitialValueType = model.InitialValueType;
                            initialValue.Note = model.Note;
                            List<InitialValueDetails> initialValueDetails = new List<InitialValueDetails>();
                            List<InitialValueDetails> addInitialValueDetails = new List<InitialValueDetails>();
                            long id = await IdGenerator.GenerateChildClassIdAsync<InitialValueDetails>
                                (await initialValueDetailsRepository.GetAsync());
                            foreach (InitialValueDetailsAddViewModel item in model.InitialValueAddDetails)
                            {
                                InitialValueDetails initialValueDetail = await initialValueDetailsRepository.GetAsync(item.Id);
                                if (initialValueDetail != null)
                                {
                                    initialValueDetail.RecieveAmount = item.RecieveAmount;
                                    initialValueDetail.PaidAmount = item.PaidAmount;
                                    initialValueDetail.PersonType = item.Type;
                                    if (initialValueDetail.PaidAmount == null && initialValueDetail.RecieveAmount == null)
                                    {
                                        await initialValueDetailsRepository.DeleteAsync(initialValueDetail);
                                        FileDeleter.DeleteFormCDrive(initialValueDetail.DocumentName, "InitialVlauesPdf");
                                    }
                                    else
                                    {
                                        if (initialValueDetail.DocumentName != null && item.DocumentName == null)
                                        {
                                            FileDeleter.DeleteFormCDrive(initialValueDetail.DocumentName, "InitialVlauesPdf");
                                            initialValueDetail.DocumentName = null;
                                        }
                                        if (item.PdfDocument != null)
                                        {
                                            if (initialValueDetail.DocumentName != null)
                                            {
                                                FileDeleter.DeleteFormCDrive(initialValueDetail.DocumentName, "InitialVlauesPdf");
                                            }
                                            initialValueDetail.DocumentName = FileUploader.UploadPdf(item.PdfDocument, "InitialVlauesPdf");
                                        }
                                        initialValueDetails.Add(initialValueDetail);
                                    }
                                }
                                else
                                {
                                    if (item.PaidAmount > 0 || item.RecieveAmount > 0)
                                    {
                                        InitialValueDetails addInitialValueDetail = new InitialValueDetails
                                        {
                                            Id = id + 1,
                                            RecieveAmount = item.RecieveAmount,
                                            PaidAmount = item.PaidAmount,
                                            InitialValueId = initialValue.Id,
                                            PersonId = item.PersonId,
                                            PersonType = item.Type
                                        };
                                        id++;
                                        if (item.PdfDocument != null)
                                        {
                                            initialValueDetail.DocumentName = FileUploader.UploadPdf(item.PdfDocument, "InitialVlauesPdf");
                                        }
                                        addInitialValueDetails.Add(addInitialValueDetail);
                                    }
                                }
                            }
                            InitialValue result = null;
                            HistoryDetector.ObjectChangeDetector<InitialValue>(oldInitialValue, initialValue, token, out bool isChanges, auditLog);
                            if (isChanges)
                            {
                                result = await initialValueRepository.UpdateAsync(initialValue);
                            }
                            List<InitialValueDetails> result2 = await initialValueDetailsRepository.UpdateRangeAsync(initialValueDetails);
                            await initialValueDetailsRepository.AddRangeAsync(addInitialValueDetails);
                            if (result2.Count > 0)
                            {
                                transaction.Complete();
                                response.ResponseObj = result;
                                response.Message = "Initial Values updated Successfull.";
                                auditLog.Result = "Success";
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        else
                        {
                            response.Message = "Initial Values no found.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Initial Value! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteInitialValue(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    InitialValue initialValue = await initialValueRepository.GetAsync(id);
                    if (initialValue != null)
                    {
                        await initialValueRepository.DeleteAsync(initialValue);
                        List<InitialValueDetails> lstInitialValues = await initialValueDetailsRepository
                            .FilterListAsync(x => x.InitialValueId == id);
                        await initialValueDetailsRepository.DeleteRangeAsync(lstInitialValues);
                        response.Message = "Initial Value Deleted Successfully.";
                        auditLog.Action = "Initial Value:Delete record with id " + initialValue.Id;
                        auditLog.Result = "Success";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = initialValue;
                    }
                    else
                    {
                        response.Message = "Not found any initial value";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchInitialValueForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<InitialValue> initialValues, long count) = await TableDataProvider.GetTableData2<InitialValue>(request.Content, token);
                List<InitialValueTableDataViewModel> initialValueTableDataViewModels = new List<InitialValueTableDataViewModel>();

                if (initialValues.Count > 0)
                {
                    foreach (InitialValue initialValue in initialValues)
                    {
                        IEnumerable<InitialValueDetails> initialValueDetails = await initialValueDetailsRepository
                            .FilterListAsync(e => e.InitialValueId == initialValue.Id);
                        InitialValueTableDataViewModel initialValueTableDataViewModel = new InitialValueTableDataViewModel
                        {
                            Id = initialValue.Id,
                            InitialValueNo = initialValue.InitialValueNo,
                            InitialValueTypeName = Formater.GetEnumValueDescription<InitialValueType>(initialValue.InitialValueType),
                            DateString = Formater.FormatDateddMMyyyy(initialValue.Date),
                            Date = initialValue.Date,
                            NumOfPerson = initialValueDetails.Count(),
                            TotalDebitAmount = initialValueDetails.Sum(e => e.PaidAmount),
                            TotalCreditAmount = initialValueDetails.Sum(e => e.RecieveAmount),
                            InstituteId = initialValue.InstituteId,
                            CampusId = initialValue.CampusId,
                            Status = initialValue.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(initialValue.Status)
                        };
                        initialValueTableDataViewModels.Add(initialValueTableDataViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = initialValueTableDataViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, InitialValue>(request.Content, "Status", token),
                    typeOptions = TableDataProvider.GetAllStatusWithValue<InitialValueType, InitialValue>(request.Content, "InitialValueType", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchInitialValue(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    InitialValue initialValue = await initialValueRepository.GetAsync(id);
                    if (initialValue != null && DataController.IsReturnable(initialValue, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = initialValue;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<InitialValue> initialValues = await DataController.GetDataList<InitialValue>(token);
                    if (initialValues.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = initialValues;
                    }
                    else
                    {
                        response.Message = "Not found any Initial Value";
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
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    InitialValue initialValue = await initialValueRepository.GetAsync(id);

                    if (initialValue != null && DataController.IsReturnable(initialValue, token))
                    {
                        InitialValueTableDataViewModel initialValueTableDataViewModel = new InitialValueTableDataViewModel
                        {
                            Id = initialValue.Id,
                            InitialValueNo = initialValue.InitialValueNo,
                            InitialValueTypeName = Formater.GetEnumValueDescription<InitialValueType>(initialValue.InitialValueType),
                            DateString = Formater.FormatDateddMMyyyy(initialValue.Date),
                            ActionHistory = await HistoryDetector.GetHistory(initialValue.ActionHistory, accessToken),
                            Status = initialValue.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(initialValue.Status)
                        };
                        List<InitialValueForDetailsViewModel> initialValueForDetailsViewModels = new List<InitialValueForDetailsViewModel>();
                        IEnumerable<InitialValueDetails> initialValueDetails = await initialValueDetailsRepository.FilterListAsync
                            (e => e.InitialValueId == initialValue.Id);

                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                        foreach (InitialValueDetails item in initialValueDetails)
                        {
                            InitialValueForDetailsViewModel initialValueForDetailsViewModel = new InitialValueForDetailsViewModel()
                            {
                                PersonName = users.Find(x => x.Id == item.PersonId).FullName,
                                CreditAmount = item.RecieveAmount != null ? item.RecieveAmount : 0,
                                DebitAmount = item.PaidAmount != null ? item.PaidAmount : 0
                            };
                            initialValueForDetailsViewModels.Add(initialValueForDetailsViewModel);
                        };

                        initialValueTableDataViewModel.InitialValueDetails = initialValueForDetailsViewModels;
                        response.ResponseObj = initialValueTableDataViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Initial Value";
                    }
                    auditLog.Result = "Success";
                    auditLog.Action = "InitialValue:Search Details for id " + id;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchInitialValueAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var setting = new { id = 0, type = 0, classId = 0 };
                dynamic data = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                dynamic searchData = new ExpandoObject();
                searchData.id = data.id;
                searchData.type = data.type;
                searchData.classId = data.classId;
                long classId = searchData.classId;

                List<InitialValueDetailsAddViewModel> initialValueDetails = new List<InitialValueDetailsAddViewModel>();
                InitialValue initialValue = new InitialValue();
                InitialValueAddViewModel initialValueAddViewModel = new InitialValueAddViewModel();
                List<InitialValueDetails> foundDetails = new List<InitialValueDetails>();

                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                List<DiningBoarderExternal> diningBoarderExternals = await ApiHelper.ApiPostAsync<List<DiningBoarderExternal>>("0", "DiningBoarderExternal/search", accessToken);

                if (searchData.id > 0)
                {
                    initialValue = await initialValueRepository.GetAsync((long)searchData.id);
                    foundDetails = initialValueDetailsRepository.GetAsync().Result
                        .Where(x => x.InitialValueId == searchData.id).ToList();
                    searchData.type = initialValue.InitialValueType;
                    initialValueAddViewModel.Id = initialValue.Id;
                    initialValueAddViewModel.CampusId = initialValue.CampusId;
                    initialValueAddViewModel.InitialValueType = initialValue.InitialValueType;
                    initialValueAddViewModel.Note = initialValue.Note;
                    initialValueAddViewModel.Date = initialValue.Date;
                }
                if (searchData.type == (byte)InitialValueType.InternalTransfer)
                {
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    users = users.Where(x => x.InstituteId != 0 && x.CampusId != 0).ToList();
                    foreach (UserViewModel user in users)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = (long)user.Id,
                            PersonNo = user.UserNo,
                            PersonName = user.FullName,
                            Type = "U"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails.Where(x => x.PersonId == user.Id).FirstOrDefault();
                            initialValueDetailsAddViewModel = AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                if (searchData.type == (byte)InitialValueType.ExternalTransfer)
                {
                    List<ExternalPerson> externalPersons = await ApiHelper.ApiPostAsync<List<ExternalPerson>>("0", "ExternalPerson/search", accessToken);
                    List<SupplierCompany> supplierCompanies = await ApiHelper.ApiPostAsync<List<SupplierCompany>>("0", "SupplierCompany/search", accessToken);
                    foreach (ExternalPerson externalPerson in externalPersons)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = externalPerson.Id,
                            PersonNo = externalPerson.ExternalPersonNo,
                            PersonName = externalPerson.ExternalPersonName,
                            Type = "A"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails.Where(x => x.PersonId == externalPerson.Id && x.PersonType == "A").FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                    foreach (SupplierCompany supplierCompany in supplierCompanies)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = supplierCompany.Id,
                            PersonNo = supplierCompany.SupplierCompanyNo,
                            PersonName = supplierCompany.CompanyName,
                            Type = "B"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == supplierCompany.Id && x.PersonType == "B").FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.BankTransfer)
                {
                    List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    foreach (BankAccount bankAccount in bankAccounts)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = bankAccount.Id,
                            PersonNo = bankAccount.BankAccountNo,
                            PersonName = bankAccount.AccountNo + " - " + bankAccount.AccountName + " - " + bankAccount.BankName
                            + ", " + bankAccount.BranchName,
                            Type = "B"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == bankAccount.Id).FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.MobileBankingTransfer)
                {
                    List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
                    foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = mobileBankingAccount.Id,
                            PersonNo = mobileBankingAccount.MobileBankingAccountNo,
                            PersonName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo,
                            Type = "MB"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == mobileBankingAccount.Id).FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.Fee)
                {
                    if (classId == 0 && foundDetails.Any())
                    {
                        Student student = students.Find(x => x.Id == foundDetails.First().PersonId);
                        //Student student = await studentRepository.GetAsync(foundDetails.First().PersonId);
                        classId = student.ClassSettingId;
                    }
                    students = students.FindAll(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)StudentStatus.Student && x.ClassSettingId == classId);
                    //List<Student> students = await studentRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    //    && x.CampusId == token.CampusID && x.Status == (byte)StudentStatus.Student && x.ClassSettingId == classId);
                    foreach (Student student in students)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = student.Id,
                            PersonNo = student.StudentNo,
                            PersonName = student.StudentName,
                            Type = "S"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails.Where(x => x.PersonId == student.Id).FirstOrDefault();
                            if (exitenseData != null)
                            {
                                initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                            }
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.Donation)
                {
                    List<Donor> donors = await ApiHelper.ApiPostAsync<List<Donor>>("0", "Donor/search", accessToken);

                    //IEnumerable<Donor> donors = await donorRepository.GetAsync();
                    foreach (Donor donor in donors)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = donor.Id,
                            PersonNo = donor.DonorNo,
                            PersonName = donor.Name,
                            Type = "DO"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == donor.Id).FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.DiningBill)
                {
                    List<DiningBoarder> diningBoarders = await ApiHelper.ApiPostAsync<List<DiningBoarder>>("0", "DiningBoarder/search", accessToken);
                    foreach (DiningBoarder diningBoarder in diningBoarders)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = diningBoarder.Id,
                            PersonNo = diningBoarder.DiningBoarderNo
                        };
                        if (diningBoarder.BoarderTypeId == (byte)BoarderType.Employee)
                        {
                            Employee employee = employees.Find(x => x.Id == diningBoarder.DiningBoarderId);
                            //Employee employee = await employeeRepository.GetAsync(diningBoarder.DiningBoarderId);
                            initialValueDetailsAddViewModel.PersonName = employee.EmployeeName;
                            initialValueDetailsAddViewModel.Type = "TCHR";
                            if (searchData.id > 0)
                            {
                                InitialValueDetails exitenseData = foundDetails
                                    .Where(x => x.PersonId == diningBoarder.Id && x.PersonType == "TCHR").FirstOrDefault();
                                initialValueDetailsAddViewModel =
                                    AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                            }
                        }
                        else if (diningBoarder.BoarderTypeId == (byte)BoarderType.Student)
                        {
                            Student student = students.Find(x => x.Id == diningBoarder.DiningBoarderId);
                            //Student student = await studentRepository.GetAsync(diningBoarder.DiningBoarderId);
                            initialValueDetailsAddViewModel.PersonName = student.StudentName;
                            initialValueDetailsAddViewModel.Type = "STU";
                            if (searchData.id > 0)
                            {
                                InitialValueDetails exitenseData = foundDetails
                                    .Where(x => x.PersonId == diningBoarder.Id && x.PersonType == "STU").FirstOrDefault();
                                initialValueDetailsAddViewModel =
                                    AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                            }
                        }
                        else
                        {
                            DiningBoarderExternal external = diningBoarderExternals.Find(x => x.Id == diningBoarder.DiningBoarderId);
                            //DiningBoarderExternal external = await diningBoarderExternalRepository.GetAsync(diningBoarder.DiningBoarderId);
                            initialValueDetailsAddViewModel.PersonName = external.Name;
                            initialValueDetailsAddViewModel.Type = "EXT";
                            if (searchData.id > 0)
                            {
                                InitialValueDetails exitenseData = foundDetails
                                    .Where(x => x.PersonId == diningBoarder.Id && x.PersonType == "EXT").FirstOrDefault();
                                initialValueDetailsAddViewModel =
                                    AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                            }
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.SalaryPayment)
                {
                    employees = employees.FindAll(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);

                    //List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    //    && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);
                    foreach (Employee employee in employees)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = employee.Id,
                            PersonNo = employee.EmployeeNo,
                            PersonName = employee.EmployeeName,
                            Type = "EMP"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == employee.Id && x.PersonType == "EMP").FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.AllowancePayment)
                {
                    employees = employees.FindAll(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);

                    //List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    //    && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);
                    foreach (Employee employee in employees)
                    {
                        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                        {
                            PersonId = employee.Id,
                            PersonNo = employee.EmployeeNo,
                            PersonName = employee.EmployeeName,
                            Type = "EMPL"
                        };
                        if (searchData.id > 0)
                        {
                            InitialValueDetails exitenseData = foundDetails
                                .Where(x => x.PersonId == employee.Id && x.PersonType == "EMPL").FirstOrDefault();
                            initialValueDetailsAddViewModel =
                                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                        }
                        initialValueDetails.Add(initialValueDetailsAddViewModel);
                    }
                }
                initialValueAddViewModel.InitialValueAddDetails = initialValueDetails.OrderBy(x => x.Type).ToList();
                response.ResponseObj = new { classId = classId, initialValueAddViewModel = initialValueAddViewModel };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public InitialValueDetailsAddViewModel AssignValueToInitialValueDetailsAddViewModel(
            InitialValueDetailsAddViewModel model, InitialValueDetails exitenseData)
        {
            if (exitenseData != null)
            {
                model.Id = exitenseData.Id;
                model.RecieveAmount = exitenseData.RecieveAmount;
                model.PaidAmount = exitenseData.PaidAmount;
                model.DocumentName = exitenseData.DocumentName;
            }
            return model;
        }
        public async Task<ResponseMessage> SearchInitialDetails(RequestMessage requestObject, ResponseMessage response)
        {
            try
            {
                List<InitialValueDetails> initialValueDetails = await initialValueDetailsRepository.GetAsync();
                response.ResponseObj = initialValueDetails;
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
    }
}
