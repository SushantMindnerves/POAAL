using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class FileDetailsMaster
    {
        public int Id { get; set; }
        public string DomainId { get; set; }
        public long RequestId { get; set; }
        public string ECP_NO { get; set; }
        public long ECP_ID { get; set; }
        public string InitiatorFileName { get; set; }
        public string SPOCFileName { get; set; }
        public string TPMFileName { get; set; }
        public string ColumnName { get; set; }
        public string ColumnValue { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileSize { get; set; }

        public string EmpName { get; set; }

        public string Role { get; set; }
        public int RoleId { get; set; }
        public int ON_STAGE { get; set; }

        public string STATUS_NAME { get; set; }
        public int TYPE { get; set; }
    }
}