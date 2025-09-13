using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class SyndicateMeetingViewModel: BaseViewModel
    {
        public string SyndicateMeetingNo { get; set; }
        public DateTime? CallDate { get; set; }
        public DateTime MeetingDate { get; set; }
        public TimeSpan MeetingTime { get; set; }
        public string MeetingLocation { get; set; }
        public string NotifiedMember { get; set; }
        public List<AgendaWithDecision> AgendaWithDecision { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string PresentMemberId { get; set; }
        public byte? AgendaId { get; set; }
        public bool UpdateForVoteReason { get; set; }
        public int MemberCount { get; set; }
    }
    public class SyndicateMeetingDetailsViewModel : SyndicateMeetingViewModel
    {
        public long?[] Actions { get; set; }
        public string CallDateString { get; set; }
        public string MeetingDateString { get; set; }
        public string MeetingTimeString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public string CalledByName { get; set; }
        public bool IsRowEditable { get; set; }
    }
    public class AgendaWithDecision
    {
        public string Name { get; set; }
        public string Discussion { get; set; }
        public string Decision { get; set; }
        public string Execution { get; set; }
        public List<AgendaResult> Results { get; set; }
        public byte Status { get; set; }
    }
    public class AgendaResult
    {
        public long MemberId { get; set; }
        public string Vote { get; set; }
    }
}
