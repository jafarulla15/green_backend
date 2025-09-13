using Common.EntityModels;
using Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class SendMobileSMSViewModel<T> where T : class
    {
        public int ActionId { get; set; }
        public IDictionary<string, string> ToWhomAndMessage { get; set; }
        public T ModelObj { get; set; }
        public string Message { get; set; }
    }
    public class SendMobileSMSRequestViewModel
    {
        public byte EntityModelId { get; set; }
        public string Data { get; set; }
    }
}
