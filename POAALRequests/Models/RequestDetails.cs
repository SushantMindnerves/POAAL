using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace POAALRequests.Models
{
    public class RequestDetails
    {
        public long RequestId { get; set; }
        public string Name { get; set; }
        public string BEHALF_REQUESTER_NAME { get; set; }
        public string BEHALF_REQUESTER_DOMAIN_ID { get; set; }
        public string BEHALF_REQUESTER_EMAILID { get; set; }
        public string AuthorisedSignatoryName { get; set; }
        public string AuthorisedSignatoryDomainId { get; set; }
        public string AuthorisedSignatoryEmailId{ get; set; }
        public string AuthorisedSignatoryPAName { get; set; }
        public string AuthorisedSignatoryPADomainId { get; set; }
        public string AuthorisedSignatoryPAEmailId{ get; set; }

        public int dtId { get; set; }
        public string STATUS_NAME { get; set; }
        public string REQUESTER_DOMAIN_ID { get; set; }
        public string REQUESTER_EMAIL_ID { get; set; }
        public string Address { get; set; }
        public string Designation { get; set; }
        public string FathersName { get; set; }

        public string Entity { get; set; }

        public string OthersCompanyDetails { get; set; }

        public long EmpCode { get; set; }

        public DateTime? ClosingTime { get; set; } 
        public string ReasonForIssuance { get; set; }
        public string SubjectMatter { get; set; }   
        public string ExistingPOA { get; set; }    
        public int RenewalOrNew { get; set; }   
        public int SpecificOrGeneral { get; set; } 
        public string TermOfPOA { get; set; }     
        public string HODName { get; set; }        
        public string HODMailId { get; set; }        
        public string HODDomainId { get; set; }        
        public string POAType { get; set; }

        public string ExstingPOAType { get; set; }

        public string ExstingPOATypeDetails { get; set; }

        public int ON_STAGE { get; set; }
        public int IS_REQUESTER_APPROVE { get; set; }
        public int Status { get; set; }
        public int HODSTATUS { get; set; }
        public string HOD_COMMENT { get; set; }

        public string RequesterResponse_HOD { get; set; }
        public string HOD_APPROVE_DATE { get; set; }

        public string LEGAL_Name { get; set; }
        public string LEGAL_MailId { get; set; }
        public string LEGAL_DomainId { get; set; }
        public int LEGALSTATUS { get; set; }
        public string LEGAL_APPROVE_DATE { get; set; }
        public string SENTTODEPTHEADCOM { get; set; }
        public string LEGAL_COMMENT { get; set; }

        public string RequesterResponse_LEGAL { get; set; }
        public string LEGALHOD_Name { get; set; }
        public string LEGALHOD_MailId { get; set; }
        public string LEGALHOD_DomainId { get; set; }
        public int LEGALHODSTATUS { get; set; }
        public string LEGALHOD_APPROVE_DATE { get; set; }
        public string ExpiryDate { get; set; }
        public string LEGALHOD_COMMENT { get; set; }

        public string RequesterResponse_LEGALHOD { get; set; }
        public string ClosingRemark { get; set; }
        public string DEPTHeadClosingRemark { get; set; }
        public string LegalTeamClosingRemark { get; set; }
      
        public int ActionBy { get; set; } = -1;

        public string SUBMITTED_BY { get; set; }
        public string UPDATED_BY { get; set; }
        public string CreatedDate { get; set; }
        public string RequesterVerifyComment { get; set; }

        public string ResponseToQuery { get; set; }

        public string QueryToInitiatorRemark { get; set; }
        public string QueryToLegalTeamRemark { get; set; }
        public string ResponseToLegalHODQuery { get; set; }
        public bool isSurrendered { get; set; }
        public string DateofSurrender { get; set; }


        public DateTime SUBMITTED_ON { get; set; }
        public DateTime UPDATED_ON { get; set; }
        public List<FileDetailsMaster> fileDetails { get; set; }



    }
}