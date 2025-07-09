using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using DBController;
using System.Data;

namespace HQWebService
{
    public class CommonFunc
    {

        #region 共通方法

        /// <summary>
        ///     获得HQ当前最大版本号
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static int GetMaxVersionHq(string tableName)
        {
            var dbControler = new DBControl();
            const string strSql = "SELECT VERSION FROM [IF_CONTROL_VERSION]  WHERE TABLENAME = @TableName";
            var dict = new Dictionary<string, object>();
            dict["@TableName"] = tableName;
            DataSet ds = dbControler.SearchTableDataSet(strSql, dict);
            if (ds != null
                && ds.Tables.Count > 0
                && ds.Tables[0].Rows.Count > 0
                && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["VERSION"].ToString()))
            {
                return int.Parse(ds.Tables[0].Rows[0]["VERSION"].ToString());
            }

            return 0;
        }

        /// <summary>
        /// 获得HQ当前最大紧急下发版本号
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public static int GetMaxVersionUrgent(string tableName)
        {
            var dbControler = new DBControl();
            const string strSql = "SELECT VERSION_NOW FROM [IF_CONTROL_VERSION]  WHERE TABLENAME = @TableName";
            var dict = new Dictionary<string, object>();
            dict["@TableName"] = tableName;
            DataSet ds = dbControler.SearchTableDataSet(strSql, dict);
            if (ds != null
                && ds.Tables.Count > 0
                && ds.Tables[0].Rows.Count > 0
                && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["VERSION_NOW"].ToString()))
            {
                return int.Parse(ds.Tables[0].Rows[0]["VERSION_NOW"].ToString());
            }

