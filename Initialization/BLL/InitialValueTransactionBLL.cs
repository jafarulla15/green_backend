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
    public class InitialValueTransactionBLL
    {
        private readonly IRepository<InitialValue> initialValueRepository;
        private readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
        private readonly IRepository<InitialValueTransaction> initialValueTransactionRepository;
        AuditLog auditLog = new AuditLog();

        public InitialValueTransactionBLL(IRepository<InitialValue> initialValueRepository, IRepository<InitialValueDetails> initialValueDetailsRepository,
            IRepository<InitialValueTransaction> initialValueTransactionRepository)
        {
            this.initialValueRepository = initialValueRepository;
            this.initialValueDetailsRepository = initialValueDetailsRepository;
            this.initialValueTransactionRepository = initialValueTransactionRepository;
        }
        public async Task<ResponseMessage> UpdateInitialValueTransaction(InitialValueTransactionViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    var initialValueTransaction = await initialValueTransactionRepository.GetAsync(model.Id);

                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        initialValueTransaction.Status = model.Status > 0 ? (byte)model.Status : initialValueTransaction.Status;
                        (initialValueTransaction, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InitialValueTransaction>
                            (model.ActionName, initialValueTransaction, token);
                        var result = await initialValueTransactionRepository.UpdateAsync(initialValueTransaction);
                        response.Message = AppHelper.GetResponseMessage<InitialValueTransaction>(model.ActionName);
                        response.ResponseObj = await GetTableData(result);
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task SaveInitialValueTransaction(InitialValueTransactionViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model.RecieveAmount > 0 || model.PaidAmount > 0)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<InitialValueTransaction>
                        (await initialValueTransactionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    InitialValueTransaction collectionResult = null;
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                            JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);

                        InitialValueTransaction initialValueTransaction = new InitialValueTransaction()
                        {
                            Id = codeAndId.Id + 1,
                            PersonId = model.PersonId,
                            InstituteId = (long)model.InstituteId,
                            CampusId = (long)model.CampusId,
                            PersonType = model.PersonType,
                            InitialValueTransactionNo = codeAndId.No,
                            TransactionNoUser = model.TransactionNoUser,
                            ClassSettingId = model.ClassSettingId,
                            RecieveAmount = model.RecieveAmount,
                            PaidAmount = model.PaidAmount,
                            Note = instruementViewModel != null ? instruementViewModel.Note : null,
                            Instrument = model.Instrument,
                            TransactionDate = model.TransactionDate,
                            CollectionModeId = model.CollectionModeId,
                            InitialValueType = model.InitialValueType
                        };
                        if (model.CollectionModeId == (byte)PaymentMode.Cash)
                        {
                            initialValueTransaction.Status = (byte)InitialValueTransactionStatus.Approved;
                        }
                        else
                        {
                            initialValueTransaction.Status = (byte)InitialValueTransactionStatus.Requested;
                        }
                        (initialValueTransaction, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<InitialValueTransaction>
                            ("Create", initialValueTransaction, token);
                        collectionResult = await initialValueTransactionRepository.AddAsync(initialValueTransaction);

                        if (collectionResult.Id > 0)
                        {
                            if (model.CollectionModeId == (byte)PaymentMode.AccountPayeeCheque)
                            {
                                BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                bankTransfer.Deposit = model.RecieveAmount;
                                bankTransfer.Withdraw = model.PaidAmount;
                                bankTransfer.RequestBy = token.UserID;
                                bankTransfer.TransferFromForm = (byte)TransferFromForm.FeeCollection;
                                bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                bankTransfer.Status = (byte)TransferStatus.Requested;
                                bankTransfer.Note = "This transaction if form initial value transaction with id-" + collectionResult.InitialValueTransactionNo;

                                BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);
                                //response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token, httpRequest);
                                if (transfer != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Initial value transaction successfully.";
                                }
                            }
                            else if (model.CollectionModeId == (byte)PaymentMode.DepositeToBank)
                            {
                                BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                bankTransfer.Deposit = model.RecieveAmount;
                                bankTransfer.RequestBy = token.UserID;
                                bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                                bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                bankTransfer.TransferFromForm = (byte)TransferFromForm.FeeCollection;
                                bankTransfer.Status = (byte)TransferStatus.Requested;
                                bankTransfer.Note = "This transaction if form initial value transaction with id-" + collectionResult.InitialValueTransactionNo;

                                BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);
                                //response = await bankTransferBLL.CreateBankTransfer(bankTransfer, response, token, httpRequest);
                                if (transfer != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Initial value transaction successfully.";
                                }
                            }
                            else if (model.CollectionModeId == (byte)PaymentMode.MobileBanking)
                            {
                                MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                                mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                                mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                mobileBankTransfer.Deposit = model.RecieveAmount;
                                mobileBankTransfer.Withdraw = model.PaidAmount;
                                mobileBankTransfer.RequestBy = token.UserID;
                                mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                mobileBankTransfer.TransferFrom = (byte)TransferFromForm.FeeCollection;
                                mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                                mobileBankTransfer.Note = "This transaction if form initial value transaction with id-" + collectionResult.InitialValueTransactionNo;

                                MobileBankingTransfer transfer = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(mobileBankTransfer.ToString(), "MobileBankTransfer/save", accessToken);
                                //response = await mobileBankingTransferBLL.CreateMobileBankingTransfer(mobileBankTransfer, response, token, httpRequest);
                                if (transfer != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Initial value transaction successfully.";
                                }
                            }
                            transaction.Complete();
                            auditLog.Action = "Initial Value Transaction:Create record with id " + initialValueTransaction.Id;
                            auditLog.Result = "Success";
                            response.Message = "Initial value transaction successfully.";
                            //if (model.FeeTypeId == (byte)FeeType.Collection)
                            //{
                            //    ReportTemplate report = await reportRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
                            //        && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.FeeCollection);
                            //    if (report == null)
                            //    {
                            //        report = await reportRepository.FilterOneAsync(x => x.InstituteId == 0
                            //        && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                            //    }

                            //    Student student = await studentRepository.GetAsync(model.StudentId);
                            //    Campus campus = await campusRepository.GetAsync(student.CampusId);
                            //    var campusImage = campus != null ? ImageConverter.ConvertToBase64("CampusImages", campus.LogoImage, hostingEnvironment) : null;
                            //    var data = new
                            //    {
                            //        StudentNo = student.StudentNo,
                            //        StudentName = student.StudentName,
                            //        InstituteName = instituteRepository.Get(student.InstituteId).InstituteName,
                            //        CampusName = campus.CampusName,
                            //        StudentAddress = "N/A",
                            //        PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(model.CollectedDate),
                            //        PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)model.CollectionModeId),
                            //        CollectedBy = userRepository.Get(feeCollection.CollectedBy).FullName,
                            //        CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                            //        ForwardedBy = "-",
                            //        ForwardedDate = "-",
                            //        ApprovedBy = "-",
                            //        ApprovedDate = "-",
                            //        FeeCollectionNo = feeCollection.FeeCollectionNo,
                            //    };

                            //    report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                            //    string total =
                            //        System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                            //            NumberReader.ReadNumberToWords((int)model.PayingFeeList.Sum(x => x.Amount)));
                            //    response.ResponseObj = new
                            //    {
                            //        report = report,
                            //        campusImage = campusImage,
                            //        total = total
                            //    };
                            //    transaction.Complete();
                            //    response.StatusCode = (byte)StatusCode.Success;
                            //    response.Message = "Initialization Collection save successfully.";
                            //}
                        }
                        //if (model.FeeTypeId == (byte)FeeType.Deduction)
                        //{
                        //    transaction.Complete();
                        //    response.StatusCode = (byte)StatusCode.Success;
                        //    response.Message = "Initialization deduction save successfully.";
                        //}
                    }
                    //if (model.FeeTypeId == (byte)FeeType.Collection && collectionResult != null)
                    //{
                    //    Student selectedstudent = await studentRepository.GetAsync(model.StudentId);
                    //    Institute institute = await instituteRepository.GetAsync(selectedstudent.InstituteId);
                    //    string paidDetails = "paid TK" + collectionResult.Amount.ToString("N2") + " as fee/s on "
                    //        + Formater.FormatDateddMMyyyy(collectionResult.CollectedDate) + "\n-" + institute.InstituteName;
                    //    await studentsBLL.SendMessage(13, selectedstudent, token, paidDetails);
                    //}
                    //else if (model.FeeTypeId == (byte)FeeType.Deduction && collectionResult != null)
                    //{
                    //    //string applicantMsg = "Dear " + applicant.ApplicantsName + ",\n" +
                    //    //"Your application for class " + className.Name + " has been submitted successfully with id " + applicant.ApplicantNo +
                    //    //" and fee " + feeCollection.Amount + " has been received\n" +
                    //    //"-" + institute.InstituteName;

                    //    //string sonOrDaughter = basicInfo.GenderId == (byte)Gender.FEMALE? "daughter's": "son's";

                    //    //string fatherMsg = "Dear " + basicInfo.FatherName + ",\n" +
                    //    //"Your "+ sonOrDaughter + " application for class " + className.Name + " has been submitted successfully with id " + applicant.ApplicantNo +
                    //    //" and fee " + feeCollection.Amount + " has been received\n" +
                    //    //"-" + institute.InstituteName;

                    //    //string motherMsg = "Dear " + basicInfo.MotherName + ",\n" +
                    //    //"Your " + sonOrDaughter + " application for class " + className.Name + " has been submitted successfully with id " + applicant.ApplicantNo +
                    //    //" and fee " + feeCollection.Amount + " has been received\n" +
                    //    //"-" + institute.InstituteName;

                    //    //string gurdianMsg = "Dear " + guardianInfo.GuardianName + ",\n" +
                    //    //"Your foster child's application for class " + className.Name + " has been submitted successfully with id " + applicant.ApplicantNo +
                    //    //" and fee " + feeCollection.Amount + " has been received\n" +
                    //    //"-" + institute.InstituteName;

                    //    //IDictionary<string, string> messages = new Dictionary<string, string>();

                    //    //messages.Add("MobileNo", applicantMsg);
                    //    //messages.Add("BasicInfo:FatherMobileNo", fatherMsg);
                    //    //messages.Add("BasicInfo:MotherMobileNo", motherMsg);
                    //    //messages.Add("GardianInfo:MobileNo", gurdianMsg);
                    //    //await Messenger.SendMobileMessage(applicant, feeCollection, token);
                    //}
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Initialization Collection save failed.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
        }
        public async Task<ResponseMessage> searchInitialValueTransactionForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<InitialValueTransaction> initialValueTransactions, long count) = await TableDataProvider
                    .GetTableData2<InitialValueTransaction>(request.Content, token);
                List<InitialValueTransactionDetailsViewModel> detailsViewModels = new List<InitialValueTransactionDetailsViewModel>();

                if (initialValueTransactions.Count > 0)
                {
                    foreach (var initialValueTransaction in initialValueTransactions)
                    {
                        detailsViewModels.Add(await GetTableData(initialValueTransaction));
                    }
                }
                response.ResponseObj = new
                {
                    data = detailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<InitialValueTransactionStatus, InitialValueTransaction>
                        (request.Content, "Status", token),
                    typeOptions = TableDataProvider.GetAllStatusWithValue<InitialValueType, InitialValueTransaction>(request.Content,
                        "InitialValueType", token)
                };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<InitialValueTransactionDetailsViewModel> GetTableData(InitialValueTransaction initialValue)
        {
            //Student student = await studentRepository.GetAsync(feeCollection.StudentId);
            InitialValueTransactionDetailsViewModel detailsViewModel = new InitialValueTransactionDetailsViewModel
            {
                Id = initialValue.Id,
                InitialValueTransactionNo = initialValue.InitialValueTransactionNo,
                PersonName = "Later",
                InitialValueTypeName = Formater.GetEnumValueDescription<InitialValueType>(initialValue.InitialValueType),
                RecieveAmount = initialValue.RecieveAmount,
                PaidAmount = initialValue.PaidAmount,
                Note = initialValue.Note,
                TransactionDate = initialValue.TransactionDate,
                TransactionDateString = Formater.FormatDateddMMyyyy(initialValue.TransactionDate),
                Status = initialValue.Status,
                CreatedBy = initialValue.ObjActionHistory.CreatedBy,
                StatusName = Formater.GetEnumValueDescription<InitialValueTransactionStatus>((int)initialValue.Status)
            };
            return detailsViewModel;
        }
        public async Task<ResponseMessage> SearchAddData(ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
                List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();
                if (mobileBankingAccounts.Count > 0)
                {
                    foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                    {
                        MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                        {
                            Id = mobileBankingAccount.Id,
                            MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                            MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                            MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo
                        };
                        mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
                    }
                }
                response.ResponseObj = new { bankAccounts = bankAccounts, mobileBankingAccounts = mobileBankingAccountDetailsViewModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //public async Task<ResponseMessage> SearchDataToPrintFeeCollection(RequestMessage requestMessage,
        //    ResponseMessage response, UserAuthorization token)
        //{
        //    try
        //    {
        //        long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
        //        if (id > 0)
        //        {
        //            FeeCollection feeCollection = await feeCollectionRepository.GetAsync(id);
        //            if (feeCollection != null && DataController.IsReturnable(feeCollection, token))
        //            {
        //                Student student = await studentRepository.GetAsync(feeCollection.StudentId);
        //                List<FeeCollectionDetails> feeCollectionDetails = await feeCollectionDetailsRepository.FilterListAsync(x =>
        //                    x.FeeCollectionId == id);

        //                List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(s =>
        //                s.ApplicableFor.Date <= feeCollection.ObjActionHistory.CreatedDate.Date && s.StudentId == feeCollection.StudentId);
        //                List<FeeCollection> feeCollections = await feeCollectionRepository.FilterListAsync(x =>
        //                         x.StudentId == feeCollection.StudentId && x.Status == (byte)FeeCollectionStatus.Approved
        //                         && x.CollectedDate <= feeCollection.CollectedDate);
        //                List<PayingFees> payingFees = new List<PayingFees>();
        //                var oldFeeCollectionDetails = await feeCollectionDetailsRepository.FilterListAsync(x =>
        //                    feeCollections.Select(y => y.Id).Contains(x.FeeCollectionId));
        //                var payables = feePayables.GroupBy(x => x.FeeId);
        //                foreach (var payable in payables)
        //                {
        //                    List<FeeCollectionDetails> feeColDetails = oldFeeCollectionDetails.FindAll(x =>
        //                        x.FeeId == payable.FirstOrDefault().FeeId && !feeCollectionDetails.Select(y => y.Id).Contains(x.Id));

        //                    var paidAmount = feeCollectionDetails.FindAll(x => x.FeeId == payable.FirstOrDefault().FeeId)
        //                        .Sum(x => x.FeeAmount);
        //                    PayingFees payingFee = new PayingFees
        //                    {
        //                        FeeId = payable.FirstOrDefault().FeeId,
        //                        FeeName = FeeRepository.Get(payable.FirstOrDefault().FeeId).FeeName,
        //                        Payable = payable.Sum(x => x.FeeAmount) - feeColDetails.Sum(x => x.FeeAmount),
        //                        StudentId = student.Id
        //                    };
        //                    payingFee.Amount = paidAmount;
        //                    payingFee.DueAmount = payingFee.Payable - paidAmount;
        //                    payingFees.Add(payingFee);
        //                }
        //                ReportTemplate report = await reportRepository.FilterOneAsync(x => x.InstituteId == feeCollection.InstituteId
        //                                                    && x.CampusId == feeCollection.CampusId && x.ReportId == (byte)Reports.FeeCollection);
        //                if (report == null)
        //                {
        //                    report = await reportRepository.FilterOneAsync(x => x.InstituteId == 0
        //                    && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
        //                }

        //                Campus campus = await campusRepository.GetAsync(student.CampusId);
        //                var campusImage = campus != null ? ImageConverter.ConvertToBase64("CampusImages", campus.LogoImage, hostingEnvironment) : null;
        //                var data = new
        //                {
        //                    StudentNo = student.StudentNo,
        //                    StudentName = student.StudentName,
        //                    InstituteName = instituteRepository.Get(student.InstituteId).InstituteName,
        //                    CampusName = campus.CampusName,
        //                    StudentAddress = await addressFormater.FormatAddress(new AddressViewModel
        //                    {
        //                        Country = student.ObjBasicInfo.BirthCountryId,
        //                        District = student.ObjAddress.PresentDistrictId.ToString(),
        //                        PoliceStation = student.ObjAddress.PresentPostOfficeId,
        //                        PostCode = student.ObjAddress.PresentPostCode,
        //                        PostOffice = student.ObjAddress.PresentPostOfficeId,
        //                        RoadBlockSector = student.ObjAddress.PresentRoadBlockSector,
        //                        Upazila = student.ObjAddress.PresentUpazilaId,
        //                        VillageHouse = student.ObjAddress.PresentVillageHouse
        //                    }),
        //                    FatherName = student.ObjBasicInfo.FatherName,
        //                    PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
        //                    PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)feeCollection.CollectionModeId),
        //                    CollectedBy = userRepository.Get(feeCollection.CollectedBy).FullName,
        //                    CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
        //                    FeeCollectionNo = feeCollection.FeeCollectionNo,
        //                    ForwardedBy = "-",
        //                    ForwardedDate = "-",
        //                    ApprovedBy = "-",
        //                    ApprovedDate = "-"
        //                };

        //                report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
        //                string total =
        //                    System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
        //                        NumberReader.ReadNumberToWords((int)feeCollectionDetails.Sum(x => x.FeeAmount)));
        //                response.ResponseObj = new
        //                {
        //                    report = report,
        //                    campusImage = campusImage,
        //                    total = total,
        //                    studentName = student.StudentName,
        //                    payingFees = payingFees
        //                };
        //            }
        //            else
        //            {
        //                response.Message = "Not found any student.";
        //                response.StatusCode = (byte)StatusCode.Failed;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        public async Task<ResponseMessage> SearchPersons(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var setting = new { id = 0, type = 0, classId = 0, key = "" };
                dynamic data = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                dynamic searchData = new ExpandoObject();
                searchData.id = data.id;
                searchData.type = data.type;
                searchData.classId = data.classId;
                long classId = searchData.classId;
                byte personType = (byte)searchData.type;

                List<PersonDetailsForInivialValueTransaction> persons = new List<PersonDetailsForInivialValueTransaction>();

                if (searchData.type == (byte)InitialValueType.Fee)
                {
                    string key = data.key.ToLower();
                    var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "StudentName", No = "StudentNo" };
                    string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                    List<Student> students = new List<Student>();
                    if (decision != null)
                    {
                        students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                        students = students.Where(e => e[decision].ToString().ToLower().Contains(key)
                        && e.Status >= (byte)StudentStatus.Student).ToList();
                    }
                    foreach (Student student in students)
                    {
                        PersonDetailsForInivialValueTransaction person = new PersonDetailsForInivialValueTransaction()
                        {
                            Id = student.Id,
                            InstituteId = student.InstituteId,
                            CampusId = student.CampusId,
                            PersonNo = student.StudentNo,
                            Name = student.StudentName,
                            FathersName = student.ObjBasicInfo.FatherName,
                            Mobile = student.MobileNo,
                            PersonType = personType,
                            ClassSettingId = student.ClassSettingId,
                            InitialValueType = personType
                        };
                        persons.Add(person);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.Donation)
                {
                    List<Donor> donors = await ApiHelper.ApiPostAsync<List<Donor>>(data.key, "Donor/searchBySearchKey", accessToken);

                    //await donorBLL.SearchDonorBySearchKey(response, new RequestMessage { Content = data.key }, token);
                    //var donors = (List<Donor>)response.ResponseObj;
                    foreach (var donor in donors)
                    {
                        PersonDetailsForInivialValueTransaction person = new PersonDetailsForInivialValueTransaction()
                        {
                            Id = donor.Id,
                            InstituteId = donor.InstituteId,
                            CampusId = donor.CampusId,
                            PersonNo = donor.DonorNo,
                            Name = donor.Name,
                            FathersName = donor.FathersName,
                            Mobile = donor.MobileNo,
                            PersonType = personType,
                            InitialValueType = personType
                        };
                        persons.Add(person);
                    }
                }
                else if (searchData.type == (byte)InitialValueType.DiningBill)
                {
                    List<DiningBoarderDetailsViewModel> borders = await ApiHelper.ApiPostAsync<List<DiningBoarderDetailsViewModel>>(data.key, "DiningBoarder/searchBySearchKey", accessToken);

                    //await diningBoarderBLL.SearchBoarderBySearchKey(response, new RequestMessage { Content = data.key }, token);
                    //var borders = (List<DiningBoarderDetailsViewModel>)response.ResponseObj;
                    foreach (var border in borders)
                    {
                        PersonDetailsForInivialValueTransaction person = new PersonDetailsForInivialValueTransaction()
                        {
                            Id = (long)border.Id,
                            InstituteId = (long)border.InstituteId,
                            CampusId = (long)border.CampusId,
                            PersonNo = border.BoarderNo,
                            Name = border.BoarderName,
                            FathersName = border.FathersName,
                            Mobile = border.Mobile,
                            PersonType = personType,
                            InitialValueType = personType
                        };
                        persons.Add(person);
                    }
                }
                //else if (searchData.type == (byte)InitialValueType.SalaryPayment)
                //{
                //    List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                //        && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);
                //    foreach (Employee employee in employees)
                //    {
                //        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                //        {
                //            PersonId = employee.Id,
                //            PersonNo = employee.EmployeeNo,
                //            PersonName = employee.EmployeeName,
                //            Type = "EMP"
                //        };
                //        if (searchData.id > 0)
                //        {
                //            InitialValueDetails exitenseData = foundDetails
                //                .Where(x => x.PersonId == employee.Id && x.PersonType == "EMP").FirstOrDefault();
                //            initialValueDetailsAddViewModel =
                //                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                //        }
                //        initialValueDetails.Add(initialValueDetailsAddViewModel);
                //    }
                //}
                //else if (searchData.type == (byte)InitialValueType.AllowancePayment)
                //{
                //    List<Employee> employees = await employeeRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                //        && x.CampusId == token.CampusID && x.Status == (byte)EmployeeStatus.Approved);
                //    foreach (Employee employee in employees)
                //    {
                //        InitialValueDetailsAddViewModel initialValueDetailsAddViewModel = new InitialValueDetailsAddViewModel()
                //        {
                //            PersonId = employee.Id,
                //            PersonNo = employee.EmployeeNo,
                //            PersonName = employee.EmployeeName,
                //            Type = "EMPL"
                //        };
                //        if (searchData.id > 0)
                //        {
                //            InitialValueDetails exitenseData = foundDetails
                //                .Where(x => x.PersonId == employee.Id && x.PersonType == "EMPL").FirstOrDefault();
                //            initialValueDetailsAddViewModel =
                //                AssignValueToInitialValueDetailsAddViewModel(initialValueDetailsAddViewModel, exitenseData);
                //        }
                //        initialValueDetails.Add(initialValueDetailsAddViewModel);
                //    }
                //}
                //initialValueAddViewModel.InitialValueAddDetails = initialValueDetails.OrderBy(x => x.Type).ToList();
                response.ResponseObj = new { classId = classId, persons };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchPersonsAmount(RequestMessage requestMessage,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<PersonDetailsForInivialValueTransaction>(requestMessage.Content);

                var initialValue = await initialValueRepository.FilterOneAsync(x => x.InstituteId == data.InstituteId && x.CampusId == data.CampusId
                    && x.InitialValueType == data.PersonType && x.ClassSettingId == data.ClassSettingId);
                if (initialValue != null)
                {
                    var initialValueDetails = await initialValueDetailsRepository.FilterOneAsync(x => x.InitialValueId == initialValue.Id
                        && x.PersonId == data.Id);
                    if (initialValueDetails != null)
                    {
                        var initialTransaction = await initialValueTransactionRepository.FilterListAsync(x => x.PersonId == data.Id
                            && x.InitialValueType == data.PersonType && x.ClassSettingId == data.ClassSettingId
                            && x.Status != (byte)InitialValueTransactionStatus.Rejected);

                        data.PaidAmount = initialValueDetails.PaidAmount;
                        data.RecieveAmount = initialValueDetails.RecieveAmount;

                        if (initialTransaction.Count > 0)
                        {
                            data.PaidAmount = initialValueDetails.PaidAmount - initialTransaction.Sum(x => x.PaidAmount);
                            data.RecieveAmount = initialValueDetails.RecieveAmount - initialTransaction.Sum(x => x.RecieveAmount);
                        }

                        data.PayingAmount = data.PaidAmount;
                        data.RecievingAmount = data.RecieveAmount;

                        response.ResponseObj = data;
                        return response;
                    }
                }
                response.StatusCode = (byte)StatusCode.Failed;
                response.Message = "Not found any initial value for this person";
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public void AssignValueToInitialValueDetailsAddViewModel(
            PersonDetailsForInivialValueTransaction model, InitialValueDetails exitenseData)
        {
            if (exitenseData != null)
            {
                model.RecieveAmount = exitenseData.RecieveAmount;
                model.PaidAmount = exitenseData.PaidAmount;
            }
        }
    }
}
