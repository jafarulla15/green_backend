using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class SyndicateElectionViewModel: BaseViewModel
    {
        public string SyndicateElectionNo { get; set; }
        public DateTime ElectionDate { get; set; }
        public TimeSpan VotingTimeFrom { get; set; }
        public TimeSpan VotingTimeTo { get; set; }
        public DateTime FinalVoterListPublicationDate { get; set; }
        public DateTime StartDateOfNominationSubmission { get; set; }
        public DateTime EndDateOfNominationSubmission { get; set; }
        public DateTime LastDateOfNominationWithdraw { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class SyndicateElectionDetailsViewModel : SyndicateElectionViewModel
    {
        public string ElectionDateString { get; set; }
        public string FinalVoterListPublicationDateString { get; set; }
        public string VotingTimeString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
