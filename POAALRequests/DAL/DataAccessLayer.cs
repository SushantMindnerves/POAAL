using POAALRequests.Models;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace POAALRequests.DAL
{
    public class DataAccessLayer
    {
        public static SqlConnection dbcon = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionStringSQL"].ConnectionString);

        public DataAccessLayer()
        {
        }

        private static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionStringSQL"].ConnectionString);
        }

        //public bool UpdateassRequeststatus(Requester objRequester)
        //{
        //    SqlConnection dbcon = GetSqlConnection();
        //    ArrayList arrchangerequest = new ArrayList();

        //    arrchangerequest.Add(new Object[] { "@mREQUEST_ID", objRequester.RequestID });
        //    arrchangerequest.Add(new Object[] { "@mRoleId", objRequester.Action });
        //    arrchangerequest.Add(new Object[] { "@mUserID", objRequester.DepartmentID });
        //    arrchangerequest.Add(new Object[] { "@mChange", objRequester.Change });
        //    arrchangerequest.Add(new Object[] { "@mMail", objRequester.Requester_Attach1 });
        //    arrchangerequest.Add(new Object[] { "@mDate", objRequester.Requester_Attach2 });
        //    arrchangerequest.Add(new Object[] { "@mComm", objRequester.Requester_Attach3 });
        //    arrchangerequest.Add(new Object[] { "@mPL_Type", objRequester.MTypeofPL });
        //    arrchangerequest.Add(new Object[] { "@mPL_Segment", objRequester.MPLSegment });

        //    try
        //    {
        //        return CommonDBFunctions.ExecuteNonQuery("DCI_SP_REQUEST_STATUS_UPDATE", arrchangerequest, dbcon);
        //    }
        //    catch (Exception Exp)
        //    {
        //        throw new Exception(Exp.Message);
        //    }
        //}

        public string ExecuteScalar(string SP_name, string para, string paramName = null)
        {
            string value = "";

            if (dbcon.State == ConnectionState.Connecting || dbcon.State == ConnectionState.Open)
                dbcon.Close();

            dbcon.Open();
            SqlCommand dbcmd = new SqlCommand(SP_name, dbcon);
            dbcmd.CommandType = CommandType.StoredProcedure;

            if (paramName == null)
                dbcmd.Parameters.AddWithValue("@mDOMAINID", para);
            else
                dbcmd.Parameters.AddWithValue(paramName, para);

            try
            {
                var val=dbcmd.ExecuteScalar();
                value = val!=null?val.ToString():"0";
            }
            catch
            {
                value = "1";
            }
            dbcon.Close();

            return value;
        }

        public string ExecuteScalar(string SP_name, int para, string paramName = null)
        {
            if (dbcon.State != ConnectionState.Closed)
                dbcon.Close();
            dbcon.Open();

            string value = "";

            SqlCommand dbcmd = new SqlCommand(SP_name, dbcon);
            dbcmd.CommandType = CommandType.StoredProcedure;

            if (paramName == null)
                dbcmd.Parameters.AddWithValue("@mDOMAINID", para);
            else
                dbcmd.Parameters.AddWithValue(paramName, para);

            try
            {
                value = dbcmd.ExecuteScalar().ToString();
            }
            catch
            {
                value = "1";
            }

            dbcon.Close();

            return value;
        }

        public string ExecuteScalar(string SP_name, int para, int Tur)
        {
            if (dbcon.State != ConnectionState.Closed)
                dbcon.Close();
            dbcon.Open();

            string value = "";
            SqlCommand dbcmd = new SqlCommand(SP_name, dbcon);
            dbcmd.CommandType = CommandType.StoredProcedure;
            dbcmd.Parameters.AddWithValue("@mDOMAINID", para);
            dbcmd.Parameters.AddWithValue("@mTur", Tur);

            try
            {
                value = dbcmd.ExecuteScalar().ToString();
            }
            catch
            {
                value = "1";
            }
            dbcon.Close();

            return value;
        }

        public static bool LogEmailToDB(string dciNo, string from, string to, string cc, string bcc, string subject, string exception)
        {
            var result = false;

            using (var dbcon = GetSqlConnection())
            {
                var parameters = new ArrayList();
                parameters.Add(new Object[] { "@dciNo", dciNo });
                parameters.Add(new Object[] { "@portal", "DCI" });
                parameters.Add(new Object[] { "@from", from });
                parameters.Add(new Object[] { "@to", to });
                parameters.Add(new Object[] { "@cc", cc });
                parameters.Add(new Object[] { "@bcc", bcc });
                parameters.Add(new Object[] { "@subject", subject });
                parameters.Add(new Object[] { "@exception", exception });

                result = CommonDBFunctions.ExecuteNonQuery("[dbo].[DCI_UPDATE_MAILDATA]", parameters, dbcon);
            }

            return result;
        }



        public int GetMaxofRequestNo()
        {
            try
            {
                return CommonDBFunctions.ExecuteScalar("DCI_SP_MAX_DCIREQUESTNO");
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        /// <summary>
        /// Added by Priya for DCi reallocation on 22-dec-2010
        /// </summary>
        /// <param name="objFirstFilter"></param>
        /// <returns></returns>
        public bool UpdateDepartment(int mRequestID, int mDEPARTMENT)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrupdatefirst = new ArrayList();

            arrupdatefirst.Add(new Object[] { "@mRequestID", mRequestID });
            arrupdatefirst.Add(new Object[] { "@mDEPARTMENT", mDEPARTMENT });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATE_DEPARTMENT", arrupdatefirst, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

      
        //public bool UpdateForTPM(TPM objTPM)
        //{
        //    SqlConnection dbcon = GetSqlConnection();
        //    ArrayList arrupdatetpm = new ArrayList();

        //    arrupdatetpm.Add(new Object[] { "@mRequestID", objTPM.RequestID });
        //    arrupdatetpm.Add(new Object[] { "@mHighFeasibility", objTPM.TechFeasibility });
        //    arrupdatetpm.Add(new Object[] { "@mComment", objTPM.HighFeasibility });
        //    arrupdatetpm.Add(new Object[] { "@mReestimatetsg", objTPM.Re_Estimate });
        //    arrupdatetpm.Add(new Object[] { "@mReestimatepd", objTPM.Re_EstimatePD });
        //    arrupdatetpm.Add(new Object[] { "@mExtCost ", objTPM.Material_Cost });
        //    arrupdatetpm.Add(new Object[] { "@mTestCost", objTPM.Resource });
        //    arrupdatetpm.Add(new Object[] { "@mRollCost", objTPM.Testing });
        //    arrupdatetpm.Add(new Object[] { "@mTimeCompletion", objTPM.Time_Completion });
        //    arrupdatetpm.Add(new Object[] { "@mTimeEstimate", objTPM.Time_Estimate });
        //    arrupdatetpm.Add(new Object[] { "@mCostImpact", objTPM.Cost_Impact });
        //    arrupdatetpm.Add(new Object[] { "@mIncreaseper", objTPM.Increase_Per });
        //    arrupdatetpm.Add(new Object[] { "@mTurbine2", objTPM.Turbine2 });
        //    arrupdatetpm.Add(new Object[] { "@mOtherProduct", objTPM.Products });
        //    arrupdatetpm.Add(new Object[] { "@mIncreaseexp", objTPM.Increase_Exp });
        //    arrupdatetpm.Add(new Object[] { "@mSBU", objTPM.SBU });
        //    arrupdatetpm.Add(new Object[] { "@mNonfinImpact", objTPM.Nonfin_Impact });
        //    arrupdatetpm.Add(new Object[] { "@mUserID", objTPM.UserID });
        //    arrupdatetpm.Add(new Object[] { "@mReason", objTPM.Comment });
        //    arrupdatetpm.Add(new Object[] { "@mFile", objTPM.Filebrowse });
        //    arrupdatetpm.Add(new Object[] { "@mProj", objTPM.ProjType });
        //    arrupdatetpm.Add(new Object[] { "@mRemTPM", objTPM.Remark });
        //    arrupdatetpm.Add(new Object[] { "@mRejReason", objTPM.MRejReason });
        //    arrupdatetpm.Add(new Object[] { "MTPM_APPL_TCN", objTPM.MTPM_APPL_TCN });
        //    arrupdatetpm.Add(new Object[] { "MTPM_APPL_ECI", objTPM.MTPM_APPL_ECI });
        //    arrupdatetpm.Add(new Object[] { "MTPM_APPL_BOTH", objTPM.MTPM_APPL_BOTH });
        //    arrupdatetpm.Add(new Object[] { "@mProjectNo", objTPM.MProjecNo });
        //    arrupdatetpm.Add(new Object[] { "@mchangeType", objTPM.MChangeType });
        //    arrupdatetpm.Add(new Object[] { "@mChange", objTPM.Change });
        //    arrupdatetpm.Add(new Object[] { "@mDCIType", objTPM.MDCIType });
        //    arrupdatetpm.Add(new Object[] { "@mReqType", objTPM.RequestNo });
        //    arrupdatetpm.Add(new Object[] { "@mAdditional_Days", objTPM.AdditionalDays });
        //    /*added by kirti - start*/
        //    arrupdatetpm.Add(new Object[] { "@mISDCIDesignIssueTPM", objTPM.ISDCIDesignIssueTPM });
        //    arrupdatetpm.Add(new Object[] { "@mDCIDesignIssueReasonTPM", objTPM.DCIDesignIssueReasonTPM });
        //    /*added by kirti - end*/

        //    try
        //    {
        //        return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATE_TPM", arrupdatetpm, dbcon);
        //    }
        //    catch (Exception Exp)
        //    {
        //        throw new Exception(Exp.Message);
        //    }
        //}

        //public bool UpdateTPMADMIN(TPM objTPM)
        //{
        //    SqlConnection dbcon = GetSqlConnection();
        //    ArrayList arrupdatetpm = new ArrayList();

        //    arrupdatetpm.Add(new Object[] { "@mRequestID", objTPM.RequestID });
        //    arrupdatetpm.Add(new Object[] { "@mHighFeasibility", objTPM.TechFeasibility });
        //    arrupdatetpm.Add(new Object[] { "@mComment", objTPM.HighFeasibility });
        //    arrupdatetpm.Add(new Object[] { "@mReestimatetsg", objTPM.Re_Estimate });
        //    arrupdatetpm.Add(new Object[] { "@mReestimatepd", objTPM.Re_EstimatePD });
        //    arrupdatetpm.Add(new Object[] { "@mExtCost", objTPM.Material_Cost });
        //    arrupdatetpm.Add(new Object[] { "@mTestCost", objTPM.Resource });
        //    arrupdatetpm.Add(new Object[] { "@mRollCost", objTPM.Testing });
        //    arrupdatetpm.Add(new Object[] { "@mTimeCompletion", objTPM.Time_Completion });
        //    arrupdatetpm.Add(new Object[] { "@mTimeEstimate", objTPM.Time_Estimate });
        //    arrupdatetpm.Add(new Object[] { "@mCostImpact", objTPM.Cost_Impact });
        //    //arrupdatetpm.Add(new Object[] { "@mtpm_turbine1", objTPM.Turbine1 });
        //    arrupdatetpm.Add(new Object[] { "@mIncreaseper", objTPM.Increase_Per });
        //    arrupdatetpm.Add(new Object[] { "@mTurbine2", objTPM.Turbine2 });
        //    arrupdatetpm.Add(new Object[] { "@mOtherProduct", objTPM.Products });
        //    arrupdatetpm.Add(new Object[] { "@mIncreaseexp", objTPM.Increase_Exp });
        //    arrupdatetpm.Add(new Object[] { "@mSBU", objTPM.SBU });
        //    arrupdatetpm.Add(new Object[] { "@mNonFinImpact", objTPM.Nonfin_Impact });
        //    arrupdatetpm.Add(new Object[] { "@mUserID", objTPM.UserID });
        //    arrupdatetpm.Add(new Object[] { "@mReason", objTPM.Comment });
        //    arrupdatetpm.Add(new Object[] { "@mFile", objTPM.Filebrowse });
        //    arrupdatetpm.Add(new Object[] { "@mProj", objTPM.ProjType });
        //    arrupdatetpm.Add(new Object[] { "@mRemTPM", objTPM.Remark });
        //    arrupdatetpm.Add(new Object[] { "@mRejReason", objTPM.MRejReason });
        //    arrupdatetpm.Add(new Object[] { "@MTPM_APPL_TCN", objTPM.MTPM_APPL_TCN });
        //    arrupdatetpm.Add(new Object[] { "@MTPM_APPL_ECI", objTPM.MTPM_APPL_ECI });
        //    arrupdatetpm.Add(new Object[] { "@MTPM_APPL_BOTH", objTPM.MTPM_APPL_BOTH });
        //    arrupdatetpm.Add(new Object[] { "@mProjectNo", objTPM.MProjecNo });
        //    arrupdatetpm.Add(new Object[] { "@mChangeType", objTPM.MChangeType });
        //    arrupdatetpm.Add(new Object[] { "@mChange", objTPM.Change });
        //    arrupdatetpm.Add(new Object[] { "@mDCITYpe", objTPM.MDCIType });
        //    arrupdatetpm.Add(new Object[] { "@massMail", objTPM.MAssmail });
        //    arrupdatetpm.Add(new Object[] { "@massate", objTPM.MAssData });
        //    arrupdatetpm.Add(new Object[] { "@massComm", objTPM.MAssComment });
        //    arrupdatetpm.Add(new Object[] { "@mchMail", objTPM.Mchmail });
        //    arrupdatetpm.Add(new Object[] { "@mchDate", objTPM.MchData });
        //    arrupdatetpm.Add(new Object[] { "@mchComm", objTPM.MChComment });
        //    arrupdatetpm.Add(new Object[] { "@mPL_Type", objTPM.MTypeofPL });
        //    arrupdatetpm.Add(new Object[] { "@mPL_Segment", objTPM.MPLSegment });

        //    try
        //    {
        //        return CommonDBFunctions.ExecuteNonQuery("DCI_SP_ADMIN_TPM", arrupdatetpm, dbcon);
        //    }
        //    catch (Exception Exp)
        //    {
        //        throw new Exception(Exp.Message);
        //    }
        //}

        public DataSet GetRequestsLists(int id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            int filterID = 0, tpmID = 0, cpmID = 0;
            switch (roleid)
            {
                case 2:
                    filterID = id;
                    break;

                case 3:
                    tpmID = id;
                    break;

                case 4:
                    cpmID = id;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mStatusId", statusID });
            arrgetdata.Add(new Object[] { "@mFilterid", filterID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });

            try
            {
                //Start : Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
                if (TypeID == 10 || TypeID == 19)
                {
                    arrgetdata.Add(new Object[] { "@mTypeID", TypeID });
                    return CommonDBFunctions.GetDataSet("DCI_SP_RETURN_QUERY_TPM_PM", arrgetdata, dbcon);
                }
                else
                {
                    return CommonDBFunctions.GetDataSet("DCI_SP_GETSTATUS", arrgetdata, dbcon);
                }
                //END : Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetDataByTurbines(string id, int statusID, int roleid, string FromDate, string ToDate, string ReqName)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            string tpmID = "none", cpmID = "none";
            switch (roleid)
            {
                case 3:
                    tpmID = id;
                    break;

                case 4:
                    cpmID = id;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mStatusId", statusID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });

            try
            {
                //Start : Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
                {
                    return CommonDBFunctions.GetDataSet("DCI_SP_GETDATABYTURBINE", arrgetdata, dbcon);
                }
                //END : Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet CHECKPROJECTNO(string ProjectNo)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mProjectNo", ProjectNo });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_CHECKPROJECTNO", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetAllRequest(string DomainID, int userid, int roleid, string FromDate, string ToDate, string ReqName, string MailID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            int filterID = 0, tpmID = 0, cpmID = 0;
            switch (roleid)
            {
                case 2:
                    filterID = userid;
                    break;

                case 3:
                    tpmID = userid;
                    break;

                case 4:
                    cpmID = userid;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mDomain", DomainID });
            arrgetdata.Add(new Object[] { "@mFilterid", filterID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });
            arrgetdata.Add(new Object[] { "@EmailID", MailID });
            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETALLREQUEST", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetAllRequestByTurbine(string DomainID, string id, int roleid, string FromDate, string ToDate, string ReqName, string MailID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            string tpmID = "none", cpmID = "none";
            switch (roleid)
            {
                case 3:
                    tpmID = id;
                    break;

                case 4:
                    cpmID = id;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mDomain", DomainID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });
            arrgetdata.Add(new Object[] { "@EmailID", MailID });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETALLBYTURBINE", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetRequestsListsCount(int id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            int filterID = 0, tpmID = 0, cpmID = 0;
            switch (roleid)
            {
                case 2:
                    filterID = id;
                    break;

                case 3:
                    tpmID = id;
                    break;

                case 4:
                    cpmID = id;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mStatusId", statusID });
            arrgetdata.Add(new Object[] { "@mFilterid", filterID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });

            try
            {
                {
                    return CommonDBFunctions.GetDataSet("DCI_SP_GETDCICOUNT", arrgetdata, dbcon);
                }
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetCountByTurbine(string id, int statusID, int roleid, string FromDate, string ToDate, string ReqName, int TypeID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            string tpmID = "none", cpmID = "none";
            switch (roleid)
            {
                case 3:
                    tpmID = id;
                    break;

                case 4:
                    cpmID = id;
                    break;
            }

            arrgetdata.Add(new Object[] { "@mStatusId", statusID });
            arrgetdata.Add(new Object[] { "@mTPMid", tpmID });
            arrgetdata.Add(new Object[] { "@mCPMid", cpmID });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });
            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETCOUNTBYTURBINE", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetQuerySentItems(string UserID, int flg)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mFilterid", UserID });
            arrgetdata.Add(new Object[] { "@mflag", flg });

            try
            {
                //Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
                return CommonDBFunctions.GetDataSet("DCI_SP_GETSENTITEMS", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetAssCharItems(string MailID, int flg)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@EmailID", MailID });
            arrgetdata.Add(new Object[] { "@mflag", flg });

            try
            {
                //Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
                return CommonDBFunctions.GetDataSet("DCI_SP_GETASS_CHART_ITEMS", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetTurbinesForUser(int UserID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@UserID", UserID });

            try
            {
                //Added By Priya For Displaying DCIs Under Query From PM & TPM on 21st DEC 2010
                return CommonDBFunctions.GetDataSet("DCI_SP_GETTURBINES", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetRequestsData(int Requestid, bool isTemporaryID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mRequestNo", Requestid });
            arrgetdata.Add(new Object[] { "@isTemporaryID", (isTemporaryID ? 1 : 0) });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_POPULATEREQUESTDATA", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetRequestsDataAdmin(int Requestid, bool isTemporaryID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mRequestNo", Requestid });
            arrgetdata.Add(new Object[] { "@isTemporaryID", 0 });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETDATA_ADMIN", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetRequestsDataPrint(int Requestid, string roleid)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mRequestNo", Requestid });
            arrgetdata.Add(new Object[] { "@mRoleid", roleid });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_PRINTDATA", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetDCIStatus(int Requestid, int FLG)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mDCI_No", Requestid });
            arrgetdata.Add(new Object[] { "@mFLG", FLG });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETDCISTATUS", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetMailDta(int Requestid, int FLG)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@RequestID", Requestid });
            arrgetdata.Add(new Object[] { "@Flg", FLG });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETMAILDATA", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetRollOut(int RoleID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mflag", RoleID });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETROLLOUTS", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public bool StatusChangeUR(int roleid, int requestno, int userID, int mStatusId)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@mStatusby", roleid });
            arrstatus.Add(new Object[] { "@mRequestNo", requestno });
            arrstatus.Add(new Object[] { "@mUserID", userID });
            arrstatus.Add(new Object[] { "@mStatusId", mStatusId });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATESTATUS", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public bool StatusChange_condition(int roleid, int requestno, int userID, int mStatusId, string Comment)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@mStatusby", roleid });
            arrstatus.Add(new Object[] { "@mRequestNo", requestno });
            arrstatus.Add(new Object[] { "@mUserID", userID });
            arrstatus.Add(new Object[] { "@mStatusId", mStatusId });
            arrstatus.Add(new Object[] { "@mComment", Comment });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATESTATUS_CONDITION", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public int CheckLevel(int roleid, int requestno, int userID)
        {
            int result = 0;
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@mStatusby", roleid });
            arrstatus.Add(new Object[] { "@mRequestNo", requestno });
            arrstatus.Add(new Object[] { "@mUserID", userID });

            try
            {
                result = CommonDBFunctions.ExecuteScalar("DCI_SP_CHECKLEVEL", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
            return result;
        }

        public bool StatusChangeAcc(int roleid, int requestno, int userID, int mStatusId)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatusacc = new ArrayList();

            arrstatusacc.Add(new Object[] { "@mStatusby", roleid });
            arrstatusacc.Add(new Object[] { "@mRequestNo", requestno });
            arrstatusacc.Add(new Object[] { "@mUserID", userID });
            arrstatusacc.Add(new Object[] { "@mStatusId", mStatusId });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATESTATUS", arrstatusacc, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public bool StatusChangeRej(int roleid, int requestno, int userID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatusrej = new ArrayList();

            arrstatusrej.Add(new Object[] { "@mStatusby", roleid });
            arrstatusrej.Add(new Object[] { "@mRequestNo", requestno });
            arrstatusrej.Add(new Object[] { "@mUserID", userID });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_STATUSREJECT", arrstatusrej, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetExcelDump(int mStatusId)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mStatusId", mStatusId });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_EXCELDUMP", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        #region---------Added By Priya forLoading Excel on 24-dec-2010------------
        public DataSet LoadExcelForInitiator(string mDomain, string mReq, string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mDomain", mDomain });
            arrgetdata.Add(new Object[] { "@mReq", mReq });
            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_EXCELDUMP_INITIATOR", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        public DataSet LoadExcelForSPOC(int mdept, string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();


            arrgetdata.Add(new Object[] { "@mdept", mdept });
            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_EXCELDUMP_SPOC", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadExcelForTPM(string mTurbineTypeId, string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();


            arrgetdata.Add(new Object[] { "@mTurbineTypeId", mTurbineTypeId });
            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("SP_DCI_EXCELDUMPTPMPM", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadExcelForADMIN(string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_EXCEL_DUMP_ADMIN", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        /// <summary>
        /// Added By Priya for admin Update
        /// </summary>
        /// <param name="objRequester"></param>
        /// <returns></returns>
      

        public int AssignExistingCharter(int DCINo, int CharterDCINo)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrchangerequest = new ArrayList();

            arrchangerequest.Add(new Object[] { "@mDCINo", DCINo });
            arrchangerequest.Add(new Object[] { "@mCharterDCINo", CharterDCINo });

            SqlCommand test = new SqlCommand();
            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_AssignExistingCharter", test, arrchangerequest, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public bool UpdateAssessmentData(int requestno, string mAGComment, int UserId)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@mRequestID", requestno });
            arrstatus.Add(new Object[] { "@mAGComment", mAGComment });
            arrstatus.Add(new Object[] { "@mUserId", UserId });


            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATE_AG_COMMENT", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public bool UpdateCharteringData(int requestno, string mCharter_Attach, int UserId)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@mRequestID", requestno });
            arrstatus.Add(new Object[] { "@mCharter_Attach", mCharter_Attach });
            arrstatus.Add(new Object[] { "@mUserId", UserId });


            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_SP_UPDATE_CHARTERING", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public int ReturnDCICount(string SP_name, int para)
        {
            int value = 0;
            dbcon.Open();											//Database Connection has been opened.
            SqlCommand dbcmd = new SqlCommand(SP_name, dbcon);	//Object of SqlCommand as dbcmd defined and initilized
            dbcmd.CommandType = CommandType.StoredProcedure;
            dbcmd.Parameters.AddWithValue("@mRequestID", para);

            //param.Value = para;
            try
            {
                value = Convert.ToInt32(dbcmd.ExecuteScalar());		//dbcmd command executed and single value will be returned
            }
            catch
            {
                value = 0;
            }
            dbcon.Close();											//Database Connection closed.

            return value;
        }

        public DataSet LoadSummaryReport(string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_SUMMARY_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadRejectedReport(string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_REJECTED_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadTimeLinesReport(string whereConditin)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@whereConditin", whereConditin });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_TimeLine_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        public DataSet LoadTimeLinesNewReport(string whereCondition)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@whereCondition", whereCondition });
            // arrgetdata.Add(new Object[] { "@mToDate", mToDate });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GET_TIMELINE", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        public DataSet LoadPipeLineReport(string mfromDate, string mToDate, string mDepartment, string mTurbineType, string mSubSystem, string mRequestType, int mProjectCategory)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });
            arrgetdata.Add(new Object[] { "@mDepartment", mDepartment });
            arrgetdata.Add(new Object[] { "@mTurbineType", mTurbineType });
            arrgetdata.Add(new Object[] { "@mSubSystem", mSubSystem });
            arrgetdata.Add(new Object[] { "@mRequestType", mRequestType });
            arrgetdata.Add(new Object[] { "@mProjectCategory", mProjectCategory });

            try
            {
                //return CommonDBFunctions.GetDataSet("DCI_SP_PIPELINE_REPORT", arrgetdata, dbcon);
                return CommonDBFunctions.GetDataSet("DCI_SP_PIPELINE_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetMasters()
        {
            SqlConnection dbcon = GetSqlConnection();
            try
            {
                //return CommonDBFunctions.GetDataSet("DCI_SP_PIPELINE_REPORT", arrgetdata, dbcon);
                return CommonDBFunctions.GetDataSet("DCI_MASTER_PAGE_LOAD", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        public DataSet GetMasterData(int TABLE_ID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@TABLE_ID", TABLE_ID });
            try
            {
                //return CommonDBFunctions.GetDataSet("DCI_SP_PIPELINE_REPORT", arrgetdata, dbcon);
                return CommonDBFunctions.GetDataSet("DCI_MASTER_LOAD", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadDCIOverViewReport(string mfromDate, string mToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mfromDate", mfromDate });
            arrgetdata.Add(new Object[] { "@mToDate", mToDate });


            try
            {
                //return CommonDBFunctions.GetDataSet("DCI_SP_PIPELINE_REPORT", arrgetdata, dbcon);
                return CommonDBFunctions.GetDataSet("DCI_SP_DCIOverView_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public string LoadPipeLineReporttemp(string mfromDate, string mToDate, string mDepartment, string mTurbineType, string mSubSystem, string mRequestType, int mProjectCategory)
        {
            string value = "";
            //SqlConnection dbcon = new SqlConnection(strCnn);	//Object of SqlConnection as dbcon defined and initilized
            dbcon.Open();											//Database Connection has been opened.
            SqlCommand dbcmd = new SqlCommand("DCI_SP_PIPELINE_REPORT", dbcon);	//Object of SqlCommand as dbcmd defined and initilized
            dbcmd.CommandType = CommandType.StoredProcedure;
            //OleDbParameter param = new OleDbParameter();
            //param.DbType =
            //param.ParameterName = "mDOMAINID";
            dbcmd.Parameters.AddWithValue("@mfromDate", mfromDate);
            dbcmd.Parameters.AddWithValue("@mToDate", mToDate);
            dbcmd.Parameters.AddWithValue("@mDepartment", mDepartment);
            dbcmd.Parameters.AddWithValue("@mTurbineType", mTurbineType);
            dbcmd.Parameters.AddWithValue("@mSubSystem", mSubSystem);
            dbcmd.Parameters.AddWithValue("@mRequestType", mRequestType);
            dbcmd.Parameters.AddWithValue("@mProjectCategory", mProjectCategory);

            //param.Value = para;
            try
            {
                value = dbcmd.ExecuteScalar().ToString();		//dbcmd command executed and single value will be returned
            }
            catch
            {
                value = "1";
            }
            dbcon.Close();											//Database Connection closed.

            return value;
        }
        #endregion ---------Added By Priya forLoading Excel on 24-dec-2010------------
        /// <summary>
        /// Provide Request Only for readonly access
        /// Author: Ritesh Saraf; Date:19 Aug 2010
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="ReqName"></param>
        /// <returns>Request Deatails</returns>
        public DataSet GetRequestReadOnly(string FromDate, string ToDate, string ReqName)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mFromDate", FromDate });
            arrgetdata.Add(new Object[] { "@mToDate", ToDate });
            arrgetdata.Add(new Object[] { "@mRequesterName", ReqName });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_READONLY", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        
        public DataSet GetDCICount(int RequestID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mRequestID", RequestID });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GET_COUNT_DCI", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public static DataSet GetDatatoSAP(string DCINO)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList InParams = new ArrayList();
            ArrayList OutParamName = new ArrayList();

            InParams.Add(new Object[] { "@mDCINO", DCINO });

            OutParamName.Add("NoramlData");
            OutParamName.Add("PhaseData");
            OutParamName.Add("TaskData");

            try
            {
                return CommonDBFunctions.GetMultiTableDataSet("CHARTER_PKG_GETDATATOSAP.CHARTER_SP_GETDATATOSAP", dbcon, OutParamName, InParams);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        

        #region Drodown Fill Data
        public DataSet LoadAllDepartments()
        {
            DataSet dsDept = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsDept = CommonDBFunctions.GetDataSet("DCI_SP_LOADAllDEPARTMENTS", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsDept;
        }

        public DataSet LoadAllTurbines()
        {
            DataSet dsTurbines = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsTurbines = CommonDBFunctions.GetDataSet("DCI_SP_LOADALLTURBINES", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsTurbines;
        }

        public DataSet GET_PLTYPES()
        {
            DataSet dsTurbines = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsTurbines = CommonDBFunctions.GetDataSet("DCI_SP_GET_PLTYPES", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsTurbines;
        }

        public DataSet LoadAllModelVersions()
        {
            DataSet dsModels = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsModels = CommonDBFunctions.GetDataSet("DCI_SP_LOADAllMODELVERSIONS", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsModels;
        }

        public DataSet LoadAllRequestTypes()
        {
            DataSet dsReqTypes = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsReqTypes = CommonDBFunctions.GetDataSet("DCI_SP_LOADAllREQUESTTYPES", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsReqTypes;
        }

        public DataSet LoadAllComponents()
        {
            DataSet dsComponents = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsComponents = CommonDBFunctions.GetDataSet("DCI_SP_LOADALLCOMPONENTS", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsComponents;
        }

        public DataSet LoadRejectedResons(int RoleID)
        {
            DataSet DSREASONS = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@RoleID", RoleID });

            try
            {
                DSREASONS = CommonDBFunctions.GetDataSet("DCI_SP_LOADREJECTEDREASONS", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return DSREASONS;
        }

        public DataSet LoadAllSubComponents()
        {
            DataSet dsSubComponents = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                dsSubComponents = CommonDBFunctions.GetDataSet("DCI_SP_LOADALLSUBCOMPONENTS", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsSubComponents;
        }

        //Start : Added By Priya For Displaying DCIs Under Query From SPOC on 21st DEC 2010
        public DataSet RequestPerUser(string domianid, int TypeId, int IsQueryFromUser, string FromDate, string ToDate)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrperuser = new ArrayList();

            arrperuser.Add(new Object[] { "@mDomain", domianid });
            arrperuser.Add(new Object[] { "@mTypeId", TypeId });
            arrperuser.Add(new Object[] { "@mFromDate", FromDate });
            arrperuser.Add(new Object[] { "@mToDate", ToDate });

            try
            {
                if (IsQueryFromUser == 0)
                {
                    return CommonDBFunctions.GetDataSet("DCI_SP_REQUEST_PER_USER", arrperuser, dbcon);
                }
                else
                {
                    return CommonDBFunctions.GetDataSet("DCI_SP_RETURN_QUERY_SPOC", arrperuser, dbcon);
                }
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetCharterandAssInfo(string EmailID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrperuser = new ArrayList();

            arrperuser.Add(new Object[] { "@EmailID", EmailID });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_GETCHARTERS", arrperuser, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetAttachments(string RequestID)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrperuser = new ArrayList();

            arrperuser.Add(new Object[] { "@mRequestID", RequestID });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GETATTACHMENTS", arrperuser, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetDCILogger(string RequestID, string Operaton)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrperuser = new ArrayList();

            arrperuser.Add(new Object[] { "@mDCI_NO", RequestID });
            arrperuser.Add(new Object[] { "@mFLG", Operaton });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_GET_LOGGER", arrperuser, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        //END : Added By Priya For Displaying DCIs Under Query From SPOC on 21st DEC 2010
        #endregion

        #region Added by suraj on 03-Jul-2014.
        public static DataSet Get_ProjectPlanDetails(string DCINO)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            //arrgetdata.Add(new Object[] { "@mOperation", OPERATION });
            if (DCINO != null)
                arrgetdata.Add(new Object[] { "@mdci_no", DCINO });
            else
                arrgetdata.Add(new Object[] { "@mdci_no", String.Empty });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_GETPROJECTPLANDETAILS", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        public static bool UpdateProjectPlanData(string DCIId, string Revised_Planned_Date, string Extended_Project_Date, string RecharterReason)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList ObjArrList = new ArrayList();
            ObjArrList.Add(new Object[] { "@mDCI_NO", DCIId });
            ObjArrList.Add(new Object[] { "@mRevised_Planned_Date", Revised_Planned_Date });
            ObjArrList.Add(new Object[] { "@mExtended_Project_Date", Extended_Project_Date });
            ObjArrList.Add(new Object[] { "@mRecharterReason", RecharterReason });

            try
            {
                return CommonDBFunctions.ExecuteNonQuery("DCI_UPDATEPROJECTPLAN", ObjArrList, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }
        #endregion

        //Added by suraj on 16-Feb-15
        private int CHECK_OPENCLOSED_DCI(string mDCI_NO)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@mDCI_NO", mDCI_NO });

            try
            {
                return CommonDBFunctions.ExecuteScalar("SP_CHECK_OPENCLOSED_DCI", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        //Added by suraj for New Request Types.
        public DataSet LoadAllRequestTypes_New()
        {
            DataSet dsReqTypes = new DataSet();
            SqlConnection dbcon = GetSqlConnection();

            try
            {
                dsReqTypes = CommonDBFunctions.GetDataSet("DCI_SP_LOADAllREQUESTTYPES_New", dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsReqTypes;
        }

        public DataSet LoadAllSubComponents(int componentId)
        {
            DataSet dsSubComponents = new DataSet();
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@ComponentID", componentId });

            try
            {
                dsSubComponents = CommonDBFunctions.GetDataSet("DCI_LOADALLSUBCOMPONENTS_NEW", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsSubComponents;
        }

        public DataSet LoadAllComponents(int deptId)
        {
            DataSet dsComponents = new DataSet();
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            arrstatus.Add(new Object[] { "@DeptId", deptId });

            try
            {
                dsComponents = CommonDBFunctions.GetDataSet("DCI_SP_LOADAllCOMPONENTS_New", arrstatus, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsComponents;
        }

        public DataSet GET_PLTYPES(string DCI)
        {
            DataSet dsTurbines = new DataSet();

            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrstatus = new ArrayList();

            try
            {
                int isOpen = 0;

                isOpen = CHECK_OPENCLOSED_DCI(DCI);
                if (isOpen == 1)
                {
                    dsTurbines = CommonDBFunctions.GetDataSet("DCI_SP_GET_PLTYPES", dbcon);
                }
                else
                {
                    dsTurbines = CommonDBFunctions.GetDataSet("DCI_SP_GET_PLTYPES_ARCH", dbcon);
                }

            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }

            return dsTurbines;
        }
        #region Admin Console Added by suraj on 28-April-15.

       
        #endregion

        public void SaveMailData(string subject, string To, string Cc, string Bcc)
        {
            try
            {
                SqlConnection dbcon = GetSqlConnection();
                ArrayList ObjArrList = new ArrayList();
                ObjArrList.Add(new Object[] { "@mSubject", subject });
                ObjArrList.Add(new Object[] { "@mTo", To });
                ObjArrList.Add(new Object[] { "@mCc", Cc });
                ObjArrList.Add(new Object[] { "@mBcc", Bcc });
                ObjArrList.Add(new Object[] { "@mMailDate", DateTime.Now.ToShortDateString() });
                CommonDBFunctions.ExecuteNonQuery("DCI_UPDATE_MAILDATA", ObjArrList, dbcon);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet LoadTimeLinesNewClosedReport(string whereCondition)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@whereCondition", whereCondition });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_GET_TIMELINE_ARCH", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet LoadTimeLinesClosedReport(string whereConditin)
        {
            SqlConnection dbcon = GetSqlConnection();
            ArrayList arrgetdata = new ArrayList();

            arrgetdata.Add(new Object[] { "@whereCondition", whereConditin });

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_TIMELINE_CLOSED_REPORT", arrgetdata, dbcon);
            }
            catch (Exception Exp)
            {
                throw new Exception(Exp.Message);
            }
        }

        public DataSet GetFormControlsData()
        {
            SqlConnection dbcon = GetSqlConnection();

            try
            {
                return CommonDBFunctions.GetDataSet("DCI_SP_LOADALLFORMCONTROLSDATA", dbcon);
            }
            catch (Exception exp)
            {
                throw new Exception(exp.Message);
            }
        }
    }
}