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
    public class FeeSettingsBLL
    {
        private readonly IRepository<FeeSetting> feeSettingRepository;
        private readonly IRepository<Fees> FeeRepository;
        private readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
        private readonly IRepository<FeeCollection> feeCollectionRepository;
        private readonly FeePayableBLL feePayableBLL;
        AuditLog auditLog = new AuditLog();
        public FeeSettingsBLL(IRepository<FeeSetting> feeSettingRepository, IRepository<Fees> FeeRepository,
            IRepository<FeeCollectionDetails> feeCollectionDetailsRepository,
            IRepository<FeeCollection> feeCollectionRepository, FeePayableBLL feePayableBLL)
        {
            this.feeSettingRepository = feeSettingRepository;
            this.FeeRepository = FeeRepository;
            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
            this.feeCollectionRepository = feeCollectionRepository;
            this.feePayableBLL = feePayableBLL;
        }
        public async Task<ResponseMessage> CreateFeeSetting(FeeSettingsViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FeeSetting>
                    (await feeSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                FeeSetting feeSetting = new FeeSetting();
                feeSetting.Id = codeAndId.Id + 1;
                feeSetting.InstituteId = token.InstituteID;
                feeSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                feeSetting.FeeSettingNo = codeAndId.No;
                feeSetting.ObjClassSettingsId = model.ClassSettingsId;
                feeSetting.FeeId = (long)model.FeeId;
                feeSetting.ApplicableTypeId = model.ApplicableTypeId;
                feeSetting.ValidFromDate = model.ValidFromDate;
                feeSetting.ValidToDate = model.ValidToDate;
                feeSetting.FeeAmount = model.FeeAmount;
                feeSetting.ApplicableForDate = model.ApplicableForDate;
                feeSetting.NotApplicableForWhom = model.NotApplicableForWhom;
                feeSetting.Status = model.Status > 0 ? (byte)model.Status : (byte)FeeSettingStatus.Saved;
                (feeSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeSetting>("Create", feeSetting, token);
                FeeSetting result = await feeSettingRepository.AddAsync(feeSetting);

                if (result != null)
                {
                    auditLog.Action = "Fee Setting:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.ResponseObj = result;
                    response.Message = "Fee Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Fee Setting Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchApplicationFee(ApplicationFeeSearchViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //FeeSetting feeSetting = await DataController.GetCampusDataIfHasElseInstituteData<FeeSetting>(x =>
                //    x.Status == (byte)FeeSettingStatus.Approved && x.FeeId == model.FeeId
                //    && x.ObjClassSettingsId.Contains(model.ClassId), token);

                List<FeeSetting> feeSettings = await feeSettingRepository.FilterListAsync(x => x.FeeId == model.FeeId && x.Status == (byte)FeeSettingStatus.Approved
                && x.InstituteId == token.InstituteID && (x.CampusId == token.CampusID || x.CampusId == 0));
                FeeSetting feeSetting = feeSettings.Find(x => x.ObjClassSettingsId.Contains(model.ClassId));
                if (feeSetting != null)
                {
                    FeeCollection feeCollection = await feeCollectionRepository.FilterOneAsync(x => x.StudentId == model.Id);

                    if (feeCollection != null)
                    {
                        var data = await feeCollectionDetailsRepository.FilterOneAsync(x =>
                            x.FeeId == feeSetting.FeeId && x.FeeCollectionId == feeCollection.Id);
                        if (data == null)
                        {
                            response.ResponseObj = feeSetting;
                        }
                        else
                        {
                            response.Message = "Your application fee is paid.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                        response.ResponseObj = feeSetting;
                }
                else
                {
                    response.Message = "Not found any fee seeting";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Something went wrong please contact with administrator.";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateFeeSetting(FeeSettingsViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                FeeSetting feeSetting = await feeSettingRepository.GetAsync((long)model.Id);
                FeeSetting oldFeeSetting = HistoryDetector.CloneObject<FeeSetting>(feeSetting);
                if (feeSetting != null)
                {
                    bool isChanges = false;
                    feeSetting.Status = model.Status > 0 ? (byte)model.Status : feeSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (feeSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeSetting>(model.ActionName, feeSetting, token);
                    }
                    else
                    {
                        feeSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        feeSetting.ObjClassSettingsId = model.ClassSettingsId;
                        feeSetting.FeeId = (long)model.FeeId;
                        feeSetting.ApplicableTypeId = model.ApplicableTypeId;
                        feeSetting.ValidFromDate = model.ValidFromDate;
                        feeSetting.ValidToDate = model.ValidToDate;
                        feeSetting.FeeAmount = model.FeeAmount;
                        feeSetting.ApplicableForDate = model.ApplicableForDate;
                        HistoryDetector.ObjectChangeDetector<FeeSetting>(oldFeeSetting, feeSetting, token, out isChanges);
                    }
                    if (model.IsManage && isChanges)
                    {
                        feeSetting.ClassSettingsId = oldFeeSetting.ClassSettingsId;
                        feeSetting.FeeId = oldFeeSetting.FeeId;
                        feeSetting.ApplicableTypeId = oldFeeSetting.ApplicableTypeId;
                        feeSetting.ValidFromDate = ApplicableDateCounter.GetFormDate(feeSetting);
                        feeSetting.ValidToDate = oldFeeSetting.ValidToDate;
                        feeSetting.FeeAmount = oldFeeSetting.FeeAmount;
                        feeSetting.Status = (byte)FeeSettingStatus.Closed;
                        (feeSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FeeSetting>("Close", oldFeeSetting, token);
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await feePayableBLL.CreateFeePayable(token, response, httpRequest, accessToken);

                            await feeSettingRepository.UpdateAsync(feeSetting);
                            model.Status = (byte)FeeSettingStatus.Approved;
                            model.NotApplicableForWhom = feeSetting.NotApplicableForWhom;
                            await CreateFeeSetting(model, response, token, httpRequest, accessToken);
                            transaction.Complete();
                            auditLog.Action = "Fee Setting:Update record with id " + feeSetting.Id;
                            auditLog.Result = "Success";
                            response.Message = "Fee Setting Manage Successfull";
                            response.ResponseObj = await GetTableData(feeSetting, accessToken);
                        }
                    }
                    else
                    {
                        FeeSetting result = await feeSettingRepository.UpdateAsync(feeSetting);
                        if (result != null)
                        {
                            if (model.ActionName != null)
                                response.Message = $"Fee Setting {model.ActionName} successfully.";
                            else
                                response.Message = "Fee Setting Update Successfully.";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = await GetTableData(feeSetting, accessToken);
                            auditLog.Action = "Fee Setting:Update record with id " + feeSetting.Id;
                            auditLog.Result = "Success";
                        }
                        else
                        {
                            if (model.ActionName != null)
                                response.Message = $"Fee Setting {model.ActionName} Failed.";
                            else
                                response.Message = "Fee Setting Update Failed.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Fee Setting! Please try again...";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteFeeSetting(RequestMessage request, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeSetting feeSetting = await feeSettingRepository.GetAsync(id);
                    if (feeSetting != null && DataController.IsReturnable(feeSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<FeeSetting>(feeSetting))
                        {
                            await feeSettingRepository.DeleteAsync(feeSetting);
                            auditLog.Action = "Fee Setting:Delete record with id " + feeSetting.Id;
                            auditLog.Result = "Success";
                            response.Message = "Fee Setting has been Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = feeSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this data";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Fee Setting";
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
        public async Task<ResponseMessage> SearchFeeSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FeeSetting feeSetting = await feeSettingRepository.GetAsync(id);
                    if (feeSetting != null && DataController.IsReturnable(feeSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feeSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<FeeSetting> feeSettings = await DataController.GetDataList<FeeSetting>(token);
                    if (feeSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feeSettings;
                    }
                    else
                    {
                        response.Message = "Not found any fee setting";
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
        public async Task<ResponseMessage> Details(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    FeeSetting feeSetting = await feeSettingRepository.GetAsync(id);
                    if (feeSetting != null)
                    {
                        FeeSettingDetailsViewModel feeSettingsViewModel = new FeeSettingDetailsViewModel
                        {
                            Id = feeSetting.Id,
                            ClassName = await GetClassNameFromFeeSetting(feeSetting, accessToken),
                            FeeName = FeeRepository.Get(feeSetting.FeeId).FeeName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(feeSetting.ApplicableTypeId),
                            FeeAmount = feeSetting.FeeAmount,
                            ValidityString = Formater.FormatDateddMMyyyy(feeSetting.ValidFromDate) + " - " +
                                (feeSetting.ValidToDate != null ? Formater.FormatDateddMMyyyy(feeSetting.ValidToDate) :
                                 feeSetting.ApplicableTypeId == (byte)ApplicableType.SpecificDate ? Formater.FormatDateddMMyyyy(feeSetting.ValidFromDate) : "Continuing"),
                            Status = feeSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<FeeSettingStatus>(feeSetting.Status),
                            ActionHistory = await HistoryDetector.GetHistory(feeSetting.ActionHistory, accessToken)
                        };
                        if (feeSetting.NotApplicableForWhom != null)
                        {
                            List<long> notApplicableId = JsonConvert.DeserializeObject<List<long>>(feeSetting.NotApplicableForWhom);
                            List<StudentsViewModel> studentsViewModels = new List<StudentsViewModel>();
                            if (notApplicableId.Count > 0)
                            {
                                List<StudentDetailsViewModel> students = await ApiHelper.ApiPostAsync<List<StudentDetailsViewModel>>("0", "Student/search", accessToken);
                                foreach (long studentId in notApplicableId)
                                {
                                    StudentDetailsViewModel student = students.Find(x => x.Id == studentId);
                                    //Student student = await studentRepository.GetAsync(studentId);
                                    StudentsViewModel studentsViewModel = new StudentsViewModel()
                                    {
                                        StudentNo = student.StudentNo,
                                        StudentName = student.StudentName,
                                        ClassName = student.ClassName,
                                        MobileNo = student.MobileNo
                                    };
                                    studentsViewModels.Add(studentsViewModel);
                                }
                                feeSettingsViewModel.NotApplicableStudents = studentsViewModels;
                            }
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = feeSettingsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                    auditLog.Result = "Success";
                    auditLog.Action = "Fee Setting:Search Details for id " + id;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<FeeSettingDetailsViewModel> AsignDataToFeeSettingViewModel(FeeSetting feeSetting, string accessToken)
        {
            ClassSettingDetailsViewModel classSetting = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(feeSetting.ClassSettingsId.ToString(), "ClassSetting/searchDetails", accessToken);

            //ClassSetting classSetting = await classSettingRepository.GetAsync(feeSetting.ClassSettingsId);
            Fees fee = await FeeRepository.GetAsync(feeSetting.FeeId);
            //ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
            //FeeType feeType = feesTypeDAL.GetFeeType((long)feeSetting.FeeTypeId);
            FeeSettingDetailsViewModel feeSettingsViewModel = new FeeSettingDetailsViewModel
            {
                Id = feeSetting.Id,
                ClassSettingsId = feeSetting.ObjClassSettingsId,
                ClassName = classSetting.ClassName,
                FeeId = feeSetting.FeeId,
                FeeName = fee.FeeName,
                ApplicableTypeId = feeSetting.ApplicableTypeId,
                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(feeSetting.ApplicableTypeId),
                FeeAmount = feeSetting.FeeAmount,
                ValidFromDate = feeSetting.ValidFromDate,
                ValidToDate = feeSetting.ValidToDate,
                Status = feeSetting.Status
            };
            return feeSettingsViewModel;
        }
        public async Task<ResponseMessage> SearchFeeSettingCreateData(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                long[] classSettingsId = new long[] { };
                FeeSetting feeSetting = null;
                if (id > 0)
                    feeSetting = await feeSettingRepository.GetAsync(id);
                if (feeSetting != null && feeSetting.NotApplicableForWhom != null)
                {
                    var studentsId = JsonConvert.DeserializeObject<long[]>(feeSetting.NotApplicableForWhom);

                    List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                    students = students.FindAll(x => studentsId.Contains(x.Id));

                    //List<Student> students = await studentRepository.FilterListAsync(x => studentsId.Contains(x.Id));
                    classSettingsId = students.Select(x => x.ClassSettingId).ToArray();
                }
                List<Fees> lstFee = await DataController.GetActiveDataListAsync<Fees>(token);

                List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);

                classSettings = classSettings.FindAll(x => x.Status == (byte)Status.Active && x.Admissible);
                //List<ClassSetting> classSettings = await DataController.GetDataListWithExpression<ClassSetting>(x => x.Status == (byte)Status.Active
                //        && x.Admissible, token);
                List<ClassSettingDetailsViewModel> classNames = new List<ClassSettingDetailsViewModel>();
                foreach (var classSetting in classSettings)
                {
                    //ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                    ClassSettingDetailsViewModel classNameDetailsViewModel = new ClassSettingDetailsViewModel
                    {
                        Id = classSetting.Id,
                        ClassName = classSetting.ClassName + "-" + classSetting.ClassKey,
                        ClassLevelId = classSetting.ClassLevelId,
                        ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(classSetting.ClassLevelId),
                        ClassKey = classSetting.ClassKey,
                        InstituteId = classSetting.InstituteId,
                        CampusId = classSetting.CampusId,
                        ClassGroupId = classSetting.ClassGroupId,
                        IsEditable = !classSettingsId.Contains((long)classSetting.Id)
                    };
                    classNames.Add(classNameDetailsViewModel);
                };

                response.ResponseObj = new { feeSettingCreateDate = new { lstClassName = classNames, lstFee = lstFee }, feeSetting };
                response.StatusCode = (byte)StatusCode.Success;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchFeeSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FeeSetting> feeSettings, long count) = await TableDataProvider.GetTableData2<FeeSetting>(request.Content, token);
                List<FeeSettingDetailsViewModel> feeSettingsViewModels = new List<FeeSettingDetailsViewModel>();
                if (feeSettings.Count > 0)
                {
                    foreach (FeeSetting feeSetting in feeSettings)
                    {
                        feeSettingsViewModels.Add(await GetTableData(feeSetting, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = feeSettingsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<FeeSettingStatus, FeeSetting>(request.Content, "Status", token),
                    feeNameOptions = TableDataProvider.GetReferenceTableValueAndId<Fees, FeeSetting>(
                            request.Content, "FeeId", "FeeName", token),
                    feeTypeOptions = TableDataProvider.GetAllStatusWithValue<ApplicableType, FeeSetting>(request.Content, "ApplicableTypeId", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<FeeSettingDetailsViewModel> GetTableData(FeeSetting feeSetting, string accessToken)
        {
            Fees fee = await FeeRepository.GetAsync(feeSetting.FeeId);
            FeeSettingDetailsViewModel feeSettingsViewModel = new FeeSettingDetailsViewModel
            {
                Id = feeSetting.Id,
                FeeName = fee.FeeName,
                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(feeSetting.ApplicableTypeId),
                FeeAmount = feeSetting.FeeAmount,
                ValidFromDate = feeSetting.ValidFromDate,
                ValidToDate = feeSetting.ValidToDate,
                ValidityString = Formater.FormatDateddMMyyyy(feeSetting.ValidFromDate) + " - " +
                    (feeSetting.ValidToDate != null ? Formater.FormatDateddMMyyyy(feeSetting.ValidToDate) :
                    feeSetting.ApplicableTypeId == (byte)ApplicableType.SpecificDate ? Formater.FormatDateddMMyyyy(feeSetting.ValidFromDate) : "Continuing"),
                InstituteId = feeSetting.InstituteId,
                CampusId = feeSetting.CampusId,
                Status = feeSetting.Status,
                StatusName = Formater.GetEnumValueDescription<FeeSettingStatus>(feeSetting.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(feeSetting),
                CreatedBy = feeSetting.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(feeSetting.ActionHistory),
            };
            feeSettingsViewModel.ClassName = await GetClassNameFromFeeSetting(feeSetting, accessToken);

            return feeSettingsViewModel;
        }
        public async Task<ResponseMessage> searchFeeSettingNotApplicableForAddData(ResponseMessage response,
            UserAuthorization token, RequestMessage requestMessage, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                FeeSetting feeSetting = await feeSettingRepository.GetAsync(id);
                if (feeSetting != null && DataController.IsReturnable(feeSetting, token))
                {
                    List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                    students = students.FindAll(x => feeSetting.ObjClassSettingsId.Contains(x.ClassSettingId)
                        && x.Status == (byte)StudentStatus.Student && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);

                    //List<Student> students = await studentRepository.FilterListAsync(x => feeSetting.ObjClassSettingsId.Contains(x.ClassSettingId)
                    //    && x.Status == (byte)StudentStatus.Student && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);
                    if (students.Count > 0)
                    {
                        List<StudentDetailsViewModel> list = new List<StudentDetailsViewModel>();
                        long[] addedStudents = feeSetting.NotApplicableForWhom != null ?
                            JsonConvert.DeserializeObject<long[]>(feeSetting.NotApplicableForWhom) : new long[0];
                        List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                        foreach (Student student in students)
                        {

                            ClassSettingDetailsViewModel classSetting = classSettings.Find(x => x.Id == student.ClassSettingId);

                            //ClassSetting classSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
                            //ClassName className = await classNameRepository.GetAsync(student.ClassSettingId);
                            StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel
                            {
                                Id = student.Id,
                                StudentId = student.Id,
                                StudentName = student.StudentName,
                                ClassName = classSetting.ClassName + "-" + classSetting.ClassKey,
                                ClassSettingId = (long)classSetting.Id,
                                MobileNo = student.MobileNo,
                                StudentNo = student.StudentNo,
                                IsChecked = addedStudents.Contains(student.Id)
                            };
                            list.Add(studentDetailsViewModel);
                        }
                        response.ResponseObj = list.OrderBy(x => x.ClassSettingId).ToList();
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any student!";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fee Setting!";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SaveFeeSettingNotApplicableForWhom(NotApplicableForWhomViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                FeeSetting feeSetting = await feeSettingRepository.GetAsync(model.FeeSettingId);
                FeeSetting oldFeeSetting = HistoryDetector.CloneObject<FeeSetting>(feeSetting);
                byte status = feeSetting.Status;
                if (feeSetting != null)
                {
                    string s = "";
                    bool isChanges = false;
                    var students = model.Students.Select(x => x.StudentId).ToArray();
                    feeSetting.NotApplicableForWhom = JsonConvert.SerializeObject(students);
                    if (status < (byte)FeeSettingStatus.Saved)
                    {
                        feeSetting.Status = (byte)FeeSettingStatus.Saved;
                        (feeSetting, s) = HistoryDetector.DetectChangesOnRowAction<FeeSetting>("Save", feeSetting, token);
                    }
                    feeSetting = HistoryDetector.ObjectChangeDetector<FeeSetting>(oldFeeSetting, feeSetting, token, out isChanges);
                    if (model.IsManage && isChanges)
                    {
                        feeSetting.Status = (byte)FeeSettingStatus.Closed;
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            FeeSettingsViewModel feeSettingsViewModel = new FeeSettingsViewModel();
                            feeSettingsViewModel.ClassSettingsId = JsonConvert.DeserializeObject<List<long>>(feeSetting.ClassSettingsId);
                            feeSettingsViewModel.FeeId = (long)feeSetting.FeeId;
                            feeSettingsViewModel.ApplicableTypeId = feeSetting.ApplicableTypeId;
                            feeSettingsViewModel.ValidFromDate = ApplicableDateCounter.GetFormDate(feeSetting);
                            feeSettingsViewModel.ValidToDate = feeSetting.ValidToDate;
                            feeSettingsViewModel.FeeAmount = feeSetting.FeeAmount;
                            feeSettingsViewModel.Status = (byte)FeeSettingStatus.Approved;
                            feeSettingsViewModel.NotApplicableForWhom = feeSetting.NotApplicableForWhom;
                            (feeSetting, s) = HistoryDetector.DetectChangesOnRowAction<FeeSetting>("Close", oldFeeSetting, token);

                            await feePayableBLL.CreateFeePayable(token, response, httpRequest, accessToken);
                            await feeSettingRepository.UpdateAsync(feeSetting);
                            await CreateFeeSetting(feeSettingsViewModel, response, token, httpRequest, accessToken);
                            transaction.Complete();
                            response.Message = "Fee Setting Manage Successfull";
                        }
                    }
                    else
                    {
                        var result = await feeSettingRepository.UpdateAsync(feeSetting);
                        response.StatusCode = (byte)StatusCode.Success;
                        response.Message = "Fee Setting " + (status < (byte)FeeSettingStatus.Saved ? "Created" : "Updated") + " Successfull";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fee Setting!";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<string> GetClassNameFromFeeSetting(FeeSetting feeSetting, string accessToken)
        {
            string name = "";
            List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
            classSettings = classSettings.FindAll(x => feeSetting.ObjClassSettingsId.Contains((long)x.Id));
            //List<ClassSettingDetailsViewModel> classSetting = await classSettingRepository.FilterListAsync(x =>
            //                feeSetting.ObjClassSettingsId.Contains(x.Id));
            //List<ClassName> classNames = await classNameRepository.FilterListAsync(x =>
            //    classSetting.Select(y => y.ClassNameId).Contains(x.Id));
            for (int i = 0; i < classSettings.Count; i++)
            {
                name += classSettings[i].ClassName + "-" + classSettings[i].ClassKey + (i == classSettings.Count - 1 ? "" : ",");

                //name += classNames.Find(e => e.Id == classSetting[i].ClassNameId).Name
                //    + "-" + classSetting[i].ClassKey + (i == classSetting.Count - 1 ? "" : ",");
            }
            return name;
        }
    }
}