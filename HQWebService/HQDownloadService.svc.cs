using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using DBController;

namespace HQWebService
{
    // 注意: 如果更改此处的类名 "HQDownloadService"，也必须更新 Web.config 中对 "HQDownloadService" 的引用。
    public class HQDownloadService : IHQDownloadService
    {
        #region 1.0-下载接口初始化
        public ResponseParameter DoWork(RequestParameter param)
        {
            var re = new ResponseParameter();

            try
            {
                //查询Job配置
                List<Config> listConfig = CommonFunc.GetConfig(param.JobId, param.StoreId);
                if (listConfig == null || listConfig.Count.Equals(0))
                {
                    re.strMsg = "NONE CONFIG";
                    DBControl.ErrorLogInfo("STORE=" + param.StoreId + " JOB=" + param.JobId + " RESULT=" + re.strMsg);
                    return re;
                }
                re.dsConfig = listConfig;
                if (Consts.JobExecType.FirstJob.Equals(listConfig[0].exec_type))
                {
                    re.strMsg = "OK";
                }
                else if (Consts.JobExecType.DownloadNormal.Equals(listConfig[0].exec_type)) //隔天下发
                {
                    if (Consts.IsComplex.Complex.Equals(listConfig[0].is_complex)) //主从表
                    {
                        re.strMsg = "OK";
                        re.dsData = DownloadNormalComplex(param, listConfig);
                    }
                    else
                    {
                        re.strMsg = "OK";
                        re.dsData = DownloadNormal(param, listConfig);
                    }
                }
                else if (Consts.JobExecType.Upload.Equals(listConfig[0].exec_type))
                {
                    //上传类型直接返回配置
                    re.strMsg = "OK";
                }
                else
                {
                    re.strMsg = "ERROR CONFIG EXEC TYPE";
                }
               
            }
            catch (Exception ex)
            {
                DBControl.ErrorLogInfo("STORE=" + param.StoreId + " JOB=" + param.JobId);
                DBControl.ErrorLogInfo(ex);
                re.strMsg = "Exception:" + ex.Message;
            }

            return re;
        }
        #endregion

        #region 2.0-单表下发
        private DataSet DownloadNormal(RequestParameter param, IEnumerable<Config> listConfig)
        {
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            dictParam["@STORE_ID"] = param.StoreId;
            var dbControler = new DBControl();
            var dsData = new DataSet();

            foreach (var c in listConfig)
            {
                //HQ该表当前最大版本号
                var hqMaxVersion = CommonFunc.GetMaxVersionHq(c.f_table_name);
                //请求MO的当前版本号
                var moCurrentVersion = 0;
                var dr = param.dsVersion.Tables[0].Select("TABLENAME = '" + c.t_table_name + "'");
                
                if (dr != null 
                    &&dr.Length > 0
                    &&!string.IsNullOrEmpty(dr[0]["VERSION"].ToString()))
                {
                    moCurrentVersion = int.Parse(dr[0]["VERSION"].ToString());
                }
               //如果当前版本号大于等于则不下发
                if (moCurrentVersion >= hqMaxVersion)
                {
                    continue;
                }
                //select max range
                int selectTopRange = moCurrentVersion + 100000;
                if (selectTopRange > hqMaxVersion)
                {
                    selectTopRange = hqMaxVersion;
                }

                var dt = new DataTable();
                var strSql = string.Empty;
                while (dt.Rows.Count.Equals(0))
                {
                    //根据配置生成查询sql
                    strSql = CommonFunc.GetSqlDownNormal(c, param.StoreId, selectTopRange, moCurrentVersion);

                    //查询数据
                    dt = dbControler.SearchTableData(strSql, dictParam);

                    if (selectTopRange >= hqMaxVersion)
                    {
                        break;
                    }

                    selectTopRange += 100000;
                }

                CommonFunc.SetTableConfig(c, dt);
                dsData.Tables.Add(dt);
            }
            return dsData;
        }

        #endregion

