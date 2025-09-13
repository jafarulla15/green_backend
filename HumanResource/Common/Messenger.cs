using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using Newtonsoft.Json;
using HumanResource.Common;
using HumanResource.Models;
using HumanResource.Repository;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;

namespace CommonBLL
{
    public static class Messenger
    {
        public async static Task SendMobileMessage<TableName>(int actionId, UserAuthorization token, IDictionary<string, string> toWhomAndMessages,
            TableName data) where TableName : BaseModel
        {
            try
            {
                //SQL server connection instance
                HumanResourceDbContext serviceHelperDbContext = new HumanResourceDbContext();
                //MongoDb connection instance
                //IMongoDbSettings mERPDbContext = MongoDbSetting.GetMongoDbSettings();
                IRepository<MessageApiSetting> messageApiSettingRepository = new Repository<MessageApiSetting>(serviceHelperDbContext);
                IRepository<MessageSetting> messageSettingRepository = new Repository<MessageSetting>(serviceHelperDbContext);
                IRepository<MessageHistory> messageHistoryRepository = new Repository<MessageHistory>(serviceHelperDbContext);

                long id = await IdGenerator.GenerateChildClassIdAsync(await messageHistoryRepository.GetAsync());

                MessageApiSetting messageApiSetting = await messageApiSettingRepository.FilterOneAsync(x =>
                x.InstituteId == data.InstituteId && x.CampusId == data.CampusId && x.Status == (byte)Status.Active);

                if (messageApiSetting != null)
                {
                    MessageSetting messageSetting = await messageSettingRepository.FilterOneAsync(x => x.InstituteId == data.InstituteId
                        && x.CampusId == data.CampusId && x.Status == (byte)Status.Active);
                    if (messageSetting != null)
                    {
                        List<MessageSettingSaveViewModel> models = JsonConvert.DeserializeObject<List<MessageSettingSaveViewModel>>(messageSetting.Settings);

                        MessageSettingSaveViewModel tableName = models.Find(x => x.TableName == typeof(TableName).Name);
                        MessageSettingActionsViewModel action = tableName.Actions.Find(e => e.ActionId == actionId);
                        if (tableName != null && action != null)
                        {
                            List<MessageSendToWhomViewModel> sendToWhom = action.SendToWhom;
                            IDictionary<string, string> mobileAndMessages = new Dictionary<string, string>();
                            foreach (var whom in sendToWhom)
                            {
                                if (whom.Property.Contains(":"))
                                {
                                    string[] properties = whom.Property.Split(":");
                                    dynamic obj = JsonConvert.DeserializeObject(data[properties[0]].ToString());
                                    string mobilePropertyName = properties[properties.Length - 1];
                                    var mobile = (string)obj[mobilePropertyName];
                                    if (!string.IsNullOrEmpty(mobile) && !CheckIfAlreadyMobileAdded(mobileAndMessages, mobile))
                                    {
                                        if (!whom.DefaultMessage)
                                        {
                                            mobileAndMessages.Add(mobile, whom.Message);
                                        }
                                        else
                                        {
                                            string message = toWhomAndMessages[whom.Property];
                                            mobileAndMessages.Add(mobile, message);
                                        }
                                    }
                                }
                                else if (whom.Property.Contains(">"))
                                {
                                    string[] properties = whom.Property.Split(">");
                                    string refTableName = properties[0];
                                    Type type = typeof(TableName);
                                    List<PropertyInfo> propertyInfos = type.GetProperties().Where(x =>
                                        x.PropertyType.Assembly.FullName == type.Assembly.FullName).ToList();
                                    var refType = propertyInfos.Find(x => x.Name == refTableName);
                                    Type genericClass = typeof(Repository<>);
                                    Type constructedClass = genericClass.MakeGenericType(refType.PropertyType);
                                    dynamic created = Activator.CreateInstance(constructedClass, serviceHelperDbContext);
                                    var @object = await created.GetReferenceData(type.Name + "Id", (long)data["Id"], null);

                                    AssignMobileAndMessage(@object, properties[1], whom, mobileAndMessages, toWhomAndMessages);
                                }
                                else
                                {
                                    AssignMobileAndMessage(data, whom.Property, whom, mobileAndMessages, toWhomAndMessages);
                                }
                            }
                            if (mobileAndMessages.Any())
                            {
                                List<MessageHistory> messageHistories = new List<MessageHistory>();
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
                                HttpClient httpClient = new HttpClient();
                                foreach (var mobileAndMessage in mobileAndMessages)
                                {
                                    int numberOfMessage = GetMessageCount(mobileAndMessage.Value);
                                    if (messageApiSetting.RemainingQty >= numberOfMessage)
                                    {
                                        string uri = $"https://smsplus.sslwireless.com/api/v3/send-sms?api_token={messageApiSetting.ApiToken}&sid={messageApiSetting.Sid}&sms={mobileAndMessage.Value}&msisdn={mobileAndMessage.Key}&csms_id={builder.ToString()}";
                                        //var result = await httpClient.GetAsync(uri);
                                        string apiResposne = String.Empty;
                                        WebClient wc = new WebClient();
                                        apiResposne = wc.DownloadString(uri);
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
                                            MobileNo = mobileAndMessage.Key,
                                            SentMessage = mobileAndMessage.Value,
                                            SentTime = DateTime.UtcNow,
                                            ActionId = actionId,
                                            PersonId = (long)data["Id"],
                                            TableName = tableName.TableName,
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
                                await messageHistoryRepository.AddRangeAsync(messageHistories);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
        }
        public async static Task<bool> SendConfirmMailWithHTMLFormat(MessengeDetails messengeDetails)
        {
            try
            {
                //var message = new MimeMessage();
                //message.From.Add(new MailboxAddress(messengeDetails.CampusName, messengeDetails.MailForm));
                //message.To.Add(new MailboxAddress(messengeDetails.MailToUserName, messengeDetails.MailTo));
                //message.Subject = messengeDetails.MessageSubject;
                //BodyBuilder builder = new BodyBuilder();
                //builder.HtmlBody = messengeDetails.MessageBodyInHTML;
                //message.Body = builder.ToMessageBody();
                //using (SmtpClient client = new SmtpClient())
                //{
                //    client.ConnectAsync("smtp.gmail.com", 587, true);
                //    client.AuthenticateAsync(messengeDetails.MailForm, messengeDetails.MailFormPassword);
                //    client.SendAsync(message);
                //    client.DisconnectAsync(true);
                //} 
                MailMessage message = new MailMessage(messengeDetails.MailForm, messengeDetails.MailTo);
                string mailbody = messengeDetails.MessageBodyInHTML;
                message.Subject = messengeDetails.MessageSubject;
                message.Body = mailbody;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
                NetworkCredential basicCredential1 = new
                NetworkCredential(messengeDetails.MailForm, messengeDetails.MailFormPassword);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = basicCredential1;
                client.Send(message);

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        //public static bool SendTextEmail(long campusId, string message)
        //{
        //    try
        //    {
        //        var mimeMessage = new MimeMessage();
        //        mimeMessage.From.Add(new MailboxAddress(campusId.ToString(), "greenleafpc03@gmail.com"));
        //        mimeMessage.To.Add(new MailboxAddress("greenLeafTechBd", "greenleafpc03@gmail.com"));
        //        mimeMessage.Subject = "Exception";
        //        BodyBuilder builder = new BodyBuilder();
        //        builder.HtmlBody = message;
        //        mimeMessage.Body = builder.ToMessageBody();
        //        //using (SmtpClient client = new SmtpClient())
        //        //{
        //        //    client.Connect("smtp.gmail.com", 587, false);
        //        //    client.Authenticate("greenleafpc03@gmail.com", "GreenLeafPC03!@#$");
        //        //    client.Send(mimeMessage);
        //        //    client.Disconnect(true);
        //        //}
        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        return false;
        //    }
        //}
        public static string GetHTMLMessage(string Link, string UserName, string CampusName)
        {
            string message =
                    "<body>" +
                     "<div style ='background: #1DB9A4; height: 250px; width: 50%; margin: auto; color: white; text-transform: uppercase; padding-top: 5px'>" +
                        "<h1 style = 'font-weight: 600px; font-size: 60px;  line-height: 0px;' >" +
                        "<p style = 'text-align: center;'> Welcome!</p></h1>" +
                        "<p style = 'text-align: center;'>" + UserName + "</p>" +
                        "<p style = 'text-align: center;'> Thank you to be with us.</p>" +
                        "<p style = 'text-align: center;' > some one try to open a account at " + CampusName + " </p> " +
                        "<p style = 'text-align: center;' >if its not work send confirm link again</p>" +
                        "<p style = 'text-align: center;' > The purpose of this mail to confirm that it's you</p>" +
                      "</div>" +
                      "<div style = 'width: 50%; margin: auto;'>" +
                        "<p> Dear Sir or Madam,</p>" +
                        "<p> We are pleased to let you know that your need to click the button bellow to verified successfully.</p>" +
                        " <p> Please click this button to continue your registration:</p>" +
                        " <a style = 'height: 2rem; widht: 2vm; background: #1DB9A4; color: white;  padding: .6rem; margin-top: 30px; text-decoration: none;'" +
                           " href='" + Link + "'>CONFIRM NOW</a>" +
                        "<p>If you need help please contact with us</p>" +
                        "<strong> Email: greenleaftechbd@gmail.com" +
                        "<p> This is an system generated e-mail.Please do not reply to this e-mail address.</p></strong>" +
                       "</div>" +
                     "</body> ";
            return message;
        }
        public static string GetPasswordResetMessage(string Link, string UserName, string CampusName)
        {
            string message =
                    "<body>" +
                     "<div style ='background: #1DB9A4; height: 250px; width: 50%; margin: auto; color: white; text-transform: uppercase; padding-top: 5px'>" +
                        "<h1 style = 'font-weight: 600px; font-size: 60px;  line-height: 0px;' >" +
                        "<p style = 'text-align: center;'> Hello!</p></h1>" +
                        "<p style = 'text-align: center;'>" + UserName + "</p>" +
                        "<p style = 'text-align: center;'> Thank you to be with us.</p>" +
                        "<p style = 'text-align: center;' > some one try to reset your password </p> " +
                        "<p style = 'text-align: center;' >if its you then clik the confirm button to continue</p>" +
                        "<p style = 'text-align: center;' > The purpose of this mail to confirm that it's you</p>" +
                      "</div>" +
                      "<div style = 'width: 50%; margin: auto;'>" +
                        "<p> Dear Sir or Madam,</p>" +
                        " <p> Please click this confirm button to change password:</p>" +
                        " <a style = 'height: 2rem; widht: 2vm; background: #1DB9A4; color: white;  padding: .6rem; margin-top: 30px; text-decoration: none;'" +
                           " href='" + Link + "'>CONFIRM</a>" +
                        "<p>If you need any help please contact with us</p>" +
                        "<strong> Email: greenleaftechbd@gmail.com" +
                        "<p> This is an system generated e-mail.Please do not reply to this e-mail address.</p></strong>" +
                       "</div>" +
                     "</body> ";
            return message;
        }
        public static string GetEmailChangeMessage(string Link, string UserName, string actionPerformerName, string formEmail, string toEmail)
        {
            string message =
                    "<body>" +
                     "<div style ='background: #1DB9A4; height: 250px; width: 50%; margin: auto; color: white; text-transform: uppercase; padding-top: 5px'>" +
                        "<h1 style = 'font-weight: 600px; font-size: 60px;  line-height: 0px;' >" +
                        "<p style = 'text-align: center;'> Hello!</p></h1>" +
                        "<p style = 'text-align: center;'>" + UserName + "</p>" +
                        "<p style = 'text-align: center;' > " + actionPerformerName + " try to change your email form "
                        + formEmail + " to " + toEmail + " </p> " +
                        "<p style = 'text-align: center;' >if its you then clik the confirm button to continue</p>" +
                        "<p style = 'text-align: center;' > The purpose of this mail to confirm that it's you</p>" +
                      "</div>" +
                      "<div style = 'width: 50%; margin: auto;'>" +
                        "<p> Dear Sir or Madam,</p>" +
                        " <p> Please click this confirm button to change email:</p>" +
                        " <a style = 'height: 2rem; widht: 2vm; background: #1DB9A4; color: white;  padding: .6rem; margin-top: 30px; text-decoration: none;'" +
                           " href='" + Link + "'>CONFIRM</a>" +
                        "<p>If you need any help please contact with us</p>" +
                        "<strong> Email: greenleaftechbd@gmail.com" +
                        "<p> This is an system generated e-mail.Please do not reply to this e-mail address.</p></strong>" +
                       "</div>" +
                     "</body> ";
            return message;
        }
        public static void AssignMobileAndMessage<ObjectType>(ObjectType obj, string mobilePropertyName, MessageSendToWhomViewModel whom,
            IDictionary<string, string> mobileAndMessage, IDictionary<string, string> toWhomAndMessages) where ObjectType : PrimaryKeyModel
        {
            var mobile = (string)obj[mobilePropertyName];
            string mob = mobile.Substring(0, 1);
            if (mob == "+")
            {
                mobile = mobile.Substring(1, mobile.Length - 1);
            }
            if (!string.IsNullOrEmpty(mobile) && !CheckIfAlreadyMobileAdded(mobileAndMessage, mobile))
            {
                if (!whom.DefaultMessage)
                {
                    mobileAndMessage.Add(mobile, whom.Message);
                }
                else
                {
                    string message = toWhomAndMessages[whom.Property];
                    mobileAndMessage.Add(mobile, message);
                }
            }
        }
        public static bool CheckIfAlreadyMobileAdded(IDictionary<string, string> mobileAndMessage, string mobile)
        {
            if (mobileAndMessage.Any())
            {
                var addedMobile = mobileAndMessage.Keys.FirstOrDefault(x => x == mobile);
                if (addedMobile != null)
                {
                    return true;
                }
            }
            return false;
        }
        public static int GetMessageCount(string message)
        {
            int remainingLength = message.Length;
            int messageCount = 0;
            while (!(remainingLength <= 0))
            {
                messageCount++;
                switch (messageCount)
                {
                    case 1:
                        remainingLength = remainingLength - 160;
                        break;
                    case 2:
                        remainingLength = remainingLength - 153;
                        break;
                }
            }
            return messageCount;
        }
    }
    public class MessengeDetails
    {
        public string MessageSubject { get; set; }
        public string MessageBodyInHTML { get; set; }
        public string MailForm { get; set; }
        public string MailFormPassword { get; set; }
        public string MailTo { get; set; }
        public string MailToUserName { get; set; }
        public string CampusName { get; set; }
    }
}
