using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Connect
{
    public partial class ActivityLog
    {
        public int LogId { get; set; }
        public Nullable<int> UserId { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public Nullable<System.DateTime> Timestamp { get; set; }

        public virtual Users User { get; set; }
    }
}