        #region 3.0-主从表下发
        /// <summary>
        /// 根据Is_Main_Table字段判断主表
        /// </summary>
        /// <param name="param"></param>
        /// <param name="listConfig"></param>
        /// <returns></returns>
        private DataSet DownloadNormalComplex(RequestParameter param, List<Config> listConfig)
        {
            Dictionary<string, object> dictParam = new Dictionary<string, object>();
            dictParam["@STORE_ID"] = param.StoreId;
            DBControl dbControler = new DBControl();
            DataSet dsData = new DataSet();
            string strSql;

            #region 主表数据
            Config c = listConfig.Find(it => it.Is_Main_Table.Equals("1"));
            if (c == null)
            {
                throw new Exception(param.JobId + ":未配置主表");
            }
            //HQ该表当前最大版本号
            int hqMaxVersion = CommonFunc.GetMaxVersionHq(c.f_table_name);
            //请求MO的当前版本号
            int moCurrentVersion = 0;
            DataRow[] dr = param.dsVersion.Tables[0].Select("TABLENAME = '" + c.t_table_name + "'");
            if (dr != null
                   && dr.Length > 0
                   && !string.IsNullOrEmpty(dr[0]["VERSION"].ToString()))
            {
                moCurrentVersion = int.Parse(dr[0]["VERSION"].ToString());
            }

            if (moCurrentVersion >= hqMaxVersion)
            {
                return null;
            }
            //追加如果含有附件判断表,根据主键去附件判断表查找数据
            //如果值存在则下发,不存在则不下发
            if (!string.IsNullOrEmpty(c.Main_AddConditon_table_Name))
            {
                //
            }
            //select max rang
            int selectTopRange = moCurrentVersion + 100000;
            if (selectTopRange > hqMaxVersion)
            {
                selectTopRange = hqMaxVersion;
            }
            var dt = new DataTable();
            while (dt.Rows.Count.Equals(0))
            {
                //根据配置生成查询sql
                strSql = CommonFunc.GetSqlDownNormal(c, param.StoreId, selectTopRange, moCurrentVersion);
                //查询数据
                dt = dbControler.SearchTableData(strSql, dictParam);
                if (selectTopRange >= hqMaxVersion)
                {
                    break;
                }
                selectTopRange += 100000;
            }
            //查询没数据
            if (dt.Rows.Count.Equals(0))
            {
                return null;
            }
            CommonFunc.SetTableConfig(c, dt);
            dsData.Tables.Add(dt);
            #endregion

            #region 从表
            string[] pk = c.primary_key.Split(',');
            int pkCount = pk.Length;//获取主表的主键,如果主表的主键只有两个
            foreach (Config cs in listConfig)
            {
                //如果是主表则忽略
                if (cs.Is_Main_Table.ToString().Equals("1"))
                {
                    if (cs.f_table_name.Equals(c.f_table_name))
                    {
                        continue;
                    }
                }
                string[] fk = cs.primary_key.Split(',');//获取从表的主键
                int fkCount = fk.Length;
                List<StringBuilder> listStrWhereFk = new List<StringBuilder>(fkCount);
                StringBuilder strWhereFk = new StringBuilder();
                int nCount = pk.Length;
                if (nCount > fk.Length)
                {
                    nCount = fk.Length;
                }
                for (int i = 0; i < nCount; i++)
                {
                    listStrWhereFk.Add(new StringBuilder());
                    listStrWhereFk[i].Append(fk[i] + " IN ( ");
                }
                bool isFirst = true;
                foreach (DataRow drMaster in dt.Rows)
                {
                    for (int i = 0; i < nCount; i++)
                    {
                        if (!isFirst)
                        {
                            listStrWhereFk[i].Append(",");
                        }

                        listStrWhereFk[i].Append("'");
                        listStrWhereFk[i].Append(drMaster[pk[i]]);
                        listStrWhereFk[i].Append("'");
                    }
                    isFirst = false;
                }
                for (int i = 0; i < nCount; i++)
                {
                    if (i > 0)
                    {
                        strWhereFk.Append(" AND ");
                    }
                    strWhereFk.Append(listStrWhereFk[i].ToString());
                    strWhereFk.Append(" ) ");
                }
                //主表
                if (cs == listConfig[0])
                {
                    continue;
                }
                //根据配置生成查询sql
                strSql = CommonFunc.GetSqlDownComplex(cs, strWhereFk.ToString(), param.StoreId);
                if (string.IsNullOrEmpty(strSql))
                {
                    continue;
                }
                //查询数据
                DataTable dtSub = dbControler.SearchTableData(strSql, dictParam);
                CommonFunc.SetTableConfig(cs, dtSub);
                dsData.Tables.Add(dtSub);
            }

            #endregion

            return dsData;
        }

        #endregion
    }
}