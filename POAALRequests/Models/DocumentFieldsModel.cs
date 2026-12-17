using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class DocumentFieldsModel
    {
        public long RequestId { get; set; }
        public string AuthorisedSignatoryName { get; set; }
        public string AuthorisedSignatoryEmailId { get; set; }
        public string AuthorisedSignatoryDomainId { get; set; }
        public string AuthorisedSignatoryFatherName { get; set; }
        public string Entity { get; set; }
        public string IOCL { get; set; }
        public string AuthorisedSignatoryAddress { get; set; }
        public string ExpiryDate { get; set; }
        public string Address { get; set; }
        public string SubjectMatter { get; set; }
        public string HandOnDate { get; set; }
        public string Place { get; set; }
        public string Regards { get; set; }
        public int TemplateId { get; set; }
    }
}