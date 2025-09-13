using Common.Models;

namespace Common.EntityModels
{
    public class SyndicateElection : BaseModel
    {
        public string SyndicateElectionNo { get; set; }
        public string ElectionName { get; set; }
        public DateTime ElectionDate { get; set; }
        public TimeSpan VotingTimeFrom { get; set; }
        public TimeSpan VotingTimeTo { get; set; }
        public DateTime FinalVoterListPublicationDate { get; set; }
        public DateTime StartDateOfNominationSubmission { get; set; }
        public DateTime EndDateOfNominationSubmission { get; set; }
        public DateTime LastDateOfNominationWithdraw { get; set; }
        public byte Status { get; set; }
    }
}
