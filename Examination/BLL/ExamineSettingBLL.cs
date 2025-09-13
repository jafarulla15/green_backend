using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Examination.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Transactions;

namespace Examination.BLL
{
    public class ExamineSettingBLL
    {
        private readonly IRepository<ExamineSetting> examineSettingRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<ExamineSettingDetails> examineSettingDetailsRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<Examiner> examinerRepository;
        private readonly IRepository<ExamObtainedMark> examObtainedMarkRepository;
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;

        public ExamineSettingBLL(IRepository<ExamineSetting> examineSettingRepository, IRepository<ExamName> examNameRepository,
            IRepository<ExamApplicable> examApplicableRepository, IRepository<ExamSetting> examSettingRepository, IRepository<Examiner> examinerRepository,
            IRepository<ExamObtainedMark> examObtainedMarkRepository, IRepository<ExamineCommittee> examineCommitteeRepository)
        {
            this.examineSettingRepository = examineSettingRepository;
            this.examNameRepository = examNameRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examSettingRepository = examSettingRepository;
            this.examinerRepository = examinerRepository;
            this.examObtainedMarkRepository = examObtainedMarkRepository;
            this.examineCommitteeRepository = examineCommitteeRepository;
        }
        public async Task<ResponseMessage> CreateExamineSetting(ExamineSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamineSetting>
                    (await examineSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamineSetting examineSetting = new ExamineSetting()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    ExamineSettingNo = codeAndId.No,
                    ApplicableExamId = model.ApplicableExamId,
                    AcademicYearId = (byte)model.AcademicYearId,
                    SettingDetails = JsonConvert.SerializeObject(model.SettingDetails, new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    }),
                    Status = (byte)ExamineSettingStatus.Saved
                };
                (examineSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamineSetting>("Create", examineSetting, token);
                ExamineSetting result = await examineSettingRepository.AddAsync(examineSetting);
                if (result != null)
                {
                    model.Id = result.Id;
                    response.ResponseObj = model;
                    response.Message = "Examine Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Examine Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamineSetting(ExamineSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                ExamineSetting examineSetting = await examineSettingRepository.GetAsync((long)model.Id);
                ExamineSetting oldExamineSetting = HistoryDetector.CloneObject<ExamineSetting>(examineSetting);
                if (examineSetting != null)
                {
                    ExamObtainedMark examObtainedMark = null;
                    bool isUpdate = false;
                    examineSetting.Status = model.Status > 0 ? (byte)model.Status : examineSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (examineSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamineSetting>(model.ActionName,
                            examineSetting, token, model.RejectReason);
                    }
                    else
                    {
                        examineSetting.SettingDetails = JsonConvert.SerializeObject(model.SettingDetails, new JsonSerializerSettings
                        {
                            ContractResolver = new CamelCasePropertyNamesContractResolver()
                        });
                        if (examineSetting.Status == (byte)ExamineSettingStatus.Approved)
                        {
                            examObtainedMark = await examObtainedMarkRepository.FilterOneAsync(x =>
                                x.ExamApplicableId == examineSetting.ApplicableExamId);
                            foreach (var setting in model.SettingDetails)
                            {
                                var obj = examObtainedMark.ObjObtainedMarkDetails.FirstOrDefault(x => x.ClassSubjectId == setting.ClassSubjectId);
                                if (obj.ExaminerMarkDistribution.Count != setting.Examiners.Count)
                                {
                                    isUpdate = true;
                                    var objToUpdate = examObtainedMark.ObjObtainedMarkDetails;
                                    var newExaminer = setting.Examiners.FindAll(x => !obj.ExaminerMarkDistribution.Select(y => y.ExaminerId)
                                    .Contains(x.ExaminerId));
                                    obj.ExaminerMarkDistribution = obj.ExaminerMarkDistribution
                                        .Concat(newExaminer.Select(x => new ExaminerMarkDistribution
                                        {
                                            ExaminerId = x.ExaminerId,
                                            ExaminerTypeId = x.ExaminerType
                                        }).ToList()).ToList();

                                    var oldItemIndex = objToUpdate.FindIndex(x => x.ClassSubjectId == obj.ClassSubjectId);
                                    objToUpdate[oldItemIndex] = obj;
                                    examObtainedMark.ObjObtainedMarkDetails = objToUpdate;
                                }
                            }
                        }
                    }
                    if (model.Status == (byte)ExamineSettingStatus.Approved)
                    {
                        CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamObtainedMark>
                            (await examObtainedMarkRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);

                        examObtainedMark = new ExamObtainedMark
                        {
                            Id = codeAndId.Id + 1,
                            ExamObtainedMarkNo = codeAndId.No,
                            CampusId = examineSetting.CampusId,
                            ExamApplicableId = examineSetting.ApplicableExamId,
                            AcademicYearId = examineSetting.AcademicYearId,
                            InstituteId = examineSetting.InstituteId,
                            Status = (byte)ExamObtainedMarkStatus.Drafted
                        };
                        (examObtainedMark, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamObtainedMark>("Create", examObtainedMark, token);
                        List<ExamineExaminerSettingDetails> examineExaminerSettingDetails = JsonConvert.DeserializeObject
                            <List<ExamineExaminerSettingDetails>>(examineSetting.SettingDetails);

                        List<ExamObtainedMarkDetailsViewModel> examObtainedMarkDetailsViewModels =
                            examineExaminerSettingDetails.Select(x => new ExamObtainedMarkDetailsViewModel
                            {
                                ClassSubjectId = x.ClassSubjectId,
                                ExaminerMarkDistribution = x.Examiners.Select(y => new ExaminerMarkDistribution
                                {
                                    ExaminerId = y.ExaminerId,
                                    ExaminerTypeId = y.ExaminerType
                                }).ToList(),
                                Status = (byte)ExamObtainedMarkStatus.Drafted
                            }).ToList();
                        examObtainedMark.ObtainedMarkDetails = JsonConvert.SerializeObject(examObtainedMarkDetailsViewModels);
                    }

                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        examineSetting = HistoryDetector.ObjectChangeDetector<ExamineSetting>
                            (oldExamineSetting, examineSetting, token, out bool isChanges);

                        ExamineSetting result = await examineSettingRepository.UpdateAsync(examineSetting);
                        if (examObtainedMark != null && !isUpdate)
                            await examObtainedMarkRepository.AddAsync(examObtainedMark);
                        else if (examObtainedMark != null && isUpdate)
                            await examObtainedMarkRepository.UpdateAsync(examObtainedMark);

                        EmployeeViewModel employee = null;
                        if (token.PersonTypeId == (byte)PersonType.Employee)
                        {
                            employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                        }
                        response.ResponseObj = await GetTableData(result, employee, accessToken);
                        response.Message = "Examine Setting " + model.ActionName + " Successfully With ID: " + result.ExamineSettingNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        transaction.Complete();
                    }
                    //if (model.IsPublish)
                    //{
                    //    examineSetting.Status = (byte)Status.Active;
                    //}
                    //else
                    //{
                    //    examineSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    //    examineSetting.SettingDetails = JsonConvert.SerializeObject(model.SettingDetails);
                    //    examineSetting.UpdatedBy = token.UserID;
                    //    examineSetting.UpdatedDate = DateTime.Now;
                    //}
                    //ExamineSetting result = await examineSettingRepository.UpdateAsync(examineSetting);
                    //if (result != null)
                    //{
                    //    response.ResponseObj = result;
                    //    response.Message = "Examine Setting Updated Successfully";
                    //    response.StatusCode = (byte)StatusCode.Success;
                    //}
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Exam Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamineSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamineSetting examineSetting = await examineSettingRepository.GetAsync(id);
                    if (examineSetting != null && DataController.IsReturnable(examineSetting, token))
                    {
                        await examineSettingRepository.DeleteAsync(examineSetting);
                        List<ExamineSettingDetails> lstExamineSettingDetails = await examineSettingDetailsRepository.FilterListAsync(x => x.ExamineSettingId == id);
                        await examineSettingDetailsRepository.DeleteRangeAsync(lstExamineSettingDetails);
                        response.Message = "Examine Setting Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineSetting;
                    }
                    else
                    {
                        response.Message = "Not found any Examine Setting";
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
        public async Task<ResponseMessage> SearchExamineSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamineSetting examineSetting = await examineSettingRepository.GetAsync(id);
                    if (examineSetting != null && DataController.IsReturnable(examineSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamineSetting> examineSettings = await DataController.GetDataList<ExamineSetting>(token);
                    if (examineSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Setting";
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

        public async Task<ResponseMessage> SearchExamineSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamineSetting> examineSettings, List<AcademicYear> academicYears, long selectedAcademicYear) =
                   await DataController.GetFilteredDataWithAcademicYears<ExamineSetting>(request, token, accessToken);

                List<ExamineSettingTableDataViewModel> examineSettingTableDataViewModels = new List<ExamineSettingTableDataViewModel>();

                if (examineSettings.Count > 0)
                {
                    EmployeeViewModel employee = null;
                    if (token.PersonTypeId == (byte)PersonType.Employee)
                    {
                        employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                    }
                    foreach (ExamineSetting examineSetting in examineSettings)
                    {
                        examineSettingTableDataViewModels.Add(await GetTableData(examineSetting, employee, accessToken));
                    }
                    response.ResponseObj = new { tableData = examineSettingTableDataViewModels, academicYears, selectedAcademicYear };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Examine Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ExamineSettingTableDataViewModel> GetTableData(ExamineSetting examineSetting, EmployeeViewModel employee, string accessToken)
        {
            ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examineSetting.ApplicableExamId);
            ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);

            ClassSettingDetailsViewModel classSettingDetails = await ApiHelper.ApiPostAsync<ClassSettingDetailsViewModel>(examSetting.ClassSettingId.ToString(), "ClassSetting/search", accessToken);

            AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
            List<ExamineCommittee> examineCommittees = await examineCommitteeRepository.GetAsync();
            ExamineCommittee examineCommittee = examineCommittees.Find(x => x.ObjApplicableExamId.Contains(examineSetting.ApplicableExamId));
            ExamineSettingTableDataViewModel examineSettingTableDataViewModel = new ExamineSettingTableDataViewModel
            {
                Id = examineSetting.Id,
                ExamineSettingNo = examineSetting.ExamineSettingNo,
                ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                AcademicYearName = academicYear.YearName,
                InstituteId = examineSetting.InstituteId,
                CampusId = examineSetting.CampusId,
                Status = examineSetting.Status,
                ClassName = classSettingDetails.ClassName + "-" + classSettingDetails.ClassKey,
                StatusName = Formater.GetEnumValueDescription<ExamineSettingStatus>(examineSetting.Status),
                Actions = HistoryDetector.GetActionPerformer(examineSetting.ActionHistory),
                CreatedBy = examineSetting.ObjActionHistory.CreatedBy
            };
            if (employee != null && examineCommittee != null)
            {
                var ex = examineCommittee.ObjCommitteeMember.FirstOrDefault(x => x.ExaminerId == employee.Id);
                examineSettingTableDataViewModel.IsActionPerformable = ex != null;
                examineSettingTableDataViewModel.IsHeadOfCommittee = ex != null && ex.CommitteeDesignation ==
                    (byte)ExamineCommitteeDesignation.Chairman;
            }
            return examineSettingTableDataViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamineSetting examineSetting = await examineSettingRepository.GetAsync(id);

                    if (examineSetting != null)
                    {
                        ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examineSetting.ApplicableExamId);
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);                       
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        ExamineSettingTableDataViewModel examineSettingTableDataViewModel = new ExamineSettingTableDataViewModel
                        {
                            Id = examineSetting.Id,
                            ExamineSettingNo = examineSetting.ExamineSettingNo,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            AcademicYearName = academicYear.YearName,
                            InstituteId = examineSetting.InstituteId,
                            CampusId = examineSetting.CampusId,
                            Status = examineSetting.Status,
                            ClassName = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName,
                            StatusName = Formater.GetEnumValueDescription<ExamineSettingStatus>(examineSetting.Status)
                        };
                        List<ExamineExaminerSettingDetails> examineExaminerSettingDetails = JsonConvert
                            .DeserializeObject<List<ExamineExaminerSettingDetails>>(examineSetting.SettingDetails);
                        List<ExamineExaminerSettingDetailsViewModel> detailsViewModels = new List<ExamineExaminerSettingDetailsViewModel>();                        
                        foreach (var item in examineExaminerSettingDetails)
                        {
                            var model = new ExamineExaminerSettingDetailsViewModel()
                            {
                                ClassSubjectName = classSubjects.Find(x => x.Id == item.ClassSubjectId).SubjectName
                            };
                            model.Examiners = item.Examiners.Select(x => new ExaminerInExamineDetailsViewModel
                            {
                                ExaminerName = examinerRepository.Get(x.ExaminerId).Name,
                                ExaminerTypeName = GetExaminerSerial(x.ExaminerType)
                            }).ToList();
                            detailsViewModels.Add(model);
                        }
                        examineSettingTableDataViewModel.ExamineExaminerSettingDetails = detailsViewModels;
                        examineSettingTableDataViewModel.ActionHistory = await HistoryDetector.GetHistory(examineSetting.ActionHistory, accessToken);
                        response.ResponseObj = examineSettingTableDataViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Examine Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamineSettingToPublish(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamineSetting examineSetting = await examineSettingRepository.GetAsync(id);

                    if (examineSetting != null && DataController.IsReturnable(examineSetting, token))
                    {
                        //List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x => x.AcademicYearId == examineSetting.AcademicYearId
                        //    && x.ExamNameId == examineSetting.ExamNameId);

                        //List<long> classSettingId = examApplicables.Select(x => x.ClassSettingId).Distinct().ToList();

                        //ExamineSettingPublishViewModel examineSettingPublishViewModel = new ExamineSettingPublishViewModel
                        //{
                        //    Id = examineSetting.Id,
                        //    ExamineSettingNo = examineSetting.ExamineSettingNo,
                        //    ExamName = examNameRepository.Get(examineSetting.ExamNameId).Name,
                        //    Status = examineSetting.Status,
                        //    AcademicYearName = academicYearRepository.Get(examineSetting.AcademicYearId).YearName
                        //};
                        //List<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x => classSettingId.Contains(x.Id));

                        //foreach (ClassSetting item in classSettings)
                        //{
                        //    ExamineSettingDetails examineSettingDetails = await examineSettingDetailsRepository.FilterOneAsync(x =>
                        //    x.ClassSettingId == item.Id && x.ExamineSettingId == examineSetting.Id);
                        //    ClassName className = await classNameRepository.GetAsync(item.ClassNameId);
                        //    ClassExamineAssignViewModel classExamineAssignViewModel = new ClassExamineAssignViewModel
                        //    {
                        //        Id = item.Id,
                        //        ClassNo = item.Sequence,
                        //        ClassName = className.Name + "-" + item.ClassKey,
                        //        ClassSettingId = item.Id,
                        //        ClassKey = item.ClassKey,
                        //        Status = item.Status
                        //    };
                        //    examineSettingPublishViewModel.ClassName.Add(classExamineAssignViewModel);
                        //    if (examineSettingDetails != null && examineSetting.Id == examineSettingDetails.ExamineSettingId)
                        //    {
                        //        classExamineAssignViewModel.ExamineSettingDetailsId = examineSettingDetails.Id;
                        //        classExamineAssignViewModel.IsComplete = true;
                        //    };
                        //}
                        //response.ResponseObj = examineSettingPublishViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                EmployeeViewModel employee = null;
                if (token.PersonTypeId == (byte)PersonType.Employee)
                {
                    employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                }
                if (employee != null)
                {
                    var examineCommittee = await examineCommitteeRepository.FilterListAsync(x => x.Status == (byte)ExamineCommitteeStatus.Approved);
                    examineCommittee = examineCommittee.FindAll(x =>
                        x.ObjCommitteeMember.FirstOrDefault(y => y.ExaminerId == employee.Id) != null);
                    if (examineCommittee.Count > 0)
                    {
                        List<ExamApplicable> examApplicables = await examApplicableRepository.GetAsync();

                        examApplicables = examApplicables.FindAll(x =>
                            examineCommittee.SelectMany(e => e.ObjApplicableExamId).Contains(x.Id));

                        if (examApplicables.Count > 0)
                        {
                            List<ExamSetting> examSettings = await examSettingRepository.FilterListAsync(x =>
                                examApplicables.Select(y => y.ExamSettingId).Contains(x.Id));
                            List<long> academicYear = examApplicables.Select(x => x.AcademicYearId).Distinct().ToList();
                            var examNamesId = examSettings.Select(x => new
                            {
                                ExamNameId = x.ExamNameId,
                                AcademicYearId = examApplicables.Find(y => y.ExamSettingId == x.Id).AcademicYearId,
                                ClassSettingId = x.ClassSettingId
                            }).Distinct().ToList();
                            List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                            academicYears = academicYears.FindAll(x => academicYear.Contains(x.Id));
                            List<ExamName> examNames = await DataController.GetActiveDataListAsync<ExamName>(token);

                            var settings = examNamesId.Join(examNames, setting => setting.ExamNameId, name => name.Id, (se, na) =>
                            new
                            {
                                Id = se.ExamNameId,
                                Name = na.Name,
                                AcademicYearId = se.AcademicYearId,
                                ClassSettingId = se.ClassSettingId
                            }).ToList();

                            var classSettingsId = examSettings.Select(x => new
                            {
                                ClassSettingId = x.ClassSettingId,
                                AcademicYearId = examApplicables.Find(y => y.ExamSettingId == x.Id).AcademicYearId
                            }).Distinct().ToList();

                            List<ClassSettingDetailsViewModel> classSettings = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                            var classSettingsWithAcademicYear = classSettings.Join(classSettingsId, setting => setting.Id, name => name.ClassSettingId, (se, na) =>
                            new
                            {
                                Id = se.Id,
                                ClassNameId = se.ClassNameId,
                                Key = se.ClassKey,
                                AcademicYearId = na.AcademicYearId,
                                Sequence = se.Sequence,
                                ClassGroupId = se.ClassGroupId,
                                ClassName = se.ClassName
                            }).ToList();
                            List<ClassGroup> classGroups = await ApiHelper.ApiPostAsync<List<ClassGroup>>("0", "ClassGroup/search", accessToken);
                            classGroups = classGroups.FindAll(x => classSettings.Select(y => y.ClassGroupId).Contains(x.Id));
                            List<ClassSettingSelectionViewModel> selectionViewModels = new List<ClassSettingSelectionViewModel>();
                            foreach (var item in classSettingsWithAcademicYear)
                            {
                                var data = selectionViewModels.Find(x => x.AcademicYearId == item.AcademicYearId && x.Name == item.ClassName);
                                ClassSettingSelectionViewModel created = null;
                                if (data == null)
                                {
                                    created = new ClassSettingSelectionViewModel
                                    {
                                        Id = (long)item.Id,
                                        Name = item.ClassName,
                                        ParentClassId = 0,
                                        ClassGroupId = item.ClassGroupId,
                                        AcademicYearId = item.AcademicYearId
                                    };
                                    selectionViewModels.Add(created);
                                }
                                if (item.Sequence >= 11)
                                {
                                    ClassSettingSelectionViewModel classSettingSelectionViewModel = new ClassSettingSelectionViewModel
                                    {
                                        Id = (long)item.Id,
                                        Name = item.Key,
                                        ParentClassId = data != null ? data.Id : created.Id,
                                        ClassGroupId = item.ClassGroupId,
                                        AcademicYearId = item.AcademicYearId
                                    };
                                    selectionViewModels.Add(classSettingSelectionViewModel);
                                }
                            }
                            List<Examiner> examiners = await DataController.GetDataListWithExpression<Examiner>(x =>
                                x.Status == (byte)ExaminerStatus.Active, token);
                            response.ResponseObj = new
                            {
                                academicYear = academicYears,
                                classSettings = selectionViewModels,
                                classGroups,
                                examiners
                            };
                        }
                    }
                    else
                    {
                        response.Message = "To create a examine setting you need to be a committee member";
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
        public async Task<ResponseMessage> SearchExamApplicable(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                var keys = JsonConvert.DeserializeObject<ApplicableExamSearchViewModel>(requestObject.Content);

                List<ExamSetting> examSettings = await examSettingRepository.FilterListAsync(x =>
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID
                    && x.ClassSettingId == keys.ClassSettingId);

                List<ExamineSetting> examineSettings = await examineSettingRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                EmployeeViewModel employee = null;
                if (token.PersonTypeId == (byte)PersonType.Employee)
                {
                    employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                }
                if (employee != null)
                {
                    var examineCommittee = await examineCommitteeRepository.FilterListAsync(x => x.Status == (byte)ExamineCommitteeStatus.Approved);
                    examineCommittee = examineCommittee.FindAll(x =>
                        x.ObjCommitteeMember.FirstOrDefault(y => y.ExaminerId == employee.Id) != null);
                    List<ExamApplicable> examApplicables = await examApplicableRepository.GetAsync();

                    examApplicables = examApplicables.FindAll(x => examineCommittee.SelectMany(e => e.ObjApplicableExamId).Contains(x.Id) &&
                        examSettings.Select(y => y.Id).Contains(x.ExamSettingId) && examineSettings.Select(p => p.ApplicableExamId)
                        .Contains(x.Id) && x.AcademicYearId == keys.AcademicYearId);
                    List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                    foreach (ExamApplicable item in examApplicables)
                    {
                        ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);
                        ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                        {
                            Id = item.Id,
                            Name = item.ExamApplicableNo + " " + examNameRepository.Get(examSetting.ExamNameId).Name
                                + " " + Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId)
                        };
                        List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(item.ApplicableDetails);
                        List<ApplicableDetailsViewModel> applicableDetailsViewModels = new List<ApplicableDetailsViewModel>();
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        foreach (var sub in applicableDetails)
                        {
                            ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                            {
                                Id = sub.ClassSubjectId
                            };
                            applicableDetailsViewModel.ClassSubjectName = classSubjects.Find(x => x.Id == sub.ClassSubjectId).SubjectName;
                            applicableDetailsViewModels.Add(applicableDetailsViewModel);
                        }
                        examApplicableDetailsViewModel.ApplicableDetailsViewModels = applicableDetailsViewModels;
                        examApplicableDetails.Add(examApplicableDetailsViewModel);
                    }
                    if (examApplicableDetails.Count > 0)
                        response.ResponseObj = examApplicableDetails;
                    else
                        response.Message = "Not found any exam applicable of this class";
                }

            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUpdateData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                ExamineSetting examineSetting = await examineSettingRepository.GetAsync(id);

                ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examineSetting.ApplicableExamId);

                List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                {
                    Id = examApplicable.Id,
                    Name = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName + " " + examNameRepository.Get(examSetting.ExamNameId).Name
                };
                examApplicableDetails.Add(examApplicableDetailsViewModel);
                List<ExamineExaminerSettingDetails> examineExaminerSettingDetails = JsonConvert
                            .DeserializeObject<List<ExamineExaminerSettingDetails>>(examineSetting.SettingDetails);
                List<Object> subjects = new List<Object>();               
                foreach (var item in examineExaminerSettingDetails)
                {
                    ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ClassSubjectId);
                    var model = new
                    {
                        id = classSubject.Id,
                        ClassSubjectName = classSubject.SubjectName
                    };
                    subjects.Add(model);
                }
                List<Examiner> examiners = await DataController.GetDataListWithExpression<Examiner>(x =>
                        x.Status == (byte)ExaminerStatus.Active, token);
                response.ResponseObj = new { examineSetting, lstExamApplicables = examApplicableDetails, subjects, examiners };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public string GetExaminerSerial(byte examinerTypeId)
        {
            switch (examinerTypeId)
            {
                case 1:
                    return "1st";
                case 2:
                    return "2nd";
                case 3:
                    return "3rd";
            }
            return examinerTypeId + "th";
        }
    }
}