            return 0;
        }

        public static string GetSqlUrgent(Config c, string pkValue, bool isStoreTable, string storeId)
        {
            string[] fromCols = c.f_columns.Split(',');
            string[] toCols = c.t_columns.Split(',');
            if (fromCols.Length != toCols.Length)
            {
                return string.Empty;
            }
            var strSql = new StringBuilder();
            strSql.Append("SELECT NULL AS IS_DEL, NULL AS DEL_WHERE");
            for (int i = 0; i < fromCols.Length; i++)
            {
                strSql.Append(",");
                strSql.Append(fromCols[i] + " AS " + toCols[i]);
            }
            if (isStoreTable)
            {
                strSql.Append(" FROM " + c.f_table_name + "_STORE ");
                strSql.Append(" WHERE " + c.store_column_name + " = '" + storeId + "'");
            }
            else
            {
                strSql.Append(" FROM " + c.f_table_name + " ");
                strSql.Append(" WHERE " + " 1=1 ");
            }

            strSql.Append(" AND " + pkValue.Replace(",", " AND "));

            return strSql.ToString();
        }

        /// <summary>
        /// 从表查询SQL
        /// </summary>
        /// <param name="c">查询配置</param>
        /// <param name="strWhereFK">外键条件</param>
        /// <param name="storeId"></param>
        /// <returns></returns>
        public static string GetSqlDownComplex(Config c, string strWhereFK, string storeId)
        {
            string[] fromCols = c.f_columns.Split(',');
            string[] toCols = c.t_columns.Split(',');
            if (fromCols.Length != toCols.Length)
            {
                return string.Empty;
            }
            var strM = new StringBuilder();
            var strStore = new StringBuilder();
            var strSql = new StringBuilder();

            strSql.Append(" SELECT ");
            strSql.Append(" * FROM ");

            strM.Append("SELECT NULL AS IS_DEL, NULL AS DEL_WHERE");
            strStore.Append("SELECT NULL AS IS_DEL,NULL AS DEL_WHERE");

            //查询字段及别名
            for (int i = 0; i < fromCols.Length; i++)
            {
                //增加支持变量
                fromCols[i] = fromCols[i].ToUpper().Replace("@STORE_ID", "'" + storeId + "'");
                strM.Append(",");
                strM.Append(fromCols[i] + " AS " + toCols[i]);
            }
            strM.Append(" FROM " + c.f_table_name + " ");
            strM.Append(" WHERE " + strWhereFK);
            if (!string.IsNullOrEmpty(c.f_sql_append))
            {
                strStore.Append(" AND " + c.f_sql_append);
                strM.Append(" AND " + c.f_sql_append);
            }
            //建议修改为没有数据下载也需要更新本地版本号，
            //如果有SRORE表则需要查看单的配置表是否下发而不是链接查询
            //如果配置表存在该店配置,则将变量@STORE_ID置换为本地门店号
            strSql.Append("( " + strM);
            strSql.Append(") AS A ");
            return strSql.ToString();
        }

        /// <summary>
        /// 普通表查询SQL
        /// </summary>
        /// <param name="c">查询配置</param>
        /// <param name="storeId"></param>
        /// <param name="toVersion"></param>
        /// <param name="fromVersion"></param>
        /// <returns></returns>
        public static string GetSqlDownNormal(Config c, string storeId, int toVersion, int fromVersion)
        {
            //取得下载配置信息
            string[] fromCols = c.f_columns.Split(',');
            string[] toCols = c.t_columns.Split(',');
            if (fromCols.Length != toCols.Length)
            {
                return string.Empty;
            }

            var strM = new StringBuilder();
            var strDelete = new StringBuilder();
            var strSql = new StringBuilder();
            var strOrder = new StringBuilder();

            strSql.Append(" SELECT ");
            //是否限量
            int limit = 0;
            if (!string.IsNullOrEmpty(c.limit_number))
            {
                limit = int.Parse(c.limit_number);
            }
            if (limit > 0)
            {
                strSql.Append(" TOP " + limit + " ");
            }
            //没配字段 select *
            strSql.Append(" * FROM ");
            strM.Append("SELECT ");

            //查询字段及别名
            for (int i = 0; i < fromCols.Length; i++)
            {
                if (i.Equals(0))
                {
                    strM.Append(" ");
                }
                else
                {
                    strM.Append(",");
                }
                //增加支持变量
                fromCols[i] = fromCols[i].ToUpper().Replace("@STORE_ID", "'" + storeId + "'");
                strM.Append(fromCols[i] + " AS " + toCols[i]);
            }

            strM.Append(" FROM " + c.f_table_name + " ");
            strM.Append(" WHERE " + c.version_column_name + " > " + fromVersion
                        + " AND " + c.version_column_name + " <= " + toVersion);

            if (!string.IsNullOrEmpty(c.f_sql_append))
            {
                strM.Append(" AND " + c.f_sql_append);
            }
            strSql.Append(" ( " + strM);
            strSql.Append(" ) AS A ");

            //扩展条件
            strSql.Append(" ORDER BY ");
            strOrder.Append(c.version_column_name);
            strSql.Append(strOrder);

            return strSql.ToString();
        }

        public static string GetJobList(string storeID)
        {
            string strJobList = "";
            DataTable dt = new DataTable();
            var dbControler = new DBControl();
            var dict = new Dictionary<string, object>();
            string strSql = "";
            dict["@STORE_ID"] = storeID;
            strSql = "SELECT * FROM IF_HQ_DOWNLOAD_CONFIG WHERE DELETE_FLAG=0 AND STORE_ID=@STORE_ID ORDER BY ORDER_ID";
            dt = dbControler.SearchTableData(strSql, dict);
            return strJobList;
        }

        public static List<Config> GetConfig(string key,string storeID)
        {
            var dbControler = new DBControl();
            var dict = new Dictionary<string, object>();
            string strSql = "";

            dict["@JOB_NAME"] = key;
            dict["@STORE_ID"] = storeID;
            strSql = "SELECT * FROM IF_HQ_DOWNLOAD_CONFIG WHERE JOB_NAME = @JOB_NAME AND STORE_ID=@STORE_ID ORDER BY ORDER_ID";
            DataTable dt = dbControler.SearchTableData(strSql, dict);
            if (dt == null || dt.Rows.Count <= 0)
            {
                var dictHQ = new Dictionary<string, object>();
                dictHQ["@JOB_NAME"] = key;
                dictHQ["@STORE_ID"] = Consts.HQ_STORE_ID;
                strSql = "SELECT * FROM IF_HQ_DOWNLOAD_CONFIG WHERE JOB_NAME = @JOB_NAME AND STORE_ID=@STORE_ID ORDER BY ORDER_ID";
                dt = dbControler.SearchTableData(strSql, dictHQ);
            }

            var list = new List<Config>();
            foreach (DataRow dr in dt.Rows)
            {
                var c = new Config
                {
                    job_name = dr["JOB_NAME"].ToString(),
                    f_table_name = dr["F_TABLE_NAME"].ToString(),
                    f_columns = dr["F_COLUMNS_VALUES"].ToString(),
                    t_columns = dr["T_COLUMNS_VALUES"].ToString(),
                    t_table_name = dr["T_TABLE_NAME"].ToString(),
                    primary_key = dr["PRIMARY_KEY"].ToString(),
                    order = dr["ORDER_ID"].ToString(),
                    limit_number = dr["LIMIT_NUMBER"].ToString(),
                    f_sql_append = dr["F_SQL_APPEND"].ToString(),
                    f_by_store_id = dr["F_BY_STORE_ID"].ToString(),
                    f_by_version_or_update = dr["F_BY_VERSION_OR_UPDATE"].ToString(),
                    update_column_name = dr["UPDATE_COLUMN_NAME"].ToString(),
                    store_column_name = dr["STORE_COLUMN_NAME"].ToString(),
                    version_column_name = dr["VERSION_COLUMN_NAME"].ToString(),
                    //store_id = dr["STORE_ID"].ToString(),
                    store_id = storeID,
                    exec_type = dr["EXEC_TYPE"].ToString(),
                    is_complex = dr["IS_COMPLEX"].ToString(),
                    has_store_table = dr["HAS_STORE_TABLE"].ToString(),
                    UpLoad_Feild_Name = dr["UPLOAD_FIELD_NAME"].ToString(),
                    ReLoad_Is_Allowed = dr["ReLoad_Is_Allowed"].ToString(),
                    UpLoad_DataTime_Name = dr["UpLoad_DataTime_Name"].ToString(),
                    Is_Main_Table = dr["IS_MAIN_TABLE"].ToString(),
                    Main_AddConditon_table_Name = dr["Main_AddConditon_table_Name"].ToString(),
                };

                if (string.IsNullOrEmpty(c.store_column_name))
                {
                    c.store_column_name = "STORE_ID";
                }
                if (string.IsNullOrEmpty(c.version_column_name))
                {
                    c.version_column_name = "VERSION";
                }
                if (string.IsNullOrEmpty(c.update_column_name))
                {
                    c.update_column_name = "UPDATED_ON";
                }
                list.Add(c);
            }
            return list;
        }

        public static void SetTableConfig(Config c, DataTable dtToConfig)
        {
            //设置表名
            dtToConfig.TableName = c.t_table_name;
            ////设置主键
            //string[] primaryKeys = c.primary_key.Split(',');
            //var colKeys = new DataColumn[primaryKeys.Length];
            //for (int i = 0; i < primaryKeys.Length; i++)
            //{
            //    colKeys[i] = dtToConfig.Columns[primaryKeys[i]];
            //}
            //dtToConfig.PrimaryKey = colKeys;
        }

        public static DataTable GetDownNow(Config c, int versionNow, string store)
        {
            var dbControler = new DBControl();

            var dict = new Dictionary<string, object>
            {
                {"@STORE_ID", store},
                {"@TABLENAME", c.t_table_name},
                {"@VERSION", versionNow}
            };

            const string strSql = @"SELECT B.TABLENAME,B.PKVALUE,B.VERSION,'STOER'AS IS_STORE 
                            FROM IF_DOWN_CONFIG_STORE B 
                            WHERE B.STORE_ID = @STORE_ID AND B.TABLENAME = @TABLENAME AND B.VERSION > @VERSION
                            UNION 
                            SELECT A.TABLENAME,A.PKVALUE,A.VERSION,'' AS IS_STORE
                            FROM IF_DOWN_CONFIG A
                            WHERE A.TABLENAME = @TABLENAME AND A.VERSION > @VERSION
                            ORDER BY VERSION";
            return dbControler.SearchTableData(strSql, dict);
        }

        #endregion


        public static string[] Flag_Col = { "IS_DEL", "DEL_WHERE" };

        public static DataTable getNotAllowNullCols(string tableName)
        {
            DBControl dbControler = new DBControl();
            string strSQL = "select name from syscolumns where id=object_id('" + tableName + "') and isnullable=0";
            DataTable dt = dbControler.SearchTableData(strSQL);
            //DataSet dsVersion = new DataSet();
            //dsVersion.Tables.Add(dt);

            return dt;
        }

        public static string ValuesSQL(DataColumn col, object value, DataTable dtNotAllowNull)
        {
            Type dataType = col.DataType;
            bool isAllowNull = true;
            if (dtNotAllowNull != null)
            {
                DataRow[] drs = dtNotAllowNull.Select("name='" + col.ColumnName + "'");
                if (drs != null && drs.Length > 0)
                {
                    isAllowNull = false;
                }
            }

            string strSQL = string.Empty;
            if (value == null || string.IsNullOrEmpty(value.ToString()))
            {
                if (isAllowNull)
                {
                    return strSQL + "NULL";
                }

                if (dataType.Equals(typeof(DateTime)))
                {
                    return strSQL + "'" + DateTime.Now.ToString(Consts.TIME_FORMAT) + "'";
                }

                if (dataType.Equals(typeof(int)) || dataType.Equals(typeof(decimal)))
                {
                    return strSQL + "0";
                }

                return strSQL + "''";

            }

            if (dataType.Equals(typeof(DateTime)))
            {

                return strSQL + "'" + ((DateTime)value).ToString(Consts.TIME_FORMAT) + "'";
            }

            if (dataType.Equals(typeof(int)) || dataType.Equals(typeof(decimal)))
            {
                return strSQL + value.ToString();
            }

            //2023/06/06 MOD BY FCH)chenxu STR
            //return strSQL + "'" + value.ToString() + "'";
            return strSQL + "N'" + value.ToString() + "'";
            //2023/06/06 MOD BY FCH)chenxu END
        }

        public static string setSQL(DataColumn col, string colName, object value, DataTable dtNotAllowNull)
        {
            string strSQL = " " + colName + " = ";

            return strSQL + ValuesSQL(col, value, dtNotAllowNull);
        }

        public static string whereSQL(DataColumn col, string colName, object value, DataTable dtNotAllowNull)
        {
            string strSQL = " " + colName;
            if (value == null)//|| string.IsNullOrEmpty(value.ToString()))
            {
                return strSQL + " IS NULL";
            }
            return strSQL + " = " + ValuesSQL(col, value, dtNotAllowNull);
        }

        public static string getUpdateSQL(DataRow dr, string pks, string table_name, DataTable dtNotAllowNull)
        {
            string[] pk = pks.Split(',');

            //设置主键:先根据主键更新,没有数据先更新再新增
            if (pk == null || pk.Length.Equals(0))
            {
                return null;
            }

            if (string.IsNullOrEmpty(table_name))
            {
                return null;
            }

            if (dr == null || dr.ItemArray.Length.Equals(0))
            {
                return null;
            }

            StringBuilder strSQL = new StringBuilder(" UPDATE " + table_name + " SET ");
            StringBuilder strWhere = new StringBuilder(" WHERE 1=1 ");
            for (int i = 0; i < pk.Length; i++)
            {
                strWhere.Append("AND " + whereSQL(dr.Table.Columns[pk[i]], dr.Table.Columns[pk[i]].ColumnName, dr[pk[i]], dtNotAllowNull));
            }
            int t = 0;
            for (int i = 0; i < dr.ItemArray.Length; i++)
            {
                if (Flag_Col.Contains(dr.Table.Columns[i].ColumnName))
                {
                    continue;
                }
                if (t > 0)
                {
                    strSQL.Append(" , ");
                }
                t++;
                strSQL.Append(setSQL(dr.Table.Columns[i], dr.Table.Columns[i].ColumnName, dr[i], dtNotAllowNull));
            }

            return strSQL.Append(strWhere).ToString();
        }

        public static string getInsertSQL(DataRow dr, string table_name, DataTable dtNotAllowNull)
        {

            if (string.IsNullOrEmpty(table_name))
            {
                return null;
            }

            if (dr == null || dr.ItemArray.Length.Equals(0))
            {
                return null;
            }
            StringBuilder strSQL = new StringBuilder();
            StringBuilder strValues = new StringBuilder();
            strSQL.Append("INSERT " + table_name + "(");
            int t = 0;
            for (int i = 0; i < dr.ItemArray.Length; i++)
            {
                if (Flag_Col.Contains(dr.Table.Columns[i].ColumnName))
                {
                    continue;
                }

                if (t > 0)
                {
                    strSQL.Append(",");
                }

                strSQL.Append(dr.Table.Columns[i].ColumnName);
                t++;
            }
            strSQL.Append(") VALUES (");
            t = 0;
            for (int i = 0; i < dr.ItemArray.Length; i++)
            {

                if (Flag_Col.Contains(dr.Table.Columns[i].ColumnName))
                {
                    continue;
                }

                if (t > 0)
                {
                    strSQL.Append(",");
                }

                strSQL.Append(ValuesSQL(dr.Table.Columns[i], dr[i], dtNotAllowNull));
                t++;
            }
            strSQL.Append(")");


            return strSQL.ToString();
        }

        public static string getDeleteSql(string where, string table_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" DELETE FROM " + table_name + " WHERE ");
            strSql.Append(where.Replace(",", " AND "));
            return strSql.ToString();
        }

        public static string getDeleteComplexSql(DataRow dr, string pks, string table_name, DataTable dtNotAllowNull)
        {
            string[] pk = pks.Split(',');

            StringBuilder strWhere = new StringBuilder(" DELETE FROM " + table_name + " WHERE 1=1 ");
            for (int i = 0; i < pk.Length; i++)
            {
                strWhere.Append("AND " + whereSQL(dr.Table.Columns[pk[i]], dr.Table.Columns[pk[i]].ColumnName, dr[pk[i]], dtNotAllowNull));
            }
            return strWhere.ToString();
        }
    }
}