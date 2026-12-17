using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace POAALRequests.DAL
{
    public class CommonDBFunctions
    {
        public static SqlConnection dbcon = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionStringSQL"].ConnectionString);

        /// <summary>
        /// Returns Data Set.
        /// </summary>
        /// <param name="StoredProcedureName">Name of the Stored Procedure</param>
        /// <param name="DBConnectionString">SqlConnection String Name</param>
        /// <param name="ParamList">Parameter List</param>
        /// <returns>DataSet</returns>
        public static DataSet GetDataSet(string StoredProcedureName, ArrayList ParamList, SqlConnection DBConnectionString)
        {
            DataSet dslocal = new DataSet();
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand dbcmd = new SqlCommand(StoredProcedureName, DBConnectionString);
                dbcmd.CommandTimeout = 9000;
                dbcmd.CommandType = CommandType.StoredProcedure;

                foreach (object item in ParamList)
                {
                    Object[] ItemArray = ((Object[])item);
                    for (int i = 0; i < ItemArray.Length; i += 2)
                    {
                        SqlParameter para = new SqlParameter(ItemArray[i].ToString(), ItemArray[i + 1]);
                        dbcmd.Parameters.Add(para);
                    }
                }
                SqlDataAdapter dbAdapter = new SqlDataAdapter(dbcmd);

                dbAdapter.Fill(dslocal);

                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();
            }
            catch (Exception Exp)
            {
                throw;
            }

            return dslocal;
        }

        /// <summary>
        /// Returns Data Set
        /// </summary>
        /// <param name="StoredProcedureName"></param>
        /// <returns>DataSet</returns>
        public static DataSet GetDataSet(string StoredProcedureName, SqlConnection DBConnectionString)
        {
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand dbcmd = new SqlCommand(StoredProcedureName, DBConnectionString);
                dbcmd.CommandTimeout = 9000;
                dbcmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter dbAdapter = new SqlDataAdapter(dbcmd);
                DataSet dslocal = new DataSet();

                dbAdapter.Fill(dslocal);

                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();

                return dslocal;
                
            }
            catch (Exception Exp)
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="StoredProcedureName">Stored Procedure Name</param>
        /// <param name="ParamList">Parameter List</param>
        /// <param name="DBConnectionString">Connection STring</param>
        /// <returns></returns>
        public static bool ExecuteNonQuery(string StoredProcedureName, ArrayList ParamList, SqlConnection DBConnectionString)
        {
            bool TransStatus = false;
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand dbcmd = new SqlCommand(StoredProcedureName, DBConnectionString);
                dbcmd.CommandTimeout = 9000;
                dbcmd.CommandType = CommandType.StoredProcedure;

                foreach (object item in ParamList)
                {
                    Object[] ItemArray = ((Object[])item);
                    for (int i = 0; i < ItemArray.Length; i += 2)
                    {
                        SqlParameter para = new SqlParameter(ItemArray[i].ToString(), ItemArray[i + 1]);
                        dbcmd.Parameters.Add(para);
                    }
                }

                int RowsAffected = 0;
                RowsAffected = dbcmd.ExecuteNonQuery();

                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();

                if (RowsAffected > 0)
                    TransStatus = true;
            }
            catch (Exception Exp)
            {
                throw;
            }

            return TransStatus;
        }

        public static int ExecuteScalar(string SP_name)
        {
            int value = 0;
            dbcon.Open();
            SqlCommand dbcmd = new SqlCommand(SP_name, dbcon);
            dbcmd.CommandType = CommandType.StoredProcedure;
            try
            {
                value = Convert.ToInt32(dbcmd.ExecuteScalar());
            }
            catch
            {
                value = -1;
            }
            dbcon.Close();

            return value;
        }

        public static int ExecuteScalar(string SP_name, ArrayList ParamList, SqlConnection DBConnectionString)
        {
            int result = 0;
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand dbcmd = new SqlCommand(SP_name, DBConnectionString);
                dbcmd.CommandTimeout = 9000;
                dbcmd.CommandType = CommandType.StoredProcedure;


                foreach (object item in ParamList)
                {
                    Object[] ItemArray = ((Object[])item);
                    for (int i = 0; i < ItemArray.Length; i += 2)
                    {
                        SqlParameter para = new SqlParameter(ItemArray[i].ToString(), ItemArray[i + 1]);
                        dbcmd.Parameters.Add(para);
                    }
                }

                SqlParameter returnParameter = new SqlParameter();
                returnParameter.ParameterName = "@return_value";
                returnParameter.SqlDbType = SqlDbType.Int;
                returnParameter.SqlValue = 0;
                returnParameter.Direction = ParameterDirection.Output;
                dbcmd.Parameters.Add(returnParameter);

                try
                {
                    result = Convert.ToInt32(dbcmd.ExecuteScalar());
                    result = Convert.ToInt32(dbcmd.Parameters["@return_value"].Value);
                }
                catch (Exception ex)
                {
                    result = -1;
                }
                finally
                {
                    if (DBConnectionString.State != ConnectionState.Closed)
                        DBConnectionString.Close();
                }
            }
            catch (Exception Exp)
            {
                throw;
            }

            return result;
        }

        public static int ExecuteNonQuery(string StoredProcedureName, SqlCommand dbcmdd, ArrayList ParamList, SqlConnection DBConnectionString)
        {
            int returnValue = 0;
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand dbcmd = new SqlCommand(StoredProcedureName, DBConnectionString);
                dbcmd.CommandTimeout = 9000;
                dbcmd.CommandType = CommandType.StoredProcedure;

                foreach (object item in ParamList)
                {
                    Object[] ItemArray = ((Object[])item);
                    for (int i = 0; i < ItemArray.Length; i += 2)
                    {
                        SqlParameter para = new SqlParameter(ItemArray[i].ToString(), ItemArray[i + 1]);
                        dbcmd.Parameters.Add(para);
                    }
                }
                dbcmd.Parameters.Add("@return_value", SqlDbType.BigInt).Direction = ParameterDirection.Output;

                int RowsAffected = 0;
                RowsAffected = dbcmd.ExecuteNonQuery();
                returnValue = Convert.ToInt32(dbcmd.Parameters["@return_value"].Value);

                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();
            }
            catch (Exception Exp)
            {
                throw;
            }

            return returnValue;
        }

        public static DataSet GetMultiTableDataSet(string StoredProcedureName, SqlConnection DBConnectionString, ArrayList OutParamNames, ArrayList InParams)
        {
            try
            {
                if (DBConnectionString.State == ConnectionState.Closed)
                    DBConnectionString.Open();

                SqlCommand cmd = DBConnectionString.CreateCommand();
                cmd.CommandText = StoredProcedureName;
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (object item in InParams)
                {
                    Object[] ItemArray = ((Object[])item);
                    for (int i = 0; i < ItemArray.Length; i += 2)
                    {
                        SqlParameter para = new SqlParameter(ItemArray[i].ToString(), ItemArray[i + 1]);
                        cmd.Parameters.Add(para);
                    }
                }

                DataSet dslocal = new DataSet();
                SqlDataAdapter dbAdapter = new SqlDataAdapter(cmd);
                dbAdapter.Fill(dslocal);
                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();
                return dslocal;
            }
            catch (Exception Exp)
            {
                throw;
            }
            finally
            {
                if (DBConnectionString.State == ConnectionState.Open)
                    DBConnectionString.Close();
            }

        }
    }
}