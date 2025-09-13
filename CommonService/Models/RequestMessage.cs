using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
  public class RequestMessage
    {
        public string Content { get; set; }
        public int MessageType { get; set; }
        public string httpContext { get; set; }
    }
}
