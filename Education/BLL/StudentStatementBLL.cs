using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class StudentStatementBLL
    {
        private readonly IRepository<FeePayable> feepayableRepository;
        private readonly StudentBLL studentsBLL;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;
        private readonly IRepository<Student> studentRepository;

        public StudentStatementBLL(IRepository<FeePayable> feePayableRepository, StudentBLL studentsBLL,
            IRepository<FeeCollection> feeCollectionRepository, IRepository<Fees> feeRepository,
            IRepository<FeeDeduction> feeDeductionRepository, IRepository<Student> studentRepository)
        {
            this.feepayableRepository = feePayableRepository;
            this.studentsBLL = studentsBLL;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeRepository = feeRepository;
            this.feeDeductionRepository = feeDeductionRepository;
            this.studentRepository = studentRepository;
        }
        public async Task<ResponseMessage> GetStudentStatement(StudentStateMentSearchViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Student student = await studentRepository.FilterOneAsync(x => x.Id == model.StudentId);
                if (student != null && DataController.IsReturnable(student, token))
                {
                    ReportingDataFromServiceHelperViewModel serviceHelperData = await ApiHelper.ApiPostAsync<ReportingDataFromServiceHelperViewModel>(student.CampusId.ToString(), "CommonService/studentStatementData", accessToken);

                    ReportingDataFromInitializationViewModel financeData = await ApiHelper.ApiPostAsync<ReportingDataFromInitializationViewModel>("0", "FinanceCommonOperation/studentStatementData", accessToken);

                    ReportingDataFromDiningViewModel diningData = await ApiHelper.ApiPostAsync<ReportingDataFromDiningViewModel>(student.Id.ToString(), "DiningCommonOperation/studentStatementData", accessToken);

                    ReportingDataFromInventoryViewModel inventoryData = await ApiHelper.ApiPostAsync<ReportingDataFromInventoryViewModel>(student.Id.ToString(), "InventoryCommonOperation/studentStatementData", accessToken);

                    List<Statement> statements = new List<Statement>();
                    List<InitialValueDetails> initialValuesDetails = new List<InitialValueDetails>();
                    if (financeData.InitialValueList != null)
                    {
                        foreach (InitialValue initialValue in financeData.InitialValueList)
                        {
                            if (initialValue.InitialValueType == (byte)InitialValueType.Fee)
                            {
                                InitialValueDetails details = financeData.InitialValueDetailsList.Find(x => x.InitialValueId == initialValue.Id && x.PersonId == student.Id);
                                if (details != null)
                                    initialValuesDetails.Add(details);
                            }
                            else
                            {
                                if (diningData.DiningBoarder != null)
                                {
                                    InitialValueDetails details = financeData.InitialValueDetailsList.Find(x => x.InitialValueId == initialValue.Id && x.PersonId == diningData.DiningBoarder.Id);
                                    if (details != null)
                                        initialValuesDetails.Add(details);
                                }
                            }
                        }
                        foreach (InitialValueDetails item in initialValuesDetails)
                        {
                            InitialValue initialValue = financeData.InitialValueList.Find(x => x.Id == item.InitialValueId);
                            Statement statement = new Statement
                            {
                                DateTime = AppHelper.GetDateWithTimeSpan(initialValue.Date),
                                Payable = item.RecieveAmount > 0 ? (decimal)item.RecieveAmount : 0,
                                PersonId = item.PersonId,
                                Paid = item.PaidAmount > 0 ? (decimal)item.PaidAmount : 0,
                                Instruments = initialValue.InitialValueNo,
                                Particulars = item.RecieveAmount > 0 ? "Payable as initial value" : "Paid as initial value",
                                Type = (byte)StatementDataType.InitialValue
                            };
                            statements.Add(statement);
                        }
                    }

                    List<FeePayable> feePayables = await feepayableRepository.FilterListAsync(x => x.StudentId == model.StudentId);
                    List<FeeCollection> feeCollections = new List<FeeCollection>();
                    List<FeeDeduction> feeDeductions = new List<FeeDeduction>();
                    List<FeeCollection> feeCollectionsWhenStudent = await feeCollectionRepository.FilterListAsync(x =>
                    x.StudentId == model.StudentId && x.Status == (byte)FeeCollectionStatus.Approved);
                    feeCollections.AddRange(feeCollectionsWhenStudent);

                    List<FeeDeduction> feeDeductionsWhenStudent = await feeDeductionRepository.FilterListAsync(x =>
                    x.StudentId == model.StudentId && x.Status == (byte)FeeCollectionStatus.Approved);
                    feeDeductions.AddRange(feeDeductionsWhenStudent);

                    StudentStateMentViewModel studentStateMentViewModel = new StudentStateMentViewModel();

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
                                AcademicYear academicYear = serviceHelperData.AcademicYears.Find(x => x.StartDate.Date == feePayable.ApplicableFor.Date);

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
                            Particulars = "Paid to " + $"{serviceHelperData.UserList.Find(x => x.Id == feeCollection.CollectedBy).FullName} as fee/s({feeCollection.Note})",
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
                            Particulars = "Waiver by " + $"{serviceHelperData.UserList.Find(x => x.Id == feeDeduction.DeductedBy).FullName} as fee deduction ({feeDeduction.Note})",
                            Type = (byte)StatementDataType.FeeCollection
                        };
                        statements.Add(statement);
                    }
                    if (inventoryData != null)
                    {
                        foreach (InventorySales inventorySale in inventoryData.InventorySalesList)
                        {
                            Statement statement = new Statement
                            {
                                Id = inventorySale.Id,
                                DateTime = AppHelper.GetDateWithTimeSpan(inventorySale.SalesDate),
                                Payable = inventorySale.TotalBill,
                                PersonId = Convert.ToInt64(inventorySale.CustomerId),
                                Paid = 0,
                                Instruments = inventorySale.InventorySalesNo,
                                Particulars = $"Paid to {serviceHelperData.UserList.Find(x => x.Id == inventorySale.ObjActionHistory.CreatedBy).FullName} " +
                                $"as inventory sale ({ inventorySale.Note })",
                                Type = (byte)StatementDataType.InventorySales
                            };
                            statements.Add(statement);
                        }
                        foreach (InventoryCollection inventoryCollection in inventoryData.InventoryCollectionList)
                        {
                            Statement statement = new Statement
                            {
                                Id = inventoryCollection.Id,
                                DateTime = AppHelper.GetDateWithTimeSpan(inventoryCollection.CollectionDate),
                                Payable = 0,
                                PersonId = Convert.ToInt64(inventoryCollection.CustomerId),
                                Paid = inventoryCollection.Amount,
                                Instruments = inventoryCollection.InventoryCollectionNo,
                                Particulars = $"Paid to {serviceHelperData.UserList.Find(x => x.Id == inventoryCollection.ObjActionHistory.CreatedBy).FullName} " +
                                $"as inventory collection ({ inventoryCollection.Note })",
                                Type = (byte)StatementDataType.InventoryCollection
                            };
                            statements.Add(statement);
                        }
                    }
                    if (diningData.DiningBoarder != null)
                    {
                        foreach (DiningBillDetails item in diningData.DiningBillDetailsList)
                        {
                            DiningBill diningBill = diningData.DiningBillList.Find(x => x.Id == item.DiningBillId);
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
                        foreach (DiningBillCollection item in diningData.DiningBillCollectionList)
                        {
                            Statement statement = new Statement
                            {
                                Id = item.Id,
                                DateTime = AppHelper.GetDateWithTimeSpan(item.CollectionDate),
                                Payable = 0,
                                PersonId = item.BoarderId,
                                Paid = item.Amount,
                                Instruments = item.DiningBillCollectionNo,
                                Particulars = $"Paid to {serviceHelperData.UserList.Find(x => x.Id == item.ObjActionHistory.CreatedBy).FullName} as dining bill" + "(" + item.Note + ")",
                                Type = (byte)StatementDataType.DiningBillCollection
                            };
                            statements.Add(statement);
                        }
                    }
                    RequestMessage requestMessage = new RequestMessage();
                    requestMessage.Content = JsonConvert.SerializeObject(student.Id);
                    await studentsBLL.SearchStudentDetails(requestMessage, response, token, accessToken);
                    studentStateMentViewModel.StudentDetails = (StudentFullDetailsViewModel)response.ResponseObj;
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

                        if (serviceHelperData.ReportTemplate != null)
                        {
                            var data = new
                            {
                                StudentNo = student.StudentNo,
                                StudentName = student.StudentName,
                                InstituteName = serviceHelperData.Campus.InstituteName,
                                CampusName = serviceHelperData.Campus.CampusName,
                                StudentAddress = "N/A",
                                StartDate = Formater.FormatDateddMMyyyy(model.FormDate),
                                EndDate = Formater.FormatDateddMMyyyy(model.ToDate),
                                FatherName = studentStateMentViewModel.StudentDetails.studentBasic.FatherName,
                                ClassName = studentStateMentViewModel.StudentDetails.studentDetais.ClassName,
                                ClassRoll = studentStateMentViewModel.StudentDetails.studentDetais.ClassRoll,
                                Mobile = studentStateMentViewModel.StudentDetails.studentDetais.MobileNo,
                                TodayDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(DateTime.UtcNow)
                            };
                            serviceHelperData.ReportTemplate.Html = await ReportDataInitializer.InitializeData(data, serviceHelperData.ReportTemplate.Html);
                        }

                        response.ResponseObj = new
                        {
                            statements = studentStateMentViewModel,
                            report = serviceHelperData.ReportTemplate,
                            campusImage = serviceHelperData.Campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", serviceHelperData.Campus.LogoImage) : null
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
    }
}
