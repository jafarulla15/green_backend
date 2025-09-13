using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class MessageHistoryViewModel
    {
        public long Id { get; set; }
        public string TableName { get; set; }
        public int ActionId { get; set; }
        public long PersonId { get; set; }
        public string MobileNo { get; set; }
        public string SentMessage { get; set; }
        public DateTime SentTime { get; set; }
        public string PersonName { get; set; }
        public string FatherName { get; set; }
        public string SentTimeString { get; set; }
        public string ActionName { get; set; }
    }
    public class ResponseMessageModel
    {
        public string Status { get; set; }
        public int Status_code { get; set; }
        public string Error_message { get; set; }
        //public string Smsinfo { get; set; }
    }
}
