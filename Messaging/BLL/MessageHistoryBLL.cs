using Common.EntityModels;
using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Messaging.Common;
using Messaging.Models;

namespace Messaging.BLL
{
    public class MessageHistoryBLL
    {

        public async Task<ResponseMessage> SearchMessageHistoryForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<MessageHistory> messageHistories, long count) = await TableDataProvider.GetTableData2<MessageHistory>(request.Content, token);
                List<MessageHistoryViewModel> messageHistoryViewModels = new List<MessageHistoryViewModel>();

                if (messageHistories.Count > 0)
                {
                    foreach (MessageHistory messageHistory in messageHistories)
                    {
                        MessagingDbContext dbContext = new MessagingDbContext();
                        List<MessageSettingData> messageSettingData = MessageSettingDataStructure.GetMessageSettingDataStructure();
                        MessageSettingData data = messageSettingData.Find(x => x.TableName == messageHistory.TableName);
                        MessageHistoryViewModel messageHistoryViewModel = new MessageHistoryViewModel
                        {
                            Id = messageHistory.Id,
                            ActionName = data.ActionNames.Find(x => x.Id == messageHistory.ActionId).Name,
                            MobileNo = messageHistory.MobileNo,
                            //PersonName = await GetPersonName(messageHistory.TableName, messageHistory.PersonId, messageHistory.MobileNo, accessToken),
                            SentMessage = messageHistory.SentMessage,
                            SentTime = messageHistory.SentTime,
                            SentTimeString = Formater.FormatDateTimeddMMyyyyHHMMSSmm(messageHistory.SentTime),
                            TableName = messageHistory.TableName
                        };
                        messageHistoryViewModels.Add(messageHistoryViewModel);
                    }
                    response.ResponseObj = new { data = messageHistoryViewModels, numberOfRow = count };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Message History";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //public async Task<string> GetPersonName(string tableName, long personId, string mobileNo, string accessToken)
        //{
        //    string name = String.Empty;
        //    switch (tableName)
        //    {
        //        case "Applicant":
        //        case "Student":
        //            Student student = await ApiHelper.ApiPostAsync<Student>(personId.ToString(), "Student/search", accessToken);
        //            //Student student = await studentRepository.FilterOneAsync(x => x.Id == personId && x.MobileNo == mobileNo);
        //            if (student != null)
        //            {
        //                //var studentGurdian = await studentGurdianRepository.FilterOneAsync(x =>
        //                //    x.StudentId == student.Id);
        //                var studentBasicInfo = JsonConvert.DeserializeObject<ApplicantBasicInfoViewModel>(student.BasicInfo);
        //                name = student != null && student.MobileNo == mobileNo ? student.StudentName : null;
        //                //studentGurdian != null && studentGurdian.MobileNo == mobileNo ? studentGurdian.GuardianName :
        //                //studentBasicInfo != null && studentBasicInfo.FatherMobileNo == mobileNo ? studentBasicInfo.FatherName :
        //                //studentBasicInfo != null && studentBasicInfo.MotherMobileNo == mobileNo ? studentBasicInfo.MotherName : null;
        //            }
        //            break;
        //        case "Employee":
        //            Employee employee = await ApiHelper.ApiPostAsync<Employee>(personId.ToString(), "Employee/search", accessToken);
        //            //Employee employee = await employeeRepository.FilterOneAsync(x => x.Id == personId && x.MobileNo == mobileNo);
        //            name = employee != null ? employee.EmployeeName : null;
        //            break;
        //        default:
        //            name = "No Name";
        //            break;
        //    }
        //    return name;
        //}
    }
}
