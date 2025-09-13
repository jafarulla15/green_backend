using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Library.Common;
using Newtonsoft.Json;

namespace Library.BLL
{
    public class LibraryMemberBLL
    {
        private readonly IRepository<LibraryMember> libraryMemberRepository;
        public LibraryMemberBLL(IRepository<LibraryMember> libraryMemberRepository)
        {
            this.libraryMemberRepository = libraryMemberRepository;
        }
        public async Task<ResponseMessage> CreateLibraryMember(LibraryMemberViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<LibraryMember>
                    (await libraryMemberRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                LibraryMember libraryMember = new LibraryMember();
                libraryMember.Id = codeAndId.Id + 1;
                libraryMember.InstituteId = token.InstituteID;
                libraryMember.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                libraryMember.LibraryMemberNo = codeAndId.No;
                libraryMember.LibraryMemberId = model.LibraryMemberId;
                libraryMember.BoarderTypeId = model.BoarderTypeId;
                libraryMember.MemberName = model.MemberName;
                libraryMember.EnrollmentDate = model.EnrollmentDate;
                libraryMember.Status = (byte)Status.Active;
                (libraryMember, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<LibraryMember>("Create", libraryMember, token);
                LibraryMember result = await libraryMemberRepository.AddAsync(libraryMember);

                if (result != null)
                {
                    //---------------------Message Api----------------------------

                    //Student student = await studentRepository.GetAsync(result.LibraryMemberId);
                    //if (result.LibraryMemberId == student.Id && result.BoarderTypeId == (byte)BoarderType.Student)
                    //{
                    //    Campus campus = await campusRepository.GetAsync(student.CampusId);
                    //    Institute institute = await instituteRepository.GetAsync(student.InstituteId);
                    //    string boarderDetails = "successfully enrolled as a library Member " + " on " + Formater.FormatDateddMMyyyy(result.EnrollmentDate)
                    //        + ".\n-" + institute.InstituteName;
                    //    await studentBLL.SendMessage(14, student, token, boarderDetails);
                    //}
                    response.ResponseObj = result;
                    response.Message = "Library Member Created Successfully With ID: " + result.LibraryMemberNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Library Member! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteLibraryMember(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryMember libraryMember = await libraryMemberRepository.GetAsync(id);
                    if (libraryMember != null && DataController.IsReturnable(libraryMember, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<LibraryMember>(libraryMember))
                        {
                            await libraryMemberRepository.DeleteAsync(libraryMember);
                            response.Message = "Library Member Deleted Successfully with id: " + libraryMember.LibraryMemberNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = libraryMember;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Library Member";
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
        public async Task<ResponseMessage> SearchLibraryMember(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    LibraryMember libraryMember = await libraryMemberRepository.GetAsync(id);
                    if (libraryMember != null && DataController.IsReturnable(libraryMember, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryMember;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<LibraryMember> libraryMembers = await DataController.GetDataList<LibraryMember>(token);
                    if (libraryMembers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = libraryMembers;
                    }
                    else
                    {
                        response.Message = "Not found any Library Member";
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
        public async Task<ResponseMessage> searchLibraryMemberForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<LibraryMember> libraryMembers, long count) = await TableDataProvider.GetTableData2<LibraryMember>(request.Content, token);
                List<LibraryMemberDetailsViewModel> libraryMemberDetailsViewModels = new List<LibraryMemberDetailsViewModel>();
                if (libraryMembers.Count > 0)
                {
                    foreach (LibraryMember libraryMember in libraryMembers)
                    {
                        LibraryMemberDetailsViewModel libraryMemberDetailsViewModel = new LibraryMemberDetailsViewModel
                        {
                            Id = libraryMember.Id,
                            LibraryMemberNo = libraryMember.LibraryMemberNo,
                            MemberName = libraryMember.MemberName,
                            MemberTypeName = Formater.GetEnumValueDescription<PersonType>(libraryMember.BoarderTypeId),
                            BoarderTypeId = libraryMember.BoarderTypeId,
                            EnrollmentDate = libraryMember.EnrollmentDate,
                            EnrollmentDateString = Formater.FormatDateddMMyyyy(libraryMember.EnrollmentDate),
                            InstituteId = libraryMember.InstituteId,
                            CampusId = libraryMember.CampusId,
                            Status = libraryMember.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(libraryMember.Status),
                            LibraryMemberId = libraryMember.LibraryMemberId,
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(libraryMember)
                        };
                        libraryMemberDetailsViewModels.Add(libraryMemberDetailsViewModel);
                    }
                    if (libraryMembers != null)
                    {
                        libraryMemberDetailsViewModels = libraryMemberDetailsViewModels.OrderBy(x => x.BoarderTypeId).ToList();
                    }
                }
                response.ResponseObj = new
                {
                    data = libraryMemberDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, LibraryMember>(request.Content, "Status", token),
                    memberTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, LibraryMember>(request.Content, "BoarderTypeId", token)
                };
            }
            catch (Exception e)
            {
                // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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
                    LibraryMember libraryMember = await libraryMemberRepository.GetAsync(id);

                    if (libraryMember != null)
                    {
                        LibraryMemberDetailsViewModel libraryMemberDetailsViewModel = new LibraryMemberDetailsViewModel();
                        if (libraryMember.BoarderTypeId == (byte)PersonType.Employee)
                        {
                            libraryMemberDetailsViewModel = await GetEmployeeDetails(libraryMember, libraryMember.LibraryMemberId, accessToken);
                        }
                        else
                        {
                            libraryMemberDetailsViewModel = await GetStudentDetails(libraryMember, libraryMember.LibraryMemberId, accessToken);
                        }
                        libraryMemberDetailsViewModel.EnrollmentDateString = Formater.FormatDateddMMyyyy(libraryMember.EnrollmentDate);
                        response.ResponseObj = libraryMemberDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Library Member";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<LibraryMemberDetailsViewModel> GetStudentDetails(LibraryMember libraryMember, long studentId,
            string accessToken)
        {
            StudentFullDetailsViewModel details = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(studentId.ToString(), "Student/searchDetails", accessToken);

            LibraryMemberDetailsViewModel libraryMemberDetailsViewModel = new LibraryMemberDetailsViewModel();
            libraryMemberDetailsViewModel.LibraryMemberId = (long)details.studentDetais.StudentId;
            libraryMemberDetailsViewModel.CampusId = details.studentDetais.CampusId;
            libraryMemberDetailsViewModel.CampusName = details.studentDetais.CampusName;
            libraryMemberDetailsViewModel.BoarderTypeId = (byte)PersonType.Student;
            libraryMemberDetailsViewModel.MemberName = details.studentDetais.StudentName;
            libraryMemberDetailsViewModel.FathersName = details.studentBasic.FatherName;
            libraryMemberDetailsViewModel.ClassName = details.studentDetais.ClassName;
            libraryMemberDetailsViewModel.Mobile = details.studentDetais.MobileNo;
            if (libraryMember != null)
            {
                libraryMemberDetailsViewModel.LibraryMemberNo = libraryMember.LibraryMemberNo;
                libraryMemberDetailsViewModel.MemberTypeName = Formater.GetEnumValueDescription<PersonType>(libraryMember.BoarderTypeId);
                libraryMemberDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(libraryMember.Status);
                libraryMemberDetailsViewModel.ActionHistory = await HistoryDetector.GetHistory(libraryMember.ActionHistory, accessToken);
            }
            StudentAddressDetailsViewModel studentAddressDetailsViewModel = new StudentAddressDetailsViewModel
            {
                PermanentDistrictName = details.studentAddress.PermanentDistrictName,
                PermanentPostCode = details.studentAddress.PermanentPostCode,
                PermanentPostOfficeName = details.studentAddress.PermanentPostOfficeName,
                PermanentUpazilaName = details.studentAddress.PermanentUpazilaName,
                PermanentRoadBlockSector = details.studentAddress.PermanentRoadBlockSector,
                PermanentVillageHouse = details.studentAddress.PermanentVillageHouse,
                PresentDistrictName = details.studentAddress.PresentDistrictName,
                PresentPostCode = details.studentAddress.PresentPostCode,
                PresentPostOfficeName = details.studentAddress.PresentPostOfficeName,
                PresentRoadBlockSector = details.studentAddress.PresentRoadBlockSector,
                PresentUpazilaName = details.studentAddress.PresentUpazilaName,
                PresentVillageHouse = details.studentAddress.PresentVillageHouse
            };
            libraryMemberDetailsViewModel.Address = $"{studentAddressDetailsViewModel.PresentDistrictName}, " +
                $"{studentAddressDetailsViewModel.PresentUpazilaName}, {studentAddressDetailsViewModel.PresentPostOfficeName} - " +
                $"{studentAddressDetailsViewModel.PresentPostCode} {studentAddressDetailsViewModel.PresentVillageHouse} - " +
                $"{studentAddressDetailsViewModel.PresentRoadBlockSector}";
            return libraryMemberDetailsViewModel;
        }
        public async Task<LibraryMemberDetailsViewModel> GetEmployeeDetails(LibraryMember libraryMember, long employeeId, string accessToken)
        {
            EmployeeFullDetailsViewModel details = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(employeeId.ToString(), "Employee/searchDetails", accessToken);

            LibraryMemberDetailsViewModel libraryMemberDetailsViewModel = new LibraryMemberDetailsViewModel();
            libraryMemberDetailsViewModel.LibraryMemberId = (long)details.Employee.Id;
            libraryMemberDetailsViewModel.CampusId = details.Employee.CampusId;
            libraryMemberDetailsViewModel.CampusName = details.Employee.CampusName;
            libraryMemberDetailsViewModel.BoarderTypeId = (byte)PersonType.Employee;
            libraryMemberDetailsViewModel.MemberName = details.Employee.EmployeeName;
            libraryMemberDetailsViewModel.FathersName = details.BasicInfo.FathersName;
            libraryMemberDetailsViewModel.DesignationName = details.Employee.DesignationName;
            libraryMemberDetailsViewModel.Mobile = details.Employee.MobileNo;
            if (libraryMember != null)
            {
                libraryMemberDetailsViewModel.LibraryMemberNo = libraryMember.LibraryMemberNo;
                libraryMemberDetailsViewModel.MemberTypeName = Formater.GetEnumValueDescription<PersonType>(libraryMember.BoarderTypeId);
                libraryMemberDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(libraryMember.Status);
                libraryMemberDetailsViewModel.ActionHistory = await HistoryDetector.GetHistory(libraryMember.ActionHistory, accessToken);
            }
            EmployeeAddressViewModel employeeAddressViewModel = new EmployeeAddressViewModel
            {
                PresentVillageHouse = details.Address.PresentVillageHouse,
                PresentRoadBlockSector = details.Address.PresentRoadBlockSector,
                PresentPostOffice = details.Address.PresentPostOffice,
                PresentPostCode = details.Address.PresentPostCode,
                PresentUpazila = details.Address.PresentUpazila,
                PresentDistrict = details.Address.PresentDistrict,
                PermanentVillageHouse = details.Address.PermanentVillageHouse,
                PermanentDistrict = details.Address.PermanentDistrict,
                PermanentRoadBlockSector = details.Address.PermanentRoadBlockSector,
                PermanentUpazila = details.Address.PermanentUpazila,
                PermanentPostCode = details.Address.PermanentPostCode,
                PermanentPostOffice = details.Address.PermanentPostOffice
            };
            libraryMemberDetailsViewModel.Address = $"{employeeAddressViewModel.PresentDistrict}, " +
                $"{employeeAddressViewModel.PresentUpazila}, {employeeAddressViewModel.PresentPostOffice} - " +
                $"{employeeAddressViewModel.PresentPostCode} {employeeAddressViewModel.PresentVillageHouse} - " +
                $"{employeeAddressViewModel.PresentRoadBlockSector}";
            return libraryMemberDetailsViewModel;
        }
    }
}
