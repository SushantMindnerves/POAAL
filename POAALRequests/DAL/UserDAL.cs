using POAALRequests.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace POAALRequests.DAL
{
    public class UserDAL
    {

        public DataTable GetReportingManagerDetails(string EmployeeName)
        {
            DBConnection _DBConnection = new DBConnection();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@EmployeeName", SqlDbType=SqlDbType.VarChar, Value = EmployeeName ?? "" }
            };
            DataTable dt = _DBConnection.ExecuteReader("[USP_GET_EmployeeDetails]", lstparam);
            return dt;
        }


        public string GetEmpRoleID(string mDomainID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETROLEID";
                string para = mDomainID;
                string RoleID = "";
                RoleID = dbservice.ExecuteScalar(sp_name, mDomainID, "@mDOMAINID");
                return RoleID;
            }
            catch (Exception ex) { throw; }
        }

        //added by Mita on 21.12.2010 for the changes for DCI-2 task 4-3,6-3,10-1------ END
        //added by Mita on 27.12.2010 for the changes for DCI-2 task assement and chartering------ BEGIN

       
        public string GetUserID(string mDomainID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETUSERID";
                string para = mDomainID;
                string UserID = "";
                UserID = dbservice.ExecuteScalar(sp_name, mDomainID, "@mDOMAINID");
                if (UserID == null)
                {
                    UserID = "1";
                }
                return UserID;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetSPOCDomain(string mDeptID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETSPOCDOMAIN";
                string para = mDeptID;
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, mDeptID, "@pDeptID");
                if (UserDomain == null)
                    UserDomain = "0";

                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Added by Priya for getting SPOC Name
        /// </summary>
        /// <param name="mDeptID"></param>
        /// <returns></returns>
        /// 

        public string GetSPOCName(string mDeptID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETSPOCNAME";
                string para = mDeptID;
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, mDeptID, "@pFilterID");
                if (UserDomain == null)
                    UserDomain = "0";
                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*code start added by kirti on 23 Jan 2017*/
        public string GetSPOCEmail(string mDeptID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETSPOCEMAIL";
                string para = mDeptID;
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, mDeptID, "@pFilterID");
                if (UserDomain == null)
                    UserDomain = "0";
                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetCPMDomain(int filterid, int Turbine)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETTPMDOMAIN";
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, filterid, Turbine);
                if (UserDomain == null)
                {
                    UserDomain = "0";
                }
                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*code end added by kirti on 23 Jan 2017*/
        public string GetTPMDomain(int filterid, int Turbine)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETTPMDOMAIN";
                int filterID = 3;
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, filterID, Turbine);
                if (UserDomain == null)
                    UserDomain = "0";
                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetRequesterDomain(string mRequestID)
        {
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "DCI_SP_GETREQUESTORDOMAIN";
                string para = mRequestID;
                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, mRequestID, "@pRequestID");
                if (UserDomain == null)
                    UserDomain = "0";
                return UserDomain;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
        
      

        public int GetMaxRequestNo()
        {
            int RequestNo = 0;
            DataAccessLayer DALRequestNo = new DataAccessLayer();
            RequestNo = DALRequestNo.GetMaxofRequestNo();
            return RequestNo;
        }

      
       

        public void UpdateDepartment(int mRequestID, int mDEPARTMENT)
        {
            DataAccessLayer DALFirstFilter = new DataAccessLayer();
            DALFirstFilter.UpdateDepartment(mRequestID, mDEPARTMENT);
        }

     
       
    

     
        public DataSet GetRequestsLists(int id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetRequestsLists(id, statusID, roleid, FromDate, ToDate, ReqName, TypeID);

            return dsRequest;
        }

        public DataSet GetDataByTurbines(string id, int statusID, int roleid, string FromDate, string ToDate, string ReqName)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetDataByTurbines(id, statusID, roleid, FromDate, ToDate, ReqName);

            return dsRequest;
        }

        public DataSet CHECKPROJECTNO(string ProjectNo)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.CHECKPROJECTNO(ProjectNo);

            return dsRequest;
        }

        public DataSet GetMailData(int RequestID,int Flg)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();            
            dsRequest = DALREQUESTDATA.GetMailDta(RequestID,Flg);

            return dsRequest;
        }

        public DataSet GetAllRequest(string DomainID,int id, int roleid, string FromDate, string ToDate, string ReqName, string MailID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetAllRequest(DomainID, id, roleid, FromDate, ToDate, ReqName, MailID);

            return dsRequest;
        }

        public DataSet GetAllRequestByTurbine(string DomainID, string id, int roleid, string FromDate, string ToDate, string ReqName, string MailID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetAllRequestByTurbine(DomainID, id, roleid, FromDate, ToDate, ReqName, MailID);

            return dsRequest;
        }

        public DataSet GetRequestsListsCount(int id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetRequestsListsCount(id, statusID, roleid, FromDate, ToDate, ReqName, TypeID);

            return dsRequest;
        }

        public DataSet GetCountByTurbine(string id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetCountByTurbine(id, statusID, roleid, FromDate, ToDate, ReqName, TypeID);

            return dsRequest;
        }

        public DataSet GetTurbinesForUser(int id)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetTurbinesForUser(id);

            return dsRequest;
        }

        public DataSet GetDCICount(int RequestID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetDCICount(RequestID);

            return dsRequest;
        }

        public DataSet GetQuerySentItems(string UserID, int flg)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
             dsRequest = DALREQUESTDATA.GetQuerySentItems(UserID, flg);

            return dsRequest;
        }

        public DataSet GetAssCharItems(string MailID, int flg)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetAssCharItems(MailID, flg);

            return dsRequest;
        }

        public DataSet GetAttachments(string RequestID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetAttachments(RequestID );

            return dsRequest;
        }

        public DataSet GetDCILogger(string RequestID,string Operation)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetDCILogger(RequestID, Operation);

            return dsRequest;
        }
       
        //END : Added By Priya For Displaying DCIs Under Query From SPOC on 21st DEC 2010

        // To get Request data

        public DataSet GetRequestsData(int RequestID,bool isTemporaryID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetRequestsData(RequestID, isTemporaryID);

            return dsRequest;
        }

        public DataSet GetRequestsDataAdmin(int RequestID, bool isTemporaryID)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetRequestsDataAdmin(RequestID, isTemporaryID);

            return dsRequest;
        }
       
        // To get Request data

        // To get DCI Detail For Print

        public DataSet GetRequestsDataPrint(int RequestID, string roleid)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetRequestsDataPrint(RequestID, roleid);

            return dsRequest;
        }

        public DataSet GetDCIStatus(int RequestID,int FLG)
        {
            DataSet dsRequest = new DataSet();
            DataAccessLayer DALREQUESTDATA = new DataAccessLayer();
            dsRequest = DALREQUESTDATA.GetDCIStatus(RequestID, FLG);

            return dsRequest;
        }

        // To get DCI Detail For Print
        public void StatusChange(int roleid, int requestno, int userID, int mStatusId)
        {
            DataAccessLayer DALStatus = new DataAccessLayer();
            DALStatus.StatusChangeUR(roleid, requestno, userID, mStatusId);
        }

        public void StatusChange_condition(int roleid, int requestno, int userID, int mStatusId,string comment)
        {
            DataAccessLayer DALStatus = new DataAccessLayer();
            DALStatus.StatusChange_condition(roleid, requestno, userID, mStatusId, comment);
        }

        public void StatusChangetoAccept(int roleid, int requestno, int userID, int mStatusId)
        {
            DataAccessLayer DALStatus = new DataAccessLayer();
            DALStatus.StatusChangeAcc(roleid, requestno, userID, mStatusId);
        }

        public void StatusChangetoReject(int roleid, int requestno, int userID)
        {
            DataAccessLayer DALStatus = new DataAccessLayer();
            DALStatus.StatusChangeRej(roleid, requestno, userID);
        }

        public int CheckLevel(Int32 roleid, Int32 requestno, Int32 userID)
        {
            int result = 0;
            DataAccessLayer DALStatus = new DataAccessLayer();
            result = DALStatus.CheckLevel(roleid, requestno, userID);

            return result;
        }

        public DataSet LoadAllDepartments()
        {
            DataSet dsDept = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsDept = DALStatus.LoadAllDepartments();
            return dsDept;
        }

        public DataSet LoadAllTurbines()
        {
            DataSet dsTurbines = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsTurbines = DALStatus.LoadAllTurbines();
            return dsTurbines;
        }

        public DataSet GET_PLTYPES()
        {
            DataSet dsTurbines = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsTurbines = DALStatus.GET_PLTYPES();
            return dsTurbines;
        }

        public DataSet LoadAllComponents()
        {
            DataSet dsComponents = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsComponents = DALStatus.LoadAllComponents();
            return dsComponents;
        }

        public DataSet LoadAllRejectedResons(int RoleID)
        {
            DataSet DSREQSONS = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            DSREQSONS = DALStatus.LoadRejectedResons(RoleID);
            return DSREQSONS;
        }

        public DataSet LoadAllSubComponents()
        {
            DataSet dsSubComponents = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsSubComponents = DALStatus.LoadAllSubComponents();
            return dsSubComponents;
        }

        public DataSet LoadAllModels()
        {
            DataSet dsModels = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsModels = DALStatus.LoadAllModelVersions();
            return dsModels;
        }

        public DataSet LoadAllRequestTypes(bool newTypes)
        {
            DataSet dsReqTypes = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();

            if (newTypes)
                dsReqTypes = DALStatus.LoadAllRequestTypes_New();
            else
                dsReqTypes = DALStatus.LoadAllRequestTypes();

            return dsReqTypes;
        }

        //Start : Added By Priya For Displaying DCIs Under Query From SPOC on 21st DEC 2010
        public DataSet RequestPerUser(string domain, int Typeid, int IsQueryFromUser,string FromDate,string ToDate)
        {
            DataSet dsReqPerUser = new DataSet();
            DataAccessLayer DALReqPerUSer = new DataAccessLayer();
            dsReqPerUser = DALReqPerUSer.RequestPerUser(domain, Typeid, IsQueryFromUser, FromDate,ToDate);
            return dsReqPerUser;
        }

        public DataSet GetCharterandAssInfo(string EmailID)
        {
            DataSet dsReqPerUser = new DataSet();
            DataAccessLayer DALReqPerUSer = new DataAccessLayer();
            dsReqPerUser = DALReqPerUSer.GetCharterandAssInfo(EmailID);
            return dsReqPerUser;
        }
        //END : Added By Priya For Displaying DCIs Under Query From SPOC on 21st DEC 2010

        public DataSet LoadExcel(int mStatusId)
        {
            DataSet dsLoadExcel = new DataSet();
            DataAccessLayer DALLoadExcel = new DataAccessLayer();
            dsLoadExcel = DALLoadExcel.GetExcelDump(mStatusId);
            return dsLoadExcel;
        }

        /// <summary>
        /// Provide Request Details only ReadOnly Access
        /// Author:Ritesh Saraf; Date: 19 Aug 2010
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="ReqName"></param>
        /// <returns>Request Details</returns>

        public DataSet GetReqReadonly(string FromDate, string ToDate, string ReqName)
        {
            DataSet dsReadOnly = new DataSet();
            DataAccessLayer DALReadOnly = new DataAccessLayer();
            dsReadOnly = DALReadOnly.GetRequestReadOnly(FromDate, ToDate, ReqName);

            return dsReadOnly;
        }

      
        public static DataSet GetDatatoSAP(string DCINO)
        {
            return DataAccessLayer.GetDatatoSAP(DCINO);
        }
        //Added by suraj 

        public DataSet GetProjectPlanDetails(string DCINO)
        {
            return DataAccessLayer.Get_ProjectPlanDetails(DCINO);
        }

        public bool UpdateProjectPlanData(string DCIId, string Revised_Planned_Date, string Extended_Project_Date, string RecharterReason)
        {
            return DataAccessLayer.UpdateProjectPlanData(DCIId, Revised_Planned_Date, Extended_Project_Date, RecharterReason);
        }
        
        public DataSet LoadAllSubComponents(int compondentIds)
        {
            DataSet dsSubComponents = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsSubComponents = DALStatus.LoadAllSubComponents(compondentIds);
            return dsSubComponents;
        }

        public DataSet GET_PLTYPES(string DCI)
        {
            DataSet dsTurbines = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsTurbines = DALStatus.GET_PLTYPES(DCI);
            return dsTurbines;
        }

        public DataSet LoadAllComponents(int deptId)
        {
            DataSet dsComponents = new DataSet();
            DataAccessLayer DALStatus = new DataAccessLayer();
            dsComponents = DALStatus.LoadAllComponents(deptId);
            return dsComponents;
        }
       
    

        public void SaveMailData(string Subject, string To, string Cc, string Bcc)
        {
            try
            {
                DataAccessLayer ObjDAL = new DataAccessLayer();
                ObjDAL.SaveMailData(Subject, To, Cc, Bcc);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet LoadTimeLinesNewClosedReport(string whereCondition)
        {
            DataSet dsLoadExcel = new DataSet();
            DataAccessLayer DALLoadExcel = new DataAccessLayer();
            dsLoadExcel = DALLoadExcel.LoadTimeLinesNewClosedReport(whereCondition);
            return dsLoadExcel;
        }

        public DataSet LoadTimeLinesClosedReport(string whereConditin)
        {
            DataSet dsLoadExcel = new DataSet();
            DataAccessLayer DALLoadExcel = new DataAccessLayer();
            dsLoadExcel = DALLoadExcel.LoadTimeLinesClosedReport(whereConditin);
            return dsLoadExcel;
        }

        public DataSet GetFormControlsData()
        {
            DataSet dataSet = new DataSet();
            DataAccessLayer dal = new DataAccessLayer();
            dataSet = dal.GetFormControlsData();
            return dataSet;
        }

        public static string GetSpocList()
        {
            var result = string.Empty;

            try
            {
                result = ConfigurationManager.AppSettings["SPOCList"].ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("SPOC list not found in app configuration.", ex);
            }

            return result;
        }

        public static bool isUserTPM(string domainId)
        {
            var result = false;

            var tpmList = string.Empty;
            try
            {
                tpmList = ConfigurationManager.AppSettings["TPMList"].ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("TPM list not found in app configuration.", ex);
            }

            result = tpmList.Contains(domainId);

            return result;
        }

        public bool CheckIsLEGAL(string DomainId)
        {
            bool IsSPOC = false;
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "[DCI_CHECK_ISHOD]";
                // string para = DomainId;

                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, DomainId, "@DomainId");
                if (UserDomain == null || UserDomain == "0" || string.IsNullOrEmpty(UserDomain))
                {
                    IsSPOC = false;
                }
                else
                {
                    IsSPOC = true;
                }


                return IsSPOC;
            }
            catch (Exception ex)
            {
                // throw ex;
                return IsSPOC;
            }
        }
        public bool CheckDEPT_HEAD(string DomainId)
        {
            bool IsSPOC = false;
            try
            {
                DataAccessLayer dbservice = new DataAccessLayer();
                DataSet ds = new DataSet();
                string sp_name = "[DCI_CHECK_IS_DEPT_HEAD]";
                // string para = DomainId;

                string UserDomain = "";
                UserDomain = dbservice.ExecuteScalar(sp_name, DomainId, "@DomainId");
                if (UserDomain == null || UserDomain == "0" || string.IsNullOrEmpty(UserDomain))
                {
                    IsSPOC = false;
                }
                else
                {
                    IsSPOC = true;
                }


                return IsSPOC;
            }
            catch (Exception ex)
            {
                // throw ex;
                return IsSPOC;
            }
        }
    }
}