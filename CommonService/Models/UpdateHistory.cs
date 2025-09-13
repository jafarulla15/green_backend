using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class UpdateHistory
    {
        public UpdateHistory()
        {
            Changes = new List<ChangesOfUpdate>();
        }
        public long UpdatedBy { get; set; }
        public List<ChangesOfUpdate> Changes { get; set; }
    }
    public class ChangesOfUpdate
    {
        public DateTime UpdatedDate { get; set; }
        public string PropertyName { get; set; }
        public object OldValue { get; set; }
        public object NewValue { get; set; }
    }
}
