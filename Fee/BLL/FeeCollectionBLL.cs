using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Fee.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Fee.BLL
{
    public class FeeCollectionBLL
    {
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;
        private readonly IRepository<FeeDeductionDetails> feeDeductionDetailsRepository;
        AuditLog auditLog = new AuditLog();

        public FeeCollectionBLL(IRepository<FeeCollection> feeCollectionRepository,
            IRepository<FeeCollectionDetails> feeCollectionDetailsRepository, IRepository<Fees> feeRepository,
            IRepository<FeePayable> feePayableRepository, IRepository<FeeDeduction> feeDeductionRepository,
            IRepository<FeeDeductionDetails> feeDeductionDetailsRepository)
        {
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
            this.feeRepository = feeRepository;
            this.feePayableRepository = feePayableRepository;
            this.feeDeductionRepository = feeDeductionRepository;
            this.feeDeductionDetailsRepository = feeDeductionDetailsRepository;
        }
        public async Task<ResponseMessage> SearchStudentFeePayable(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);

                Student student = await ApiHelper.ApiPostAsync<Student>(id.ToString(), "Student/search", accessToken);
                if (student != null && DataController.IsReturnable(student, token))
                {
                    List<FeePayable> data = await feePayableRepository.FilterListAsync(s =>
                    s.StudentId == student.Id);
                    List<FeeCollection> feeCollections = await feeCollectionRepository.FilterListAsync(x =>
                        x.StudentId == student.Id && x.Status == (byte)FeeCollectionStatus.Approved);
                    List<FeeDeduction> feeDeductions = await feeDeductionRepository.FilterListAsync(x =>
                        x.StudentId == student.Id && x.Status == (byte)FeeCollectionStatus.Approved);
                    if (data.Count > 0)
                    {
                        var feePayables = data.GroupBy(x => x.FeeId);
                        List<FeePayableViewModel> newFees = new List<FeePayableViewModel>();
                        long[] key = { 1, 2, 3 };

                        //List<FeeSetting> feeSettings = await feeSettingRepository.FilterListAsync(x => x.CampusId == student.CampusId
                        //    && x.InstituteId == student.InstituteId && !key.Contains(x.FeeId) && x.ObjClassSettingsId.Contains(student.ClassSettingId) &&
                        //    x.Status == (byte)FeeSettingStatus.Approved && AppHelper.IsValidSetting(x.ValidFromDate, x.ValidToDate, DateTime.UtcNow));

                        foreach (IEnumerable<FeePayable> item in feePayables)
                        {
                            //var setting = feeSettings.FirstOrDefault(x => x.Id == item.FirstOrDefault().FeeSettingId);
                            //if (setting != null)
                            //    feeSettings.Remove(setting);
                            var feePayable = item.ToList();
                            if (key.ToList().Contains(feePayable.FirstOrDefault().FeeId))
                            {
                                continue;
                            }
                            List<FeeCollectionDetails> feeCollectionDetails = await feeCollectionDetailsRepository
                                .FilterListAsync(x => x.FeeId == feePayable.FirstOrDefault().FeeId
                                && feeCollections.Select(y => y.Id).Contains(x.FeeCollectionId));
                            List<FeeDeductionDetails> feeDeductionDetails = await feeDeductionDetailsRepository
                                .FilterListAsync(x => x.FeeId == feePayable.FirstOrDefault().FeeId
                                && feeCollections.Select(y => y.Id).Contains(x.FeeDeductionId));
                            var fee = new FeePayableViewModel()
                            {
                                StudentId = feePayable.FirstOrDefault().StudentId,
                                FeeId = feePayable.FirstOrDefault().FeeId,
                                InstituteId = feePayable.FirstOrDefault().InstituteId,
                                CampusId = feePayable.FirstOrDefault().CampusId,
                                Status = feePayable.FirstOrDefault().Status,
                                PayableFeeNo = feePayable.FirstOrDefault().FeePayableNo,
                                FeeSettingId = feePayable.FirstOrDefault().FeeSettingId > 0 ? (long)feePayable.FirstOrDefault().FeeSettingId : 0,
                                ApplicableDate = feePayable.FirstOrDefault().ApplicableFor
                            };
                            decimal paidAmount = 0;
                            if (feeCollectionDetails.Count > 0)
                            {
                                paidAmount += feeCollectionDetails.Sum(x => x.FeeAmount);
                            }
                            if (feeDeductionDetails.Count > 0)
                            {
                                paidAmount += feeDeductionDetails.Sum(x => x.FeeAmount);
                            }
                            fee.DueAmount = feePayable.Sum(x => x.FeeAmount) - paidAmount;
                            fee.PayableAmount = fee.DueAmount;
                            fee.FeeAmount = (decimal)fee.DueAmount;
                            if (fee.PayableAmount > 0)
                                newFees.Add(fee);
                        }
                        //foreach (var setting in feeSettings)
                        //{
                        //    List<FeeCollectionDetails> feeCollectionDetails = await feeCollectionDetailsRepository
                        //        .FilterListAsync(x => x.FeeId == setting.FeeId
                        //        && feeCollections.Select(y => y.Id).Contains(x.FeeCollectionId));
                        //    decimal amount = 0;
                        //    if (feeCollectionDetails.Count > 0)
                        //        amount = feeCollectionDetails.Sum(x => x.FeeAmount);
                        //    var fee = new FeePayableViewModel()
                        //    {
                        //        StudentId = student.Id,
                        //        FeeId = setting.FeeId,
                        //        InstituteId = setting.InstituteId,
                        //        CampusId = setting.CampusId,
                        //        Status = 0,
                        //        PayableFeeNo = "N/A",
                        //        FeeSettingId = setting.Id,
                        //        ApplicableDate = DateTime.UtcNow,
                        //        DueAmount = -amount,
                        //        FeeAmount = -amount,
                        //        PaidAmount = 0,
                        //        PayableAmount = -amount
                        //    };
                        //    newFees.Add(fee);
                        //}
                        response.ResponseObj = newFees;
                    }
                    else
                    {
                        response.Message = "Not found any fee payable";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Not found any student with id " + id;
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateFeeCollection(FeeCollectionViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    FeeCollection feeCollection = await feeCollectionRepository.GetAsync(model.Id);

                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        feeCollection.Status = model.Status > 0 ? (byte)model.Status : feeCollection.Status;
                        (feeCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeCollection>(model.ActionName, feeCollection, token);
                    }
                    FeeCollection result = await feeCollectionRepository.UpdateAsync(feeCollection);
                    response.Message = AppHelper.GetResponseMessage<FeeCollection>(model.ActionName);
                    response.ResponseObj = result;
                    auditLog.Action = "Fee Collection: Updated record with id " + result.Id;
                    auditLog.Result = "Success";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task SaveFeeCollection(FeeCollectionViewModel model, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model.Amount != 0)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeCollection>(await feeCollectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    FeeCollection collectionResult = null;
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                            JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);

                        FeeCollection feeCollection = new FeeCollection()
                        {
                            Id = codeAndId.Id + 1,
                            StudentId = model.StudentId > 0 ? (long)model.StudentId : (long)model.ApplicantId,
                            InstituteId = (long)model.InstituteId,
                            CampusId = (long)model.CampusId,
                            FeeCollectionNo = codeAndId.No,
                            FeeCollectionNoUser = model.FeeCollectionNoUser,
                            ClassSettingId = model.ClassSettingId,
                            Amount = model.Amount,
                            Note = instruementViewModel != null ? instruementViewModel.Note : null,
                            Instrument = model.Instrument,
                            CollectedDate = model.CollectedDate,
                            CollectedBy = token.UserID,
                            CollectionModeId = model.CollectionModeId,
                        };
                        if (model.CollectionModeId == (byte)PaymentMode.Cash)
                        {
                            feeCollection.Status = (byte)FeeCollectionStatus.Approved;
                        }
                        else
                        {
                            feeCollection.Status = (byte)FeeCollectionStatus.Requested;
                        }
                        (feeCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeCollection>("Create", feeCollection, token);
                        collectionResult = await feeCollectionRepository.AddAsync(feeCollection);

                        if (collectionResult.Id > 0)
                        {
                            long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<FeeCollectionDetails>(await feeCollectionDetailsRepository.GetAsync()));
                            List<FeeCollectionDetails> collectionDetails = new List<FeeCollectionDetails>();
                            foreach (PayingFeeViewModel collectionDetail in model.PayingFeeList)
                            {
                                if (collectionDetail.Amount > 0)
                                {
                                    FeeCollectionDetails feeCollectionDetailsRepository = new FeeCollectionDetails
                                    {
                                        Id = detailsId + 1,
                                        FeeCollectionId = collectionResult.Id,
                                        FeeId = collectionDetail.FeeId,
                                        FeeAmount = collectionDetail.Amount
                                    };
                                    detailsId++;
                                    collectionDetails.Add(feeCollectionDetailsRepository);
                                }
                            }
                            List<FeeCollectionDetails> result = await feeCollectionDetailsRepository.AddRangeAsync(collectionDetails);
                            if (result.Count > 0)
                            {
                                if (model.CollectionModeId == (byte)PaymentMode.AccountPayeeCheque)
                                {
                                    BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                    bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                    bankTransfer.Deposit = model.Amount;
                                    bankTransfer.RequestBy = token.UserID;
                                    bankTransfer.TransferFromForm = (byte)TransferFromForm.FeeCollection;
                                    bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                    bankTransfer.Status = (byte)TransferStatus.Requested;
                                    bankTransfer.Note = "This transaction if form fee Collection with id-" + collectionResult.FeeCollectionNo;

                                    BankTransfer transfer = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);

                                    if (transfer != null)
                                    {
                                        response.StatusCode = (byte)StatusCode.Success;
                                        response.Message = "Fee Collection successfully.";
                                    }
                                }
                                else if (model.CollectionModeId == (byte)PaymentMode.DepositeToBank)
                                {
                                    BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                    bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                    bankTransfer.Deposit = model.Amount;
                                    bankTransfer.RequestBy = token.UserID;
                                    bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                                    bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                    bankTransfer.TransferFromForm = (byte)TransferFromForm.FeeCollection;
                                    bankTransfer.Status = (byte)TransferStatus.Requested;
                                    bankTransfer.Note = "This transaction if form fee Collection with id-" + collectionResult.FeeCollectionNo;

                                    BankTransfer result1 = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);

                                    if (result1 != null)
                                    {
                                        response.StatusCode = (byte)StatusCode.Success;
                                        response.Message = "Fee Collection successfully.";
                                    }
                                }
                                else if (model.CollectionModeId == (byte)PaymentMode.MobileBanking)
                                {
                                    MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                                    mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                                    mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                    mobileBankTransfer.Deposit = model.Amount;
                                    mobileBankTransfer.RequestBy = token.UserID;
                                    mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                    mobileBankTransfer.TransferFrom = (byte)TransferFromForm.FeeCollection;
                                    mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                                    mobileBankTransfer.Note = "This transaction if form fee Collection with id-" + collectionResult.FeeCollectionNo;

                                    MobileBankingTransfer result2 = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(mobileBankTransfer.ToString(), "MobileBankTransfer/save", accessToken);

                                    if (result2 != null)
                                    {
                                        response.StatusCode = (byte)StatusCode.Success;
                                        response.Message = "Fee Collection successfully.";
                                    }
                                }

                            }
                            if (model.FeeTypeId == (byte)FeeType.Collection)
                            {
                                List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);

                                ReportTemplate report = reportTemplates.Find(x => x.ReportId == (byte)Reports.FeeCollection);
                                if (report == null)
                                {
                                    report = reportTemplates.Find(x => x.InstituteId == token.InstituteID
                                    && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.FeeCollection);
                                }
                                Student student = await ApiHelper.ApiPostAsync<Student>(model.StudentId.ToString(), "Student/search", accessToken);

                                CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(student.CampusId.ToString(), "Campuses/search", accessToken);

                                UserViewModel collectedby = await ApiHelper.ApiPostAsync<UserViewModel>(feeCollection.CollectedBy.ToString(), "User/search", accessToken);
                                var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                                var data = new
                                {
                                    StudentNo = student.StudentNo,
                                    StudentName = student.StudentName,
                                    InstituteName = campus.InstituteName,
                                    CampusName = campus.CampusName,
                                    StudentAddress = "N/A",
                                    PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(model.CollectedDate),
                                    PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)model.CollectionModeId),
                                    CollectedBy = collectedby.FullName,
                                    CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                                    ForwardedBy = "-",
                                    ForwardedDate = "-",
                                    ApprovedBy = "-",
                                    ApprovedDate = "-",
                                    FeeCollectionNo = feeCollection.FeeCollectionNo,
                                };

                                report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                                string total =
                                    System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                                        NumberReader.ReadNumberToWords((int)model.PayingFeeList.Sum(x => x.Amount)));
                                response.ResponseObj = new
                                {
                                    report = report,
                                    campusImage = campusImage,
                                    total = total
                                };
                                transaction.Complete();
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Fee Collection save successfully.";
                            }
                        }
                        if (model.FeeTypeId == (byte)FeeType.Deduction)
                        {
                            transaction.Complete();
                            response.StatusCode = (byte)StatusCode.Success;
                            response.Message = "Fee deduction save successfully.";
                        }
                    }
                    //if (model.FeeTypeId == (byte)FeeType.Collection && collectionResult != null)
                    //{
                    //    Student selectedstudent = await studentRepository.GetAsync(model.StudentId);
                    //    Institute institute = await instituteRepository.GetAsync(selectedstudent.InstituteId);
                    //    string paidDetails = "paid TK" + collectionResult.Amount.ToString("N2") + " as fee/s on "
                    //        + Formater.FormatDateddMMyyyy(collectionResult.CollectedDate) + "\n-" + institute.InstituteName;
                    //    await studentsBLL.SendMessage(13, selectedstudent, token, paidDetails);
                    //}
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Fee Collection save failed.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
        }

        public async Task<ResponseMessage> SearchFeeCollectionDeatils(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeCollection feeCollection = await feeCollectionRepository.GetAsync(id);
                    if (feeCollection != null)
                    {
                        List<FeeCollectionDetails> collectionDetails = await feeCollectionDetailsRepository.FilterListAsync(x =>
                            x.FeeCollectionId == id);

                        StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(feeCollection.StudentId.ToString(), "Student/searchDetails", accessToken);

                        UserViewModel collectedby = await ApiHelper.ApiPostAsync<UserViewModel>(feeCollection.CollectedBy.ToString(), "User/search", accessToken);
                        if (collectionDetails.Count > 0)
                        {
                            FeeCollectionDetailsViewModel feeCollectionViewModel = new FeeCollectionDetailsViewModel
                            {
                                FeeCollectionNo = feeCollection.FeeCollectionNo,
                                CollectionModeName = feeCollection.CollectionModeId != null ? Formater.GetEnumValueDescription<PaymentMode>((int)feeCollection.CollectionModeId) : null,
                                ClassName = studentDetails.studentDetais.ClassName,
                                Amount = feeCollection.Amount,
                                Note = feeCollection.Note,
                                InstituteName = studentDetails.studentDetais.InstituteName,
                                CampusId = feeCollection.CampusId,
                                CampusName = studentDetails.studentDetais.CampusName,
                                Status = feeCollection.Status,
                                StatusName = Formater.GetEnumValueDescription<FeeCollectionStatus>(feeCollection.Status),
                                CollectedName = feeCollection.CollectedBy > 0 ? collectedby.FullName : null,
                                CollectionDateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                                ActionHistory = await HistoryDetector.GetHistory(feeCollection.ActionHistory, accessToken),
                                StudentNo = studentDetails.studentDetais.StudentNo,
                                StudentName = studentDetails.studentDetais.StudentName
                            };
                            foreach (FeeCollectionDetails details in collectionDetails)
                            {
                                CollectionDetailsDetailsViewModel collectionDetailsViewModel = new CollectionDetailsDetailsViewModel
                                {
                                    FeeName = feeRepository.Get(details.FeeId).FeeName,
                                    FeeAmount = details.FeeAmount
                                };
                                feeCollectionViewModel.CollectionDetailsDetailsViewModels.Add(collectionDetailsViewModel);
                            }
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = feeCollectionViewModel;
                        }
                        else
                        {
                            response.Message = "Not found any data with id: " + id;
                            response.StatusCode = (byte)StatusCode.NotFound;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteFeeCollection(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeCollection feeCollection = await feeCollectionRepository.GetAsync(id);
                    if (feeCollection != null && DataController.IsReturnable(feeCollection, token))
                    {
                        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await feeCollectionRepository.DeleteAsync(feeCollection);
                            List<FeeCollectionDetails> lstFeeCollectionDetails = await feeCollectionDetailsRepository
                                    .FilterListAsync(x => x.FeeCollectionId == id);
                            await feeCollectionDetailsRepository.DeleteRangeAsync(lstFeeCollectionDetails);
                            response.Message = "Free Collection Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = feeCollection;
                            auditLog.Action = "Fee Collection: Delete record with id " + feeCollection.Id;
                            auditLog.Result = "Success";
                            transaction.Complete();
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Fee Collection";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<ResponseMessage> searchFeeCollectionForTable(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FeeCollection> feeCollections, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<FeeCollection>("CollectedDate", requestMessage.Content, token);
                List<FeeCollectionDetailsViewModel> feeCollectionDetailsViewModels = new List<FeeCollectionDetailsViewModel>();
                if (feeCollections.Count > 0)
                {
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                    foreach (FeeCollection feeCollection in feeCollections)
                    {
                        StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(feeCollection.StudentId.ToString(), "Student/searchDetails", accessToken);
                        FeeCollectionDetailsViewModel feeCollectionDetailsViewModel = new FeeCollectionDetailsViewModel
                        {
                            Id = feeCollection.Id,
                            StudentId = studentDetails.studentDetais.Id,
                            FeeCollectionId = feeCollection.Id,
                            CampusId = feeCollection.CampusId,
                            FeeCollectionNo = feeCollection.FeeCollectionNo,
                            ClassName = studentDetails.studentDetais.ClassName,
                            CollectedDate = feeCollection.CollectedDate,
                            Amount = feeCollection.Amount,
                            Note = feeCollection.Note,
                            CapturedByName = users.Find(x => x.Id == feeCollection.ObjActionHistory.CreatedBy).FullName,
                            CollectionDateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                            CollectionModeId = feeCollection.CollectionModeId != null ? feeCollection.CollectionModeId : 0,
                            Status = feeCollection.Status,
                            StatusName = Formater.GetEnumValueDescription<FeeCollectionStatus>(feeCollection.Status),
                            StudentName = studentDetails.studentDetais.StudentName,
                            StudentNo = studentDetails.studentDetais.StudentNo,
                            CapturedBy = feeCollection.ObjActionHistory.CreatedBy
                        };
                        feeCollectionDetailsViewModels.Add(feeCollectionDetailsViewModel);
                    }
                    response.ResponseObj = new { data = feeCollectionDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fee Collection";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddmissionFee(SearchFeeSettingsViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(model.Id.ToString(), "Student/searchDetails", accessToken);

                    if (studentDetails != null && DataController.IsReturnable(studentDetails, token))
                    {
                        FeeSetting feeSetting = await DataController.GetCampusDataIfHasElseInstituteData<FeeSetting>(x =>
                            x.Status == (byte)FeeSettingStatus.Approved && x.FeeId == model.FeeId && x.ObjClassSettingsId.Contains(model.ClassSettingId), token);

                        if (feeSetting != null)
                        {
                            FeeCollection feeCollection = await feeCollectionRepository.FilterOneAsync(x => x.StudentId == model.Id);
                            var data = new List<FeeCollectionDetails>();
                            if (feeCollection != null)
                            {
                                data = await feeCollectionDetailsRepository.FilterListAsync(x => x.FeeId == feeSetting.FeeId
                                    && x.FeeCollectionId == feeCollection.Id);
                            }
                            if (feeCollection == null || data.Count == 0)
                            {
                                AddmissionFeeCollectionViewModel addmissionFeeCollectionViewModel = new AddmissionFeeCollectionViewModel
                                {
                                    StudentId = (long)studentDetails.studentDetais.Id,
                                    Ammount = feeSetting.FeeAmount,
                                    StudentName = studentDetails.studentDetais.StudentName,
                                    StudentNo = studentDetails.studentDetais.StudentNo,
                                    ClassName = studentDetails.studentDetais.ClassName,
                                    FathersName = studentDetails.studentBasic.FatherName,
                                    MobileNo = studentDetails.studentDetais.MobileNo,
                                    PaymentDate = Formater.FormatDateddMMyyyy(DateTime.UtcNow),
                                    FeeSettingId = feeSetting.Id,
                                    FeeId = feeSetting.FeeId,
                                    FeeTypeId = feeSetting.ApplicableTypeId,
                                    ClassSettingId = studentDetails.studentDetais.ClassSettingId
                                };
                                response.ResponseObj = addmissionFeeCollectionViewModel;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.Message = "Your addmission fee is paid.";
                                response.StatusCode = (byte)StatusCode.Failed;
                            }
                        }
                        else
                        {
                            response.Message = "Could not found any fee setting!";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any applicant. Please apply first and try again.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SaveAddmissionFee(AddmissionFeeCollectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(model.StudentId.ToString(), "Student/searchDetails", accessToken);

                    if (studentDetails != null && DataController.IsReturnable(studentDetails, token))
                    {
                        CodeAndId feePayablecodeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>(
                            await feePayableRepository.GetAsync(), (long)studentDetails.studentDetais.CampusId, (long)studentDetails.studentDetais.InstituteId, accessToken);
                        FeePayable feePayable = new FeePayable
                        {
                            Id = feePayablecodeAndId.Id + 1,
                            FeeSettingId = model.FeeSettingId,
                            CampusId = (long)studentDetails.studentDetais.CampusId,
                            InstituteId = (long)studentDetails.studentDetais.InstituteId,
                            FeePayableNo = feePayablecodeAndId.No,
                            FeeAmount = model.Ammount,
                            FeeId = model.FeeId,
                            ApplicableFor = DateTime.UtcNow,
                            AppliedDate = DateTime.UtcNow,
                            StudentId = (long)studentDetails.studentDetais.Id,
                            ApplicableTypeId = model.FeeTypeId,
                            Status = (byte)Status.Active,
                        };
                        CodeAndId feeCollectioncodeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeCollection>(
                            await feeCollectionRepository.GetAsync(), (long)studentDetails.studentDetais.CampusId,
                            (long)studentDetails.studentDetais.InstituteId, accessToken);
                        FeeCollection feeCollection = new FeeCollection()
                        {
                            Id = feeCollectioncodeAndId.Id + 1,
                            CampusId = (long)studentDetails.studentDetais.CampusId,
                            InstituteId = (long)studentDetails.studentDetais.InstituteId,
                            FeeCollectionNo = feeCollectioncodeAndId.No,
                            Amount = model.Ammount,
                            StudentId = model.StudentId,
                            ClassSettingId = studentDetails.studentDetais.ClassSettingId,
                            CollectedDate = AppHelper.GetDateWithTimeSpan(model.CollectedDate),
                            CollectionModeId = model.CollectionModeId,
                            CollectedBy = token.UserID,
                            Status = model.CollectionModeId == (byte)PaymentMode.Cash ? (byte)FeeCollectionStatus.Approved
                                     : (byte)FeeCollectionStatus.Requested
                        };
                        (feeCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeCollection>("Create", feeCollection, token);
                        long feeCollectionDetailsId = await IdGenerator.GenerateChildClassIdAsync<FeeCollectionDetails>(await feeCollectionDetailsRepository.GetAsync());
                        FeeCollectionDetails collectionDetails = new FeeCollectionDetails()
                        {
                            Id = feeCollectionDetailsId + 1,
                            FeeCollectionId = feeCollection.Id,
                            FeeAmount = model.Ammount,
                            FeeId = model.FeeId
                        };
                        //CodeAndId codeAndId = await IdGenerator.GenerateStudentNoAsync(await studentRepository.FilterListAsync
                        //    (x => x.InstituteId == student.InstituteId && x.CampusId == student.CampusId &&
                        //    x.StudentNo != null), student.InstituteId, student.CampusId);
                        //ResponseMessage res3 = await ApiHelper.ApiPostAsyn<>(model.StudentId.ToString(), "Student/search", accessToken);
                        //Student student = JsonConvert.DeserializeObject<Student>(res3.ResponseObj.ToString());

                        //student.Status = (byte)StudentStatus.Student;
                        //studentGurdian.Status = (byte)StudentStatus.Student;
                        //student.ClassRoll = await ClassRollGenerator.GenerateClassRoll(student.AcademicYearId, student.ClassSettingId, token);
                        //string st = "";
                        //(student, st) = HistoryDetector.DetectChangesOnRowAction<Student>("Student", student, token);

                        UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(feeCollection.CollectedBy.ToString(), "User/search", accessToken);

                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await feePayableRepository.AddAsync(feePayable);
                            await feeCollectionRepository.AddAsync(feeCollection);
                            await feeCollectionDetailsRepository.AddAsync(collectionDetails);
                            List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);

                            ReportTemplate report = reportTemplates.Find(x => x.InstituteId == feeCollection.InstituteId
                                                                && x.CampusId == feeCollection.CampusId && x.ReportId == (byte)Reports.FeeCollection);

                            if (report == null)
                            {
                                report = reportTemplates.Find(x => x.InstituteId == 0 && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                            }
                            CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(studentDetails.studentDetais.CampusId.ToString(), "Campuses/search", accessToken);
                            var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                            var data = new
                            {
                                StudentNo = studentDetails.studentDetais.StudentNo,
                                StudentName = studentDetails.studentDetais.StudentName,
                                InstituteName = studentDetails.studentDetais.InstituteName,
                                CampusName = campus.CampusName,
                                StudentAddress = "N/A",
                                PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(model.CollectedDate),
                                PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)model.CollectionModeId),
                                CollectedBy = user.FullName,
                                CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                                ForwardedBy = "-",
                                ForwardedDate = "-",
                                ApprovedBy = "-",
                                ApprovedDate = "-",
                                FeeCollectionNo = feeCollection.FeeCollectionNo,
                            };

                            report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                            string total =
                                System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                                    NumberReader.ReadNumberToWords((int)model.Ammount));
                            response.ResponseObj = new
                            {
                                report = report,
                                campusImage = campusImage,
                                total = total,
                                studentName = studentDetails.studentDetais.StudentName
                            };
                            transaction.Complete();

                            response.Message = "Fee collection successfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        //Institute institute = await instituteRepository.GetAsync(student.InstituteId);
                        //string paidDetails = "completed your admission process. TK" + feeCollection.Amount.ToString("N2") + " received as admission fee on "
                        //    + Formater.FormatDateddMMyyyy(feeCollection.CollectedDate) + "\n-" + institute.InstituteName;
                        //await studentsBLL.SendMessage(6, student, token, paidDetails);
                    }
                    else
                    {
                        response.Message = "Not found any student.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SaveApplicationFee(FeeCollectionViewModel model, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                ApplicantSearchViewModel applicantInfo = await ApiHelper.ApiPostAsync<ApplicantSearchViewModel>(model.ApplicantId.ToString(), "Applicants/search", accessToken);
                Student applicant = applicantInfo.Applicant;
                if (applicant != null)
                {
                    try
                    {
                        FeeCollection feeCollection = new FeeCollection();
                        CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeCollection>
                            (await feeCollectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                        var applyingInfo = JsonConvert.DeserializeObject<ApplyingInfo>(applicant.ApplyingInfo);
                        feeCollection.Id = codeAndId.Id + 1;
                        feeCollection.StudentId = model.StudentId != null ? (long)model.StudentId : applicant.Id;
                        feeCollection.CampusId = applyingInfo.CampusId;
                        feeCollection.InstituteId = applyingInfo.InstituteId;
                        feeCollection.FeeCollectionNo = codeAndId.No;
                        feeCollection.ClassSettingId = applyingInfo.ClassSettingId;
                        feeCollection.CollectionModeId = model.CollectionModeId;
                        feeCollection.Amount = model.Amount;
                        feeCollection.CollectedDate = model.CollectedDate;
                        feeCollection.CollectedBy = token.UserID;
                        feeCollection.Status = model.CollectionModeId == (byte)PaymentMode.Cash ? (byte)FeeCollectionStatus.Approved
                                     : (byte)FeeCollectionStatus.Requested;
                        (feeCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeCollection>("Create", feeCollection, token);

                        long feeCollectionDetailsId = await IdGenerator.GenerateChildClassIdAsync<FeeCollectionDetails>
                                (await feeCollectionDetailsRepository.GetAsync());
                        FeeCollectionDetails collectionDetails = new FeeCollectionDetails()
                        {
                            Id = feeCollectionDetailsId + 1,
                            FeeCollectionId = feeCollection.Id,
                            FeeId = model.FeeID,
                            FeeAmount = feeCollection.Amount
                        };
                        CodeAndId feePayableCodeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>
                            (await feePayableRepository.GetAsync(), applicant.CampusId, applicant.InstituteId, accessToken);
                        FeePayable feePayable = new FeePayable()
                        {
                            Id = feePayableCodeAndId.Id + 1,
                            FeeId = model.FeeID,
                            CampusId = token.CampusID,
                            InstituteId = token.InstituteID,
                            FeePayableNo = feePayableCodeAndId.No,
                            ApplicableTypeId = (byte)FeeTypes.ApplicationFee,
                            FeeAmount = feeCollection.Amount,
                            ApplicableFor = DateTime.UtcNow,
                            AppliedDate = DateTime.UtcNow,
                            FeeSettingId = model.FeeSettingId,
                            StudentId = applicant.Id,
                            Status = (byte)Status.Active
                        };
                        CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(applicant.CampusId.ToString(), "Campuses/search", accessToken);
                        List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);
                        User user = await ApiHelper.ApiPostAsync<User>(feeCollection.CollectedBy.ToString(), "User/search", accessToken);
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await feePayableRepository.AddAsync(feePayable);
                            await feeCollectionRepository.AddAsync(feeCollection);
                            await feeCollectionDetailsRepository.AddAsync(collectionDetails);

                            ReportTemplate report = reportTemplates.Find(x => x.InstituteId == token.InstituteID
                                                                && x.CampusId == token.CampusID && x.ReportId == (byte)Reports.FeeCollection);
                            if (report == null)
                            {
                                report = reportTemplates.Find(x => x.InstituteId == 0
                                && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                            }

                            var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                            var data = new
                            {
                                StudentNo = applicant.StudentNo,
                                StudentName = applicant.StudentName,
                                InstituteName = campus.InstituteName,
                                CampusName = campus.CampusName,
                                StudentAddress = "N/A",
                                PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(model.CollectedDate),
                                PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)model.CollectionModeId),
                                CollectedBy = user.FullName,
                                CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                                ForwardedBy = "-",
                                ForwardedDate = "-",
                                ApprovedBy = "-",
                                ApprovedDate = "-",
                                FeeCollectionNo = feeCollection.FeeCollectionNo,
                            };

                            report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                            string total =
                                System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                                    NumberReader.ReadNumberToWords((int)model.Amount));
                            response.ResponseObj = new
                            {
                                report = report,
                                campusImage = campusImage,
                                total = total,
                                studentName = applicant.StudentName
                            };

                            transaction.Complete();

                            response.Message = "Application payment successful.";
                        }
                        //await SendMessage(applicant, model.Amount, token, accessToken);
                    }
                    catch (Exception e)
                    {
                        response.Message = "Application payment failed.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.Message = "Application payment failed.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Unable to fetch data.";
                response.StatusCode = (byte)StatusCode.Exception;
            }
            return response;
        }
        public async Task<ResponseMessage> SearchFeeCollectionAddData(ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<BankAccount> bankAccounts = await DataController.GetActiveDataListAsync<BankAccount>(token);
                List<MobileBankingAccount> mobileBankingAccounts = await DataController.GetActiveDataListAsync<MobileBankingAccount>(token);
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
        public async Task<ResponseMessage> SearchDataToPrintFeeCollection(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (id > 0)
                {
                    FeeCollection feeCollection = await feeCollectionRepository.GetAsync(id);
                    if (feeCollection != null && DataController.IsReturnable(feeCollection, token))
                    {
                        StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(feeCollection.StudentId.ToString(), "Student/searchDetails", accessToken);

                        List<FeeCollectionDetails> feeCollectionDetails = await feeCollectionDetailsRepository.FilterListAsync(x =>
                            x.FeeCollectionId == id);

                        List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(s =>
                        s.ApplicableFor.Date <= feeCollection.ObjActionHistory.CreatedDate.Date && s.StudentId == feeCollection.StudentId);
                        List<FeeCollection> feeCollections = await feeCollectionRepository.FilterListAsync(x =>
                                 x.StudentId == feeCollection.StudentId && x.Status == (byte)FeeCollectionStatus.Approved
                                 && x.CollectedDate <= feeCollection.CollectedDate);
                        List<PayingFees> payingFees = new List<PayingFees>();
                        var oldFeeCollectionDetails = await feeCollectionDetailsRepository.FilterListAsync(x =>
                            feeCollections.Select(y => y.Id).Contains(x.FeeCollectionId));
                        var payables = feePayables.GroupBy(x => x.FeeId);
                        foreach (var payable in payables)
                        {
                            List<FeeCollectionDetails> feeColDetails = oldFeeCollectionDetails.FindAll(x =>
                                x.FeeId == payable.FirstOrDefault().FeeId && !feeCollectionDetails.Select(y => y.Id).Contains(x.Id));

                            var paidAmount = feeCollectionDetails.FindAll(x => x.FeeId == payable.FirstOrDefault().FeeId)
                                .Sum(x => x.FeeAmount);
                            PayingFees payingFee = new PayingFees
                            {
                                FeeId = payable.FirstOrDefault().FeeId,
                                FeeName = feeRepository.Get(payable.FirstOrDefault().FeeId).FeeName,
                                Payable = payable.Sum(x => x.FeeAmount) - feeColDetails.Sum(x => x.FeeAmount),
                                StudentId = (long)studentDetails.studentDetais.StudentId
                            };
                            payingFee.Amount = paidAmount;
                            payingFee.DueAmount = payingFee.Payable - paidAmount;
                            payingFees.Add(payingFee);
                        }
                        List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);

                        ReportTemplate report = reportTemplates.Find(x => x.InstituteId == feeCollection.InstituteId
                                                            && x.CampusId == feeCollection.CampusId && x.ReportId == (byte)Reports.FeeCollection);
                        if (report == null)
                        {
                            report = reportTemplates.Find(x => x.InstituteId == 0 && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                        }
                        UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(feeCollection.CollectedBy.ToString(), "User/search", accessToken);

                        CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(studentDetails.studentDetais.CampusId.ToString(), "Campuses/search", accessToken);

                        var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                        var data = new
                        {
                            StudentNo = studentDetails.studentDetais.StudentNo,
                            StudentName = studentDetails.studentDetais.StudentName,
                            InstituteName = studentDetails.studentDetais.InstituteName,
                            CampusName = campus.CampusName,
                            //StudentAddress = await addressFormater.FormatAddress(new AddressViewModel
                            //{
                            //    Country = student.ObjBasicInfo.BirthCountryId,
                            //    District = student.ObjAddress.PresentDistrictId.ToString(),
                            //    PostCode = student.ObjAddress.PresentPostCode,
                            //    PostOffice = student.ObjAddress.PresentPostOfficeId,
                            //    RoadBlockSector = student.ObjAddress.PresentRoadBlockSector,
                            //    Upazila = student.ObjAddress.PresentUpazilaId,
                            //    VillageHouse = student.ObjAddress.PresentVillageHouse
                            //}),
                            FatherName = studentDetails.studentBasic.FatherName,
                            PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                            PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)feeCollection.CollectionModeId),
                            CollectedBy = user.FullName,
                            CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeCollection.CollectedDate),
                            FeeCollectionNo = feeCollection.FeeCollectionNo,
                            ForwardedBy = "-",
                            ForwardedDate = "-",
                            ApprovedBy = "-",
                            ApprovedDate = "-"
                        };

                        report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                        string total =
                            System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                                NumberReader.ReadNumberToWords((int)feeCollectionDetails.Sum(x => x.FeeAmount)));
                        response.ResponseObj = new
                        {
                            report = report,
                            campusImage = campusImage,
                            total = total,
                            studentName = studentDetails.studentDetais.StudentName,
                            payingFees = payingFees
                        };
                    }
                    else
                    {
                        response.Message = "Not found any student.";
                        response.StatusCode = (byte)StatusCode.Failed;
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
