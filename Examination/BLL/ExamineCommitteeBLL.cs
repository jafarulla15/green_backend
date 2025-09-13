using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Examination.Common;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamineCommitteeBLL
    {
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamName> examNameRepository;
        public ExamineCommitteeBLL(IRepository<ExamineCommittee> examineCommitteeRepository, IRepository<ExamSetting> examSettingRepository,
            IRepository<ExamApplicable> examApplicableRepository, IRepository<ExamName> examNameRepository)
        {
            this.examineCommitteeRepository = examineCommitteeRepository;
            this.examSettingRepository = examSettingRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examNameRepository = examNameRepository;
        }
        public async Task<ResponseMessage> CreateExamineCommittee(ExamineCommitteeViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamineCommittee>
                    (await examineCommitteeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamineCommittee examineCommittee = new ExamineCommittee()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    ExamineCommitteeNo = codeAndId.No,
                    ObjApplicableExamId = model.ApplicableExamId,
                    ObjCommitteeMember = model.CommitteeMember,
                    ObjClassGroupsId = model.ClassGroupsId,
                    ObjClassSettingsId = model.ClassSettingsId,
                    AcademicYearId = model.AcademicYearId,
                    Status = (byte)ExamineCommitteeStatus.Saved
                };
                (examineCommittee, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamineCommittee>("Create", examineCommittee, token);
                ExamineCommittee result = await examineCommitteeRepository.AddAsync(examineCommittee);
                if (result != null)
                {
                    model.Id = result.Id;
                    response.ResponseObj = model;
                    response.Message = "Examine Committee Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Committee Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamineCommittee(ExamineCommitteeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamineCommittee examineCommittee = await examineCommitteeRepository.GetAsync((long)model.Id);
                ExamineCommittee oldExamineCommittee = HistoryDetector.CloneObject<ExamineCommittee>(examineCommittee);
                if (examineCommittee != null)
                {
                    bool isChanges = false;
                    examineCommittee.Status = model.Status > 0 ? (byte)model.Status : examineCommittee.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (examineCommittee, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamineCommittee>(model.ActionName,
                            examineCommittee, token, model.RejectReason);
                    }
                    else if (model.Status == (byte)ExamineCommitteeStatus.Saved || model.Status == null)
                    {
                        examineCommittee.ApplicableExamId = JsonConvert.SerializeObject(model.ApplicableExamId);
                        examineCommittee.CommitteeMember = JsonConvert.SerializeObject(model.CommitteeMember);
                        examineCommittee.ObjClassSettingsId = model.ClassSettingsId;
                        examineCommittee.ObjClassGroupsId = model.ClassGroupsId;

                        examineCommittee = HistoryDetector.ObjectChangeDetector<ExamineCommittee>
                            (oldExamineCommittee, examineCommittee, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        ExamineCommittee result = await examineCommitteeRepository.UpdateAsync(examineCommittee);
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    response.Message = AppHelper.GetResponseMessage<ExamineCommittee>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Examine Committee Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamineCommittee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamineCommittee examineCommittee = await examineCommitteeRepository.GetAsync(id);
                    if (examineCommittee != null && DataController.IsReturnable(examineCommittee, token))
                    {
                        await examineCommitteeRepository.DeleteAsync(examineCommittee);
                        response.Message = "Examine Committee Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineCommittee;
                    }
                    else
                    {
                        response.Message = "Not found any Examine Committee";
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
        public async Task<ResponseMessage> SearchExamineCommittee(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamineCommittee examineCommittee = await examineCommitteeRepository.GetAsync(id);
                    if (examineCommittee != null && DataController.IsReturnable(examineCommittee, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineCommittee;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamineCommittee> examineCommittees = await DataController.GetDataList<ExamineCommittee>(token);
                    if (examineCommittees.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examineCommittees;
                    }
                    else
                    {
                        response.Message = "Not found any Examine Committee";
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

        public async Task<ResponseMessage> SearchExamineCommitteeForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamineCommittee> examineCommittees, List<AcademicYear> academicYears, long selectedAcademicYear) =
                    await DataController.GetFilteredDataWithAcademicYears<ExamineCommittee>(request, token, accessToken);
                List<ExamineCommitteeTableDataViewModel> examineCommitteeTableDatas = new List<ExamineCommitteeTableDataViewModel>();

                if (examineCommittees.Count > 0)
                {
                    foreach (ExamineCommittee examineCommittee in examineCommittees)
                    {
                        ExamineCommitteeTableDataViewModel examineCommitteeTableDataViewModel = new ExamineCommitteeTableDataViewModel
                        {
                            Id = examineCommittee.Id,
                            ExamineCommitteeNo = examineCommittee.ExamineCommitteeNo,
                            InstituteId = examineCommittee.InstituteId,
                            CampusId = examineCommittee.CampusId,
                            Status = examineCommittee.Status,
                            StatusName = Formater.GetEnumValueDescription<ExamineCommitteeStatus>(examineCommittee.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(examineCommittee),
                            Actions = HistoryDetector.GetActionPerformer(examineCommittee.ActionHistory),
                            CreatedBy = examineCommittee.ObjActionHistory.CreatedBy
                        };
                        List<long> ids = JsonConvert.DeserializeObject<List<long>>(examineCommittee.ApplicableExamId);
                        List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x => ids.Contains(x.Id));
                        List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                        foreach (long id in ids)
                        {
                            ExamApplicable examApplicable = examApplicables.Find(x => x.Id == id);
                            ExamSetting examSetting1 = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);

                            ClassSettingDetailsViewModel classSetting = classSettingDetails.Find(x => x.Id == examSetting1.ClassSettingId);
                            examineCommitteeTableDataViewModel.ExamName += examApplicable.ExamApplicableNo + " " +
                                examNameRepository.Get(examSetting1.ExamNameId).Name + " " +
                                Formater.GetEnumValueDescription<ExamApplicableType>(examSetting1.ApplicableTypeId)
                                + (ids.LastOrDefault() == id ? "" : ",");

                            examineCommitteeTableDataViewModel.ClassName += classSetting.ClassName + "-" + classSetting.ClassKey
                                + (ids.LastOrDefault() == id ? "" : ",");
                        }
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicables[0].AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                        examineCommitteeTableDataViewModel.AcademicYearName = academicYear.YearName;
                        examineCommitteeTableDatas.Add(examineCommitteeTableDataViewModel);
                    }
                    response.ResponseObj = new { tableData = examineCommitteeTableDatas, academicYears, selectedAcademicYear };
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamineCommittee examineCommittee = await examineCommitteeRepository.GetAsync(id);

                    if (examineCommittee != null)
                    {
                        ExamineCommitteeTableDataViewModel examineCommitteeTableDataViewModel = new ExamineCommitteeTableDataViewModel
                        {
                            Id = examineCommittee.Id,
                            ExamineCommitteeNo = examineCommittee.ExamineCommitteeNo,
                            InstituteId = examineCommittee.InstituteId,
                            CampusId = examineCommittee.CampusId,
                            Status = examineCommittee.Status,
                            StatusName = Formater.GetEnumValueDescription<ExamineCommitteeStatus>(examineCommittee.Status)
                        };
                        List<long> ids = JsonConvert.DeserializeObject<List<long>>(examineCommittee.ApplicableExamId);
                        List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                            ids.Contains(x.Id));
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicables[0].ExamSettingId);
                        List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                        foreach (long appId in ids)
                        {
                            ExamApplicable examApplicable = examApplicables.Find(x => x.Id == appId);
                            ExamSetting examSetting2 = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                            examineCommitteeTableDataViewModel.ExamName += examApplicable.ExamApplicableNo + " " +
                                examNameRepository.Get(examSetting.ExamNameId).Name + " " +
                                Formater.GetEnumValueDescription<ExamApplicableType>(examSetting2.ApplicableTypeId)
                                + (ids.LastOrDefault() == appId ? "" : ",");
                            ClassSettingDetailsViewModel classSetting = classSettingDetails.Find(x => x.Id == examSetting2.ClassSettingId);

                            examineCommitteeTableDataViewModel.ClassName += classSetting.ClassName + "-" + classSetting.ClassKey
                                + (ids.LastOrDefault() == id ? "" : ",");
                        }
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicables[0].AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                        examineCommitteeTableDataViewModel.AcademicYearName = academicYear.YearName;
                        List<ExamCommitteeMemberViewModel> examCommitteeMemberViewModels = JsonConvert
                            .DeserializeObject<List<ExamCommitteeMemberViewModel>>(examineCommittee.CommitteeMember);
                        List<ExamineExaminerCommitteeDetailsViewModel> detailsViewModels = new List<ExamineExaminerCommitteeDetailsViewModel>();
                        List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                        foreach (var item in examCommitteeMemberViewModels)
                        {
                            var member = new ExamineExaminerCommitteeDetailsViewModel
                            {
                                ExaminerName = employees.Find(x => x.Id == item.ExaminerId).EmployeeName,
                                Designation = Formater.GetEnumValueDescription<ExamineCommitteeDesignation>(item.CommitteeDesignation)
                            };
                            detailsViewModels.Add(member);
                        }
                        examineCommitteeTableDataViewModel.ExamineCommitteeMemberDetails = detailsViewModels;
                        examineCommitteeTableDataViewModel.ActionHistory = await HistoryDetector.GetHistory(examineCommittee.ActionHistory, accessToken);
                        response.ResponseObj = examineCommitteeTableDataViewModel;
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
        public async Task<ResponseMessage> SearchEmployeeBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var keysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "EmployeeName", No = "EmployeeNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, keysModel);
                List<Employee> employees = new List<Employee>();
                if (decision != null)
                {
                    employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                    employees = employees.Where(e => e[decision].ToString().ToLower().Contains(key) && e.Status == (byte)EmployeeStatus.Approved).ToList();
                }
                List<ExaminerTableDataViewModel> examinerTableDataViewModels = new List<ExaminerTableDataViewModel>();

                foreach (Employee employee in employees)
                {
                    ExaminerTableDataViewModel examinerTableDataViewModel = new ExaminerTableDataViewModel
                    {
                        Id = employee.Id,
                        ExaminerName = employee.EmployeeNo + " " + employee.EmployeeName + " " + employee.MobileNo
                    };
                    examinerTableDataViewModels.Add(examinerTableDataViewModel);
                }
                response.ResponseObj = new { employees = examinerTableDataViewModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                if (examApplicables.Count > 0)
                {
                    List<long> academicYear = examApplicables.Select(x => x.AcademicYearId).Distinct().ToList();

                    List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                    academicYears = academicYears.FindAll(x => academicYear.Contains(x.Id));

                    response.ResponseObj = new
                    {
                        academicYear = academicYears
                    };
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

                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.AcademicYearId == keys.AcademicYearId);
                List<Object> list = new List<Object>();
                List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);
                foreach (ExamApplicable item in examApplicables)
                {
                    ExamineCommittee examineCommittee = await examineCommitteeRepository.FilterOneAsync(x =>
                        x.ApplicableExamId.Contains(item.Id.ToString()) && x.Status != (byte)ExamineCommitteeStatus.Cancelled
                        && x.Status != (byte)ExamineCommitteeStatus.Rejected);
                    if (examineCommittee == null)
                    {
                        ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);
                        ClassSettingDetailsViewModel classSetting = classSettingDetails.Find(x => x.Id == examSetting.ClassSettingId);
                        list.Add(new
                        {
                            id = item.Id,
                            name = (examSetting.ApplicableTypeId != 4 ? Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId) : "") + " " +
                                examNameRepository.Get(examSetting.ExamNameId).Name + " of " + classSetting.ClassName + "-" + classSetting.ClassKey
                                + " for " + Formater.GetMonthName(item.ApplicableFor) + "-" +
                                item.ApplicableFor.Year,
                            classSettingId = classSetting.Id,
                            classGroupId = classSetting.ClassGroupId
                        });
                    }
                }
                if (list.Count > 0)
                    response.ResponseObj = list;
                else
                    response.Message = "Not fount any applicable";
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUpdateData(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                if (examApplicables.Count > 0)
                {
                    List<long> academicYear = examApplicables.Select(x => x.AcademicYearId).Distinct().ToList();

                    List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                    academicYears = academicYears.FindAll(x => academicYear.Contains(x.Id));

                    ExamineCommittee examineCommittee = await examineCommitteeRepository.GetAsync(id);

                    List<ExamCommitteeMemberViewModel> examCommitteeMemberViewModels = JsonConvert.DeserializeObject
                        <List<ExamCommitteeMemberViewModel>>(examineCommittee.CommitteeMember);

                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                    employees = employees.FindAll(x => examCommitteeMemberViewModels.Select(y => y.ExaminerId).Contains(x.Id));
                    List<ExaminerTableDataViewModel> examinerTableDataViewModels = new List<ExaminerTableDataViewModel>();
                    foreach (Employee employee in employees)
                    {
                        ExaminerTableDataViewModel examinerTableDataViewModel = new ExaminerTableDataViewModel
                        {
                            Id = employee.Id,
                            ExaminerName = employee.EmployeeNo + " " + employee.EmployeeName + " " + employee.MobileNo
                        };
                        examinerTableDataViewModels.Add(examinerTableDataViewModel);
                    }
                    //foreach (Examiner examiner in examiners)
                    //{
                    //    string mobile = "";
                    //    if (examiner.IsInternalExaminer)
                    //    {
                    //        Employee employee = await employeeRepository.GetAsync(examiner.EmployeeId);
                    //        mobile = employee.MobileNo;
                    //    }
                    //    else
                    //    {
                    //        ExaminerDetails examinerDetails = await examinerDetailsRepository.GetAsync(examiner.EmployeeId);
                    //        mobile = examinerDetails.MobileNo;
                    //    }
                    //    ExaminerTableDataViewModel examinerTableDataViewModel = new ExaminerTableDataViewModel
                    //    {
                    //        Id = examiner.Id,
                    //        ExaminerName = examiner.ExaminerNo + " " + examiner.Name + " " + mobile
                    //    };
                    //    examinerTableDataViewModels.Add(examinerTableDataViewModel);
                    //}
                    List<long> ids = JsonConvert.DeserializeObject<List<long>>(examineCommittee.ApplicableExamId);
                    ExamApplicable examApplicable = examApplicables.Find(x => x.Id == ids[0]);
                    List<ExamApplicable> addedExamApplicables = examApplicables.FindAll(x => x.AcademicYearId == examApplicable.AcademicYearId);

                    List<Object> list = new List<Object>();
                    List<ClassSettingDetailsViewModel> classSettingDetails = await ApiHelper.ApiPostAsync<List<ClassSettingDetailsViewModel>>("0", "ClassSetting/search", accessToken);

                    foreach (ExamApplicable item in addedExamApplicables)
                    {
                        ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);
                        list.Add(new
                        {
                            id = item.Id,
                            name = (examSetting.ApplicableTypeId != 4 ? Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId) : "") + " " +
                                examNameRepository.Get(examSetting.ExamNameId).Name + " of " + Formater.GetMonthName(item.ApplicableFor) + "-" +
                                item.ApplicableFor.Year,
                            classSettingId = examSetting.ClassSettingId,
                            classGroupId = classSettingDetails.Find(x => x.Id == examSetting.ClassSettingId).ClassGroupId
                        });
                    }
                    response.ResponseObj = new { list, academicYears, academicYearId = examApplicable.AcademicYearId, members = examinerTableDataViewModels, examineCommittee };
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
