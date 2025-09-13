using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Fee.Common;
using Newtonsoft.Json;

namespace Fee.BLL
{
    public class StudentStatementBLL
    {
        private readonly IRepository<FeePayable> feepayableRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;

        public StudentStatementBLL(IRepository<FeePayable> feePayableRepository,
            IRepository<FeeCollection> feeCollectionRepository, IRepository<Fees> feeRepository,
            IRepository<FeeDeduction> feeDeductionRepository)
        {
            this.feepayableRepository = feePayableRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeRepository = feeRepository;
            this.feeDeductionRepository = feeDeductionRepository;
        }
        public async Task<ResponseMessage> GetStudentStatement(StudentStateMentSearchViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(model.StudentId.ToString(), "Student/searchDetails", accessToken);

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                //Student student = await studentRepository.FilterOneAsync(x =>
                //x.Id == model.StudentId);
                if (studentDetails != null && DataController.IsReturnable(studentDetails.studentDetais, token))
                {
                    List<InitialValue> initialValues = await ApiHelper.ApiPostAsync<List<InitialValue>>("0", "InitialValue/search", accessToken);

                    initialValues = initialValues.FindAll(x => x.Status == (byte)Status.Active
                            && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill)
                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                    //List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x => x.Status == (byte)Status.Active
                    //        && (x.InitialValueType == (byte)InitialValueType.Fee || x.InitialValueType == (byte)InitialValueType.DiningBill)
                    //        && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    List<DiningBoarder> diningBoarders = await ApiHelper.ApiPostAsync<List<DiningBoarder>>("0", "DiningBoarder/search", accessToken);

                    DiningBoarder diningBoarder = diningBoarders.Find(x =>
                        x.DiningBoarderId == model.StudentId && x.BoarderTypeId == (byte)DiningBoarderType.Student);
                    //DiningBoarder diningBoarder = await diningBoarderRepository.FilterOneAsync(x =>
                    //    x.DiningBoarderId == student.Id && x.BoarderTypeId == (byte)DiningBoarderType.Student);
                    List<InitialValueDetails> initialValuesDetails = new List<InitialValueDetails>();
                    List<InitialValueDetails> lstInitialValuesDetails = await ApiHelper.ApiPostAsync<List<InitialValueDetails>>("0", "InitialValue/initialDetails", accessToken);

                    foreach (InitialValue initialValue in initialValues)
                    {
                        if (initialValue.InitialValueType == (byte)InitialValueType.Fee)
                        {
                            InitialValueDetails details = lstInitialValuesDetails.Find(x => x.InitialValueId == initialValue.Id && x.PersonId == studentDetails.studentDetais.StudentId);
                            if (details != null)
                                initialValuesDetails.Add(details);
                        }
                        else
                        {
                            if (diningBoarder != null)
                            {
                                InitialValueDetails details = lstInitialValuesDetails.Find(x => x.InitialValueId == initialValue.Id && x.PersonId == diningBoarder.Id);
                                if (details != null)
                                    initialValuesDetails.Add(details);
                            }
                        }
                    }

                    List<FeePayable> feePayables = await feepayableRepository.FilterListAsync(x =>
                    x.StudentId == model.StudentId);

                    List<FeeCollection> feeCollections = new List<FeeCollection>();
                    List<FeeDeduction> feeDeductions = new List<FeeDeduction>();
                    //if (student.ApplicantId > 0)
                    //{
                    //    List<FeeCollection> feeCollectionsWehnApplicant = await feeCollectionRepository.FilterListAsync(x =>
                    //    x.StudentOrApplicantId == student.ApplicantId && x.Status == (byte)FeeCollectionStatus.Approved
                    //    && x.feei);
                    //    feeCollections.AddRange(feeCollectionsWehnApplicant);
                    //}

                    List<FeeCollection> feeCollectionsWhenStudent = await feeCollectionRepository.FilterListAsync(x =>
                    x.StudentId == model.StudentId && x.Status == (byte)FeeCollectionStatus.Approved);
                    feeCollections.AddRange(feeCollectionsWhenStudent);

                    List<FeeDeduction> feeDeductionsWhenStudent = await feeDeductionRepository.FilterListAsync(x =>
                    x.StudentId == model.StudentId && x.Status == (byte)FeeCollectionStatus.Approved);
                    feeDeductions.AddRange(feeDeductionsWhenStudent);

                    StudentStateMentViewModel studentStateMentViewModel = new StudentStateMentViewModel();
                    List<Statement> statements = new List<Statement>();
                    foreach (InitialValueDetails item in initialValuesDetails)
                    {
                        InitialValue initialValue = initialValues.Find(x => x.Id == item.InitialValueId);
                        Statement statement = new Statement
                        {
                            DateTime = AppHelper.GetDateWithTimeSpan(initialValue.Date),
                            Payable = item.RecieveAmount > 0 ? (decimal)item.RecieveAmount : (decimal)0,
                            PersonId = item.PersonId,
                            Paid = item.PaidAmount > 0 ? (decimal)item.PaidAmount : (decimal)0,
                            Instruments = initialValue.InitialValueNo,
                            Particulars = item.RecieveAmount > 0 ? "Payable as initial value" : "Paid as initial value",
                            Type = (byte)StatementDataType.InitialValue
                        };
                        statements.Add(statement);
                    }
                    foreach (FeePayable feePayable in feePayables)
                    {
                        Statement statement = new Statement
                        {
                            DateTime = AppHelper.GetDateWithTimeSpan(feePayable.AppliedDate),
                            Payable = feePayable.FeeAmount,
                            PersonId = feePayable.StudentId,
                            Paid = 0,
                            Instruments = feePayable.FeePayableNo,
                            Particulars = "Payable as " + (feePayable.FeeId > 3 ? feeRepository.Get(feePayable.FeeId).FeeName :
                                Formater.GetEnumValueDescription<FeeTypes>((int)feePayable.FeeId)),
                            Type = (byte)StatementDataType.FeePayable
                        };
                        if (!AppHelper.IsAdmissionApplicationAdmissionTestFee(feePayable.FeeId))
                        {
                            statement.Particulars += " for ";
                            if (feePayable.ApplicableTypeId == (byte)ApplicableType.AcademicYearly)
                            {
                                AcademicYear academicYear = await DataController.GetCampusDataIfHasElseInstituteData<AcademicYear>(x =>
                                    x.StartDate.Date == feePayable.ApplicableFor.Date, token);

                                statement.Particulars += " academic year " + academicYear.YearName;
                            }
                            else if (feePayable.ApplicableTypeId == (byte)ApplicableType.Yearly)
                            {
                                statement.Particulars += feePayable.ApplicableFor.Year;
                            }
                            else
                            {
                                statement.Particulars += Formater.GetMonthName(feePayable.ApplicableFor) + '-' + feePayable.ApplicableFor.Year;
                            }
                        }
                        statements.Add(statement);
                    }
                    foreach (FeeCollection feeCollection in feeCollections)
                    {
                        Statement statement = new Statement
                        {
                            Id = feeCollection.Id,
                            DateTime = AppHelper.GetDateWithTimeSpan(feeCollection.CollectedDate),
                            Payable = 0,
                            PersonId = feeCollection.StudentId,
                            Paid = feeCollection.Amount,
                            Instruments = feeCollection.FeeCollectionNo,
                            Particulars = "Paid to " + $"{users.Find(x => x.Id == feeCollection.CollectedBy).FullName} as fee/s({feeCollection.Note})",
                            Type = (byte)StatementDataType.FeeCollection
                        };
                        statements.Add(statement);
                    }
                    foreach (FeeDeduction feeDeduction in feeDeductions)
                    {
                        Statement statement = new Statement
                        {
                            Id = feeDeduction.Id,
                            DateTime = AppHelper.GetDateWithTimeSpan(feeDeduction.DeductedDate),
                            Payable = 0,
                            PersonId = feeDeduction.StudentId,
                            Paid = feeDeduction.Amount,
                            Instruments = feeDeduction.FeeDeductionNo,
                            Particulars = "Waiver by " + $"{users.Find(x => x.Id == feeDeduction.DeductedBy).FullName} as fee deduction ({feeDeduction.Note})",
                            Type = (byte)StatementDataType.FeeCollection
                        };
                        statements.Add(statement);
                    }
                    List<InventorySales> inventorySales = await ApiHelper.ApiPostAsync<List<InventorySales>>("0", "InventorySales/search", accessToken);

                    inventorySales = inventorySales.FindAll(x =>
                        x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == model.StudentId);
                    //List<InventorySales> inventorySales = await inventorySalesRepository.FilterListAsync(x =>
                    //    x.CustomerType == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.Customer) == student.Id);
                    foreach (InventorySales inventorySale in inventorySales)
                    {
                        Statement statement = new Statement
                        {
                            Id = inventorySale.Id,
                            DateTime = AppHelper.GetDateWithTimeSpan(inventorySale.SalesDate),
                            Payable = inventorySale.TotalBill,
                            PersonId = Convert.ToInt64(inventorySale.CustomerId),
                            Paid = 0,
                            Instruments = inventorySale.InventorySalesNo,
                            Particulars = $"Paid to {users.Find(x => x.Id == inventorySale.ObjActionHistory.CreatedBy).FullName} " +
                            $"as inventory sale ({ inventorySale.Note })",
                            Type = (byte)StatementDataType.InventorySales
                        };
                        statements.Add(statement);
                    }
                    List<InventoryCollection> inventoryCollections = await ApiHelper.ApiPostAsync<List<InventoryCollection>>("0", "InventoryCollection/search", accessToken);

                    inventoryCollections = inventoryCollections.FindAll(x =>
                        x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == model.StudentId);
                    //List<InventoryCollection> inventoryCollections = await inventoryCollectionRepository.FilterListAsync(x =>
                    //    x.CustomerTypeId == (byte)InventoryCustormerType.Student && Convert.ToInt64(x.CustomerId) == student.Id);
                    foreach (InventoryCollection inventoryCollection in inventoryCollections)
                    {
                        Statement statement = new Statement
                        {
                            Id = inventoryCollection.Id,
                            DateTime = AppHelper.GetDateWithTimeSpan(inventoryCollection.CollectionDate),
                            Payable = 0,
                            PersonId = Convert.ToInt64(inventoryCollection.CustomerId),
                            Paid = inventoryCollection.Amount,
                            Instruments = inventoryCollection.InventoryCollectionNo,
                            Particulars = $"Paid to {users.Find(x => x.Id == inventoryCollection.ObjActionHistory.CreatedBy).FullName} " +
                            $"as inventory collection ({ inventoryCollection.Note })",
                            Type = (byte)StatementDataType.InventoryCollection
                        };
                        statements.Add(statement);
                    }
                    //if (await decisionMakingBLL.IsShowDinningBillInStudentStatement(token) && diningBoarder != null)
                    //{
                    if (diningBoarder != null)
                    {
                        List<DiningBillDetails> diningBillDetails = await ApiHelper.ApiPostAsync<List<DiningBillDetails>>("0", "DiningBillDetails/search", accessToken);

                        List<DiningBillCollection> diningBillCollections = await ApiHelper.ApiPostAsync<List<DiningBillCollection>>("0", "DiningBillCollection/search", accessToken);

                        diningBillDetails = diningBillDetails.FindAll(x => x.BoarderId == diningBoarder.Id);
                        //List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository
                        //    .FilterListAsync(x => x.BoarderId == diningBoarder.Id);
                        diningBillCollections = diningBillCollections.FindAll(x => x.BoarderId == diningBoarder.Id);
                        //List<DiningBillCollection> diningBillCollections = await diningBillCollectionRepository
                        //    .FilterListAsync(x => x.BoarderId == diningBoarder.Id);
                        List<DiningBill> diningBills = await ApiHelper.ApiPostAsync<List<DiningBill>>("0", "DiningBill/search", accessToken);

                        foreach (DiningBillDetails item in diningBillDetails)
                        {
                            DiningBill diningBill = diningBills.Find(x => x.Id == item.DiningBillId);
                            //DiningBill diningBill = await diningBillRepository.GetAsync(item.DiningBillId);
                            Statement statement = new Statement
                            {
                                DateTime = AppHelper.GetDateWithTimeSpan((DateTime)diningBill.AppliedDate),
                                Payable = item.TotalBill,
                                PersonId = item.BoarderId,
                                Paid = 0,
                                Instruments = diningBill.DiningBillNo,
                                Particulars = "Payable as dining bill of " + Formater.GetMonthName(diningBill.BillMonth) + "-" +
                                    diningBill.BillMonth.Year,
                                Type = (byte)StatementDataType.DiningBill
                            };
                            statements.Add(statement);
                        }
                        foreach (DiningBillCollection item in diningBillCollections)
                        {
                            Statement statement = new Statement
                            {
                                Id = item.Id,
                                DateTime = AppHelper.GetDateWithTimeSpan(item.CollectionDate),
                                Payable = 0,
                                PersonId = item.BoarderId,
                                Paid = item.Amount,
                                Instruments = item.DiningBillCollectionNo,
                                Particulars = $"Paid to {users.Find(x => x.Id == item.ObjActionHistory.CreatedBy).FullName} as dining bill" + "(" + item.Note + ")",
                                Type = (byte)StatementDataType.DiningBillCollection
                            };
                            statements.Add(statement);
                        }
                    }
                    //}
                    //RequestMessage requestMessage = new RequestMessage();
                    //requestMessage.Content = JsonConvert.SerializeObject(student.Id);
                    //await studentsBLL.SearchStudentDetails(requestMessage, response, token, httpRequest);
                    //studentStateMentViewModel.StudentDetails = (StudentFullDetailsViewModel)response.ResponseObj;
                    studentStateMentViewModel.StudentDetails = studentDetails;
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
                                DateTime = AppHelper.GetDateWithTimeSpan(
                                    beforRecord.OrderBy(x => x.DateTime).LastOrDefault().DateTime),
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
                        studentStateMentViewModel.Statements = result;
                        studentStateMentViewModel.TotalPaid = result.Sum(x => x.Paid);
                        studentStateMentViewModel.TotalPayable = result.Sum(x => x.Payable);
                        studentStateMentViewModel.TotalBalance = studentStateMentViewModel.TotalPayable -
                            studentStateMentViewModel.TotalPaid;

                        List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);

                        ReportTemplate report = reportTemplates.Find(x => x.CampusId == token.CampusID && x.InstituteId == token.InstituteID
                            && x.ReportId == (byte)Reports.StudentStatement);

                        //ReportTemplate report = await reportRepository.FilterOneAsync(x =>
                        //    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.ReportId == (byte)Reports.StudentStatement);
                        if (report == null)
                        {
                            report = reportTemplates.Find(x => x.InstituteId == 0
                            && x.CampusId == 0 && x.ReportId == (byte)Reports.StudentStatement);
                        }
                        CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(studentDetails.studentDetais.CampusId.ToString(), "Campuses/search", accessToken);

                        //var campus = await campusRepository.GetAsync(studentDetails.studentDetais.CampusId);
                        if (report != null)
                        {
                            var data = new
                            {
                                StudentNo = studentDetails.studentDetais.StudentNo,
                                StudentName = studentDetails.studentDetais.StudentName,
                                InstituteName = studentDetails.studentDetais.InstituteName,
                                CampusName = campus.CampusName,
                                StudentAddress = "N/A",
                                StartDate = Formater.FormatDateddMMyyyy(model.FormDate),
                                EndDate = Formater.FormatDateddMMyyyy(model.ToDate),
                                FatherName = studentStateMentViewModel.StudentDetails.studentBasic.FatherName,
                                ClassName = studentStateMentViewModel.StudentDetails.studentDetais.ClassName,
                                ClassRoll = studentStateMentViewModel.StudentDetails.studentDetais.ClassRoll,
                                Mobile = studentStateMentViewModel.StudentDetails.studentDetais.MobileNo,
                                TodayDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(DateTime.UtcNow)
                            };
                            report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                        }

                        response.ResponseObj = new
                        {
                            statements = studentStateMentViewModel,
                            report = report,
                            campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any student with id " + model.StudentId;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public IEnumerable<Statement> RunningTotal(List<Statement> studentStatements)
        {
            decimal runningTotal = 0;
            foreach (var studentStatement in studentStatements)
            {
                runningTotal = runningTotal + Convert.ToDecimal((studentStatement.Payable - studentStatement.Paid));
                studentStatement.Balance = runningTotal;
                studentStatement.Date = Formater.FormatDateddMMyyyy(studentStatement.DateTime);
                yield return studentStatement;
            }
        }
        //public List<StudentStateMentViewModel> GetStudentStatement(RequestMessage requestObject)
        //{
        //    var result = await _context.ViewStudentStateMent.FromSql("StudentStateMent 6").ToList();

        //    var test = result.Where(x => x.InstituteId == Student.InstituteId && x.CampusId == Student.CampusId && x.ApplicableDate > Convert.ToDateTime("2020-01-04")).Select(e => e).ToList();

        //    List<StudentStateMentViewModel> studentStateMentViewModels = new List<StudentStateMentViewModel>();
        //    foreach (var item in RunningTotal())
        //    {
        //        foreach (var i in result)
        //        {
        //            StudentStateMentViewModel studentStateMentViewModel = new StudentStateMentViewModel()
        //            {
        //                ApplicableDate = Convert.ToDateTime(i.ApplicableDate),
        //                Paid = Convert.ToDecimal(i.Paid),
        //                Payable = Convert.ToDecimal(i.Payable),
        //                Balance = item
        //            };
        //            studentStateMentViewModels.Add(studentStateMentViewModel);
        //        }
        //    }

        //    return result;
        //}
        //        internal List<StudentStateMentViewModel> GetStudentStatement(int id)
        //        {
        //            var lst = manager.Get("Select StudentID, ApplicableDate, 'Payable as per fee setting('+  +')' as Particulars, FeeAmount Payable, 0 as Paid, " +
        //"payablefeeno as Instruments from FeePayable Where StudentID = " + id + "" +
        //"union all Select StudentID, CollectionDate, 'Collection as per details('+ Note +')' as Particulars, 0 as Payable, Amount as Paid, " +
        //" FeeCollectionNo as Instruments from FeeCollection Where StudentID = " + id + "");

        //            List<StudentStateMentViewModel> studentStateMentViewModels = new List<StudentStateMentViewModel>();
        //            foreach (var item in RunningTotal(lst))
        //            {
        //                studentStateMentViewModels.Add(item);
        //            }
        //            return studentStateMentViewModels;
        //        }
        //public IEnumerable<StudentStateMentViewModel> RunningTotal(List<StudentStateMentViewModel> result)
        //{
        //    decimal runningTotal = 0;
        //    foreach (var i in result)
        //    {
        //        runningTotal = runningTotal + Convert.ToDecimal((i.Payable -  i.Paid));
        //        StudentStateMentViewModel studentStateMentViewModel = new StudentStateMentViewModel()
        //        {
        //            ApplicableDate = Convert.ToDateTime(i.ApplicableDate),
        //            Paid = Convert.ToDecimal(i.Paid),
        //            Payable = Convert.ToDecimal(i.Payable),
        //            Balance = runningTotal,
        //            Instruments = i.Instruments,
        //            Particulars = i.Particulars
        //        };
        //        yield return studentStateMentViewModel;
        //    }
        //}
        //public IEnumerable<decimal> RunningTotal()
        //{
        //    var result = await _context.ViewStudentStateMent.FromSql("StudentStateMent 6").ToList();

        //    decimal runningTotal = 0;
        //    foreach (var i in result)
        //    {
        //        runningTotal = runningTotal + Convert.ToDecimal((i.Payable - i.Paid));
        //        yield return runningTotal;
        //    }
        //}

        ////managerCode
        //public StudentStatementManager(IConfiguration configuration, UserAuthorization token, IAuditLogBLL auditLogBLL)
        //        {
        //            manager = new AdmissionBLL.AddmissionManager(configuration, token);
        //            this.Token = token;
        //            this.auditlogBll = auditLogBLL;
        //        }

        //        internal List<StudentStateMentViewModel> GetStudentStatement(int id)
        //        {
        //            var lst = manager.Get("Select StudentID, ApplicableDate, 'Payable as per fee setting('+  +')' as Particulars, FeeAmount Payable, 0 as Paid, " +
        //"payablefeeno as Instruments from FeePayable Where StudentID = " + id + "" +
        //"union all Select StudentID, CollectionDate, 'Collection as per details('+ Note +')' as Particulars, 0 as Payable, Amount as Paid, " +
        //" FeeCollectionNo as Instruments from FeeCollection Where StudentID = " + id + "");

        //            List<StudentStateMentViewModel> studentStateMentViewModels = new List<StudentStateMentViewModel>();
        //            foreach (var item in RunningTotal(lst))
        //            {
        //                studentStateMentViewModels.Add(item);
        //            }
        //            return studentStateMentViewModels;
        //        }
        //        public IEnumerable<StudentStateMentViewModel> RunningTotal(List<StudentStateMentViewModel> result)
        //        {
        //            decimal runningTotal = 0;
        //            foreach (var i in result)
        //            {
        //                runningTotal = runningTotal + Convert.ToDecimal((i.Payable  i.Paid));
        //                StudentStateMentViewModel studentStateMentViewModel = new StudentStateMentViewModel()
        //                {
        //                    ApplicableDate = Convert.ToDateTime(i.ApplicableDate),
        //                    Paid = Convert.ToDecimal(i.Paid),
        //                    Payable = Convert.ToDecimal(i.Payable),
        //                    Balance = runningTotal,
        //                    Instruments = i.Instruments,
        //                    Particulars = i.Particulars
        //                };
        //                yield return studentStateMentViewModel;
        //            }
        //        }
    }
}
