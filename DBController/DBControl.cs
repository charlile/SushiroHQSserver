using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using LogHelp;

namespace DBController
{
    public class DBControl
    {
        public static Logger LogInfo = Logger.Default;
        #region 记录日志
        /// <summary>
        ///记录通讯日志 
        /// </summary>
        public static void RunLog(string Log)
        {
            LogInfo.Info(Log);
        }
                /// <summary>
        ///记录异常日志信息
        /// </summary>
        /// <param name="ObjectName"></param>
        /// <param name="FunctionName"></param>
        /// <param name="ErrorMsg"></param>
        public static void ErrorLogInfo(string ErrorMsg)
        {
            LogInfo.Error(ErrorMsg);
        }

        /// <summary>
        /// 记录异常日志
        /// </summary>
        /// <param name="objectName"></param>
        /// <param name="ex"></param>
        public static void ErrorLogInfo(Exception ex)
        {
            LogInfo.Error("Error:",ex);
        }
        #endregion
        private SqlConnection DBConnection()
        {

            string strDBConnection = ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;

            SqlConnection myConnection = null;

            return myConnection = new SqlConnection(strDBConnection);
        }
        public int ExecNoQuery(string sqlCommand)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection myConnection = DBConnection())
                {
                    myConnection.Open();    //做成事务，此处拿到外面去
                    SqlCommand insertcommand = new SqlCommand(sqlCommand);
                    insertcommand.Connection = myConnection;

                    int r = insertcommand.ExecuteNonQuery();

                    myConnection.Close();   //做成事务，此处拿到外面去

                    return r;

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo(sqlCommand);
                ErrorLogInfo(ex);
                throw ex;
            }


        }
        public DataTable SearchTableData(string sqlCommand)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection myConnection = DBConnection())
                {
                    myConnection.Open();
                    SqlDataAdapter adapter =new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand(sqlCommand, myConnection);
                   
                    //主键                    
                    adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                    adapter.Fill(dataTable);

                    myConnection.Close();

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo(sqlCommand);
                ErrorLogInfo(ex);
                throw ex;
            }

            return dataTable;
        }
        public DataTable SearchTableData(string sqlCommand, Dictionary<string, object> dict)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection myConnection = DBConnection())
                {
                    myConnection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand(sqlCommand, myConnection);

                    AddParaToCommand(adapter.SelectCommand, dict);
                    //主键                    
                    adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                    adapter.Fill(dataTable);

                    myConnection.Close();

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo(sqlCommand);
                ErrorLogInfo(ex);
                throw ex;
            }

            return dataTable;
        }
        public DataSet SearchTableDataSet(string sqlCommand, Dictionary<string, object> dict)
        {
            DataSet dataDS = new DataSet();
            try
            {
                using (SqlConnection myConnection = DBConnection())
                {
                    myConnection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand(sqlCommand, myConnection);

                    AddParaToCommand(adapter.SelectCommand, dict);
                    //主键                    
                    adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                    adapter.Fill(dataDS);

                    myConnection.Close();

                }
            }
            catch (Exception ex)
            {
                ErrorLogInfo(sqlCommand);
                ErrorLogInfo(ex);
                throw ex;
            }

            return dataDS;
        }
        private static void AddParaToCommand(SqlCommand dbCommand, Dictionary<String, Object> dictParameter)
        {
            foreach (KeyValuePair<String, Object> kvp in dictParameter)
            {
                dbCommand.Parameters.Add(new SqlParameter(kvp.Key, kvp.Value));
            }
        }
    }
}
