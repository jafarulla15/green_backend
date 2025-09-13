using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DecissionMakingViewModel
    {
        public int DecisionMakingId { get; set; }
        public string DecisionMakingName { get; set; }
        public string UserName { get; set; }
        public byte Status { get; set; }
    }
}
