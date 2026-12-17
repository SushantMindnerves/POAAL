using POAALRequests.LogHelpers;
using POAALRequests.Models;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static POAALRequests.Models.CommonConstants;

namespace POAALRequests.DAL
{
    public class RequesterDAL
    {
        DBConnection conn = new DBConnection();

        public List<SelectListItem> GetPOATypesList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();
            SelectListItem dciType1 = new SelectListItem();
            dciType1.Text = "Renewal";
            dciType1.Value = "1";
            selectListItems.Add(dciType1);

            SelectListItem dciType2 = new SelectListItem();
            dciType2.Text = "New POA";
            dciType2.Value = "2";
            selectListItems.Add(dciType2);

            return selectListItems;
        }

        public List<SelectListItem> GetSpecificOrGeneralsList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();

            SelectListItem dciType1 = new SelectListItem();
            dciType1.Text = "Specific";
            dciType1.Value = "1";
            selectListItems.Add(dciType1);

            SelectListItem dciType2 = new SelectListItem();
            dciType2.Text = "General";
            dciType2.Value = "2";
            selectListItems.Add(dciType2);

            return selectListItems;
        }
        public RequestDetails GetUserData(RequestDetails _requestDetail, string DomainID)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainID", SqlDbType=SqlDbType.VarChar, Value=DomainID },
            };

            var dt = conn.ExecuteReader("[POAAL_Get_UserData]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        if (dr != null)
                        {

                            _requestDetail.Name = dr["EmpName"].ToString();
                            _requestDetail.REQUESTER_DOMAIN_ID = dr["DomainId"].ToString();
                            _requestDetail.REQUESTER_EMAIL_ID = dr["EmailId"].ToString();
                            _requestDetail.Address = dr["EmpLocation"].ToString();
                            _requestDetail.Designation = dr["Designation"].ToString();
                            _requestDetail.HODName = dr["MgrName"].ToString();
                            _requestDetail.HODMailId = dr["MgrMailId"].ToString();
                            _requestDetail.HODDomainId = dr["RptManagerDomain"].ToString();
                            _requestDetail.EmpCode = Convert.ToInt64(dr["EmpCode"].ToString());

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return _requestDetail;
        }
        public RequestDetails GetRequestDetails(RequestDetails _requestDetail, long RequestId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@REQUEST_ID", SqlDbType = SqlDbType.BigInt, Value = RequestId }
            };

            var dt = conn.ExecuteReader("[POAAL_GetRequestDetails ]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    if (dr != null)
                    {
                        _requestDetail.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt64(dr["REQUEST_ID"]) : 0;

                        _requestDetail.Name = dr["REQUESTER_NAME"] != DBNull.Value ? dr["REQUESTER_NAME"].ToString() : string.Empty;
                        _requestDetail.FathersName = dr["FathersName"] != DBNull.Value ? dr["FathersName"].ToString() : string.Empty;
                        _requestDetail.REQUESTER_DOMAIN_ID = dr["REQUESTER_DOMAIN_ID"] != DBNull.Value ? dr["REQUESTER_DOMAIN_ID"].ToString() : string.Empty;
                        _requestDetail.REQUESTER_EMAIL_ID = dr["REQUESTER_EMAILID"] != DBNull.Value ? dr["REQUESTER_EMAILID"].ToString() : string.Empty;


                        _requestDetail.BEHALF_REQUESTER_NAME = dr["BEHALF_REQUESTER_NAME"] != DBNull.Value ? dr["BEHALF_REQUESTER_NAME"].ToString() : string.Empty;
                        _requestDetail.BEHALF_REQUESTER_DOMAIN_ID = dr["BEHALF_REQUESTER_DOMAIN_ID"] != DBNull.Value ? dr["BEHALF_REQUESTER_DOMAIN_ID"].ToString() : string.Empty;
                        _requestDetail.BEHALF_REQUESTER_EMAILID = dr["BEHALF_REQUESTER_EMAILID"] != DBNull.Value ? dr["BEHALF_REQUESTER_EMAILID"].ToString() : string.Empty;

                        _requestDetail.STATUS_NAME = dr["STATUS_NAME"] != DBNull.Value ? dr["STATUS_NAME"].ToString() : string.Empty;
                        _requestDetail.Address = dr["Address"] != DBNull.Value ? dr["Address"].ToString() : string.Empty;
                        _requestDetail.Designation = dr["Designation"] != DBNull.Value ? dr["Designation"].ToString() : string.Empty;
                        _requestDetail.EmpCode = dr["EmpCode"] != DBNull.Value ? Convert.ToInt64(dr["EmpCode"]) : 0;
                        _requestDetail.ReasonForIssuance = dr["ReasonForIssuance"] != DBNull.Value ? dr["ReasonForIssuance"].ToString() : string.Empty;
                        _requestDetail.SubjectMatter = dr["SubjectMatter"] != DBNull.Value ? dr["SubjectMatter"].ToString() : string.Empty;
                        _requestDetail.ExistingPOA = dr["ExistingPOA"] != DBNull.Value ? dr["ExistingPOA"].ToString() : string.Empty;
                        _requestDetail.RenewalOrNew = dr["RenewalOrNew"] != DBNull.Value ? Convert.ToInt32(dr["RenewalOrNew"]) : 0;
                        _requestDetail.SpecificOrGeneral = dr["SpecificOrGeneral"] != DBNull.Value ? Convert.ToInt32(dr["SpecificOrGeneral"]) : 0;
                        _requestDetail.TermOfPOA = dr["TermOfPOA"] != DBNull.Value ? dr["TermOfPOA"].ToString() : string.Empty;
                        _requestDetail.HODName = dr["HODName"] != DBNull.Value ? dr["HODName"].ToString() : string.Empty;
                        _requestDetail.HODMailId = dr["HODMailId"] != DBNull.Value ? dr["HODMailId"].ToString() : string.Empty;
                        _requestDetail.HODDomainId = dr["HODDomainId"] != DBNull.Value ? dr["HODDomainId"].ToString() : string.Empty;
                        _requestDetail.HODSTATUS = dr["HODSTATUS"] != DBNull.Value ? Convert.ToInt32(dr["HODSTATUS"]) : 0;
                        _requestDetail.HOD_COMMENT = dr["HOD_COMMENT"] != DBNull.Value ? dr["HOD_COMMENT"].ToString() : string.Empty;
                        _requestDetail.ExstingPOAType = dr["ExstingPOAType"] != DBNull.Value ? dr["ExstingPOAType"].ToString() : string.Empty;
                        _requestDetail.ExstingPOATypeDetails = dr["ExstingPOATypeDetails"] != DBNull.Value ? dr["ExstingPOATypeDetails"].ToString() : string.Empty;
                        _requestDetail.Entity = dr["Entity"] != DBNull.Value ? dr["Entity"].ToString() : string.Empty;
                        _requestDetail.OthersCompanyDetails = dr["OthersCompanyDetails"] != DBNull.Value ? dr["OthersCompanyDetails"].ToString() : string.Empty;

                        // Format HOD_APPROVE_DATE
                        _requestDetail.HOD_APPROVE_DATE = dr["HOD_APPROVE_DATE"] != DBNull.Value ? Convert.ToDateTime(dr["HOD_APPROVE_DATE"]).ToString("dd-MMM-yyyy").ToUpper() : string.Empty;

                        _requestDetail.POAType = dr["POAType"] != DBNull.Value ? dr["POAType"].ToString() : string.Empty;
                        _requestDetail.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"]) : 0;
                        _requestDetail.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"]) : 0;
                        _requestDetail.IS_REQUESTER_APPROVE = dr["IS_REQUESTER_APPROVE"] != DBNull.Value ? Convert.ToInt32(dr["IS_REQUESTER_APPROVE"]) : 0;
                        _requestDetail.SUBMITTED_BY = dr["SUBMITTED_BY"] != DBNull.Value ? dr["SUBMITTED_BY"].ToString() : string.Empty;
                        _requestDetail.UPDATED_BY = dr["UPDATED_BY"] != DBNull.Value ? dr["UPDATED_BY"].ToString() : string.Empty;

                        // Format SUBMITTED_ON
                        _requestDetail.SUBMITTED_BY = dr["SUBMITTED_BY"] != DBNull.Value ? dr["SUBMITTED_BY"].ToString() : string.Empty;
                        _requestDetail.UPDATED_BY = dr["UPDATED_BY"] != DBNull.Value ? dr["UPDATED_BY"].ToString() : string.Empty;
                        _requestDetail.SUBMITTED_ON = dr["SUBMITTED_ON"] != DBNull.Value ? Convert.ToDateTime(dr["SUBMITTED_ON"]) : DateTime.MinValue;
                        _requestDetail.UPDATED_ON = dr["UPDATED_ON"] != DBNull.Value ? Convert.ToDateTime(dr["UPDATED_ON"]) : DateTime.MinValue;

                        _requestDetail.LEGAL_Name = dr["LEGAL_Name"] != DBNull.Value ? dr["LEGAL_Name"].ToString() : string.Empty;
                        _requestDetail.LEGAL_MailId = dr["LEGAL_MailId"] != DBNull.Value ? dr["LEGAL_MailId"].ToString() : string.Empty;
                        _requestDetail.LEGAL_DomainId = dr["LEGAL_DomainId"] != DBNull.Value ? dr["LEGAL_DomainId"].ToString() : string.Empty;
                        _requestDetail.LEGALSTATUS = dr["LEGAL_STATUS"] != DBNull.Value ? Convert.ToInt32(dr["LEGAL_STATUS"]) : 0;
                        _requestDetail.LEGAL_COMMENT = dr["LEGAL_COMMENT"] != DBNull.Value ? dr["LEGAL_COMMENT"].ToString() : string.Empty;

                        // Format LEGAL_APPROVE_DATE
                        _requestDetail.LEGAL_APPROVE_DATE = dr["LEGAL_APPROVE_DATE"] != DBNull.Value ? Convert.ToDateTime(dr["LEGAL_APPROVE_DATE"]).ToString("dd-MMM-yyyy").ToUpper() : string.Empty;
                        _requestDetail.CreatedDate = Convert.ToDateTime(dr["SUBMITTED_ON"]).ToString("dd-MMM-yyyy").ToUpper();

                        _requestDetail.LEGALHOD_Name = dr["LEGAL_HOD_Name"] != DBNull.Value ? dr["LEGAL_HOD_Name"].ToString() : string.Empty;
                        _requestDetail.LEGALHOD_MailId = dr["LEGAL_HOD_MailId"] != DBNull.Value ? dr["LEGAL_HOD_MailId"].ToString() : string.Empty;
                        _requestDetail.LEGALHOD_DomainId = dr["LEGAL_HOD_DomainId"] != DBNull.Value ? dr["LEGAL_HOD_DomainId"].ToString() : string.Empty;
                        _requestDetail.LEGALHODSTATUS = dr["LEGAL_HOD_STATUS"] != DBNull.Value ? Convert.ToInt32(dr["LEGAL_HOD_STATUS"]) : 0;
                        _requestDetail.LEGALHOD_COMMENT = dr["LEGAL_HOD_COMMENT"] != DBNull.Value ? dr["LEGAL_HOD_COMMENT"].ToString() : string.Empty;
                        _requestDetail.ClosingRemark = dr["ClosingRemark"] != DBNull.Value ? dr["ClosingRemark"].ToString() : string.Empty;
                        _requestDetail.ExpiryDate = dr["ExpiryDate"] != DBNull.Value ? dr["ExpiryDate"].ToString() : string.Empty;
                        _requestDetail.RequesterVerifyComment = dr["RequesterVerifyComment"] != DBNull.Value ? dr["RequesterVerifyComment"].ToString() : string.Empty;
                        _requestDetail.DEPTHeadClosingRemark = dr["DEPTHeadClosingRemark"] != DBNull.Value ? dr["DEPTHeadClosingRemark"].ToString() : string.Empty;
                        _requestDetail.LegalTeamClosingRemark = dr["LegalTeamClosingRemark"] != DBNull.Value ? dr["LegalTeamClosingRemark"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryName = dr["AuthorisedSignatoryName"] != DBNull.Value ? dr["AuthorisedSignatoryName"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryDomainId = dr["AuthorisedSignatoryDomainId"] != DBNull.Value ? dr["AuthorisedSignatoryDomainId"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryEmailId = dr["AuthorisedSignatoryEmailId"] != DBNull.Value ? dr["AuthorisedSignatoryEmailId"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryPAName = dr["AuthorisedSignatoryPAName"] != DBNull.Value ? dr["AuthorisedSignatoryPAName"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryPADomainId = dr["AuthorisedSignatoryPADomainId"] != DBNull.Value ? dr["AuthorisedSignatoryPADomainId"].ToString() : string.Empty;
                        _requestDetail.AuthorisedSignatoryPAEmailId = dr["AuthorisedSignatoryPAEmailId"] != DBNull.Value ? dr["AuthorisedSignatoryPAEmailId"].ToString() : string.Empty;
                        _requestDetail.SENTTODEPTHEADCOM = dr["SENTTODEPTHEAD"] != DBNull.Value ? dr["SENTTODEPTHEAD"].ToString() : string.Empty;

                        // Format LEGALHOD_APPROVE_DATE
                        _requestDetail.LEGALHOD_APPROVE_DATE = dr["LEGAL_HOD_APPROVE_DATE"] != DBNull.Value ? Convert.ToDateTime(dr["LEGAL_HOD_APPROVE_DATE"]).ToString("dd-MMM-yyyy").ToUpper() : string.Empty;

                        //Get Query To Initiator Details

                        _requestDetail.QueryToInitiatorRemark = dr["QueryToInitiatorDetails"] != DBNull.Value ? dr["QueryToInitiatorDetails"].ToString() : string.Empty;
                        _requestDetail.ResponseToQuery = dr["ResponseToQuery"] != DBNull.Value ? dr["ResponseToQuery"].ToString() : string.Empty;

                        _requestDetail.QueryToLegalTeamRemark = dr["QueryToLegalTeamDetails"] != DBNull.Value ? dr["QueryToLegalTeamDetails"].ToString() : string.Empty;
                        
                        _requestDetail.ResponseToLegalHODQuery = dr["ResponseToLegalHODQuery"] != DBNull.Value ? dr["ResponseToLegalHODQuery"].ToString() : string.Empty;
                          
                        _requestDetail.DateofSurrender = dr["DateofSurrender"] != DBNull.Value ? dr["DateofSurrender"].ToString() : string.Empty;
                        _requestDetail.isSurrendered = dr["IsDocumentSurrendered"] != DBNull.Value && Convert.ToBoolean(dr["IsDocumentSurrendered"]);
                        //_requestDetail.DeptHead_Query_LegalTeam = dr["DeptHead_Query_LegalTeam"] != DBNull.Value ? dr["DeptHead_Query_LegalTeam"].ToString() : string.Empty;
                        //_requestDetail.LegalTeam_Response_DeptHead = dr["LegalTeam_Response_DeptHead"] != DBNull.Value ? dr["LegalTeam_Response_DeptHead"].ToString() : string.Empty;
                        //_requestDetail.DEPTHEADSTATUS = dr["DEPTHEADSTATUS"] != DBNull.Value ? Convert.ToInt32(dr["DEPTHEADSTATUS"]) : 0;


                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }

            return _requestDetail;
        }

        public List<RequestDetails> GetMyTaskData(UserInfo _UserInfo, string Type)
        {
            // Initialize list to store tasks
            List<RequestDetails> _MyTask = new List<RequestDetails>();

            // Add tasks from various sources
            _MyTask.AddRange(GetHODAppRequest(_UserInfo.DomainID, Type));

            if (_UserInfo.IsLEGAL)
            {
                _MyTask.AddRange(GetLEGALAppRequest(_UserInfo.DomainID, Type));
                _MyTask.AddRange(GetReturnLEGALAppRequest(_UserInfo.DomainID, Type));
                _MyTask.AddRange(GetLEGAL_TEAMAppRequest(_UserInfo.DomainID, Type));
                _MyTask.AddRange(GetLEGAL_TEAMAppSentDEPTHeadRequest(_UserInfo.DomainID, Type));
            }

            _MyTask.AddRange(GetDEPT_HEADAppRequest(_UserInfo.DomainID, Type));
            _MyTask.AddRange(GetLEGALHODAppRequest(_UserInfo.DomainID, Type));
            _MyTask.AddRange(GetRequesterAppRequest(_UserInfo.DomainID, Type));

            // Deduplicate tasks by RequestId and select the one with the greatest ActionBy value

            _MyTask = _MyTask
                .GroupBy(task => task.RequestId)
                .Select(group => group.OrderByDescending(task => task.ActionBy).First()) // Take the one with highest ActionBy
                .OrderByDescending(task => task.RequestId) // Sort by RequestId
                .ToList();


            return _MyTask;
        }

        public List<RequestDetails> GetHODAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();

            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_HOD_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_HOD_REQUESTS_COMPLETED]", lstparam);
            }


            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());

                            if (_eCPDetails.Status == STATUS_BY.HOD)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.HOD);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetLEGALAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();

            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_LEGAL_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_LEGAL_REQUESTS_COMPLETED]", lstparam);
            }


            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();

                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());
                            if ((_eCPDetails.Status == STATUS_BY.LEGAL && _eCPDetails.ON_STAGE == ON_STAGE.LEGAL) || _eCPDetails.ON_STAGE == ON_STAGE.RETURN_LEGAL || _eCPDetails.Status == STATUS_BY.QUERY_TO_LEGALTEAM && _eCPDetails.ON_STAGE == ON_STAGE.LEGAL)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            // _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetReturnLEGALAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();

            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_Return_LEGAL_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_Return_LEGAL_REQUESTS_COMPLETED]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();

                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());

                            if (_eCPDetails.Status == STATUS_BY.QUERYTOLEGALTEAM || _eCPDetails.Status == STATUS_BY.RETURN_LEGAL && _eCPDetails.ON_STAGE == ON_STAGE.RETURN_LEGAL)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.RETURN_LEGAL);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetLEGAL_TEAMAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();


            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_LEGAL_TEAMApp_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_LEGAL_TEAMApp_REQUESTS_COMPLETED]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();

                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());
                            
                            if ((_eCPDetails.Status == STATUS_BY.REQUESTER_AND_LEGAL_TEAM && _eCPDetails.ON_STAGE == ON_STAGE.REQUESTER_AND_LEGAL_TEAM) || (_eCPDetails.Status == STATUS_BY.CLOSING_STAGE && _eCPDetails.ON_STAGE == ON_STAGE.CLOSING_STAGE) ||(_eCPDetails.Status == STATUS_BY.REQUESTVERIFIREDBYREQUESTER && _eCPDetails.ON_STAGE == ON_STAGE.REQUESTVERIFIREDBYREQUESTER))
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }



                            //_eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetLEGAL_TEAMAppSentDEPTHeadRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();


            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_LEGAL_TEAMAppSentDEPTHead_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_LEGAL_TEAMAppSentDEPTHead_REQUESTS_Completed]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();

                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());
                            if (_eCPDetails.Status == STATUS_BY.REQUESTER_AND_LEGAL_TEAM && _eCPDetails.ON_STAGE == ON_STAGE.REQUESTER_AND_LEGAL_TEAM)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }



                            //_eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL);
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetLEGALHODAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();

            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_LEGAL_HOD_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_LEGAL_HOD_REQUESTS_COMPLETED]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());

                            if (_eCPDetails.Status == CommonConstants.STATUS_BY.LEGAL_HOD && _eCPDetails.ON_STAGE == CommonConstants.ON_STAGE.LEGAL_HOD)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL_HOD);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            //_eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.LEGAL_HOD);
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        public List<RequestDetails> GetDEPT_HEADAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };
            List<RequestDetails> ecpDetailsList = new List<RequestDetails>();

            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_DEPT_HEAD_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_DEPT_HEAD_REQUESTS_COMPLETED]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _eCPDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
                            _eCPDetails.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"].ToString());

                            if (_eCPDetails.Status == CommonConstants.STATUS_BY.DEPT_HEAD && _eCPDetails.ON_STAGE == CommonConstants.ON_STAGE.DEPT_HEAD)
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.DEPT_HEAD);
                            }
                            else
                            {
                                _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            //_eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.DEPT_HEAD);
                            ecpDetailsList.Add(_eCPDetails);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return ecpDetailsList;
        }

        //public List<RequestDetails> GetDEPT_HEADAppRequest(string DomainId)
        //{
        //    List<SqlParameter> lstparam = new List<SqlParameter>() {
        //      new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

        //    };
        //    List<RequestDetails> ecpDetailsList = new List<RequestDetails>();
        //    var dt = conn.ExecuteReader("[POAAL_SP_GET_DEPT_HEAD_REQUESTS]", lstparam);

        //    try
        //    {
        //        if (dt.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                DataRow dr = dt.Rows[i];
        //                RequestDetails _eCPDetails = new RequestDetails();
        //                if (dr != null)
        //                {
        //                    _eCPDetails.Status = Convert.ToInt32(dr["Status"].ToString());
        //                    _eCPDetails = GetRequestDetailsFromDr(dr, ActionBy.DEPT_HEAD);
        //                    ecpDetailsList.Add(_eCPDetails);

        //                }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //         Logger.LogException(e);
        //    }
        //    return ecpDetailsList;
        //}

        public List<RequestDetails> GetAllData(UserInfo _UserInfo)
        {
            // Initialize list to store all tasks
            List<RequestDetails> allTasks = new List<RequestDetails>();

            // Add tasks from different sources
            allTasks.AddRange(GetMyTaskData(_UserInfo, "Pending"));

            List<RequestDetails> myInstanceData = GetMyInstanceData(_UserInfo.DomainID, ActionBy.View);
            allTasks.AddRange(myInstanceData);

            List<RequestDetails> allMyTaskData = GetAllMyTask(_UserInfo.DomainID);
            allTasks.AddRange(allMyTaskData);

            // Deduplicate tasks by RequestId and ActionBy
            allTasks = allTasks
                .Distinct(new CustomObjectComparer()) // Use the updated comparer
                .ToList();

            allTasks = allTasks
            .GroupBy(task => task.RequestId)
            .Select(group => group.OrderByDescending(task => task.ActionBy).First()) // Take the one with highest ActionBy
            .OrderByDescending(task => task.RequestId) // Sort by RequestId
            .ToList();

            return allTasks;
        }

        public class CustomObjectComparer : IEqualityComparer<RequestDetails>
        {
            public bool Equals(RequestDetails x, RequestDetails y)
            {
                // Compare objects by Id
                return x.RequestId == y.RequestId;
            }

            public int GetHashCode(RequestDetails obj)
            {
                // Get hash code based on Id
                return obj.RequestId.GetHashCode();
            }
        }

        public List<RequestDetails> GetMyInstanceData(string DomainId, int actionBy = 0)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };


            List<RequestDetails> requestDetailsList = new List<RequestDetails>();
            var dt = conn.ExecuteReader("[POAAL_SP_GET_MY_CREATED_REQUEST]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _requestDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _requestDetails.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"].ToString()) : 0;
                            _requestDetails.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt32(dr["REQUEST_ID"].ToString()) : 0;
                            _requestDetails.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"].ToString()) : 0;

                            if (_requestDetails.Status == CommonConstants.STATUS_BY.DRAFT)
                            {
                                _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.INITIATOR);
                            }
                            else if (_requestDetails.Status == CommonConstants.STATUS_BY.INITIATOR || _requestDetails.ON_STAGE == CommonConstants.ON_STAGE.INITIATOR || _requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_TO_REQUESTER)
                            {
                                _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.INITIATOR);
                            }
                            else
                            {
                                _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            requestDetailsList.Add(_requestDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }

            requestDetailsList = requestDetailsList
               .GroupBy(task => task.RequestId)
               .Select(group => group.OrderByDescending(task => task.ActionBy).First()) // Take the one with highest ActionBy
               .OrderByDescending(task => task.RequestId) // Sort by RequestId
               .ToList();

            return requestDetailsList;
        }

        public List<RequestDetails> GetQueryToRequesterRequestes(int actionBy = 0)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

            };


            List<RequestDetails> requestDetailsList = new List<RequestDetails>();
            var dt = conn.ExecuteReader("[POAAL_SP_GET_QueryToRequester_REQUEST]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _requestDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _requestDetails.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"].ToString()) : 0;
                            _requestDetails.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt32(dr["REQUEST_ID"].ToString()) : 0;
                            _requestDetails.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"].ToString()) : 0;

                            //if (_requestDetails.Status == CommonConstants.STATUS_BY.DRAFT)
                            //{
                            //    _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.INITIATOR);
                            //}
                            //else if (_requestDetails.Status == CommonConstants.STATUS_BY.INITIATOR || _requestDetails.ON_STAGE == CommonConstants.ON_STAGE.INITIATOR || _requestDetails.ON_STAGE == CommonConstants.ON_STAGE.RETURN_TO_REQUESTER)
                            //{
                            //    _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.INITIATOR);
                            //}
                            //else
                            //{
                            _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            //}
                            requestDetailsList.Add(_requestDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return requestDetailsList;
        }

        public List<RequestDetails> GetAllMyTask(string DomainId, int actionBy = 0)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };


            List<RequestDetails> requestDetailsList = new List<RequestDetails>();
            var dt = conn.ExecuteReader("[POAAL_GET_All_Request_My_Task]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _requestDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _requestDetails.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"].ToString()) : 0;
                            _requestDetails.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt32(dr["REQUEST_ID"].ToString()) : 0;
                            _requestDetails.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"].ToString()) : 0;

                            _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.View);

                            requestDetailsList.Add(_requestDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return requestDetailsList;
        }

        public string GetEmails(string ActionType)
        {
            string emails = string.Empty;

            // Define parameters
            List<SqlParameter> lstparam = new List<SqlParameter>
            {
               new SqlParameter { ParameterName = "@ActionType", SqlDbType = SqlDbType.NVarChar, Value = ActionType }
            };

            try
            {
                // Execute the stored procedure
                var dt = conn.ExecuteReader("[dbo].[POAAL_SP_GET_Emails_DEPARMENTWISE]", lstparam);

                // Check if the DataTable has rows
                if (dt != null && dt.Rows.Count > 0)
                {
                    // Extract email from the first row, assuming column name is "Email"
                    //emails = dt.Rows[0]["Emails"]?.ToString() ?? string.Empty;
                    emails = string.Join(",", dt.AsEnumerable().Select(row => row["Emails"]?.ToString().Replace("\t", "").Trim()));

                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }

            return emails;
        }

        public List<RequestDetails> GetRequesterAppRequest(string DomainId, string type)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId },

            };


            List<RequestDetails> requestDetailsList = new List<RequestDetails>();


            // Declare dt as DataTable explicitly
            DataTable dt;

            if (type == "Pending")
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_REQUESTERAPP_REQUESTS]", lstparam);
            }
            else
            {
                dt = conn.ExecuteReader("[POAAL_SP_GET_REQUESTERAPP_REQUESTS_COMPLETED]", lstparam);
            }

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _requestDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _requestDetails.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"].ToString()) : 0;
                            _requestDetails.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt32(dr["REQUEST_ID"].ToString()) : 0;
                            _requestDetails.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"].ToString()) : 0;

                            if (_requestDetails.Status == CommonConstants.STATUS_BY.RETURN_TO_REQUESTER_FOR_VERIFY)
                            {
                                _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.INITIATOR);
                            }

                            else
                            {
                                _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.View);
                            }
                            requestDetailsList.Add(_requestDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return requestDetailsList;
        }

        RequestDetails GetRequestDetailsFromDr(DataRow dr, int ActionBy)
        {
            RequestDetails Details = new RequestDetails();
            try
            {
                Details.RequestId = Convert.ToInt64(dr["REQUEST_ID"]);
                Details.Name = dr["REQUESTER_NAME"].ToString();
                Details.BEHALF_REQUESTER_NAME = dr["BEHALF_REQUESTER_NAME"].ToString();
                Details.Address = dr["Address"].ToString();

                Details.Designation = dr["Designation"].ToString();
                Details.EmpCode = Convert.ToInt64(dr["EmpCode"]);
                Details.ReasonForIssuance = dr["ReasonForIssuance"].ToString();
                Details.SubjectMatter = dr["SubjectMatter"].ToString();
                Details.ExistingPOA = dr["ExistingPOA"].ToString();
                Details.RenewalOrNew = Convert.ToInt32(dr["RenewalOrNew"]);
                Details.SpecificOrGeneral = Convert.ToInt32(dr["SpecificOrGeneral"]);
                Details.TermOfPOA = dr["TermOfPOA"].ToString();
                Details.HODName = dr["HODName"].ToString();
                Details.HODMailId = dr["HODMailId"].ToString();
                Details.HODDomainId = dr["HODDomainId"].ToString();
                Details.ExpiryDate = dr["ExpiryDate"].ToString();
                Details.POAType = dr["POAType"].ToString();
                Details.Status = Convert.ToInt32(dr["Status"]);
                Details.ON_STAGE = Convert.ToInt32(dr["ON_STAGE"]);
                Details.SUBMITTED_BY = dr["SUBMITTED_BY"].ToString();
                Details.STATUS_NAME = dr["STATUS_NAME"].ToString();
                Details.UPDATED_BY = dr["UPDATED_BY"].ToString();
                Details.SUBMITTED_ON = Convert.ToDateTime(dr["SUBMITTED_ON"]);
                Details.CreatedDate = Convert.ToDateTime(dr["SUBMITTED_ON"]).ToString("dd-MMM-yyyy").ToUpper();

                Details.UPDATED_ON = Convert.ToDateTime(dr["UPDATED_ON"]);
                Details.ActionBy = ActionBy;

                return Details;
            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);
                return null;
            }
        }

        public long InsertRequestDetails(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@REQUEST_ID", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@REQUESTER_NAME", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Name ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@REQUESTER_EMAIL_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.REQUESTER_EMAIL_ID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@REQUESTER_DOMAIN_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.REQUESTER_DOMAIN_ID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@FathersName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.FathersName ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_EMAILID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_EMAILID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_NAME", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_NAME ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_DOMAIN_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_DOMAIN_ID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@Address", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Address ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@Designation", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Designation ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@EmpCode", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.EmpCode },
              new SqlParameter { ParameterName = "@ReasonForIssuance", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ReasonForIssuance ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@SubjectMatter", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.SubjectMatter ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@ExistingPOA", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExistingPOA ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@RenewalOrNew", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RenewalOrNew  },
              new SqlParameter { ParameterName = "@SpecificOrGeneral", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.SpecificOrGeneral },
              new SqlParameter { ParameterName = "@TermOfPOA", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.TermOfPOA ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODName ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODMailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODMailId ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODDomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODDomainId ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@POAType", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.POAType ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.Status  },
              new SqlParameter { ParameterName = "@ON_STAGE", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.ON_STAGE },
              new SqlParameter { ParameterName = "@SUBMITTED_BY", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.SUBMITTED_BY ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@UPDATED_BY", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.UPDATED_BY ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@SUBMITTED_ON", SqlDbType = SqlDbType.DateTime, Value = _requestDetail.SUBMITTED_ON },
              new SqlParameter { ParameterName = "@UPDATED_ON", SqlDbType = SqlDbType.DateTime, Value = _requestDetail.UPDATED_ON },
              new SqlParameter { ParameterName = "@ExstingPOAType", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.ExstingPOAType ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@ExstingPOATypeDetails", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExstingPOATypeDetails?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@Entity", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Entity ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@OthersCompanyDetails", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.OthersCompanyDetails ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@RequesterResponse_HOD", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_HOD ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@RequesterResponse_LEGAL", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_LEGAL ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@RequesterResponse_LEGALHOD", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_LEGALHOD ??(object) DBNull.Value},
              new SqlParameter { ParameterName = "@ResponseToQuery", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ResponseToQuery ??(object) DBNull.Value},


            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_InsertOrUpdateRequestDetails]", lstparam);
                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = result + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = result;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.TYPE = 0;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.RoleId = ActionBy.INITIATOR;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.INITIATOR;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }
                InsertActivityLog("Initiator", username, domainId, _requestDetail.Status, result, _requestDetail.ResponseToQuery, "Request RaisedBy Initiator");
            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


                //throw new Exception(Exp.Message);
            }
            return result;
        }

        public long InsertAdminRequestDetails(RequestDetails _requestDetail, int Action, string domainId)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@REQUEST_ID", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@REQUESTER_NAME", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Name ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@FathersName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.FathersName ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@REQUESTER_EMAIL_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.REQUESTER_EMAIL_ID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@REQUESTER_DOMAIN_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.REQUESTER_DOMAIN_ID ?? (object)DBNull.Value },

              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_EMAILID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_EMAILID ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_NAME", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_NAME ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@BEHALF_REQUESTER_DOMAIN_ID", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.BEHALF_REQUESTER_DOMAIN_ID ?? (object)DBNull.Value },


               new SqlParameter { ParameterName = "@Address", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Address ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@Designation", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Designation ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@EmpCode", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.EmpCode },
              new SqlParameter { ParameterName = "@ReasonForIssuance", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ReasonForIssuance ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@SubjectMatter", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.SubjectMatter ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@ExistingPOA", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExistingPOA ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@RenewalOrNew", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RenewalOrNew  },
              new SqlParameter { ParameterName = "@SpecificOrGeneral", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.SpecificOrGeneral },
              new SqlParameter { ParameterName = "@TermOfPOA", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.TermOfPOA ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODName ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODMailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODMailId ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@HODDomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HODDomainId ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@POAType", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.POAType ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.Status  },
              new SqlParameter { ParameterName = "@ON_STAGE", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.ON_STAGE },
              new SqlParameter { ParameterName = "@SUBMITTED_BY", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.SUBMITTED_BY ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@UPDATED_BY", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.UPDATED_BY ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@SUBMITTED_ON", SqlDbType = SqlDbType.DateTime, Value = _requestDetail.SUBMITTED_ON },
              new SqlParameter { ParameterName = "@UPDATED_ON", SqlDbType = SqlDbType.DateTime, Value = _requestDetail.UPDATED_ON },
              new SqlParameter { ParameterName = "@ExstingPOAType", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.ExstingPOAType ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@ExstingPOATypeDetails", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExstingPOATypeDetails?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@Entity", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.Entity ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@OthersCompanyDetails", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.OthersCompanyDetails ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@RequesterResponse_HOD", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_HOD ?? (object)DBNull.Value },
              new SqlParameter { ParameterName = "@RequesterResponse_LEGAL", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_LEGAL ?? (object)DBNull.Value},
              new SqlParameter { ParameterName = "@RequesterResponse_LEGALHOD", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterResponse_LEGALHOD ??(object) DBNull.Value},

              new SqlParameter { ParameterName = "@HODStatus", SqlDbType = SqlDbType.Int, Value = _requestDetail.HODSTATUS  },
              new SqlParameter { ParameterName = "@HODComment", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HOD_COMMENT  ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_STATUS", SqlDbType = SqlDbType.Int, Value = _requestDetail.LEGALSTATUS },
              new SqlParameter { ParameterName = "@LEGAL_DomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_DomainId ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_Name", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_Name ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_MailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_MailId ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_COMMENT", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_COMMENT ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_HOD_DomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_DomainId ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_HOD_MailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_MailId ?? string.Empty },
              new SqlParameter { ParameterName = "@LEGAL_HOD_Name", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_Name ?? string.Empty }

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_InsertOrUpdateAdminRequestDetails]", lstparam);

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


                throw new Exception(Exp.Message);
            }
            return result;
        }

        public List<SelectListItem> GetStatus(int Action = 0)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {
              new SqlParameter { ParameterName="@STATUS_BY", SqlDbType=SqlDbType.Int, Value=Action }
            };

            List<SelectListItem> listItems = new List<SelectListItem>();
            var dt = conn.ExecuteReader("[DCI_GET_STATUS]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        if (dr != null)
                        {
                            SelectListItem listItem = new SelectListItem();
                            listItem.Text = dr["STATUS"].ToString();
                            listItem.Value = dr["STATUS_ID"].ToString();
                            listItems.Add(listItem);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return listItems;
        }

        public long ApproveHODRequestDetails(RequestDetails _requestDetail, int Action, string domainId, string username)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@HODStatus", SqlDbType = SqlDbType.Int, Value = _requestDetail.HODSTATUS  },
              new SqlParameter { ParameterName = "@HODComment", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HOD_COMMENT  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_Update_HOD_POAAL_REQUEST_DETAILS]", lstparam);
                InsertActivityLog("HOD", username, domainId, _requestDetail.HODSTATUS, result, _requestDetail.HOD_COMMENT.ToString(), "Request Approved By HOD");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


                // throw new Exception(Exp.Message);
            }
            return result;
        }

        public long ApproveLegalRequestDetails(RequestDetails _requestDetail, int Action, string domainId, string username, IEnumerable<HttpPostedFileBase> FilesLegalTeam,string fileuploadFolderPath)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
                new SqlParameter { ParameterName = "@LEGAL_STATUS", SqlDbType = SqlDbType.Int, Value = _requestDetail.LEGALSTATUS },
                new SqlParameter { ParameterName = "@LEGAL_DomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_DomainId ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_Name", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_Name ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_MailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_MailId ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_COMMENT", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGAL_COMMENT ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_HOD_DomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_DomainId ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_HOD_MailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_MailId ?? string.Empty },
                new SqlParameter { ParameterName = "@LEGAL_HOD_Name", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_Name ?? string.Empty }
            };

            try
            {

                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_Update_Legal_POAAL_REQUEST_DETAILS]", lstparam);

                if (FilesLegalTeam != null)
                {
                    foreach (var file in FilesLegalTeam)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.TYPE = 0;
                            fileDetailsMaster.RoleId = ActionBy.LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.LEGAL;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }

                if (_requestDetail.LEGALSTATUS == CommonConstants.STATUS_BY.QUERY_TO_REQUESTER)
                {
                    InsertActivityLog("LEGAL", username, domainId, _requestDetail.LEGALSTATUS, result, _requestDetail.LEGAL_COMMENT.ToString(), "Request Sent to Requester for Modification");

                }
                else
                {
                    InsertActivityLog("LEGAL", username, domainId, _requestDetail.LEGALSTATUS, result, _requestDetail.LEGAL_COMMENT.ToString(), "Request Approved By LEGAL");

                }

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long ApproveLegalHODRequestDetails(RequestDetails _requestDetail, int Action, string domainId, string username, IEnumerable<HttpPostedFileBase> FilesLegalHOD, string fileuploadFolderPath)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@LegalHODStatus", SqlDbType = SqlDbType.Int, Value = _requestDetail.LEGALHODSTATUS  },
              new SqlParameter { ParameterName = "@LegalHODComment", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LEGALHOD_COMMENT  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_Update_LegalHOD_POAAL_REQUEST_DETAILS]", lstparam);

                if (FilesLegalHOD != null)
                {
                    foreach (var file in FilesLegalHOD)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;

                            if (_requestDetail.LEGALHODSTATUS == CommonConstants.STATUS_BY.QUERY_TO_LegalTeam)
                            {
                                fileDetailsMaster.TYPE = 1;
                            }
                            else
                            {
                                fileDetailsMaster.TYPE = 0;
                            }
                          
                            fileDetailsMaster.RoleId = ActionBy.LEGAL_HOD;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.LEGAL_HOD;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }
                if (_requestDetail.LEGALHODSTATUS==CommonConstants.STATUS_BY.QUERY_TO_LegalTeam)
                {
                    InsertActivityLog("LEGALHOD", username, domainId, _requestDetail.LEGALHODSTATUS, result, _requestDetail.LEGALHOD_COMMENT.ToString(), "Request Resent By LEGALHOD");

                }
                else {
                    InsertActivityLog("LEGALHOD", username, domainId, _requestDetail.LEGALHODSTATUS, result, _requestDetail.LEGALHOD_COMMENT.ToString(), "Request Approved By LEGALHOD");
                }

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long ApproveReturn_To_RequesterDetails(RequestDetails _requestDetail, int Action, string domainId, string username)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@ReturnRequesterRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.RequesterVerifyComment  },
              new SqlParameter { ParameterName = "@IS_REQUESTER_APPROVE", SqlDbType = SqlDbType.BigInt, Value = CommonConstants.RequesterApprove.Approve  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_RETURN_REQUESTER_REQUEST]", lstparam);
                InsertActivityLog("Initiator", username, domainId, _requestDetail.Status, result, _requestDetail.RequesterVerifyComment.ToString(), "Request Reviwed By Initiator");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long InsertActivityLog(string Role, string username, string DomainId, int Status, long RequestId, string Comments, string Type)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
             new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = RequestId > 0 ? (object)RequestId : DBNull.Value },
             new SqlParameter { ParameterName = "@UserName", SqlDbType = SqlDbType.NVarChar, Value = !string.IsNullOrEmpty(username) ? (object)username : DBNull.Value },
             new SqlParameter { ParameterName = "@LogDescription", SqlDbType = SqlDbType.NVarChar, Value = !string.IsNullOrEmpty(Type) ? (object)Type : DBNull.Value },
             new SqlParameter { ParameterName = "@Comments", SqlDbType = SqlDbType.NVarChar, Value = !string.IsNullOrEmpty(Comments) ? (object)Comments : DBNull.Value },
             new SqlParameter { ParameterName = "@Status", SqlDbType = SqlDbType.Int, Value = Status },
             new SqlParameter { ParameterName = "@Role", SqlDbType = SqlDbType.NVarChar, Value = !string.IsNullOrEmpty(Role) ? (object)Role : DBNull.Value },
             new SqlParameter { ParameterName = "@ActionBy", SqlDbType = SqlDbType.NVarChar, Value = !string.IsNullOrEmpty(DomainId) ? (object)DomainId : DBNull.Value }
            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_InsertActivityLog]", lstparam);
            }
            catch (Exception Exp)                                    
            {
                Logger.LogException(Exp);
            }

            return result;   
        }
        public long Sent_request_To_DEPTHEAD(RequestDetails _requestDetail, int Action, string domainId, string username)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@SENTTODEPTHEAD", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.SENTTODEPTHEADCOM  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_SENT_REQUEST_TO_DEPT_HEAD]", lstparam);
                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.ClosingRemark.ToString(), "Request Sent To DeptHead");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }
        public long ClosedReturn_To_RequesterDetails(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;

            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@LegalTeamClosingRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LegalTeamClosingRemark  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_RETURN_REQUESTER_CLOSED_REQUEST]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.TYPE = 0;
                            fileDetailsMaster.RoleId = ActionBy.LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.REQUESTER_AND_LEGAL_TEAM;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }

                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.LegalTeamClosingRemark.ToString(), "Request Closed By Legal Team");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }
        public long FinalClosedRequestDetails(RequestDetails _requestDetail, int Action, string domainId, string username)
        {
            long result = 0;

            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@DateofSurrender", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.DateofSurrender  },
              new SqlParameter { ParameterName = "@isSurrendered", SqlDbType = SqlDbType.Bit, Value = _requestDetail.isSurrendered  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_FINAL_CLOSED_REQUEST]", lstparam);

              

                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, "Documents have been surrendered by the Legal Team.", "Documents have been surrendered by the Legal Team.");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long CloseRequest(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@ClosingRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ClosingRemark  },
              new SqlParameter { ParameterName = "@ExpiryDate", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExpiryDate  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_CLOSE_REQUEST]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.RoleId = ActionBy.RETURN_LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.RETURN_LEGAL;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long LegalRequestUpdateData(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

               new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
               new SqlParameter { ParameterName = "@AuthorisedSignatoryDomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryDomainId ?? "" },
               new SqlParameter { ParameterName = "@AuthorisedSignatoryEmailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryEmailId},
               new SqlParameter { ParameterName = "@AuthorisedSignatoryName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryName },
               new SqlParameter { ParameterName = "@AuthorisedSignatoryPADomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPADomainId  ?? ""},
               new SqlParameter { ParameterName = "@AuthorisedSignatoryPAEmailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPAEmailId  ?? ""},
               new SqlParameter { ParameterName = "@AuthorisedSignatoryPAName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPAName ?? "" },
               new SqlParameter { ParameterName = "@LegalRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ClosingRemark },
               new SqlParameter { ParameterName = "@ExpiryDate", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExpiryDate  },
               //new SqlParameter { ParameterName = "@LegalTeam_Response_DeptHead", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LegalTeam_Response_DeptHead ?? "" },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_LEGALUPDATE_REQUEST]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.TYPE = 0;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.RoleId = ActionBy.RETURN_LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.RETURN_LEGAL;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }

                    }

                }
                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.ClosingRemark.ToString(), "Request sent to initiator for Review");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }
        public long LegalRequestSentBackToRequester(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

               new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
                 new SqlParameter { ParameterName = "@LegalRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ClosingRemark },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_SENDBACKTOREQUESTER_REQUEST]", lstparam);

                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.ClosingRemark.ToString(), "Request sent back to Requester");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }


        public long RejectRequest(long RequestId,string rejectReason, UserInfo userInfo)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

               new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = RequestId > 0 ? (object)RequestId : 0 },
               new SqlParameter { ParameterName = "@RejectReason", SqlDbType = SqlDbType.VarChar, Value = rejectReason },
               new SqlParameter { ParameterName = "@CreatedBy", SqlDbType = SqlDbType.VarChar, Value = userInfo.DomainID }
            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("POAAL_REJECT_REQUEST", lstparam);

                InsertActivityLog("LEGAL", userInfo.Name, userInfo.DomainID, 24, result, rejectReason, "Request Rejected by Legal");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long RequestSentBackToRequesterbyHOD(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

               new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
               new SqlParameter { ParameterName = "@HodRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.HOD_COMMENT },
               new SqlParameter { ParameterName = "@HODStatus", SqlDbType = SqlDbType.Int, Value = _requestDetail.HODSTATUS  },


            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_SENDBACKTOREQUESTER_REQUEST_HOD]", lstparam);

                InsertActivityLog("HOD", username, domainId, _requestDetail.Status, result, _requestDetail.HOD_COMMENT.ToString(), "Request sent back to Requester");

            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }


        public long SentRequestDirectToDEPTHEADData(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@AuthorisedSignatoryDomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryDomainId ?? "" },
              new SqlParameter { ParameterName = "@AuthorisedSignatoryEmailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryEmailId},
              new SqlParameter { ParameterName = "@AuthorisedSignatoryName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryName },
              new SqlParameter { ParameterName = "@AuthorisedSignatoryPADomainId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPADomainId  ?? ""},
              new SqlParameter { ParameterName = "@AuthorisedSignatoryPAEmailId", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPAEmailId  ?? ""},
              new SqlParameter { ParameterName = "@AuthorisedSignatoryPAName", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.AuthorisedSignatoryPAName ?? "" },
              //new SqlParameter { ParameterName = "@LegalTeam_Response_DeptHead", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.LegalTeam_Response_DeptHead ?? "" },
              new SqlParameter { ParameterName = "@LegalRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ClosingRemark },
              new SqlParameter { ParameterName = "@ExpiryDate", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExpiryDate  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_SENT_REQUEST_To_DIRECT_DEPT_HEAD]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.TYPE = 0;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.RoleId = ActionBy.RETURN_LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.RETURN_LEGAL;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }

                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.ClosingRemark.ToString(), "Request sent to AuthorisedSignatory for Approval");
            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long DeparmentHODRequestUpdateData(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@DEPTHeadClosingRemark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.DEPTHeadClosingRemark},
              //new SqlParameter { ParameterName = "@DEPTHEADSTATUS", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.DEPTHEADSTATUS}

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_DEPTHEAD_REQUEST]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.TYPE = 1;
                            fileDetailsMaster.RoleId = ActionBy.DEPT_HEAD;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.DEPT_HEAD;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }


                InsertActivityLog("DeptHead", username, domainId, _requestDetail.Status, result, _requestDetail.DEPTHeadClosingRemark.ToString(), "Request Approved By Authorised Signatory");


            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public long ReviewReturnRequest(RequestDetails _requestDetail, int Action, string domainId, IEnumerable<HttpPostedFileBase> Files, string fileuploadFolderPath, string username)
        {
            long result = 0;
            FileDetailsMaster fileDetailsMaster = new FileDetailsMaster();

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {

              new SqlParameter { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _requestDetail.RequestId > 0 ? (object)_requestDetail.RequestId : 0 },
              new SqlParameter { ParameterName = "@Remark", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ClosingRemark  },
              new SqlParameter { ParameterName = "@ExpiryDate", SqlDbType = SqlDbType.VarChar, Value = _requestDetail.ExpiryDate  },

            };

            try
            {
                // Execute the stored procedure and get the result
                result = conn.ExecuteScalar("[POAAL_RETURN_TO_REQUESTER_REQUEST]", lstparam);

                if (Files != null)
                {
                    foreach (var file in Files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = _requestDetail.RequestId + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fileuploadFolderPath, fileName);
                            file.SaveAs(filePath);
                            long fileSizeInBytes = new FileInfo(filePath).Length;
                            double fileSizeInKb = (double)fileSizeInBytes / 1024;

                            string formattedFileSize = fileSizeInKb.ToString("0.00") + " KB";

                            // Save the file to the server
                            file.SaveAs(filePath);
                            fileDetailsMaster.DomainId = domainId;
                            fileDetailsMaster.FilePath = filePath;
                            fileDetailsMaster.RequestId = _requestDetail.RequestId;
                            fileDetailsMaster.FileName = fileName;
                            fileDetailsMaster.FileSize = formattedFileSize;
                            fileDetailsMaster.RoleId = ActionBy.RETURN_LEGAL;
                            fileDetailsMaster.ON_STAGE = CommonConstants.ON_STAGE.RETURN_LEGAL;

                            var fileId = InsertFileDetails(fileDetailsMaster);


                        }
                    }

                }

                InsertActivityLog("LEGAL", username, domainId, _requestDetail.Status, result, _requestDetail.ClosingRemark.ToString(), "Request Sent to Requester For Verfication");
            }
            catch (Exception Exp)
            {
                Logger.LogException(Exp);


            }
            return result;
        }

        public UserInfo GetHODNAMESUserData(string DomainID)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                //new SqlParameter { ParameterName="@DomainID", SqlDbType=SqlDbType.VarChar, Value=DomainID },
            };
            UserInfo userInfo = new UserInfo();
            var dt = conn.ExecuteReader("[POAAL_Get_UserData]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        if (dr != null)
                        {

                            userInfo.HODName = dr["HOD_Name"].ToString();
                            userInfo.HODMailId = dr["HOD_Email"].ToString();
                            userInfo.HODDomainId = dr["HOD_DomainID"].ToString();

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return userInfo;
        }

        public long InsertFileDetails(FileDetailsMaster objRequester)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>() {

              new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.VarChar, Value=objRequester.DomainId ?? "" },
              new SqlParameter { ParameterName="@FilePath", SqlDbType=SqlDbType.VarChar, Value=objRequester.FilePath ?? "" },
              new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.VarChar, Value=objRequester.RequestId  },
              new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.VarChar, Value=objRequester.FileName ?? "" },
              new SqlParameter { ParameterName="@FileSize", SqlDbType=SqlDbType.VarChar, Value=objRequester.FileSize ?? "" },
              new SqlParameter { ParameterName="@RoleId", SqlDbType=SqlDbType.Int, Value=objRequester.RoleId},
              new SqlParameter { ParameterName="@Type", SqlDbType=SqlDbType.Int, Value=objRequester.TYPE},
              new SqlParameter { ParameterName="@ON_STAGE", SqlDbType=SqlDbType.Int, Value=objRequester.ON_STAGE},

            };

            try
            {
                result = conn.ExecuteScalar("[POAAL_SP_INSERT_FILE_DETAILS]", lstparam);
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return result;
        }

        public List<FileDetailsMaster> GetECPFiles(long RequestId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>() {

                new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value=RequestId},

            };

            List<FileDetailsMaster> FilesDetailsList = new List<FileDetailsMaster>();
            var dt = conn.ExecuteReader("[POAAL_GET_FILES_ON_REQUEST_ID]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        FileDetailsMaster _fileDetail = new FileDetailsMaster();
                        if (dr != null)
                        {
                            _fileDetail.Id = dr["Id"] != DBNull.Value && !string.IsNullOrEmpty(dr["Id"].ToString()) ? Convert.ToInt32(dr["Id"]) : 0;
                            _fileDetail.RequestId = dr["RequestId"] != DBNull.Value && !string.IsNullOrEmpty(dr["RequestId"].ToString()) ? Convert.ToInt32(dr["RequestId"]) : 0;
                            _fileDetail.DomainId = dr["DomainId"] != DBNull.Value ? dr["DomainId"].ToString() : string.Empty;
                            _fileDetail.FileName = dr["FileName"] != DBNull.Value ? dr["FileName"].ToString() : string.Empty;
                            _fileDetail.FilePath = dr["FilePath"] != DBNull.Value ? dr["FilePath"].ToString() : string.Empty;
                            _fileDetail.FileSize = dr["FileSize"] != DBNull.Value ? dr["FileSize"].ToString() : string.Empty;
                            _fileDetail.EmpName = dr["EmpName"] != DBNull.Value ? dr["EmpName"].ToString() : string.Empty;
                            _fileDetail.Role = (Convert.ToInt32(dr["TYPE"]) == 1) ? "DEPTHEAD" : "LEGALTEAM";
                            _fileDetail.STATUS_NAME = dr["STATUS_NAME"] != DBNull.Value ? dr["STATUS_NAME"].ToString() : string.Empty;
                            _fileDetail.RoleId = dr["RoleId"] != DBNull.Value && !string.IsNullOrEmpty(dr["RoleId"].ToString()) ? Convert.ToInt32(dr["RoleId"]) : 0;
                            _fileDetail.ON_STAGE = dr["ON_STAGE"] != DBNull.Value && !string.IsNullOrEmpty(dr["ON_STAGE"].ToString()) ? Convert.ToInt32(dr["ON_STAGE"]) : 0;
                            _fileDetail.TYPE = dr["TYPE"] != DBNull.Value && !string.IsNullOrEmpty(dr["TYPE"].ToString()) ? Convert.ToInt32(dr["TYPE"]) : 0;

                            FilesDetailsList.Add(_fileDetail);
                        }
                    }

                }
            }

            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return FilesDetailsList;
        }

        public long DeleteFiles(int id, long RequestId)
        {
            long result = 0;
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@Id", SqlDbType=SqlDbType.Int, Value=id },
                new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value=RequestId },
            };
            try
            {
                result = conn.ExecuteScalar("[POAAL_SP_DELETE_FILE_DETAILS]", lstparam);
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return result;
        }


        public DataTable GetMailTemplates(long TicketId)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@TicketId", SqlDbType = SqlDbType.BigInt, Value= TicketId }
            };
            return conn.ExecuteReader("Usp_Get_MailTemplates", Input);
        }

        // Getting reporting manager details using Employee name

        //Get Entity List Data for drop down from store procedure

        public List<EntityModel> GetCompanyList()
        {
            List<EntityModel> companyList = new List<EntityModel>();
            var dt = conn.ExecuteReader("POAAL_GET_ActiveEntities");

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        // Create an instance of EntityModel
                        EntityModel entity = new EntityModel
                        {
                            CompanyID = dr["CompanyID"] != DBNull.Value ? Convert.ToInt32(dr["CompanyID"]) : 0,
                            CompanyName = dr["CompanyName"] != DBNull.Value ? dr["CompanyName"].ToString() : string.Empty
                        };

                        // Add the created entity to the list
                        companyList.Add(entity);
                    }
                }
            }
            catch (Exception e)
            {
                // Log the exception if logging is set up
                // Logger.LogException(e);
            }
            return companyList;  // Return the list of companies
        }

        public List<EntityModel> GetCompanydataCount()
        {
            List<EntityModel> companyList = new List<EntityModel>();
            var dt = conn.ExecuteReader("GetCompanydataCount");

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        // Create an instance of EntityModel
                        EntityModel entity = new EntityModel
                        {
                            CompanyID = dr["CompanyID"] != DBNull.Value ? Convert.ToInt32(dr["CompanyID"]) : 0,
                            Count = dr["EntityCount"] != DBNull.Value ? Convert.ToInt32(dr["EntityCount"]) : 0,
                            CompanyName = dr["CompanyName"] != DBNull.Value ? dr["CompanyName"].ToString() : string.Empty

                        };

                        // Add the created entity to the list
                        companyList.Add(entity);
                    }
                }
            }
            catch (Exception e)
            {
                // Log the exception if logging is set up
                // Logger.LogException(e);
            }
            return companyList;  // Return the list of companies
        }

        public List<POA> GetPOAALdataCount()
        {
            List<POA> companyList = new List<POA>();
            var dt = conn.ExecuteReader("GetPOAALdataCount");

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        // Create an instance of EntityModel
                        POA entity = new POA
                        {
                            TypeCount = dr["TypeCount"] != DBNull.Value ? Convert.ToInt32(dr["TypeCount"]) : 0,
                            POAName = dr["POAType"] != DBNull.Value ? dr["POAType"].ToString() : string.Empty

                        };

                        // Add the created entity to the list
                        companyList.Add(entity);
                    }
                }
            }
            catch (Exception e)
            {
                // Log the exception if logging is set up
                // Logger.LogException(e);
            }
            return companyList;  // Return the list of companies
        }

        public List<RequestDetails> GetAllRequest(int RequestId = 0, string SubjectMatter = "", string Name = "", string Keyword = "", string FromDate = "", string ToDate = "")
        {
            List<SqlParameter> lstparam = new List<SqlParameter>();

            if (RequestId > 0)
                lstparam.Add(new SqlParameter("@RequestId", RequestId));

            if (!string.IsNullOrEmpty(SubjectMatter))
                lstparam.Add(new SqlParameter("@SubjectMatter", SubjectMatter));

            if (!string.IsNullOrEmpty(Name))
                lstparam.Add(new SqlParameter("@Name", Name));

            if (!string.IsNullOrEmpty(Keyword))
                lstparam.Add(new SqlParameter("@Keyword", Keyword));

            if (!string.IsNullOrEmpty(FromDate))
                lstparam.Add(new SqlParameter("@FromDate", FromDate));

            if (!string.IsNullOrEmpty(ToDate))
                lstparam.Add(new SqlParameter("@ToDate", ToDate));

            List<RequestDetails> requestDetailsList = new List<RequestDetails>();
            var dt = conn.ExecuteReader("[dbo].[POAAL_SP_GET_ALL_REQUESTS]", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];
                        RequestDetails _requestDetails = new RequestDetails();
                        if (dr != null)
                        {
                            _requestDetails.ON_STAGE = dr["ON_STAGE"] != DBNull.Value ? Convert.ToInt32(dr["ON_STAGE"]) : 0;
                            _requestDetails.RequestId = dr["REQUEST_ID"] != DBNull.Value ? Convert.ToInt32(dr["REQUEST_ID"]) : 0;
                            _requestDetails.Status = dr["Status"] != DBNull.Value ? Convert.ToInt32(dr["Status"]) : 0;

                            _requestDetails = GetRequestDetailsFromDr(dr, ActionBy.View);

                            requestDetailsList.Add(_requestDetails);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                // Logger.LogException(e);
            }
            return requestDetailsList;
        }

        public DataTable GetAllRequestforDump(int RequestId = 0, string SubjectMatter = "", string Name = "", string Keyword = "", string FromDate = "", string ToDate = "")
        {
            List<SqlParameter> lstparam = new List<SqlParameter>();
            DataTable dt = new DataTable();
            if (RequestId > 0)
                lstparam.Add(new SqlParameter("@RequestId", RequestId));

            if (!string.IsNullOrEmpty(SubjectMatter))
                lstparam.Add(new SqlParameter("@SubjectMatter", SubjectMatter));

            if (!string.IsNullOrEmpty(Name))
                lstparam.Add(new SqlParameter("@Name", Name));

            if (!string.IsNullOrEmpty(Keyword))
                lstparam.Add(new SqlParameter("@Keyword", Keyword));

            if (!string.IsNullOrEmpty(FromDate))
                lstparam.Add(new SqlParameter("@FromDate", FromDate));

            if (!string.IsNullOrEmpty(ToDate))
                lstparam.Add(new SqlParameter("@ToDate", ToDate));

            List<RequestDetails> requestDetailsList = new List<RequestDetails>();

            try
            {
                dt = conn.ExecuteReader("[dbo].[POAAL_SP_GET_ALL_REQUESTS_FOR_DUMP]", lstparam);
            }

            catch (Exception e)
            {
                // Logger.LogException(e);
            }
            return dt;
        }

        public List<ActivityLog> GetActivityLog(long RequestId)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
               new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value=RequestId}
            };

            List<ActivityLog> listItems = new List<ActivityLog>();
            var dt = conn.ExecuteReader("[dbo].[POAAL_GetActivityLog]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        // Map the DataRow to an ActivityLog object
                        ActivityLog listItem = new ActivityLog
                        {
                            RequestId = dr["RequestId"] != DBNull.Value
                                ? Convert.ToInt32(dr["RequestId"])
                                : 0,
                            ActivityDate = dr["ActivityDate"] != DBNull.Value
                                ? DateTime.Parse(dr["ActivityDate"].ToString()).ToString("dd-MMM-yyyy HH:mm:ss")
                                : string.Empty,
                            UserName = dr["UserName"] != DBNull.Value
                                ? dr["UserName"].ToString()
                                : string.Empty,
                            Role = dr["Role"] != DBNull.Value
                                ? dr["Role"].ToString()
                                : string.Empty,
                            Comments = dr["Comments"] != DBNull.Value
                                ? dr["Comments"].ToString()
                                : "NA",
                            Status =
                            dr["Status"] != DBNull.Value
                                ? dr["Status"].ToString()
                                : string.Empty,
                            ActionBy = dr["ActionBy"] != DBNull.Value
                                ? dr["ActionBy"].ToString()
                                : string.Empty,
                            LogDescription = dr["LogDescription"] != DBNull.Value
                                ? dr["LogDescription"].ToString()
                                : string.Empty
                        };

                        // Add the mapped object to the list
                        listItems.Add(listItem);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogException(e);
            }
            return listItems;
        }


    }
}