using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class FeeAdditionBLL
    {
        private readonly IRepository<FeePayable> feePayableRepository;
        private readonly IRepository<Fees> feeRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<ClassGroup> classGroupRepository;

        public FeeAdditionBLL(IRepository<FeePayable> feePayableRepository, IRepository<Fees> feeRepository,
            IRepository<Student> studentRepository, IRepository<ClassSetting> classSettingRepository,
            IRepository<ClassName> classNameRepository, IRepository<ClassGroup> classGroupRepository)
        {
            this.feePayableRepository = feePayableRepository;
            this.feeRepository = feeRepository;
            this.studentRepository = studentRepository;
            this.classSettingRepository = classSettingRepository;
            this.classNameRepository = classNameRepository;
            this.classGroupRepository = classGroupRepository;
        }
        public async Task<ResponseMessage> SaveFeeAdditon(FeeAdditionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<FeePayable> feePayables = new List<FeePayable>();
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeePayable>
                        (await feePayableRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    foreach (StudentDetailsViewModel student in model.Students)
                    {
                        FeePayable feePayable = new FeePayable
                        {
                            Id = codeAndId.Id + 1,
                            InstituteId = token.InstituteID,
                            CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            FeePayableNo = codeAndId.No,
                            StudentId = (long)student.StudentId,
                            ApplicableFor = DateTime.UtcNow,
                            FeeId = model.FeeAdditon.FeeId,
                            FeeAmount = model.FeeAdditon.Amount,
                            Status = (byte)FeePaybleStatus.Requested,
                            ApplicableTypeId = (byte)ApplicableType.SpecificDate,
                            Note = model.FeeAdditon.Note
                        };
                        (feePayable, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeePayable>("Create", feePayable, token);
                        codeAndId.Id++;
                        feePayables.Add(feePayable);
                    }
                    if (feePayables.Count > 0)
                    {
                        var result = await feePayableRepository.AddRangeAsync(feePayables);
                        response.Message = "Fee Addition Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = result;
                    }
                }
                else
                {
                    response.Message = "Fee Addition Created Failed";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Fee Addition! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateFeeAddition(FeePayableViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    FeePayable feePayable = await feePayableRepository.GetAsync(model.Id);
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        feePayable.Status = model.Status > 0 ? (byte)model.Status : feePayable.Status;
                        (feePayable, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeePayable>(model.ActionName, feePayable, token);
                    }
                    FeePayable result = await feePayableRepository.UpdateAsync(feePayable);
                    response.Message = AppHelper.GetResponseMessage<FeeCollection>(model.ActionName);
                    response.ResponseObj = await GetTableData(result);
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CancelFeeAddition(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                string no = JsonConvert.DeserializeObject<string>(request.Content);
                if (!string.IsNullOrEmpty(no))
                {
                    List<FeePayable> updatableFeePayable = new List<FeePayable>();
                    List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(x =>
                    x.FeePayableNo == no && token.InstituteID == x.InstituteId && x.CampusId == token.CampusID);
                    if (feePayables.Count > 0)
                    {
                        foreach (var item in feePayables)
                        {
                            item.Status = (byte)FeeCollectionStatus.Rejected;
                            updatableFeePayable.Add(item);
                        }
                        var result = await feePayableRepository.UpdateRangeAsync(feePayables);
                        if (result.Count > 0)
                        {
                            response.Message = "Fee addition cancel successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any fee addition";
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
        public async Task<ResponseMessage> searchFeeAdditionForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<FeePayable> feePayables, long count) = await TableDataProvider.GetTableData2<FeePayable>(request.Content, token, x => x.FeeSettingId == 0);
                List<FeePayableDetailsViewModel> feePayableDetailsViewModels = new List<FeePayableDetailsViewModel>();
                if (feePayables.Count > 0)
                {
                    foreach (FeePayable feePayable in feePayables)
                    {
                        feePayableDetailsViewModels.Add(await GetTableData(feePayable));
                    }
                }
                response.ResponseObj = new
                {
                    data = feePayableDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<FeePaybleStatus, FeePayable>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<FeePayableDetailsViewModel> GetTableData(FeePayable feePayable)
        {
            FeePayableDetailsViewModel feePayableDetailsViewModel = new FeePayableDetailsViewModel
            {
                Id = feePayable.Id,
                InstituteId = feePayable.InstituteId,
                CampusId = feePayable.CampusId,
                ApplicableDate = feePayable.ApplicableFor,
                ApplicableDateString = Formater.FormatDateddMMyyyy(feePayable.ApplicableFor),
                FeeAmount = feePayable.FeeAmount,
                PayableFeeNo = feePayable.FeePayableNo,
                FeeName = feeRepository.Get(feePayable.FeeId).FeeName,
                CreatedBy = feePayable.ObjActionHistory.CreatedBy,
                Status = feePayable.Status,
                StatusName = Formater.GetEnumValueDescription<FeePaybleStatus>(feePayable.Status)
            };
            return feePayableDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    List<FeePayable> feePayables = await feePayableRepository.FilterListAsync(x => x.Id == id);
                    if (feePayables.Count > 0)
                    {
                        Student student1 = await studentRepository.FilterOneAsync(x => x.Id == feePayables.FirstOrDefault().StudentId);

                        ClassSetting classSetting = await classSettingRepository.GetAsync(student1.ClassSettingId);
                        FeePayableDetailsViewModel feePayableDetailsViewModel = new FeePayableDetailsViewModel
                        {
                            PayableFeeNo = feePayables.FirstOrDefault().FeePayableNo,
                            FeeName = feeRepository.Get(feePayables.FirstOrDefault().FeeId).FeeName,
                            ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                            ApplicableDateString = Formater.FormatDateddMMyyyy(feePayables.FirstOrDefault().ApplicableFor),
                            FeeAmount = feePayables.Sum(x => x.FeeAmount),
                            Status = feePayables.FirstOrDefault().Status,
                            StatusName = Formater.GetEnumValueDescription<FeePaybleStatus>(feePayables.FirstOrDefault().Status),
                            InstituteId = feePayables.FirstOrDefault().InstituteId,
                            CampusId = feePayables.FirstOrDefault().CampusId
                        };
                        List<StudentDetailsViewModel> studentDetailsViewModels = new List<StudentDetailsViewModel>();
                        foreach (var feePayable in feePayables)
                        {
                            Student student = await studentRepository.FilterOneAsync(x => x.Id == feePayable.StudentId);
                            StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel
                            {
                                StudentNo = student.StudentNo,
                                StudentName = student.StudentName,
                                MobileNo = student.MobileNo,
                                FeeAmount = feePayable.FeeAmount
                            };
                            studentDetailsViewModels.Add(studentDetailsViewModel);
                        }
                        feePayableDetailsViewModel.StudentDetails = studentDetailsViewModels;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feePayableDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any Fee Payable";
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
        public async Task<ResponseMessage> SearchFeeAdditionAddData(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<FeePayableDetailsViewModel> newFees = new List<FeePayableDetailsViewModel>();
                long[] key = { 1, 2, 3 };
                List<Fees> fees = await DataController.GetActiveDataListAsync<Fees>(token);
                List<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x => x.Status == (byte)Status.Active && !x.IsPrevEduQual);
                List<ClassSettingDetailsViewModel> model = new List<ClassSettingDetailsViewModel>();
                foreach (ClassSetting classSetting in classSettings)
                {
                    ClassSettingDetailsViewModel classSettingViewModel = new ClassSettingDetailsViewModel
                    {
                        ClassSettingNo = classSetting.ClassSettingNo,
                        Sequence = classSetting.Sequence,
                        ClassSettingId = classSetting.ClassNameId,
                        ClassGroupName = classGroupRepository.Get(classSetting.ClassGroupId).GroupName,
                        ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(classSetting.ClassLevelId),
                        ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                        Note = classSetting.Note,
                        ClassKey = classSetting.ClassKey,
                        ActionHistory = await HistoryDetector.GetHistory(classSetting.ActionHistory, accessToken),
                        StatusName = Formater.GetEnumValueDescription<Status>(classSetting.Status),
                        IsPrevEduQual = classSetting.IsPrevEduQual
                    };
                    model.Add(classSettingViewModel);
                }
                foreach (Fees fee in fees)
                {
                    if (key.ToList().Contains(fee.Id))
                    {
                        continue;
                    }
                    var feePayableDetails = new FeePayableDetailsViewModel()
                    {
                        FeeId = fee.Id,
                        InstituteId = fee.InstituteId,
                        CampusId = fee.CampusId,
                        Status = fee.Status,
                        FeeName = fee.FeeName
                    };
                    newFees.Add(feePayableDetails);
                }
                response.ResponseObj = new { fees = newFees, classNames = model };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
