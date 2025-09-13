using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DecisionMakingViewModel
    {
        public long? Id { get; set; }
        public DecisionMakingViewModel()
        {
            DecisionDetails = new List<DecisionDetails>();
        }
        public string DecisionMakingNo { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string Decision { get; set; }
        public byte Status { get; set; }
        public List<DecisionDetails> DecisionDetails { get; set; }
    }
    public class DecisionMakingTableViewModel: DecisionMakingViewModel
    {
        public int NumberOfDecision { get; set; }
        public string StatusName { get; set; }
    }
    public class DecisionDetails
    {
        public int DecisionId { get; set; }
        public bool Decision { get; set; }
    }
}
