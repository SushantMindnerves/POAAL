using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class ActivityLog
    {
        public int ID { get; set; } // Represents the primary key
        public long RequestId { get; set; } // Represents the associated request
        public string ActivityDate { get; set; } // Date of the activity
        public string UserName { get; set; } // Name of the user who performed the activity
        public string LogDescription { get; set; } // Description of the log entry
        public string Comments { get; set; } // Additional comments
        public string Status { get; set; } // Status of the activity
        public string Role { get; set; } // Role of the user
        public string ActionBy { get; set; } // Person who performed the action
    }

}