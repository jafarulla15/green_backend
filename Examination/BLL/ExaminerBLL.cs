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
    public class ExaminerBLL
    {
        private readonly IRepository<Examiner> examinerRepository;
        private readonly AddressFormater addressFormater;

        public ExaminerBLL(IRepository<Examiner> examinerRepository, AddressFormater addressFormater)
        {
            this.examinerRepository = examinerRepository;
            this.addressFormater = addressFormater;
        }
        public async Task<ResponseMessage> CreateExaminer(ExaminerViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Examiner>(await examinerRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID, accessToken);
                Examiner examiner = new Examiner();
                examiner.Id = codeAndId.Id + 1;
                examiner.InstituteId = token.InstituteID;
                examiner.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                examiner.ExaminerNo = codeAndId.No;
                examiner.PersonTypeId = model.PersonTypeId;
                examiner.PersonId = model.PersonId;
                examiner.Name = model.Name;
                examiner.EnrollmentDate = model.EnrollmentDate;
                examiner.Status = (byte)ExaminerStatus.Saved;
                (examiner, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Examiner>("Create", examiner, token);

                Examiner result = await examinerRepository.AddAsync(examiner);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Examiner Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Examiner! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExaminer(ExaminerViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Examiner examiner = await examinerRepository.GetAsync(model.Id);
                Examiner oldexaminer = HistoryDetector.CloneObject<Examiner>(examiner);
                if (examiner != null)
                {
                    examiner.Status = model.Status > 0 ? (byte)model.Status : examiner.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (examiner, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Examiner>(model.ActionName,
                            examiner, token, model.RejectReason);
                    }
                    Examiner result = await examinerRepository.UpdateAsync(examiner);
                    if (result != null)
                    {
                        response.ResponseObj = await GetTableData(result);
                        response.Message = AppHelper.GetResponseMessage<Examiner>(model.ActionName);
                        response.StatusCode = (byte)StatusCode.Success;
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
                response.Message = "Failed To Update Examiner Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExaminer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Examiner examiner = await examinerRepository.GetAsync(id);
                    if (examiner != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Examiner>(examiner))
                        {
                            await examinerRepository.DeleteAsync(examiner);
                            response.Message = "Examiner Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = examiner;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Examiner";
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
        public async Task<ResponseMessage> SearchExaminer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Examiner examiner = await examinerRepository.GetAsync(id);
                    if (examiner != null && DataController.IsReturnable(examiner, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examiner;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Examiner> examiners = await DataController.GetDataList<Examiner>(token);
                    if (examiners.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examiners;
                    }
                    else
                    {
                        response.Message = "Not found any Examiner";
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

        public async Task<ResponseMessage> searchExaminerForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<Examiner> examiners, long count) = await TableDataProvider.GetTableData2<Examiner>(request.Content, token);
                List<ExaminerTableDataViewModel> examinerTableDataViewModels = new List<ExaminerTableDataViewModel>();
                if (examiners.Count > 0)
                {
                    foreach (Examiner examiner in examiners)
                    {
                        examinerTableDataViewModels.Add(await GetTableData(examiner));
                    }
                }
                response.ResponseObj = new
                {
                    data = examinerTableDataViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<ExaminerStatus, Examiner>(request.Content, "Status", token),
                    examinerTypeVal = TableDataProvider.GetAllStatusWithValue<ExaminerEnum, Examiner>(request.Content, "PersonTypeId", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ExaminerTableDataViewModel> GetTableData(Examiner examiner)
        {
            ExaminerTableDataViewModel examinerTableDataViewModel = new ExaminerTableDataViewModel
            {
                Id = examiner.Id,
                ExaminerNo = examiner.ExaminerNo,
                ExaminerName = examiner.Name,
                EnrollmentDateString = Formater.FormatDateddMMyyyy(examiner.EnrollmentDate),
                Name = examiner.Name,
                InstituteId = examiner.InstituteId,
                CampusId = examiner.CampusId,
                Status = examiner.Status,
                PersonTypeName = Formater.GetEnumValueDescription<ExaminerEnum>(examiner.PersonTypeId),
                StatusName = Formater.GetEnumValueDescription<ExaminerStatus>(examiner.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(examiner),
                CreatedBy = examiner.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(examiner.ActionHistory)
            };
            return examinerTableDataViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    Examiner examiner = await examinerRepository.GetAsync(id);

                    if (examiner != null)
                    {
                        PersonDetailsViewModel model = new PersonDetailsViewModel
                        {
                            Id = examiner.Id,
                            No = examiner.ExaminerNo,
                            Name = examiner.Name,
                            EnrollmentDateString = Formater.FormatDateddMMyyyy(examiner.EnrollmentDate),
                            ActionHistory = await HistoryDetector.GetHistory(examiner.ActionHistory, accessToken),
                            TypeName = Formater.GetEnumValueDescription<ExaminerEnum>(examiner.PersonTypeId),
                            StatusName = Formater.GetEnumValueDescription<ExaminerStatus>(examiner.Status)
                        };
                        List<EmployeeEduQualViewModel> eduQualViewModels = new List<EmployeeEduQualViewModel>();
                        if (examiner.PersonTypeId == (byte)ExaminerEnum.Employee)
                        {
                            EmployeeFullDetailsViewModel details = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(examiner.PersonId.ToString(), "Employee/searchDetails", accessToken);

                            model.FathersName = details.BasicInfo.FathersName;
                            model.MobileNo = details.Employee.MobileNo;
                            model.Email = details.Employee.Email;
                            model.DateOfBirthString = Formater.FormatDateddMMyyyy(details.BasicInfo.DateOfBirth);
                            model.BloodGroupName = Formater.GetEnumValueDescription<BloodGroup>(details.BasicInfo.BloodGroupId);
                            model.GenderName = Formater.GetEnumValueDescription<Gender>(details.BasicInfo.GenderId);
                            model.ReligionName = Formater.GetEnumValueDescription<Religion>(details.BasicInfo.ReligionId);
                            model.PassportNo = details.BasicInfo.PassportNo;
                            model.NationalIdNo = details.BasicInfo.NationalIdno;
                            model.NationalityName = details.BasicInfo.Nationality;

                            foreach (EmployeeEduQualViewModel eduQual in details.EduQual)
                            {
                                long boardId;
                                EmployeeEduQualViewModel employeeEduQualViewModel = new EmployeeEduQualViewModel
                                {
                                    ExamName = eduQual.ExamName,
                                    RegistrationNo = eduQual.RegistrationNo,
                                    RollNo = eduQual.RollNo,
                                    SubjectName = eduQual.SubjectName,
                                    BordorUniversityName = Int64.TryParse(eduQual.BordorUniversity, out boardId) == true ?
                                    eduQual.BordorUniversityName : eduQual.BordorUniversity,
                                    PassingYear = eduQual.PassingYear,
                                    ResultString = eduQual.Result != 4 ? Formater.GetEnumValueDescription<Result>(eduQual.Result) :
                                        Formater.GetEnumValueDescription<Result>(eduQual.Result) + " " + eduQual.ResultCgpa + " out of " +
                                        (eduQual.Gpascale == 1 ? 5 : 4).ToString(),
                                    Result = eduQual.Result,
                                    Gpascale = eduQual.Gpascale,
                                    ResultCgpa = eduQual.ResultCgpa
                                };
                                eduQualViewModels.Add(employeeEduQualViewModel);
                            }
                            model.EduQual = eduQualViewModels;
                            model.PresentVillageHouse = details.Address.PresentVillageHouse;
                            model.PresentRoadBlockSector = details.Address.PresentRoadBlockSector;
                            model.PresentPostOffice = details.Address.PresentPostOffice;
                            model.PresentPostCode = details.Address.PresentPostCode;
                            model.PresentUpazila = details.Address.PresentUpazila;
                            model.PresentDistrict = details.Address.PresentDistrict;
                        }
                        else
                        {
                            NonEmployeeTableDataViewModel detailData = await ApiHelper.ApiPostAsync<NonEmployeeTableDataViewModel>(examiner.PersonId.ToString(), "NonEmployee/searchDetails", accessToken);
                            PersonDetailsViewModel model1 = new PersonDetailsViewModel();
                            model.FathersName = detailData.FathersName;
                            model.MobileNo = detailData.MobileNo;
                            model.Email = detailData.Email;
                            model.DateOfBirthString = Formater.FormatDateddMMyyyy(detailData.DateOfBirth);
                            //model.GenderName = Formater.GetEnumValueDescription<Gender>(detailData.GenderId);
                            model.ReligionName = Formater.GetEnumValueDescription<Religion>(detailData.ReligionId);
                            //model.PassportNo = detailData.PassportNo;
                            //model.NationalIdNo = detailData.NationalIdno;
                            //model.NationalityName = detailData.Nationality;
                            if (detailData.EducationalQualification != null)
                            {
                                List<EmployeeEduQual> eduQuals = JsonConvert.DeserializeObject<List<EmployeeEduQual>>(detailData.EducationalQualification);
                                if (eduQuals.Count > 0)
                                {
                                    foreach (var eduQual in eduQuals)
                                    {
                                        long boardId;
                                        EmployeeEduQualViewModel eduQualViewModel = new EmployeeEduQualViewModel
                                        {
                                            ExamName = eduQual.ExamName,
                                            RegistrationNo = eduQual.RegistrationNo,
                                            RollNo = eduQual.RollNo,
                                            SubjectName = eduQual.SubjectName,
                                            //BordorUniversityName = Int64.TryParse(eduQual.BordorUniversity, out boardId) == true && boardId > 0 ?
                                            //    educationBoardRepository.Get(boardId).BoardUniversityName : null,
                                            PassingYear = eduQual.PassingYear,
                                            Result = eduQual.Result,
                                            Gpascale = eduQual.Gpascale,
                                            ResultCgpa = eduQual.ResultCgpa
                                        };
                                        eduQualViewModels.Add(eduQualViewModel);
                                    }
                                }
                            }
                            model.EduQual = eduQualViewModels;
                            model.PresentVillageHouse = detailData.PresentVillageHouse;
                            model.PresentRoadBlockSector = detailData.PresentRoadBlockSector;
                            model.PresentPostOffice = detailData.PresentPostOfficeName;
                            model.PresentPostCode = detailData.PresentPostCode;
                            model.PresentUpazila = detailData.PresentUpazilaName;
                            model.PresentDistrict = detailData.PresentDistrictName;
                        }
                        response.ResponseObj = model;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Examiner";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<Examiner> CheckIfExaminer(long userId, UserAuthorization token)
        {
            Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);
            return examiner;
        }
    }
}
