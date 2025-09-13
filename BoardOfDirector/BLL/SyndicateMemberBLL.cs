using BoardOfDirector.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BoardOfDirector.BLL
{
    public class SyndicateMemberBLL
    {
        private readonly IRepository<SyndicateMember> syndicateRepository;
        private readonly IRepository<MemberDesignation> memberDesignationRepository;
        private readonly IRepository<SyndicateBoardSession> syndicateBoardSessionRepository;

        public SyndicateMemberBLL(IRepository<SyndicateMember> syndicateRepository, IRepository<MemberDesignation> memberDesignationRepository,
            IRepository<SyndicateBoardSession> syndicateBoardSessionRepository)
        {
            this.syndicateRepository = syndicateRepository;
            this.memberDesignationRepository = memberDesignationRepository;
            this.syndicateBoardSessionRepository = syndicateBoardSessionRepository;
        }
        public async Task<ResponseMessage> CreateSyndicateMember(SyndicateMemberViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SyndicateMember>
                    (await syndicateRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                SyndicateMember syndicate = new SyndicateMember();
                syndicate.Id = codeAndId.Id + 1;
                syndicate.InstituteId = token.InstituteID;
                syndicate.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                syndicate.SyndicateMemberNo = codeAndId.No;
                syndicate.PersonTypeId = model.PersonTypeId;
                syndicate.PersonId = model.PersonId;
                syndicate.ApplyingDesignationId = model.ApplyingDesignationId;
                syndicate.ApplyingSessionId = model.ApplyingSessionId;
                syndicate.MemberName = model.MemberName != null ? model.MemberName : model.Name;
                syndicate.Status = (byte)SyndicateMemberStatus.Saved;
                HistoryDetector.DetectChangesOnRowAction<SyndicateMember>("Create", syndicate, token);
                SyndicateMember result = await syndicateRepository.AddAsync(syndicate);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Syndicate Member Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.Message = "Failed to create syndicate member!";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Syndicate Member! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSyndicateMember(SyndicateMemberViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                SyndicateMember syndicateMember = await syndicateRepository.GetAsync((long)model.Id);
                SyndicateMember oldsyndicateMember = HistoryDetector.CloneObject<SyndicateMember>(syndicateMember);

                bool isChanges = false;
                syndicateMember.Status = model.Status > 0 ? (byte)model.Status : syndicateMember.Status;
                if (!string.IsNullOrEmpty(model.ActionName))
                {
                    isChanges = true;
                    (syndicateMember, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SyndicateMember>(model.ActionName, syndicateMember, token);
                }
                else
                {
                    syndicateMember.ApplyingDesignationId = model.ApplyingDesignationId;
                    syndicateMember.ApplyingSessionId = model.ApplyingSessionId;

                    HistoryDetector.ObjectChangeDetector<SyndicateMember>(oldsyndicateMember, syndicateMember, token, out isChanges);
                }
                if (isChanges)
                {
                    SyndicateMember result = await syndicateRepository.UpdateAsync(syndicateMember);
                    response.ResponseObj = await GetTableData(result);
                }
                response.Message = AppHelper.GetResponseMessage<SyndicateMember>(model.ActionName);

            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Syndicate Member Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSyndicateMember(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateMember syndicate = await syndicateRepository.GetAsync(id);
                    if (syndicate != null && DataController.IsReturnable(syndicate, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<SyndicateMember>(syndicate))
                        {
                            await syndicateRepository.DeleteAsync(syndicate);
                            response.Message = "Syndicate Member Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = syndicate;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Member";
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
        public async Task<ResponseMessage> SearchSyndicateMember(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateMember syndicate = await syndicateRepository.GetAsync(id);
                    if (syndicate != null && DataController.IsReturnable(syndicate, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicate;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SyndicateMember> syndicates = await DataController.GetDataList<SyndicateMember>(token);
                    if (syndicates.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicates;
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Member";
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

        public async Task<ResponseMessage> SearchSyndicateMemberForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<SyndicateMember> syndicates, long count) = await TableDataProvider.GetTableData2<SyndicateMember>(request.Content, token);
                List<SyndicateMemberDetailsViewModel> syndicateMemberDetailsViewModels = new List<SyndicateMemberDetailsViewModel>();
                if (syndicates.Count > 0)
                {
                    foreach (SyndicateMember syndicate in syndicates)
                    {
                        syndicateMemberDetailsViewModels.Add(await GetTableData(syndicate));
                    }
                }
                response.ResponseObj = new
                {
                    data = syndicateMemberDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<SyndicateMemberStatus, SyndicateMember>(request.Content, "Status", token),
                    designationOptions = TableDataProvider.GetReferenceTableValueAndId<MemberDesignation, SyndicateMember>(
                           request.Content, "ApplyingDesignationId", "DesignationName", token),
                    sessionOptions = TableDataProvider.GetReferenceTableValueAndId<SyndicateBoardSession, SyndicateMember>(
                           request.Content, "ApplyingSessionId", "SessionName", token),
                    memberTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, SyndicateMember>(request.Content, "PersonTypeId", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<SyndicateMemberDetailsViewModel> GetTableData(SyndicateMember syndicate)
        {
            SyndicateMemberDetailsViewModel syndicateMemberDetailsViewModel = new SyndicateMemberDetailsViewModel
            {
                Id = syndicate.Id,
                SyndicateMemberNo = syndicate.SyndicateMemberNo,
                PersonTypeId = syndicate.PersonTypeId,
                ApplyingSessionName = syndicateBoardSessionRepository.Get(syndicate.ApplyingSessionId).SessionName,
                MemberName = syndicate.MemberName,
                PersonId = syndicate.PersonId,
                MemberDesignationName = memberDesignationRepository.Get(syndicate.ApplyingDesignationId).DesignationName,
                PersonTypeName = Formater.GetEnumValueDescription<PersonType>(syndicate.PersonTypeId),
                InstituteId = syndicate.InstituteId,
                CampusId = syndicate.CampusId,
                Status = syndicate.Status,
                StatusName = Formater.GetEnumValueDescription<SyndicateMemberStatus>(syndicate.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(syndicate),
                CreatedBy = syndicate.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(syndicate.ActionHistory),
            };
            return syndicateMemberDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    SyndicateMember syndicate = await syndicateRepository.GetAsync(id);

                    if (syndicate != null)
                    {
                        SyndicateMemberDetailsViewModel syndicateMemberDetails = new SyndicateMemberDetailsViewModel
                        {
                            SyndicateMemberNo = syndicate.SyndicateMemberNo,
                            PersonTypeId = syndicate.PersonTypeId,
                            ApplyingSessionName = syndicateBoardSessionRepository.Get(syndicate.ApplyingSessionId).SessionName,
                            PersonId = syndicate.PersonId,
                            MemberName = syndicate.MemberName,
                            MemberDesignationName = memberDesignationRepository.Get(syndicate.ApplyingDesignationId).DesignationName,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(syndicate.PersonTypeId),
                            Status = syndicate.Status,
                            StatusName = Formater.GetEnumValueDescription<SyndicateMemberStatus>(syndicate.Status),
                            ActionHistory = await HistoryDetector.GetHistory(syndicate.ActionHistory, accessToken),
                        };
                        if (syndicate.PersonTypeId == (byte)PersonType.Employee)
                        {
                            EmployeeFullDetailsViewModel details = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(syndicate.PersonId.ToString(), "Employee/searchDetails", accessToken);

                            syndicateMemberDetails.FathersName = details.BasicInfo.FathersName;
                            syndicateMemberDetails.MobileNo = details.Employee.MobileNo;
                            syndicateMemberDetails.Email = details.Employee.Email;
                            syndicateMemberDetails.DateOfBirthString = details.BasicInfo.DateOfBirthString;
                            syndicateMemberDetails.Height = details.BasicInfo.Height;
                            syndicateMemberDetails.BloodGroupName = details.BasicInfo.BloodGroup;
                            syndicateMemberDetails.GenderName = details.BasicInfo.Gender;
                            syndicateMemberDetails.ReligionName = details.BasicInfo.Religion;
                            syndicateMemberDetails.PassportNo = details.BasicInfo.PassportNo;
                            syndicateMemberDetails.NationalIdNo = details.BasicInfo.NationalIdno;
                            syndicateMemberDetails.NationalityName = details.BasicInfo.Nationality;

                            syndicateMemberDetails.MemberEduQual = details.EduQual;
                            syndicateMemberDetails.MemberAddress = details.Address;
                        }
                        else if (syndicate.PersonTypeId == (byte)PersonType.Student)
                        {
                            StudentFullDetailsViewModel studentFullDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(syndicate.PersonId.ToString(), "Student/searchDetails", accessToken);

                            if (studentFullDetails != null)
                            {
                                syndicateMemberDetails.PersonId = syndicate.PersonId;
                                syndicateMemberDetails.CampusId = studentFullDetails.studentDetais.CampusId;
                                syndicateMemberDetails.PersonTypeId = (byte)PersonType.Student;
                                syndicateMemberDetails.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(syndicate.PersonTypeId);
                                syndicateMemberDetails.Name = studentFullDetails.studentDetais.StudentName;
                                syndicateMemberDetails.FathersName = studentFullDetails.studentBasic.FatherName;
                                syndicateMemberDetails.MobileNo = studentFullDetails.studentDetais.MobileNo;

                                EmployeeAddressViewModel studentAddressDetailsViewModel = new EmployeeAddressViewModel
                                {
                                    PermanentDistrict = studentFullDetails.studentAddress.PermanentDistrictName,
                                    PermanentPostCode = studentFullDetails.studentAddress.PermanentPostCode,
                                    PermanentPostOffice = studentFullDetails.studentAddress.PermanentPostOfficeName,
                                    PermanentUpazila = studentFullDetails.studentAddress.PermanentUpazilaName,
                                    PermanentRoadBlockSector = studentFullDetails.studentAddress.PermanentRoadBlockSector,
                                    PermanentVillageHouse = studentFullDetails.studentAddress.PermanentVillageHouse,
                                    PresentDistrict = studentFullDetails.studentAddress.PresentDistrictName,
                                    PresentPostCode = studentFullDetails.studentAddress.PresentPostCode,
                                    PresentPostOffice = studentFullDetails.studentAddress.PresentPostOfficeName,
                                    PresentRoadBlockSector = studentFullDetails.studentAddress.PresentRoadBlockSector,
                                    PresentUpazila = studentFullDetails.studentAddress.PresentUpazilaName,
                                    PresentVillageHouse = studentFullDetails.studentAddress.PresentVillageHouse
                                };
                                syndicateMemberDetails.MemberAddress = studentAddressDetailsViewModel;

                                List<StudentPrevEduQualDetailsViewModel> studentPrevEduQualDetailsViewModels = studentFullDetails.studentPrevEduQual;

                                List<EmployeeEduQualViewModel> employeeEduQualViewModels = new List<EmployeeEduQualViewModel>();
                                foreach (StudentPrevEduQualDetailsViewModel eduQual in studentPrevEduQualDetailsViewModels)
                                {
                                    EmployeeEduQualViewModel employeeEduQualViewModel = new EmployeeEduQualViewModel
                                    {
                                        ExamName = eduQual.PrevEducQualBoardName,
                                        RegistrationNo = eduQual.RegistrationNo,
                                        RollNo = eduQual.ClassRole,
                                        SubjectName = eduQual.SubjectName,
                                        BordorUniversityName = eduQual.PrevEducQualBoardName,
                                        PassingYear = eduQual.PassingYear,
                                        ResultString = Formater.GetEnumValueDescription<Result>((byte)eduQual.Result),
                                    };
                                    employeeEduQualViewModels.Add(employeeEduQualViewModel);
                                }
                                syndicateMemberDetails.MemberEduQual = employeeEduQualViewModels;
                            }
                        }
                        response.ResponseObj = syndicateMemberDetails;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syndicate Member";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchSyndicateMemberAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<SyndicateMember> lstSyndicateMembers = await DataController.GetActiveDataListAsync<SyndicateMember>(token);
                List<MemberDesignation> lstMemberDesignations = await DataController.GetActiveDataListAsync<MemberDesignation>(token);
                List<SyndicateBoardSession> lstSyndicateBoardSessions = await DataController.GetActiveDataListAsync<SyndicateBoardSession>(token);

                response.ResponseObj = new
                {
                    lstSyndicateMembers,
                    lstMemberDesignations,
                    lstSyndicateBoardSessions,
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
