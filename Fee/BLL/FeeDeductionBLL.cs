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
    public class FeeDeductionBLL
    {
        private readonly IRepository<FeeDeduction> feeDeductionRepository;
        private readonly IRepository<FeeDeductionDetails> feeDeductionDetailsRepository;
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly AddressFormater addressFormater;
        AuditLog auditLog = new AuditLog();

        public FeeDeductionBLL(IRepository<FeeDeduction> feeDeductionRepository,
            IRepository<FeeDeductionDetails> feeDeductionDetailsRepository,
            IRepository<Fees> feeRepository, IRepository<FeePayable> feePayableRepository)
        {
            this.feeDeductionRepository = feeDeductionRepository;
            this.feeDeductionDetailsRepository = feeDeductionDetailsRepository;
            this.feeRepository = feeRepository;
            this.feePayableRepository = feePayableRepository;
            this.addressFormater = addressFormater;
        }
        public async Task SaveFeeDeduction(FeeDeductionViewModel model, ResponseMessage response, UserAuthorization token,
            HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model.Amount != 0)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeDeduction>(
                        await feeDeductionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    FeeDeduction deductionResult = null;
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                            JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);

                        FeeDeduction feeDeduction = new FeeDeduction()
                        {
                            Id = codeAndId.Id + 1,
                            StudentId = model.StudentId > 0 ? (long)model.StudentId : (long)model.ApplicantId,
                            InstituteId = (long)model.InstituteId,
                            CampusId = (long)model.CampusId,
                            FeeDeductionNo = codeAndId.No,
                            FeeDeductionNoUser = model.FeeDeductionNoUser,
                            ClassSettingId = model.ClassSettingId,
                            Amount = model.Amount,
                            Note = instruementViewModel != null ? instruementViewModel.Note : null,
                            Instrument = model.Instrument,
                            DeductedDate = model.DeductedDate,
                            DeductedBy = token.UserID
                        };
                        feeDeduction.Status = (byte)FeeDeductionStatus.Requested;
                        (feeDeduction, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeDeduction>("Create", feeDeduction, token);
                        (feeDeduction, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeDeduction>("Request", feeDeduction, token);
                        deductionResult = await feeDeductionRepository.AddAsync(feeDeduction);

                        if (deductionResult.Id > 0)
                        {
                            long detailsId = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<FeeDeductionDetails>(await feeDeductionDetailsRepository.GetAsync()));
                            List<FeeDeductionDetails> feeDeductionDetails = new List<FeeDeductionDetails>();
                            foreach (PayingFeeViewModel payingFee in model.PayingFeeList)
                            {
                                if (payingFee.Amount > 0)
                                {
                                    FeeDeductionDetails feeDeductionDetailsRepository = new FeeDeductionDetails
                                    {
                                        Id = detailsId + 1,
                                        FeeDeductionId = deductionResult.Id,
                                        FeeId = payingFee.FeeId,
                                        FeeAmount = payingFee.Amount
                                    };
                                    detailsId++;
                                    feeDeductionDetails.Add(feeDeductionDetailsRepository);
                                }
                            }
                            List<FeeDeductionDetails> result = await feeDeductionDetailsRepository.AddRangeAsync(feeDeductionDetails);
                            transaction.Complete();
                            response.StatusCode = (byte)StatusCode.Success;
                            response.Message = "Fee deduction save successfully.";
                        }
                    }
                    //if (deductionResult != null)
                    //{
                    //    Student selectedstudent = await studentRepository.GetAsync(model.StudentId);
                    //    Institute institute = await instituteRepository.GetAsync(selectedstudent.InstituteId);
                    //    string paidDetails = " minus TK" + deductionResult.Amount.ToString("N2") + " as fee deduction on "
                    //        + Formater.FormatDateddMMyyyy(deductionResult.DeductedDate) + "\n-" + institute.InstituteName;
                    //    await studentsBLL.SendMessage(13, selectedstudent, token, paidDetails);
                    //}
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Fee deduction save failed.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
        }
        public async Task<ResponseMessage> UpdateFeeDeduction(FeeDeductionViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    FeeDeduction feeDeduction = await feeDeductionRepository.GetAsync(model.Id);

                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        feeDeduction.Status = model.Status > 0 ? (byte)model.Status : feeDeduction.Status;
                        (feeDeduction, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeDeduction>(model.ActionName, feeDeduction, token);
                    }
                    FeeDeduction result = await feeDeductionRepository.UpdateAsync(feeDeduction);
                    response.Message = AppHelper.GetResponseMessage<FeeDeduction>(model.ActionName);
                    response.ResponseObj = result;
                    auditLog.Action = "Fee Deduction: Updated record with id " + result.Id;
                    auditLog.Result = "Success";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchFeeDeductionDeatils(RequestMessage request, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeDeduction feeDeduction = await feeDeductionRepository.GetAsync(id);
                    if (feeDeduction != null)
                    {
                        List<FeeDeductionDetails> feeDeductionDetails = await feeDeductionDetailsRepository.FilterListAsync(x =>
                            x.FeeDeductionId == id);
                        StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(feeDeduction.StudentId.ToString(), "Student/searchDetails", accessToken);

                        UserViewModel deductedby = await ApiHelper.ApiPostAsync<UserViewModel>(feeDeduction.DeductedBy.ToString(), "User/search", accessToken);
                        //Student student = await studentRepository.GetAsync(feeDeduction.StudentId);
                        if (feeDeductionDetails.Count > 0)
                        {
                            //ClassSetting classSetting = await classSettingRepository.GetAsync(feeDeduction.ClassSettingId);
                            FeeDeductionDetailsViewModel feeDeductionViewModel = new FeeDeductionDetailsViewModel
                            {
                                Id = feeDeduction.Id,
                                FeeDeductionNo = feeDeduction.FeeDeductionNo,
                                ClassName = studentDetails.studentDetais.ClassName,
                                Amount = feeDeduction.Amount,
                                Note = feeDeduction.Note,
                                InstituteName = studentDetails.studentDetais.InstituteName,
                                CampusId = feeDeduction.CampusId,
                                CampusName = studentDetails.studentDetais.CampusName,
                                Status = feeDeduction.Status,
                                StatusName = Formater.GetEnumValueDescription<FeeDeductionStatus>(feeDeduction.Status),
                                DeductedByName = feeDeduction.DeductedBy > 0 ? deductedby.FullName : null,
                                DeductedDateString = Formater.FormatDateddMMyyyy(feeDeduction.DeductedDate),
                                ActionHistory = await HistoryDetector.GetHistory(feeDeduction.ActionHistory, accessToken),
                                StudentNo = studentDetails.studentDetais.StudentNo,
                                StudentName = studentDetails.studentDetais.StudentName
                            };
                            foreach (FeeDeductionDetails details in feeDeductionDetails)
                            {
                                CollectionDetailsDetailsViewModel collectionDetailsViewModel = new CollectionDetailsDetailsViewModel
                                {
                                    FeeName = feeRepository.Get(details.FeeId).FeeName,
                                    FeeAmount = details.FeeAmount
                                };
                                feeDeductionViewModel.CollectionDetailsDetailsViewModels.Add(collectionDetailsViewModel);
                            }
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = feeDeductionViewModel;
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
                // //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteFeeDeduction(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeDeduction feeDeduction = await feeDeductionRepository.GetAsync(id);
                    if (feeDeduction != null && DataController.IsReturnable(feeDeduction, token))
                    {
                        await feeDeductionRepository.DeleteAsync(feeDeduction);
                        List<FeeDeductionDetails> lstFeeDeductionDetails = await feeDeductionDetailsRepository
                                .FilterListAsync(x => x.FeeDeductionId == id);
                        await feeDeductionDetailsRepository.DeleteRangeAsync(lstFeeDeductionDetails);
                        response.Message = "Free deduction Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feeDeduction;
                        auditLog.Action = "Fee deduction: Delete record with id " + feeDeduction.Id;
                        auditLog.Result = "Success";
                    }
                    else
                    {
                        response.Message = "Not found any Fee Deduction";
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
        public async Task<ResponseMessage> searchFeeDeductionForTable(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FeeDeduction> feeDeductions, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<FeeDeduction>("DeductedDate", requestMessage.Content, token);
                List<FeeDeductionDetailsViewModel> feeDeductionDetailsViewModels = new List<FeeDeductionDetailsViewModel>();
                if (feeDeductions.Count > 0)
                {
                    foreach (FeeDeduction feeDeduction in feeDeductions)
                    {
                        StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(feeDeduction.StudentId.ToString(), "Student/searchDetails", accessToken);

                        //Student student = await studentRepository.GetAsync(feeDeduction.StudentId);
                        //ClassSetting classSetting = await classSettingRepository.GetAsync(feeDeduction.ClassSettingId);
                        FeeDeductionDetailsViewModel feeDeductionDetailsViewModel = new FeeDeductionDetailsViewModel
                        {
                            Id = feeDeduction.Id,
                            StudentId = studentDetails.studentDetais.Id,
                            InstituteName = feeDeduction.InstituteId > 0 ? studentDetails.studentDetais.InstituteName : null,
                            CampusId = feeDeduction.CampusId,
                            CampusName = feeDeduction.CampusId > 0 ? studentDetails.studentDetais.CampusName : null,
                            FeeDeductionNo = feeDeduction.FeeDeductionNo,
                            ClassName = studentDetails.studentDetais.ClassName,
                            DeductedDate = feeDeduction.DeductedDate,
                            Amount = feeDeduction.Amount,
                            DeductedDateString = Formater.FormatDateddMMyyyy(feeDeduction.DeductedDate),
                            Status = feeDeduction.Status,
                            StatusName = Formater.GetEnumValueDescription<FeeDeductionStatus>(feeDeduction.Status),
                            StudentName = studentDetails.studentDetais.StudentName,
                            StudentNo = studentDetails.studentDetais.StudentNo,
                            CapturedBy = feeDeduction.ObjActionHistory.CreatedBy
                        };
                        feeDeductionDetailsViewModels.Add(feeDeductionDetailsViewModel);
                    }
                    response.ResponseObj = new { data = feeDeductionDetailsViewModels, monthYearSelector };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fee deduction";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDataToPrintFeeDeduction(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (id > 0)
                {
                    FeeDeduction feeDeduction = await feeDeductionRepository.GetAsync(id);
                    if (feeDeduction != null && DataController.IsReturnable(feeDeduction, token))
                    {
                        Student student = await ApiHelper.ApiPostAsync<Student>(feeDeduction.StudentId.ToString(), "Student/search", accessToken);

                        //Student student = await studentRepository.GetAsync(feeDeduction.StudentId);
                        List<FeeDeductionDetails> feeDeductionDetails = await feeDeductionDetailsRepository.FilterListAsync(x =>
                            x.FeeDeductionId == id);

                        List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(s =>
                        s.ApplicableFor.Date <= feeDeduction.ObjActionHistory.CreatedDate.Date && s.StudentId == feeDeduction.StudentId);
                        List<FeeDeduction> feeDeductions = await feeDeductionRepository.FilterListAsync(x =>
                                 x.StudentId == feeDeduction.StudentId && x.Status == (byte)FeeDeductionStatus.Approved
                                 && x.DeductedDate <= feeDeduction.DeductedDate);
                        List<PayingFees> payingFees = new List<PayingFees>();
                        var oldFeeDeductionDetails = await feeDeductionDetailsRepository.FilterListAsync(x =>
                            feeDeductions.Select(y => y.Id).Contains(x.FeeDeductionId));
                        var payables = feePayables.GroupBy(x => x.FeeId);
                        foreach (var payable in payables)
                        {
                            List<FeeDeductionDetails> feeColDetails = oldFeeDeductionDetails.FindAll(x =>
                                x.FeeId == payable.FirstOrDefault().FeeId && !feeDeductionDetails.Select(y => y.Id).Contains(x.Id));

                            var paidAmount = feeDeductionDetails.FindAll(x => x.FeeId == payable.FirstOrDefault().FeeId)
                                .Sum(x => x.FeeAmount);
                            PayingFees payingFee = new PayingFees
                            {
                                FeeId = payable.FirstOrDefault().FeeId,
                                FeeName = feeRepository.Get(payable.FirstOrDefault().FeeId).FeeName,
                                Payable = payable.Sum(x => x.FeeAmount) - feeColDetails.Sum(x => x.FeeAmount),
                                StudentId = student.Id
                            };
                            payingFee.Amount = paidAmount;
                            payingFee.DueAmount = payingFee.Payable - paidAmount;
                            payingFees.Add(payingFee);
                        }
                        List<ReportTemplate> reportTemplates = await ApiHelper.ApiPostAsync<List<ReportTemplate>>("0", "ReportTemplate/search", accessToken);

                        ReportTemplate report = reportTemplates.Find(x => x.InstituteId == feeDeduction.InstituteId
                                                            && x.CampusId == feeDeduction.CampusId && x.ReportId == (byte)Reports.FeeCollection);
                        //ReportTemplate report = await reportRepository.FilterOneAsync(x => x.InstituteId == feeDeduction.InstituteId
                        //                                    && x.CampusId == feeDeduction.CampusId && x.ReportId == (byte)Reports.FeeCollection);
                        if (report == null)
                        {
                            report = reportTemplates.Find(x => x.InstituteId == 0
                            && x.CampusId == 0 && x.ReportId == (byte)Reports.FeeCollection);
                        }
                        UserViewModel deductedBy = await ApiHelper.ApiPostAsync<UserViewModel>(feeDeduction.DeductedBy.ToString(), "User/search", accessToken);

                        CampusesDetailsViewModel campus = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(student.CampusId.ToString(), "Campuses/search", accessToken);

                        //Campus campus = await campusRepository.GetAsync(student.CampusId);
                        var campusImage = campus != null ? ImageConverter.ConvertToBase64FormCDrive("CampusImages", campus.LogoImage) : null;
                        var data = new
                        {
                            StudentNo = student.StudentNo,
                            StudentName = student.StudentName,
                            InstituteName = campus.InstituteName,
                            CampusName = campus.CampusName,
                            StudentAddress = await addressFormater.FormatAddress(new AddressViewModel
                            {
                                Country = student.ObjBasicInfo.BirthCountryId,
                                District = student.ObjAddress.PresentDistrictId.ToString(),
                                PostCode = student.ObjAddress.PresentPostCode,
                                PostOffice = student.ObjAddress.PresentPostOfficeId,
                                RoadBlockSector = student.ObjAddress.PresentRoadBlockSector,
                                Upazila = student.ObjAddress.PresentUpazilaId,
                                VillageHouse = student.ObjAddress.PresentVillageHouse
                            }, accessToken),
                            FatherName = student.ObjBasicInfo.FatherName,
                            PaymentDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeDeduction.DeductedDate),
                            //PaymentMethod = Formater.GetEnumValueDescription<PaymentMode>((int)feeDeduction.DeductionModeId),
                            CollectedBy = deductedBy.FullName,
                            CollectedDate = Formater.FormatDateTimeddMMyyyyHHMMSSmm(feeDeduction.DeductedDate),
                            FeeDeductionNo = feeDeduction.FeeDeductionNo,
                            ForwardedBy = "-",
                            ForwardedDate = "-",
                            ApprovedBy = "-",
                            ApprovedDate = "-"
                        };

                        report.Html = await ReportDataInitializer.InitializeData(data, report.Html);
                        string total =
                            System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                                NumberReader.ReadNumberToWords((int)feeDeductionDetails.Sum(x => x.FeeAmount)));
                        response.ResponseObj = new
                        {
                            report = report,
                            campusImage = campusImage,
                            total = total,
                            studentName = student.StudentName,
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