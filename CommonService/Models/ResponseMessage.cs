using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
   public class ResponseMessage
    {
        public object ResponseObj { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; } = 1;
        public bool UserType { get; set; }
    }
} 