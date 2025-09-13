using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Dining.Common;
using Newtonsoft.Json;

namespace Dining.BLL
{
    public class DiningBoarderBLL
    {
        private readonly IRepository<DiningBoarder> diningBoarderRepository;
        private readonly DiningBillCollectionBLL diningBillCollectionBLL;
        AddressFormater addressFormater = new AddressFormater();
        public DiningBoarderBLL(IRepository<DiningBoarder> diningBoarderRepository,
            DiningBillCollectionBLL diningBillCollectionBLL)
        {
            this.diningBoarderRepository = diningBoarderRepository;
            this.diningBillCollectionBLL = diningBillCollectionBLL;
        }
        public async Task<ResponseMessage> CreateDiningBoarder(DiningBoarderViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningBoarder>
                    (await diningBoarderRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                DiningBoarder diningBoarder = new DiningBoarder();
                diningBoarder.Id = codeAndId.Id + 1;
                diningBoarder.InstituteId = token.InstituteID;
                diningBoarder.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                diningBoarder.DiningBoarderNo = codeAndId.No;
                diningBoarder.PersonId = model.PersonId;
                diningBoarder.BoarderName = model.BoarderName;
                diningBoarder.PersonTypeId = model.PersonTypeId;
                diningBoarder.EnrollmentDate = AppHelper.GetDateWithTimeSpan(model.EnrollmentDate);
                diningBoarder.Status = (byte)Status.Active;
                (diningBoarder, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningBoarder>("Create", diningBoarder, token);
                DiningBoarder result = await diningBoarderRepository.AddAsync(diningBoarder);
                if (result != null)
                {
                    string boarderDetails = String.Empty;
                    IDictionary<string, string> messages = new Dictionary<string, string>();
                    if (result.PersonTypeId == (byte)PersonType.Student)
                    {
                        Student student = await ApiHelper.ApiPostAsync<Student>(result.PersonId.ToString(), "Student/search", accessToken);
                        boarderDetails = "successfully enrolled as a dining boarder " + " on " + Formater.FormatDateddMMyyyy(result.EnrollmentDate)
                            + ".\n-" + token.InstituteName;
                        await MessengerHelper.RequestToSendSMS<Student>(14, student, messages, (byte)MessageSendTo.Student, accessToken);
                        //-----------------await studentBLL.SendMessage(14, student, token, boarderDetails);
                    }
                    else if (result.PersonTypeId == (byte)PersonType.Employee)
                    {
                        Employee employee = await ApiHelper.ApiPostAsync<Employee>(diningBoarder.PersonId.ToString(), "Employee/search", accessToken);

                        boarderDetails = "Dear " + employee.EmployeeName + ",\n" + "You have successfully enrolled as a dining boarder on " + Formater.FormatDateddMMyyyy(result.EnrollmentDate)
                            + ".\n-" + token.InstituteName + "\nThank you";
                        messages.Add("MobileNo", boarderDetails);
                        await MessengerHelper.RequestToSendSMS<Employee>(14, employee, messages, (byte)MessageSendTo.Employee, accessToken);
                        //await MessengerHelper.SendMobileMessage<Employee>(14, token, messages, employee);
                    }
                    else
                    {
                        NonEmployee nonEmployee = await ApiHelper.ApiPostAsync<NonEmployee>(result.PersonId.ToString(), "NonEmployee/search", accessToken);
                        boarderDetails = "Dear " + nonEmployee.Name + ",\n" + "You have successfully enrolled as a dining boarder on " + Formater.FormatDateddMMyyyy(result.EnrollmentDate)
                            + ".\n-" + token.InstituteName + "\nThank you";
                        messages.Add("MobileNo", boarderDetails);
                        await MessengerHelper.RequestToSendSMS<NonEmployee>(14, nonEmployee, messages, (byte)MessageSendTo.ExternalDiningBoarder, accessToken);
                        // await MessengerHelper.SendMobileMessage<DiningBoarderExternal>(14, token, messages, boarderExternal);
                    }
                    response.ResponseObj = result;
                    response.Message = "Dining Boarder Created Successfully With ID: " + result.DiningBoarderNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Boarder! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningBoarder(DiningBoarderViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync((long)model.Id);
                DiningBoarder oldDiningBoarder = HistoryDetector.CloneObject<DiningBoarder>(diningBoarder);
                if (diningBoarder != null)
                {
                    bool isChanges = false;
                    diningBoarder.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    diningBoarder.PersonId = model.PersonId;
                    diningBoarder.PersonTypeId = model.PersonTypeId;
                    diningBoarder.EnrollmentDate = model.EnrollmentDate;
                    diningBoarder.BoarderName = model.BoarderName;

                    diningBoarder = HistoryDetector.ObjectChangeDetector<DiningBoarder>
                        (oldDiningBoarder, diningBoarder, token, out isChanges);
                    if (isChanges)
                    {
                        DiningBoarder result = await diningBoarderRepository.UpdateAsync(diningBoarder);
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            response.Message = "Dining Boarder updated Successfully With ID: " + result.DiningBoarderNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.DiningBoarderNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Boarder! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningBoarder(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(id);
                    if (diningBoarder != null && DataController.IsReturnable(diningBoarder, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<DiningBoarder>(diningBoarder, "BoarderId"))
                        {
                            await diningBoarderRepository.DeleteAsync(diningBoarder);
                            response.Message = "Dining Boarder Deleted Successfuly with id: " + diningBoarder.DiningBoarderNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = diningBoarder;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Dining Boarder";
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
        public async Task<ResponseMessage> searchDiningBoarderForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<DiningBoarder> diningBoarders, long count) = await TableDataProvider.GetTableData2<DiningBoarder>(request.Content, token);
                List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();

                if (diningBoarders.Count > 0)
                {
                    foreach (DiningBoarder diningBoarder in diningBoarders)
                    {
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                        {
                            Id = diningBoarder.Id,
                            DiningBoarderNo = diningBoarder.DiningBoarderNo,
                            BoarderName = diningBoarder.BoarderName,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId),
                            PersonTypeId = diningBoarder.PersonTypeId,
                            EnrollmentDate = diningBoarder.EnrollmentDate,
                            EnrollmentDateString = Formater.FormatDateddMMyyyy(diningBoarder.EnrollmentDate),
                            InstituteId = diningBoarder.InstituteId,
                            CampusId = diningBoarder.CampusId,
                            Status = diningBoarder.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(diningBoarder.Status),
                            PersonId = diningBoarder.PersonId,
                            //IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(diningBoarder, "BoarderId")
                        };
                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                    }
                    if (diningBoarders != null)
                    {
                        diningBoarderDetailsViewModels = diningBoarderDetailsViewModels.OrderBy(x => x.PersonTypeId).ToList();
                    }
                }
                response.ResponseObj = new
                {
                    data = diningBoarderDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, DiningBoarder>(request.Content, "Status", token),
                    personTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, DiningBoarder>(request.Content, "PersonTypeId", token)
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
                string key = JsonConvert.DeserializeObject<string>(request.Content).ToLower();
                var studentKeysModel = new SearchKeyViewModel() { Mobile = "MobileNo", Name = "StudentName", No = "DiningBoarderNo" };
                string decision = SearchDecisionMaker.MakeDecision(key, studentKeysModel);
                List<DiningBoarder> diningBoarders = new List<DiningBoarder>();
                List<NonEmployee> diningBoarderExternals = new List<NonEmployee>();

                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                List<NonEmployee> externals = await ApiHelper.ApiPostAsync<List<NonEmployee>>("0", "NonEmployee/search", accessToken);

                if (decision != null)
                {
                    diningBoarders = await DataController.GetDataList<DiningBoarder>(token);
                    if (decision == "DiningBoarderNo")
                    {
                        diningBoarders = diningBoarders.Where(e => e[decision].ToString().ToLower().Contains(key)).ToList();
                        if (diningBoarders.Count > 0)
                        {
                            students = students.FindAll(x => diningBoarders
                                .FindAll(y => y.PersonTypeId == (byte)PersonType.Student).Select(x2 => x2.PersonId).Contains(x.Id));
                            employees = employees.FindAll(x => diningBoarders
                                .FindAll(y => y.PersonTypeId == (byte)PersonType.Employee).Select(x2 => x2.PersonId).Contains(x.Id));
                            diningBoarderExternals = externals.FindAll(x => diningBoarders
                                .Where(y => y.PersonTypeId == (byte)PersonType.NonEmployee).Select(x2 => x2.PersonId).Contains(x.Id));
                        }
                    }
                    else
                    {
                        students = students.FindAll(e => diningBoarders
                                .FindAll(y => y.PersonTypeId == (byte)PersonType.Student).Select(x2 => x2.PersonId).Contains(e.Id)
                                && e[decision].ToString().ToLower().Contains(key));
                        employees = employees.FindAll(e => diningBoarders
                                .FindAll(y => y.PersonTypeId == (byte)PersonType.Employee).Select(x2 => x2.PersonId).Contains(e.Id)
                                && e[decision == "StudentName" ? "EmployeeName" : decision].ToString().ToLower().Contains(key));
                        diningBoarderExternals = externals.FindAll(e => diningBoarders
                                .Where(y => y.PersonTypeId == (byte)PersonType.NonEmployee).Select(x2 => x2.PersonId).Contains(e.Id)
                                && e[decision == "StudentName" ? "Name" : decision].ToString().ToLower().Contains(key));
                    }

                    List<CampusesDetailsViewModel> campuses = await ApiHelper.ApiPostAsync<List<CampusesDetailsViewModel>>("0", "Campuses/search", accessToken);

                    List<DiningBoarderDetailsViewModel> diningBoarderDetailsViewModels = new List<DiningBoarderDetailsViewModel>();
                    foreach (var student in students)
                    {
                        DiningBoarder diningBoarder = diningBoarders.FirstOrDefault(x => x.PersonId == student.Id
                            && x.PersonTypeId == (byte)PersonType.Student);
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                        {
                            Id = diningBoarder.Id,
                            InstituteId = student.InstituteId,
                            CampusId = student.CampusId,
                            CampusName = student.CampusId > 0 ? campuses.Find(x => x.Id == student.CampusId).CampusName : null,
                            BoarderName = student.StudentName,
                            Mobile = student.MobileNo,
                            DiningBoarderNo = diningBoarder.DiningBoarderNo,
                            FathersName = student.ObjBasicInfo.FatherName
                        };
                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                    }
                    List<EmployeeBasicInfo> employeeBasicInfos = await ApiHelper.ApiPostAsync<List<EmployeeBasicInfo>>("0", "EmployeeBasicInfo/search", accessToken);
                    foreach (var employee in employees)
                    {
                        DiningBoarder diningBoarder = diningBoarders.FirstOrDefault(x => x.PersonId == employee.Id
                            && x.PersonTypeId == (byte)PersonType.Employee);
                        EmployeeBasicInfo employeeBasicInfo = employeeBasicInfos.Find(x => x.EmployeeId == employee.Id);
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                        {
                            Id = diningBoarder.Id,
                            InstituteId = employee.InstituteId,
                            CampusId = employee.CampusId,
                            BoarderName = employee.EmployeeName,
                            CampusName = employee.CampusId > 0 ? campuses.Find(x => x.Id == employee.CampusId).CampusName : null,
                            Mobile = employee.MobileNo,
                            DiningBoarderNo = diningBoarder.DiningBoarderNo,
                            FathersName = employeeBasicInfo.FathersName
                        };
                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                    }
                    foreach (var diningBoarderExternal in diningBoarderExternals)
                    {
                        DiningBoarder diningBoarder = diningBoarders.FirstOrDefault(x => x.PersonId == diningBoarderExternal.Id
                            && x.PersonTypeId == (byte)PersonType.NonEmployee);
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
                        {
                            Id = diningBoarder.Id,
                            InstituteId = diningBoarderExternal.InstituteId,
                            CampusId = diningBoarderExternal.CampusId,
                            BoarderName = diningBoarderExternal.Name,
                            Mobile = diningBoarderExternal.MobileNo,
                            DiningBoarderNo = diningBoarder.DiningBoarderNo,
                            FathersName = diningBoarderExternal.FathersName
                        };
                        diningBoarderDetailsViewModels.Add(diningBoarderDetailsViewModel);
                    }
                    response.ResponseObj = diningBoarderDetailsViewModels;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningBoarder(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //-----Update Dining Boarder Name as per respective table data;
                //List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                //List<DiningBoarder> diningBoarders = await diningBoarderRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.PersonTypeId == (byte)PersonType.Student);
                //List<DiningBoarder> lst = new List<DiningBoarder>();
                //foreach (var item in diningBoarders)
                //{
                //    item.BoarderName = employees.Find(x => x.Id == item.PersonId).StudentName;
                //    lst.Add(item);
                //}
                //await diningBoarderRepository.UpdateRangeAsync(lst);
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(id);
                    if (diningBoarder != null && DataController.IsReturnable(diningBoarder, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBoarder;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningBoarder> diningBoarders = await DataController.GetDataList<DiningBoarder>(token);
                    if (diningBoarders.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBoarders;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Boarder";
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
                    DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(id);

                    if (diningBoarder != null)
                    {
                        DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
                        if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                        {
                            diningBoarderDetailsViewModel = await GetEmployeeDetails((long)diningBoarder.PersonId, diningBoarder, accessToken);
                        }
                        else if (diningBoarder.PersonTypeId == (byte)PersonType.NonEmployee)
                        {
                            NonEmployee nonEmployee = await ApiHelper.ApiPostAsync<NonEmployee>(diningBoarder.PersonId.ToString(), "NonEmployee/search", accessToken);
                            diningBoarderDetailsViewModel = await GetExternalBoarderDetails(nonEmployee, diningBoarder, accessToken);
                        }
                        else if (diningBoarder.PersonTypeId == (byte)PersonType.Guardian)
                        {
                            StudentGurdian studentGurdian = await ApiHelper.ApiPostAsync<StudentGurdian>(diningBoarder.PersonId.ToString(), "EducationCommonOperation/searchStudentGuardian", accessToken);
                            diningBoarderDetailsViewModel = await GetGuardianBoarderDetails(studentGurdian, diningBoarder, accessToken);
                        }
                        else
                        {
                            diningBoarderDetailsViewModel = await GetStudentDetails((long)diningBoarder.PersonId, diningBoarder, accessToken);
                        }
                        diningBoarderDetailsViewModel.EnrollmentDateString = Formater.FormatDateddMMyyyy(diningBoarder.EnrollmentDate);
                        diningBoarderDetailsViewModel.ActionHistory = await HistoryDetector.GetHistory(diningBoarder.ActionHistory, accessToken);
                        response.ResponseObj = diningBoarderDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Boarder";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningBoarderAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var data = new { searchKey = "", boarderTypeId = 0 };
                dynamic selializeData = JsonConvert.DeserializeObject(requestMessage.Content, data.GetType());
                string searchId = selializeData.searchKey;
                byte boarderType = (byte)selializeData.boarderTypeId;
                bool isExists = true;
                string content = JsonConvert.SerializeObject(searchId);
                DiningBoarderAddViewModel diningBoarderAddViewModel = new DiningBoarderAddViewModel();
                if (boarderType == (byte)PersonType.Student)
                {
                    List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>(content, "Student/searchBySearchKey", accessToken);

                    Student student = students.Find(x => x.StudentNo == searchId && x.Status == (byte)StudentStatus.Student);
                    if (student != null && DataController.IsReturnable(student, token))
                    {
                        if (isExists = await CheckIfAlreadyAdded(student.Id, boarderType, token))
                        {
                            diningBoarderAddViewModel.DiningBoarderDetails = await GetStudentDetails(student.Id, null, accessToken);
                        }
                    }
                }
                else
                {
                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>(content, "Employee/searchBySearchKey", accessToken);

                    Employee employee = employees.Find(x => x.EmployeeNo == searchId && x.Status == (byte)EmployeeStatus.Approved);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        if (isExists = await CheckIfAlreadyAdded(employee.Id, boarderType, token))
                        {
                            diningBoarderAddViewModel.DiningBoarderDetails = await GetEmployeeDetails(employee.Id, null, accessToken);
                        }
                    }
                }
                if (diningBoarderAddViewModel.DiningBoarderDetails != null && isExists)
                {
                    response.ResponseObj = diningBoarderAddViewModel;
                }
                else if (diningBoarderAddViewModel.DiningBoarderDetails == null && !isExists)
                {
                    response.Message = "This" + (boarderType == (byte)PersonType.Student ? " student" : " employee") + " has already been added as dining boarder";
                }
                else
                {
                    response.Message = "Not found or may not approved any" + (boarderType == (byte)PersonType.Student ? " student" : " employee") + " with id " + searchId;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        private async Task<bool> CheckIfAlreadyAdded(long diningBoarderId, byte boarderType, UserAuthorization token)
        {
            DiningBoarder diningBoarder = await diningBoarderRepository.FilterOneAsync
                    (x => x.PersonId == diningBoarderId
                    && x.PersonTypeId == boarderType && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
            return diningBoarder == null;
        }
        public async Task<DiningBoarderDetailsViewModel> GetStudentDetails(long studentId, DiningBoarder diningBoarder, string accessToken)
        {
            StudentFullDetailsViewModel studentFullDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(studentId.ToString(), "Student/searchDetails", accessToken);

            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
            if (studentFullDetails != null)
            {
                diningBoarderDetailsViewModel.PersonId = studentFullDetails.studentDetais.StudentId;
                diningBoarderDetailsViewModel.CampusId = studentFullDetails.studentDetais.CampusId;
                diningBoarderDetailsViewModel.CampusName = studentFullDetails.studentDetais.CampusName;
                diningBoarderDetailsViewModel.PersonTypeId = (byte)PersonType.Student;
                diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);
                diningBoarderDetailsViewModel.BoarderName = studentFullDetails.studentDetais.StudentName;
                diningBoarderDetailsViewModel.FathersName = studentFullDetails.studentBasic.FatherName;
                diningBoarderDetailsViewModel.ClassName = studentFullDetails.studentDetais.ClassName;
                diningBoarderDetailsViewModel.Mobile = studentFullDetails.studentDetais.MobileNo;

                StudentAddressDetailsViewModel studentAddressDetailsViewModel = new StudentAddressDetailsViewModel
                {
                    PermanentDistrictName = studentFullDetails.studentAddress.PermanentDistrictName,
                    PermanentPostCode = studentFullDetails.studentAddress.PermanentPostCode,
                    PermanentPostOfficeName = studentFullDetails.studentAddress.PermanentPostOfficeName,
                    PermanentUpazilaName = studentFullDetails.studentAddress.PermanentUpazilaName,
                    PermanentRoadBlockSector = studentFullDetails.studentAddress.PermanentRoadBlockSector,
                    PermanentVillageHouse = studentFullDetails.studentAddress.PermanentVillageHouse,
                    PresentDistrictName = studentFullDetails.studentAddress.PresentDistrictName,
                    PresentPostCode = studentFullDetails.studentAddress.PresentPostCode,
                    PresentPostOfficeName = studentFullDetails.studentAddress.PresentPostOfficeName,
                    PresentRoadBlockSector = studentFullDetails.studentAddress.PresentRoadBlockSector,
                    PresentUpazilaName = studentFullDetails.studentAddress.PresentUpazilaName,
                    PresentVillageHouse = studentFullDetails.studentAddress.PresentVillageHouse
                };
                diningBoarderDetailsViewModel.Address = $"{studentAddressDetailsViewModel.PresentDistrictName}, " +
                    $"{studentAddressDetailsViewModel.PresentUpazilaName}, {studentAddressDetailsViewModel.PresentPostOfficeName} - " +
                    $"{studentAddressDetailsViewModel.PresentPostCode} {studentAddressDetailsViewModel.PresentVillageHouse} - " +
                    $"{studentAddressDetailsViewModel.PresentRoadBlockSector}";
            }
            if (diningBoarder != null)
            {
                UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(diningBoarder.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);
                diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                diningBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(diningBoarder.Status);
                diningBoarderDetailsViewModel.CreatedByName = user.FullName;
                diningBoarderDetailsViewModel.CreatedDateString = Formater.FormatDateddMMyyyy(diningBoarder.ObjActionHistory.CreatedDate);
            }
            return diningBoarderDetailsViewModel;
        }
        public async Task<DiningBoarderDetailsViewModel> GetEmployeeDetails(long employeeId, DiningBoarder diningBoarder, string accessToken)
        {
            EmployeeFullDetailsViewModel employeeFullDetails = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(employeeId.ToString(), "Employee/searchDetails", accessToken);

            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
            diningBoarderDetailsViewModel.PersonId = employeeFullDetails.Employee.Id;
            diningBoarderDetailsViewModel.CampusId = employeeFullDetails.Employee.CampusId;
            diningBoarderDetailsViewModel.CampusName = employeeFullDetails.Employee.CampusName;
            diningBoarderDetailsViewModel.PersonTypeId = (byte)PersonType.Employee;
            diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);
            diningBoarderDetailsViewModel.BoarderName = employeeFullDetails.Employee.EmployeeName;
            diningBoarderDetailsViewModel.FathersName = employeeFullDetails.BasicInfo.FathersName;
            diningBoarderDetailsViewModel.DesignationName = employeeFullDetails.Employee.DesignationName;
            diningBoarderDetailsViewModel.Mobile = employeeFullDetails.Employee.MobileNo;
            if (diningBoarder != null)
            {
                UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(diningBoarder.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);
                diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                diningBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(diningBoarder.Status);
                diningBoarderDetailsViewModel.CreatedByName = user.FullName;
                diningBoarderDetailsViewModel.CreatedDateString = Formater.FormatDateddMMyyyy(diningBoarder.ObjActionHistory.CreatedDate);
            }
            EmployeeAddressViewModel employeeAddressViewModel = new EmployeeAddressViewModel
            {
                PresentVillageHouse = employeeFullDetails.Address.PresentVillageHouse,
                PresentRoadBlockSector = employeeFullDetails.Address.PresentRoadBlockSector,
                PresentPostOffice = employeeFullDetails.Address.PresentPostOffice,
                PresentPostCode = employeeFullDetails.Address.PresentPostCode,
                PresentUpazila = employeeFullDetails.Address.PresentUpazila,
                PresentDistrict = employeeFullDetails.Address.PresentDistrict,
                PermanentVillageHouse = employeeFullDetails.Address.PermanentVillageHouse,
                PermanentDistrict = employeeFullDetails.Address.PermanentDistrict,
                PermanentRoadBlockSector = employeeFullDetails.Address.PermanentRoadBlockSector,
                PermanentUpazila = employeeFullDetails.Address.PermanentUpazila,
                PermanentPostCode = employeeFullDetails.Address.PermanentPostCode,
                PermanentPostOffice = employeeFullDetails.Address.PermanentPostOffice
            };
            diningBoarderDetailsViewModel.Address = $"{employeeAddressViewModel.PresentDistrict}, " +
                $"{employeeAddressViewModel.PresentUpazila}, {employeeAddressViewModel.PresentPostOffice} - " +
                $"{employeeAddressViewModel.PresentPostCode} {employeeAddressViewModel.PresentVillageHouse} - " +
                $"{employeeAddressViewModel.PresentRoadBlockSector}";
            return diningBoarderDetailsViewModel;
        }
        public async Task<DiningBoarderDetailsViewModel> GetExternalBoarderDetails(NonEmployee nonEmployee, DiningBoarder diningBoarder, string accessToken)
        {
            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
            diningBoarderDetailsViewModel.PersonId = nonEmployee.Id;
            diningBoarderDetailsViewModel.PersonTypeId = (byte)PersonType.NonEmployee;
            diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);
            diningBoarderDetailsViewModel.BoarderName = nonEmployee.Name;
            diningBoarderDetailsViewModel.FathersName = nonEmployee.FathersName;
            diningBoarderDetailsViewModel.Mobile = nonEmployee.MobileNo;
            if (diningBoarder != null)
            {
                UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(diningBoarder.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);

                diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                diningBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(diningBoarder.Status);
                diningBoarderDetailsViewModel.CreatedByName = user.FullName;
                diningBoarderDetailsViewModel.CreatedDateString = Formater.FormatDateddMMyyyy(diningBoarder.ObjActionHistory.CreatedDate);
            }
            AddressViewModel address = new AddressViewModel
            {
                District = nonEmployee.PresentDistrict.ToString(),
                Upazila = nonEmployee.PresentUpazila,
                PostCode = nonEmployee.PresentPostCode,
                PostOffice = nonEmployee.PresentPostOffice,
                RoadBlockSector = nonEmployee.PresentRoadBlockSector,
                VillageHouse = nonEmployee.PresentVillageHouse
            };
            diningBoarderDetailsViewModel.Address = await addressFormater.FormatAddress(address, accessToken);
            return diningBoarderDetailsViewModel;
        }
        public async Task<DiningBoarderDetailsViewModel> GetGuardianBoarderDetails(StudentGurdian studentGurdian, DiningBoarder diningBoarder, string accessToken)
        {
            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel();
            diningBoarderDetailsViewModel.PersonId = studentGurdian.Id;
            diningBoarderDetailsViewModel.PersonTypeId = (byte)PersonType.Guardian;
            diningBoarderDetailsViewModel.PersonTypeName = Formater.GetEnumValueDescription<PersonType>(diningBoarder.PersonTypeId);
            diningBoarderDetailsViewModel.BoarderName = studentGurdian.GuardianName;
            //diningBoarderDetailsViewModel.FathersName = studentGurdian.n;
            diningBoarderDetailsViewModel.Mobile = studentGurdian.MobileNo;
            if (diningBoarder != null)
            {
                UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(diningBoarder.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);

                diningBoarderDetailsViewModel.DiningBoarderNo = diningBoarder.DiningBoarderNo;
                diningBoarderDetailsViewModel.StatusName = Formater.GetEnumValueDescription<Status>(diningBoarder.Status);
                diningBoarderDetailsViewModel.CreatedByName = user.FullName;
                diningBoarderDetailsViewModel.CreatedDateString = Formater.FormatDateddMMyyyy(diningBoarder.ObjActionHistory.CreatedDate);
            }
            AddressViewModel address = new AddressViewModel
            {
                District = studentGurdian.DistrictId.ToString(),
                Upazila = studentGurdian.UpazilaId,
                PostCode = studentGurdian.PostCode,
                PostOffice = studentGurdian.PostOfficeId,
                RoadBlockSector = studentGurdian.RoadBlockSector,
                VillageHouse = studentGurdian.VillageHouse
            };
            diningBoarderDetailsViewModel.Address = await addressFormater.FormatAddress(address, accessToken);
            return diningBoarderDetailsViewModel;
        }
    }
}
