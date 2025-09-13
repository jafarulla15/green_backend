using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Messaging.Common;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace Messaging.BLL
{
    public class InstantMessageBLL
    {
        private readonly IRepository<MessageApiSetting> messageApiSettingRepository;
        private readonly IRepository<MessageHistory> messageHistoryRepository;
        public InstantMessageBLL(IRepository<MessageApiSetting> messageApiSettingRepository,
            IRepository<MessageHistory> messageHistoryRepository)
        {
            this.messageApiSettingRepository = messageApiSettingRepository;
            this.messageHistoryRepository = messageHistoryRepository;
        }
        public async Task<ResponseMessage> InstantMessageAddData(RequestMessage request, UserAuthorization token,
            ResponseMessage response, string accessToken)
        {
            var obj = new { personType = 0, classSettingId = 0, instituteId = 0, campusId = 0 };
            dynamic searchKey = JsonConvert.DeserializeObject(request.Content, obj.GetType());
            byte typeId = (byte)searchKey.personType;
            long classSettingId = (long)searchKey.classSettingId;
            long instituteId = (long)searchKey.instituteId;
            long campusId = (long)searchKey.campusId;
            List<InstantMessageViewModel> instantMessageViewModels = new List<InstantMessageViewModel>();
            List<StatusViewModel> statusViewModels = new List<StatusViewModel>();
            byte defaultStatus = 0;
            switch (typeId)
            {
                case ((byte)MessageSendTo.Student):
                    {
                        List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                        students = students.FindAll(x => x.InstituteId == instituteId && x.CampusId == campusId && x.ClassSettingId == classSettingId);

                        foreach (Student item in students)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.StudentNo,
                                Name = item.StudentName,
                                FatherName = item.ObjBasicInfo.FatherName,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<StudentStatus>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)StudentStatus.Student;
                    }
                    break;
                case ((byte)MessageSendTo.Employee):
                    {
                        List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                        employees = employees.FindAll(x => x.InstituteId == instituteId && x.CampusId == campusId);

                        List<EmployeeBasicInfo> employeeBasicInfos = await ApiHelper.ApiPostAsync<List<EmployeeBasicInfo>>("0", "EmployeeBasicInfo/search", accessToken);

                        foreach (Employee item in employees)
                        {
                            EmployeeBasicInfo employeeBasicInfo = employeeBasicInfos.Find(x => x.EmployeeId == item.Id);
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.EmployeeNo,
                                Name = item.EmployeeName,
                                FatherName = employeeBasicInfo != null ? employeeBasicInfo.FathersName : null,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<EmployeeStatus>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)EmployeeStatus.Approved;
                    }
                    break;
                case ((byte)MessageSendTo.StudentGurdian):
                    {
                        List<StudentGurdian> studentGurdians = await ApiHelper.ApiPostAsync<List<StudentGurdian>>("0", "StudentGurdian/search", accessToken);
                        foreach (StudentGurdian item in studentGurdians)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.StudentGurdianNo,
                                Name = item.GuardianName,
                                //FatherName = item.
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<StudentStatus>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)StudentStatus.Student;
                    }
                    break;
                case ((byte)MessageSendTo.DiningBoarder):
                    {
                        List<DiningBoarder> diningBoarders = await ApiHelper.ApiPostAsync<List<DiningBoarder>>("0", "DiningBoarder/search", accessToken);
                        foreach (DiningBoarder item in diningBoarders)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.DiningBoarderNo,
                                Name = item.BoarderName,
                                //FatherName = item.
                                //Mobile = item.BoarderTypeId == (byte)BoarderType.Student ?
                                //    studentRepository.Get(item.DiningBoarderId).MobileNo : item.BoarderTypeId == (byte)BoarderType.Employee ?
                                //    employeeRepository.Get(item.DiningBoarderId).MobileNo : exDiningBoarderRepository.Get(item.DiningBoarderId).MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.ExternalPerson):
                    {
                        List<ExternalPerson> externalPersons = await ApiHelper.ApiPostAsync<List<ExternalPerson>>("0", "ExternalPerson/search", accessToken);
                        foreach (ExternalPerson item in externalPersons)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.ExternalPersonNo,
                                Name = item.ExternalPersonName,
                                FatherName = item.FathersName,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.SuplierCompany):
                    {
                        List<SupplierCompany> supplierCompanies = await ApiHelper.ApiPostAsync<List<SupplierCompany>>("0", "SupplierCompany/search", accessToken);

                        foreach (SupplierCompany item in supplierCompanies)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.SupplierCompanyNo,
                                Name = item.CompanyName,
                                //FatherName = item.OwnerName,
                                Mobile = item.ContactPersonMobile,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.ServiceProvider):
                    {
                        // List<ServiceProvider> serviceProviders = await serviceProviderRepository.FilterListAsync(x => x.InstituteId == instituteId &&
                        //x.CampusId == campusId);
                        // foreach (ServiceProvider item in serviceProviders)
                        // {
                        //     InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                        //     {
                        //         Id = item.Id,
                        //         No = item.ServiceProviderNo,
                        //         Name = item.ServiceProviderName,
                        //         //FatherName = item.,
                        //         Mobile = item.MobileNo,
                        //         Status = item.Status,
                        //         StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                        //     };
                        //     instantMessageViewModels.Add(instantMessageViewModel);
                        //}
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Manufacturer):
                    {
                        // List<InventoryManufacturer> manufacturers = await manufacturerRepository.FilterListAsync(x => x.InstituteId == instituteId &&
                        //x.CampusId == campusId);
                        // foreach (InventoryManufacturer item in manufacturers)
                        // {
                        //     InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                        //     {
                        //         Id = item.Id,
                        //         No = item.InventoryManufacturerNo,
                        //         Name = item.Name,
                        //         //FatherName = item.,
                        //         //Mobile = item.mo,
                        //         Status = item.Status,
                        //         StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                        //     };
                        //     instantMessageViewModels.Add(instantMessageViewModel);
                        // }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.DonationCandidate):
                    {
                        List<DonationCandidate> donationCandidates = await ApiHelper.ApiPostAsync<List<DonationCandidate>>("0", "DonationCandidate/search", accessToken);
                        List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);

                        foreach (DonationCandidate item in donationCandidates)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.DonationCandidateNo,
                                Name = item.CandidateName,
                                //FatherName = students.Find(x => x.Id == item.StudentId),
                                Mobile = students.Find(x => x.Id == item.StudentId).MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Teacher):
                    {
                        //List<Employee> examineCommittees = await ApiHelper.ApiPostAsync<List<ExamineCommittee>>("0", "Employee/search", accessToken);
                        //// List<DonationCandidate> donationCandidates = await donationCandidateRepository.FilterListAsync(x => x.InstituteId == instituteId &&
                        ////x.CampusId == campusId);
                        //foreach (Employee item in donationCandidates)
                        //{

                        //    InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                        //    {
                        //        Id = item.Id,
                        //        No = item.DonationCandidateNo,
                        //        Name = item.CandidateName,
                        //        //FatherName = item.,
                        //        //Mobile = item,
                        //        Status = item.Status,
                        //        StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                        //    };
                        //    instantMessageViewModels.Add(instantMessageViewModel);
                        //}
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.ExamineCommittee):
                    {
                        List<ExamineCommittee> examineCommittees = await ApiHelper.ApiPostAsync<List<ExamineCommittee>>("0", "ExamineCommittee/search", accessToken);
                        foreach (ExamineCommittee item in examineCommittees)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.ExamineCommitteeNo,
                                Name = item.CommitteeMember,
                                //FatherName = item.,
                                //Mobile = item
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Examiner):
                    {
                        List<Examiner> examiners = await ApiHelper.ApiPostAsync<List<Examiner>>("0", "Examiner/search", accessToken);
                        foreach (Examiner item in examiners)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.ExaminerNo,
                                Name = item.Name,
                                //FatherName = item.,
                                //Mobile = item.mob,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                //case ((byte)MessageSendTo.ExternalExaminer):
                //    {
                //        List<ExaminerDetails> examinerDetails = await ApiHelper.ApiPostAsync<List<ExaminerDetails>>("0", "ExaminerDetails/search", accessToken);
                //        foreach (ExaminerDetails item in examinerDetails)
                //        {

                //            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                //            {
                //                Id = item.Id,
                //                No = item.ExaminerNo,
                //                Name = item.Name,
                //                FatherName = item.MobileNo,
                //                Mobile = item.MobileNo,
                //                Status = item.Status,
                //                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                //            };
                //            instantMessageViewModels.Add(instantMessageViewModel);
                //        }
                //        defaultStatus = (byte)Status.Active;
                //    }
                //    break;
                case ((byte)MessageSendTo.LibraryMember):
                    {
                        List<LibraryMember> libraryMembers = await ApiHelper.ApiPostAsync<List<LibraryMember>>("0", "LibraryMember/search", accessToken);
                        foreach (LibraryMember item in libraryMembers)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.LibraryMemberNo,
                                Name = item.MemberName,
                                //FatherName = item.,
                                //Mobile = item.,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.HostelBoarder):
                    {
                        List<HostelBoarder> hostelBoarders = await ApiHelper.ApiPostAsync<List<HostelBoarder>>("0", "HostelBoarder/search", accessToken);
                        foreach (HostelBoarder item in hostelBoarders)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.HostelBoarderNo,
                                Name = item.BoarderName,
                                //FatherName = item.
                                //Mobile = item.BoarderTypeId == (byte)BoarderType.Student ?
                                //    studentRepository.Get(item.BoarderId).MobileNo : item.BoarderTypeId == (byte)BoarderType.Employee ?
                                //    employeeRepository.Get(item.BoarderId).MobileNo : exDiningBoarderRepository.Get(item.BoarderId).MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Donor):
                    {
                        List<Donor> donors = await ApiHelper.ApiPostAsync<List<Donor>>("0", "Donor/search", accessToken);
                        // List<Donor> donors = await donorRepository.FilterListAsync(x => x.InstituteId == instituteId &&
                        //x.CampusId == campusId);
                        foreach (Donor item in donors)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.DonorNo,
                                Name = item.Name,
                                FatherName = item.FathersName,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Founder):
                    {
                        // List<> donors = await donorRepository.FilterListAsync(x => x.InstituteId == instituteId &&
                        //x.CampusId == campusId);
                        // foreach (Donor item in donors)
                        // {

                        //     InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                        //     {
                        //         Id = item.Id,
                        //         No = item.DonorNo,
                        //         Name = item.Name,
                        //         FatherName = item.FathersName,
                        //         Mobile = item.MobileNo,
                        //            StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                        //                };
                        //        instantMessageViewModels.Add(instantMessageViewModel);
                        //}
                        //defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.User):
                    {
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                        foreach (UserViewModel item in users)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = (long)item.Id,
                                No = item.UserNo,
                                Name = item.FullName,
                                //FatherName = item.,
                                Mobile = item.MobileNo,
                                Status = (byte)item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>((byte)item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.SyndicateMember):
                    {
                        List<SyndicateMember> syndicateMembers = await ApiHelper.ApiPostAsync<List<SyndicateMember>>("0", "SyndicateMember/search", accessToken);
                        foreach (SyndicateMember item in syndicateMembers)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.SyndicateMemberNo,
                                Name = item.MemberName,
                                //FatherName = item.,
                                //Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.Visitor):
                    {
                        List<Visitors> visitors = await ApiHelper.ApiPostAsync<List<Visitors>>("0", "Visitor/search", accessToken);
                        foreach (Visitors item in visitors)
                        {

                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.VisitorsNo,
                                Name = item.Name,
                                FatherName = item.FatherName,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                    }
                    break;
                case ((byte)MessageSendTo.NonEmployee):
                    {
                        List<NonEmployee> nonEmployees = await ApiHelper.ApiPostAsync<List<NonEmployee>>("0", "NonEmployee/search", accessToken);
                        foreach (NonEmployee item in nonEmployees)
                        {
                            InstantMessageViewModel instantMessageViewModel = new InstantMessageViewModel()
                            {
                                Id = item.Id,
                                No = item.NonEmployeeNo,
                                Name = item.Name,
                                FatherName = item.FathersName,
                                Mobile = item.MobileNo,
                                Status = item.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(item.Status)
                            };
                            instantMessageViewModels.Add(instantMessageViewModel);
                        }
                        defaultStatus = (byte)Status.Active;
                        break;
                    }
                default:
                    break;

            }
            response.ResponseObj = new
            {
                persons = instantMessageViewModels,
                defaultStatus = defaultStatus
            };
            return response;
        }
        public async Task<ResponseMessage> SendMessageByNumber(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            InstantMessageModel messageModel = JsonConvert.DeserializeObject<InstantMessageModel>(request.Content);
            List<string> numbers = JsonConvert.DeserializeObject<List<string>>(messageModel.Numbers);
            MessageApiSetting messageApiSetting = await messageApiSettingRepository.FilterOneAsync(x =>
               x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
            long id = await IdGenerator.GenerateChildClassIdAsync(await messageHistoryRepository.GetAsync());
            List<MessageHistory> messageHistories = new List<MessageHistory>();
            foreach (string number in numbers)
            {
                int numberOfMessage = Messenger.GetMessageCount(messageModel.Message);
                if (messageApiSetting.RemainingQty >= numberOfMessage)
                {
                    StringBuilder builder = new StringBuilder();
                    Random random = new Random();
                    for (int i = 0; i < 16; i++)
                    {
                        int numToAppend = random.Next(0, 100);
                        if (numToAppend >= 65 && numToAppend <= 90)
                        {
                            builder.Append((char)numToAppend);
                        }
                        else
                        {
                            string value = numToAppend.ToString();
                            value = value.Substring(value.Length - 1, 1);
                            builder.Append(value);
                        }
                    };
                    //string uri = $"https://smsplus.sslwireless.com/api/v3/send-sms?api_token={messageApiSetting.ApiToken}&sid={messageApiSetting.Sid}&sms={messageModel.Message}&msisdn={number}&csms_id={builder.ToString()}";
                    string apiResposne = String.Empty;
                    string URI = "https://smsplus.sslwireless.com/api/v3/send-sms";
                    string myParameters = $"api_token={messageApiSetting.ApiToken}&sid={messageApiSetting.Sid}&sms={messageModel.Message}&msisdn={number}&csms_id={builder.ToString()}";

                    using (WebClient wc = new WebClient())
                    {
                        wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        //apiResposne = wc.DownloadString(uri);
                        apiResposne = wc.UploadString(URI, myParameters);
                    }
                    ResponseMessageModel res = JsonConvert.DeserializeObject<ResponseMessageModel>(apiResposne);
                    if (res.Status_code == 200)
                    {
                        messageApiSetting.RemainingQty = messageApiSetting.RemainingQty - numberOfMessage;
                        await messageApiSettingRepository.UpdateAsync(messageApiSetting);
                    }
                    MessageHistory messageHistory = new MessageHistory
                    {
                        Id = id + 1,
                        CampusId = token.CampusID,
                        InstituteId = token.InstituteID,
                        MobileNo = number,
                        SentMessage = messageModel.Message,
                        SentTime = DateTime.UtcNow,
                        ActionId = (int)MessageSendAction.OnSendInstantMessage,
                        //PersonId = (long)data["Id"],
                        TableName = "Instant Message",
                        APIResponse = apiResposne
                    };
                    id++;
                    messageHistories.Add(messageHistory);
                }
                else
                {
                    break;
                }
            }
            if (messageHistories.Count > 0)
            {
                await messageHistoryRepository.AddRangeAsync(messageHistories);
                response.ResponseObj = messageModel.Message;
                response.StatusCode = (byte)StatusCode.Success;
                response.Message = "SMS Send Successfully";
            }
            else
            {
                response.StatusCode = (byte)StatusCode.Failed;
                response.Message = "Faild to send SMS. Please try again later.";
            }
            return response;
        }
    }
}

