using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;

namespace POAALRequests.Models
{
    public class CommonConstants
    {
        public class ON_STAGE
        {
            public static int
            INITIATOR = 0,
            HOD = 1,
            LEGAL = 2,
            LEGAL_HOD = 3,
            RETURN_LEGAL = 4,
            CLOSE = 5,
            RETURN_TO_REQUESTER = 6,
            DEPT_HEAD=7,
            REQUESTER_AND_LEGAL_TEAM=8,
            CLOSING_STAGE=9,
            FINALCLOSING_STAGE=11,
            REQUESTVERIFIREDBYREQUESTER=10;

        }

        public class STATUS_BY
        {
            public static int
             DRAFT = -1,
             INITIATOR = 0,
             HOD = 1,
             LEGAL = 2,
             LEGAL_HOD = 3,
             RETURN_LEGAL = 4,
             //CLOSE = 5,
             RETURN_TO_REQUESTER = 6,
             RETURN_TO_LEGAL = 7,
             QUERY_TO_LEGALTEAM = 15,
             LEGAL_QUERYTOOWNER = 16,
             LEGAL_HOD_QUERYTOOWNER = 17,

             RETURN_TO_REQUESTER_FOR_VERIFY = 18,
             DEPT_HEAD = 19,
             REQUESTER_AND_LEGAL_TEAM = 20,
             CLOSING_STAGE = 21,
             REQUESTVERIFIREDBYREQUESTER= 22,
             QUERY_TO_REQUESTER=10,          
             QUERY_TO_LegalTeam=23, 
             LEGAL_HOD_APPROVE=8,
             SendbacktoRequester=24,
             QUERYTOLEGALTEAM =13;

        }

        public class ActionBy
        {
            public static int
             View = -1,
             INITIATOR = 0,
             HOD = 1,
             LEGAL = 2,
             LEGAL_HOD = 3,
             RETURN_LEGAL = 4,
             DEPT_HEAD = 5,
             LEGALQuery=6;


        } 
        public class RequesterApprove
        {
            public static int
             Approve = 1,
             NotApprove = 0;
            
        }
    }
}