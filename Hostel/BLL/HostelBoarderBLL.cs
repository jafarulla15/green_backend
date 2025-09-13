using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Hostel.Common;
using Newtonsoft.Json;

namespace Hostel.BLL
{
    public class HostelBoarderBLL
    {
        private readonly IRepository<HostelBoarder> hostelBoarderRepository;

        public HostelBoarderBLL(IRepository<HostelBoarder> hostelBoarderRepository)
        {
            this.hostelBoarderRepository = hostelBoarderRepository;
        }
        public async Task<ResponseMessage> CreateHostelBoarder(HostelBoarderViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HostelBoarder>
                    (await hostelBoarderRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HostelBoarder hostelBoarder = new HostelBoarder();
                hostelBoarder.Id = codeAndId.Id + 1;
                hostelBoarder.InstituteId = token.InstituteID;
                hostelBoarder.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                hostelBoarder.HostelBoarderNo = codeAndId.No;
                hostelBoarder.BoarderId = model.BoarderId;
                hostelBoarder.BoarderTypeId = model.BoarderTypeId;
                hostelBoarder.HostelId = model.HostelId;
                hostelBoarder.BoarderName = model.BoarderName;
                hostelBoarder.EnrollmentDate = model.EnrollmentDate;
                hostelBoarder.Status = (byte)Status.Active;
                (hostelBoarder, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HostelBoarder>("Create", hostelBoarder, token);
                HostelBoarder result = await hostelBoarderRepository.AddAsync(hostelBoarder);

                if (result != null)
                {
                    //------------Message API-----------

                    //Student student = await studentRepository.GetAsync(result.BoarderId);
                    //if (result.BoarderId == student.Id && result.BoarderTypeId == (byte)BoarderType.Student)
                    //{
                    //    Campus campus = await campusRepository.GetAsync(student.CampusId);
                    //    Institute institute = await instituteRepository.GetAsync(student.InstituteId);
                    //    string boarderDetails = "successfully enrolled as a hostel Boarder " + " on " + Formater.FormatDateddMMyyyy(result.EnrollmentDate)
                    //        + ".\n-" + institute.InstituteName;
                    //    await studentBLL.SendMessage(14, student, token, boarderDetails);
                    //}
                    response.ResponseObj = result;
                    response.Message = "Hostel Boarder Created Successfully With ID: " + result.HostelBoarderNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hostel Boarder! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHostelBoarder(HostelBoarderViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HostelBoarder hostelBoarder = await hostelBoarderRepository.GetAsync((long)model.Id);
                HostelBoarder oldHostelBoarder = HistoryDetector.CloneObject<HostelBoarder>(hostelBoarder);
                if (hostelBoarder != null)
                {
                    bool isChanges = false;
                    hostelBoarder.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    hostelBoarder.BoarderId = model.BoarderId;
                    hostelBoarder.BoarderTypeId = model.BoarderTypeId;
                    hostelBoarder.EnrollmentDate = model.EnrollmentDate;
                    hostelBoarder.HostelId = model.HostelId;
                    hostelBoarder.BoarderName = model.BoarderName;

                    hostelBoarder = HistoryDetector.ObjectChangeDetector<HostelBoarder>
                        (oldHostelBoarder, hostelBoarder, token, out isChanges);
                    if (isChanges)
                    {
                        HostelBoarder result = await hostelBoarderRepository.UpdateAsync(hostelBoarder);

                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Hostel Boarder updated Successfully With ID: " + result.HostelBoarderNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.HostelBoarderNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Hostel Boarder! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHostelBoarder(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelBoarder hostelBoarder = await hostelBoarderRepository.GetAsync(id);
                    if (hostelBoarder != null && DataController.IsReturnable(hostelBoarder, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HostelBoarder>(hostelBoarder, "BoarderId"))
                        {
                            await hostelBoarderRepository.DeleteAsync(hostelBoarder);
                            response.Message = "Hostel Boarder Deleted Successfuly with id: " + hostelBoarder.HostelBoarderNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hostelBoarder;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hostel Boarder";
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
        public async Task<ResponseMessage> searchHostelBoarderForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<HostelBoarder> hostelBoarders, long count) = await TableDataProvider.GetTableData2<HostelBoarder>(request.Content, token);
                List<HostelBoarderDetailsViewModel> hostelBoarderDetailsViewModels = new List<HostelBoarderDetailsViewModel>();

                if (hostelBoarders.Count > 0)
                {
                    foreach (HostelBoarder hostelBoarder in hostelBoarders)
                    {
                        HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel
                        {
                            Id = hostelBoarder.Id,
                            HostelBoarderNo = hostelBoarder.HostelBoarderNo,
                            BoarderName = hostelBoarder.BoarderName,
                            BoarderTypeName = Formater.GetEnumValueDescription<PersonType>(hostelBoarder.BoarderTypeId),
                            BoarderTypeId = hostelBoarder.BoarderTypeId,
                            EnrollmentDate = hostelBoarder.EnrollmentDate,
                            EnrollmentDateString = Formater.FormatDateddMMyyyy(hostelBoarder.EnrollmentDate),
                            InstituteId = hostelBoarder.InstituteId,
                            CampusId = hostelBoarder.CampusId,
                            Status = hostelBoarder.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(hostelBoarder.Status),
                            BoarderId = hostelBoarder.BoarderId,
                            //IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(hostelBoarder, "BoarderId")
                        };
                        hostelBoarderDetailsViewModels.Add(hostelBoarderDetailsViewModel);
                    }
                    if (hostelBoarders != null)
                    {
                        hostelBoarderDetailsViewModels = hostelBoarderDetailsViewModels.OrderBy(x => x.BoarderTypeId).ToList();
                    }
                }
                response.ResponseObj = new
                {
                    data = hostelBoarderDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HostelBoarder>(request.Content, "Status", token),
                    boarderTypeOptions = TableDataProvider.GetAllStatusWithValue<PersonType, HostelBoarder>(request.Content, "BoarderTypeId", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBoarderBySearchKey(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                string key = request.Content.ToLower();
                var studentKeysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "StudentName", No = "HostelBoarderNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, studentKeysModel);
                List<HostelBoarder> hostelBoarders = new List<HostelBoarder>();
                if (decision != null)
                {
                    List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                    hostelBoarders = await DataController.GetActiveDataListAsync<HostelBoarder>(token);
                    if (decision == "HostelBoarderNo")
                    {
                        hostelBoarders = hostelBoarders.Where(e => e[decision].ToString().ToLower().Contains(key)).ToList();
                        if (hostelBoarders.Count > 0)
                        {
                            students = students.FindAll(x => hostelBoarders
                                .Where(y => y.BoarderTypeId == (byte)PersonType.Student).Select(x2 => x2.BoarderId).Contains(x.Id));
                            employees = employees.FindAll(x => hostelBoarders
                                .Where(y => y.BoarderTypeId == (byte)PersonType.Employee).Select(x2 => x2.BoarderId).Contains(x.Id));
                        }
                    }
                    else
                    {
                        students.AddRange(students.FindAll(e => hostelBoarders
                                .Where(y => y.BoarderTypeId == (byte)PersonType.Student).Select(x2 => x2.BoarderId).Contains(e.Id)
                                && e[decision].ToString().ToLower().Contains(key)));
                        employees.AddRange(employees.FindAll(e => hostelBoarders
                                .Where(y => y.BoarderTypeId == (byte)PersonType.Employee).Select(x2 => x2.BoarderId).Contains(e.Id)
                                && e[decision == "StudentName" ? "EmployeeName" : decision]
                            .ToString().ToLower().Contains(key)));
                    }
                    List<HostelBoarderDetailsViewModel> hostelBoarderDetailsViewModels = new List<HostelBoarderDetailsViewModel>();
                    List<Campus> campuses = await ApiHelper.ApiPostAsync<List<Campus>>("0", "Campus/search", accessToken);
                    foreach (var student in students)
                    {
                        HostelBoarder hostelBoarder = hostelBoarders.FirstOrDefault(x => x.BoarderId == student.Id
                            && x.BoarderTypeId == (byte)PersonType.Student);
                        HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel
                        {
                            Id = hostelBoarder.Id,
                            CampusId = student.CampusId,
                            CampusName = student.CampusId > 0 ? campuses.Find(x => x.Id == student.CampusId).CampusName : null,
                            BoarderName = student.StudentName,
                            Mobile = student.MobileNo,
                            HostelBoarderNo = hostelBoarder.HostelBoarderNo
                        };
                        hostelBoarderDetailsViewModels.Add(hostelBoarderDetailsViewModel);
                    }
                    foreach (var employee in employees)
                    {
                        HostelBoarder hostelBoarder = hostelBoarders.FirstOrDefault(x => x.BoarderId == employee.Id
                            && x.BoarderTypeId == (byte)PersonType.Employee);
                        HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel
                        {
                            Id = hostelBoarder.Id,
                            CampusId = employee.CampusId,
                            BoarderName = employee.EmployeeName,
                            CampusName = employee.CampusId > 0 ? campuses.Find(x => x.Id == employee.CampusId).CampusName : null,
                            Mobile = employee.MobileNo,
                            HostelBoarderNo = hostelBoarder.HostelBoarderNo
                        };
                        hostelBoarderDetailsViewModels.Add(hostelBoarderDetailsViewModel);
                    }
                    response.ResponseObj = new { hostelBoarders = hostelBoarderDetailsViewModels };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchHostelBoarder(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelBoarder hostelBoarder = await hostelBoarderRepository.GetAsync(id);
                    if (hostelBoarder != null && DataController.IsReturnable(hostelBoarder, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostelBoarder;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HostelBoarder> hostelBoarders = await DataController.GetDataList<HostelBoarder>(token);
                    if (hostelBoarders.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostelBoarders;
                    }
                    else
                    {
                        response.Message = "Not found any Hostel Boarder";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    HostelBoarder hostelBoarder = await hostelBoarderRepository.GetAsync(id);

                    if (hostelBoarder != null)
                    {
                        HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel();
                        if (hostelBoarder.BoarderTypeId == (byte)PersonType.Employee)
                        {
                            hostelBoarderDetailsViewModel = await GetEmployeeDetails(hostelBoarder, hostelBoarder.BoarderId, accessToken);
                        }
                        else
                        {
                            hostelBoarderDetailsViewModel = await GetStudentDetails(hostelBoarder, hostelBoarder.BoarderId, accessToken);
                        }
                        hostelBoarderDetailsViewModel.EnrollmentDateString = Formater.FormatDateddMMyyyy(hostelBoarder.EnrollmentDate);
                        hostelBoarderDetailsViewModel.ActionHistory = await HistoryDetector.GetHistory(hostelBoarder.ActionHistory, accessToken);
                        response.ResponseObj = hostelBoarderDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hostel Boarder";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchHostelBoarderAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<HostelName> hostels = await DataController.GetActiveDataListAsync<HostelName>(token);
                List<HostelBoarder> hostelBoarders = await DataController.GetActiveDataListAsync<HostelBoarder>(token);


                response.ResponseObj = new { hostels, hostelBoarders };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<HostelBoarderDetailsViewModel> GetStudentDetails(HostelBoarder hostelBoarder, long studentId, string accessToken)
        {
            StudentFullDetailsViewModel details = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(studentId.ToString(), "Student/searchDetails", accessToken);

            HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel();
            hostelBoarderDetailsViewModel.BoarderId = (long)details.studentDetais.StudentId;
            hostelBoarderDetailsViewModel.CampusId = details.studentDetais.CampusId;
            hostelBoarderDetailsViewModel.CampusName = details.studentDetais.CampusName;
            hostelBoarderDetailsViewModel.BoarderTypeId = (byte)PersonType.Student;
            hostelBoarderDetailsViewModel.BoarderName = details.studentDetais.StudentName;
            hostelBoarderDetailsViewModel.FathersName = details.studentBasic.FatherName;
            hostelBoarderDetailsViewModel.ClassName = details.studentDetais.ClassName;
            hostelBoarderDetailsViewModel.Mobile = details.studentDetais.MobileNo;
            if (hostelBoarder != null)
            {
                hostelBoarderDetailsViewModel.HostelBoarderNo = hostelBoarder.HostelBoarderNo;
                hostelBoarderDetailsViewModel.BoarderTypeName = Formater.GetEnumValueDescription<PersonType>(hostelBoarder.BoarderTypeId);
                hostelBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(hostelBoarder.Status);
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
            hostelBoarderDetailsViewModel.Address = $"{studentAddressDetailsViewModel.PresentDistrictName}, " +
                $"{studentAddressDetailsViewModel.PresentUpazilaName}, {studentAddressDetailsViewModel.PresentPostOfficeName} - " +
                $"{studentAddressDetailsViewModel.PresentPostCode} {studentAddressDetailsViewModel.PresentVillageHouse} - " +
                $"{studentAddressDetailsViewModel.PresentRoadBlockSector}";
            return hostelBoarderDetailsViewModel;
        }
        public async Task<HostelBoarderDetailsViewModel> GetEmployeeDetails(HostelBoarder hostelBoarder, long employeeId, string accessToken)
        {
            EmployeeFullDetailsViewModel details = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(employeeId.ToString(), "Employee/searchDetails", accessToken);

            HostelBoarderDetailsViewModel hostelBoarderDetailsViewModel = new HostelBoarderDetailsViewModel();
            hostelBoarderDetailsViewModel.BoarderId = (long)details.Employee.Id;
            hostelBoarderDetailsViewModel.CampusId = details.Employee.CampusId;
            hostelBoarderDetailsViewModel.CampusName = details.Employee.CampusName;
            hostelBoarderDetailsViewModel.BoarderTypeId = (byte)PersonType.Employee;
            hostelBoarderDetailsViewModel.BoarderName = details.Employee.EmployeeName;
            hostelBoarderDetailsViewModel.FathersName = details.BasicInfo.FathersName;
            hostelBoarderDetailsViewModel.DesignationName = details.Employee.DesignationName;
            hostelBoarderDetailsViewModel.Mobile = details.Employee.MobileNo;
            if (hostelBoarder != null)
            {
                hostelBoarderDetailsViewModel.HostelBoarderNo = hostelBoarder.HostelBoarderNo;
                hostelBoarderDetailsViewModel.BoarderTypeName = Formater.GetEnumValueDescription<PersonType>(hostelBoarder.BoarderTypeId);
                hostelBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(hostelBoarder.Status);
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
            hostelBoarderDetailsViewModel.Address = $"{employeeAddressViewModel.PresentDistrict}, " +
                $"{employeeAddressViewModel.PresentUpazila}, {employeeAddressViewModel.PresentPostOffice} - " +
                $"{employeeAddressViewModel.PresentPostCode} {employeeAddressViewModel.PresentVillageHouse} - " +
                $"{employeeAddressViewModel.PresentRoadBlockSector}";
            return hostelBoarderDetailsViewModel;
        }
    }
}
