using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class MailModel
    {
        public string REQUEST_NO { get; set; }
        public string REQUEST_Type { get; set; }
        public string Status { get; set; }
        public string Subject { get; set; }
        public string WTG_Model { get; set; }
        public string Message { get; set; }
        public string SubjectHeader { get; set; }
        public string ToMail { get; set; }
        public string CCMail { get; set; }
    }
}