using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace POAALRequests.DAL
{
    public class SAPDAL
    {
        SAPDBConnection objDb = null;
        public SAPDAL()
        {
            objDb = new SAPDBConnection();
        }

        
        public DataTable GetReportingManagerDetails(string EmployeeName)
        {
            DataTable dt = null;
           DBConnection _DBConnection = new DBConnection();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@EmployeeName", SqlDbType=SqlDbType.VarChar, Value = EmployeeName ?? "" }
            };
            try
            {
                 dt = _DBConnection.ExecuteReader("[USP_GET_EmployeeDetails]", lstparam);
            } catch(Exception ex)
            {
                throw ex;
            }
            return dt;
        }

    }
}