using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonService.MessageBroker
{
    public class RabbitmqMessageTransferModel
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string RoutingKey { get; set; }
    }
}
