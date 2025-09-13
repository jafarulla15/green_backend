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
    public class FeesBLL
    {
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
        private readonly IRepository<FeeDeduction> feeDeductionRepository;
        private readonly IRepository<FeeDeductionDetails> feeDeductionDetailsRepository;
        AuditLog auditLog = new AuditLog();
        
        public FeesBLL(IRepository<Fees> feeRepository, IRepository<FeePayable> feePayableRepository,
            IRepository<FeeCollection> feeCollectionRepository, IRepository<FeeCollectionDetails> feeCollectionDetailsRepository,
            IRepository<FeeDeduction> feeDeductionRepository, IRepository<FeeDeductionDetails> feeDeductionDetailsRepository)
        {
            this.feeRepository = feeRepository;
            this.feePayableRepository = feePayableRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
            this.feeDeductionRepository = feeDeductionRepository;
            this.feeDeductionDetailsRepository = feeDeductionDetailsRepository;
        }
        public async Task<ResponseMessage> SaveFee(FeesViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Fees>
                        (await feeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    Fees fee = new Fees
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        FeesNo = codeAndId.No,
                        FeeName = model.FeeName,
                        Description = model.Description,
                        Status = (byte)Status.Active
                    };
                    (fee, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Fees>("Create", fee, token);
                    Fees result = await feeRepository.AddAsync(fee);
                    if (result != null)
                    {
                        auditLog.Action = "Fee:Create record with id " + result.Id;
                        auditLog.Result = "Success";
                        response.Message = "Fees Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fee;
                    }
                    else
                    {
                        response.Message = "Fee create failed";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Fee! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateFee(FeesViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    Fees fee = await feeRepository.GetAsync((long)model.Id);
                    Fees oldFee = HistoryDetector.CloneObject<Fees>(fee);
                    if (model.IsRowAction)
                    {
                        fee.Status = (byte)model.Status;
                        Fees result = await feeRepository.UpdateAsync(fee);
                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active)
                            {
                                response.Message = "Fees activated successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = fee;
                            }
                            else if (result.Status == (byte)Status.InActive)
                            {
                                response.Message = "Fees diactivated successfully.";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = fee;
                            }
                        }
                        else
                        {
                            response.Message = "Fee update failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        fee.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        fee.Description = model.Description;
                        fee.FeeName = model.FeeName;
                        HistoryDetector.ObjectChangeDetector<Fees>(oldFee, fee, token, out bool isChanges, auditLog);
                        if (isChanges)
                        {
                            Fees result = await feeRepository.UpdateAsync(fee);
                            if (result != null)
                            {
                                response.Message = "Fees Updated Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = fee;
                                auditLog.Result = "Success";
                            }
                        }
                        else
                        {
                            response.Message = "Fee update failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Fee! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteFees(RequestMessage request, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Fees fee = await feeRepository.GetAsync(id);
                    if (fee != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Fees>(fee))
                        {
                            await feeRepository.DeleteAsync(fee);
                            auditLog.Action = "Fee:Delete record with id " + fee.Id;
                            auditLog.Result = "Success";
                            response.Message = "Fee Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = fee;
                        }
                        else
                        {
                            response.Message = "You can't delete this data";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Fees";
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
        public async Task<ResponseMessage> searchFeeForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                AppDataBLL.SeedData();
                (List<Fees> fees, long count) = await TableDataProvider.GetTableData2<Fees>(request.Content, token);
                List<FeesDetailsViewModel> feesDetailsViewModels = new List<FeesDetailsViewModel>();
                if (fees.Count > 0)
                {
                    foreach (Fees fee in fees)
                    {
                        FeesDetailsViewModel feesDetailsViewModel = new FeesDetailsViewModel
                        {
                            Id = fee.Id,
                            FeeNo = fee.FeesNo,
                            FeeName = fee.FeeName,
                            Description = fee.Description,
                            InstituteId = fee.InstituteId,
                            CampusId = fee.CampusId,
                            Status = fee.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(fee.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(fee)
                        };
                        feesDetailsViewModels.Add(feesDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = feesDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Fees>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Fees fee = await feeRepository.GetAsync(id);
                    if (fee != null)
                    {
                        FeesDetailsViewModel feesDetailsViewModel = new FeesDetailsViewModel
                        {
                            FeeName = fee.FeeName,
                            Description = fee.Description,
                            Status = fee.Status,
                            ActionHistory = await HistoryDetector.GetHistory(fee.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(fee.Status)
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feesDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any Fees";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                    auditLog.Result = "Success";
                    auditLog.Action = "Fee:Search Details for id " + id;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchFee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Fees fee = await feeRepository.GetAsync(id);
                    if (fee != null && DataController.IsReturnable(fee, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fee;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Fees> fees = await DataController.GetDataList<Fees>(token);
                    if (fees.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fees;
                    }
                    else
                    {
                        response.Message = "Not found any fee";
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
        public FeesViewModel AsignDataToFeeViewModel(Fees fee)
        {
            FeesViewModel feesViewModel = new FeesViewModel
            {
                Id = fee.Id,
                FeeName = fee.FeeName,
                Description = fee.Description,
                CapturedBy = fee.ObjActionHistory.CreatedBy,
                CapturedDate = fee.ObjActionHistory.CreatedDate,
                Status = fee.Status
            };
            return feesViewModel;
        }
        public async Task<ResponseMessage> GetFeeStatement(FeeStatementSearchVM model, RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                StudentFullDetailsViewModel studentDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(model.StudentId.ToString(), "Student/searchDetails", accessToken);

                if (studentDetails != null)
                {
                    List<FeeStatementViewModel> feeStatementViewModels = new List<FeeStatementViewModel>();
                    List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(
                         x => x.StudentId == model.StudentId && x.Status == (byte)Status.Active);

                    List<FeeCollection> feeCollections = await feeCollectionRepository.FilterListAsync(
                         x => x.StudentId == model.StudentId && x.Status == (byte)FeeCollectionStatus.Approved);

                    List<FeeDeduction> feeDeductions = await feeDeductionRepository.FilterListAsync(
                         x => x.StudentId == model.StudentId && x.Status == (byte)FeeDeductionStatus.Approved);
                    StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel()
                    {
                        StudentNo = studentDetails.studentDetais.StudentNo,
                        StudentName = studentDetails.studentDetais.StudentName,
                        ClassName = studentDetails.studentDetais.ClassName,
                        ClassRoll = studentDetails.studentDetais.ClassRoll,
                        StudentDateString = Formater.FormatDateddMMyyyy(studentDetails.studentDetais.StudentDate),
                        MobileNo = studentDetails.studentDetais.MobileNo,
                        FatherName = studentDetails.studentBasic.FatherName,
                    };
                    if (feePayables.Count > 0)
                    {
                        foreach (FeePayable feePayable in feePayables)
                        {
                            FeeStatementViewModel feeStatementViewModel = new FeeStatementViewModel
                            {
                                Date = feePayable.AppliedDate,
                                DateString = Formater.FormatDateddMMyyyy(feePayable.AppliedDate),
                                FeeName = feeRepository.Get(feePayable.FeeId).FeeName,
                                Payable = feePayable.FeeAmount,
                                Particular = "Payable as fee for " + Formater.GetMonthName(feePayable.AppliedDate) + '-' + feePayable.AppliedDate.Year,
                            };
                            feeStatementViewModels.Add(feeStatementViewModel);
                        }
                    }
                    if (feeCollections.Count > 0)
                    {
                        foreach (FeeCollection feeCollection in feeCollections)
                        {
                            List<FeeCollectionDetails> details = await feeCollectionDetailsRepository.FilterListAsync(x => x.FeeCollectionId == feeCollection.Id);
                            foreach (FeeCollectionDetails item in details)
                            {
                                FeeStatementViewModel feeStatementViewModel = new FeeStatementViewModel
                                {
                                    Date = feeCollection.CollectedDate,
                                    DateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                                    FeeName = feeRepository.Get(item.FeeId).FeeName,
                                    Paid = item.FeeAmount,
                                    Particular = "Paid as fee for " + Formater.GetMonthName(feeCollection.CollectedDate) + "-" +
                                        feeCollection.CollectedDate.Year
                                };
                                feeStatementViewModels.Add(feeStatementViewModel);
                            }
                        }
                    }
                    if (feeDeductions.Count > 0)
                    {
                        foreach (FeeDeduction feeDeduction in feeDeductions)
                        {
                            List<FeeDeductionDetails> details = await feeDeductionDetailsRepository.FilterListAsync(x => x.FeeDeductionId == feeDeduction.Id);
                            foreach (FeeDeductionDetails item in details)
                            {
                                FeeStatementViewModel feeStatementViewModel = new FeeStatementViewModel
                                {
                                    Date = feeDeduction.DeductedDate,
                                    DateString = Formater.FormatDateddMMyyyy(feeDeduction.DeductedDate),
                                    FeeName = feeRepository.Get(item.FeeId).FeeName,
                                    Paid = item.FeeAmount,
                                    Particular = "Fee Waiver for " + Formater.GetMonthName(feeDeduction.DeductedDate) + "-" +
                                        feeDeduction.DeductedDate.Year
                                };
                                feeStatementViewModels.Add(feeStatementViewModel);
                            }
                        }
                    }
                    if (feeStatementViewModels.Count > 0)
                    {
                        StudentFeeStatementViewModel studentFeeStatementViewModel = new StudentFeeStatementViewModel();
                        feeStatementViewModels = feeStatementViewModels.OrderBy(x => x.Date.Date).ToList();

                        var beforRecord = feeStatementViewModels.Where(x => x.Date.Date < model.FormDate.Date).ToList();

                        feeStatementViewModels = feeStatementViewModels.Where(x => x.Date.Date >= model.FormDate.Date
                            && x.Date.Date <= model.ToDate.Date).ToList();
                        if (beforRecord.Count > 0)
                        {
                            FeeStatementViewModel beforeStatement = new FeeStatementViewModel
                            {
                                Balance = beforRecord.Sum(x => x.Balance),
                                Date = beforRecord.OrderBy(x => x.Date).LastOrDefault().Date,
                                Paid = beforRecord.Sum(x => x.Paid),
                                Payable = beforRecord.Sum(x => x.Payable),
                                Particular = "B/F"
                            };
                            feeStatementViewModels.Insert(0, beforeStatement);
                        }
                        List<FeeStatementViewModel> result = new List<FeeStatementViewModel>();
                        foreach (var item in RunningTotal(feeStatementViewModels))
                        {
                            result.Add(item);
                        }
                        studentFeeStatementViewModel.StudentDetails = studentDetailsViewModel;
                        studentFeeStatementViewModel.Statements = feeStatementViewModels;
                        studentFeeStatementViewModel.TotalPaid = result.Sum(x => x.Paid);
                        studentFeeStatementViewModel.TotalPayable = result.Sum(x => x.Payable);
                        studentFeeStatementViewModel.TotalBalance = studentFeeStatementViewModel.TotalPayable - studentFeeStatementViewModel.TotalPaid;
                        response.ResponseObj = studentFeeStatementViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "Not found any fee!";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public IEnumerable<FeeStatementViewModel> RunningTotal(List<FeeStatementViewModel> feeStatements)
        {
            decimal runningTotal = 0;
            foreach (var feeStatement in feeStatements)
            {
                runningTotal = runningTotal + Convert.ToDecimal((feeStatement.Payable - feeStatement.Paid));
                feeStatement.Balance = runningTotal;
                feeStatement.DateString = Formater.FormatDateddMMyyyy(feeStatement.Date);
                yield return feeStatement;
            }
        }
    }
}
