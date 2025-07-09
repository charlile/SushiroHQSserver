using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using DBController;

namespace HQWebService
{
    // 注意: 使用“重构”菜单上的“重命名”命令，可以同时更改代码、svc 和配置文件中的类名“HQUploadService”。
    public class HQUploadService : IHQUploadService
    {
        public UploadResponse DoWork(UploadParam param)
        {
            UploadResponse re = new UploadResponse();
            try
            {
                //查询Job配置
                List<Config> listConfig = CommonFunc.GetConfig(param.JobId, param.StoreId);
                if (Consts.IsComplex.Complex.Equals(listConfig[0].is_complex)) //主从表
                {

                    re.strMsg = UploadComplex(param, listConfig);
                }
                else
                {
                    re.strMsg = UploadNormal(param, listConfig);
                    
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

        #region 单表上传
        public string UploadNormal(UploadParam param, List<Config> listConfig)
        {
            return "OK";
        }
        #endregion

        #region 主从表上传
        public string UploadComplex(UploadParam param, List<Config> listConfig)
        {
            DBControl dbControler = new DBControl();

            string strSql = string.Empty;
            //主表数据
            DataTable dt = param.dsData.Tables[0];

            var config = from c in listConfig
                         where c.t_table_name == dt.TableName
                         select c;
            if (!config.Any())
            {
                return "NO CONFIG";
            }
            string[] pk = config.ElementAt(0).primary_key.Split(',');
            #region 主表
            //将表中内容插入数据库
            foreach (DataRow dr in dt.Rows)
            {
                string pkWhere = string.Empty;
                for (int i = 0; i < pk.Length; i++)
                {
                    if (i > 0)
                    {
                        pkWhere += " AND ";
                    }
                    pkWhere = pkWhere + " " + pk[i] + " = '" + dr[pk[i]].ToString() + "'";
                }
                #region 从表
                foreach (DataTable dtComplex in param.dsData.Tables)
                {
                    if (dtComplex == dt)
                    {
                        continue;
                    }
                    var configComplex = from c in listConfig
                                        where c.t_table_name == dtComplex.TableName
                                        select c;
                    if (!configComplex.Any())
                    {
                        continue;
                    }
                    string[] fk = configComplex.ElementAt(0).primary_key.Split(',');
                    string fkWhere = string.Empty;
                    for (int i = 0; i < fk.Length; i++)
                    {
                        if (i > 0)
                        {
                            fkWhere += " AND ";
                        }
                        fkWhere = fkWhere + " " + fk[i] + " = '" + dr[pk[i]].ToString() + "'";
                    }
                    DataTable dtNotAllowNull = CommonFunc.getNotAllowNullCols(dtComplex.TableName);
                    bool boExistData = false;
                    string strSqlSearchTemp2 = "SELECT TOP 1 " + configComplex.ElementAt(0).primary_key + " FROM " + dtComplex.TableName + " WHERE " + fkWhere;
                    DataTable dtSearchTemp2 = dbControler.SearchTableData(strSqlSearchTemp2);
                    if (dt != null || dt.Rows.Count > 0) //查询有数据
                    {
                        boExistData = true;
                    }
                    if(boExistData)
                    {
                        if (!config.ElementAt(0).ReLoad_Is_Allowed.Equals("1")) //只看主表
                        {
                            return "Error:Table[" + dtComplex.TableName + "],Primary_key[" + configComplex.ElementAt(0).primary_key + "]已存在!";
                        }
                        //允许重新加载数据默认删除已上传数据
                        else 
                        {
                            strSql = " DELETE FROM " + dtComplex.TableName + " WHERE " + fkWhere;
                            dbControler.ExecNoQuery(strSql);
                        }

                    }
                    int nLine = 0;
                    DataRow[] drComplexs = dtComplex.Select(fkWhere);
                    foreach (DataRow drComplex in drComplexs)
                    {
                        //新增从表数据
                        strSql = CommonFunc.getInsertSQL(drComplex, dtComplex.TableName, dtNotAllowNull);
                        dbControler.ExecNoQuery(strSql);

                        nLine++;
                    }
                    DBControl.RunLog("STORE=" + param.StoreId + " JOB=" + param.JobId + " Table=" + dtComplex.TableName);
                }
                #endregion

                //插入主表
                bool boExistDataPr = false;
                DataTable dtNotAllowNullMain = CommonFunc.getNotAllowNullCols(dt.TableName);
                string strSqlSearchTemp = "SELECT TOP 1 " + config.ElementAt(0).primary_key + " FROM " + dt.TableName + " WHERE " + pkWhere;
                DataTable dtSearchTemp = dbControler.SearchTableData(strSqlSearchTemp);
                if (dt != null || dt.Rows.Count > 0) //查询有数据
                {
                    boExistDataPr = true;
                }
                if (boExistDataPr)
                {
                    if (!config.ElementAt(0).ReLoad_Is_Allowed.Equals("1"))
                    {
                        return "Error:Table[" + dt.TableName + "],Primary_key[" + config.ElementAt(0).primary_key + "]已存在!";
                    }
                    else
                    {
                        strSql = " DELETE FROM " + dt.TableName + " WHERE " + pkWhere;
                        dbControler.ExecNoQuery(strSql);
                    }
                }
                strSql = CommonFunc.getInsertSQL(dr, dt.TableName, dtNotAllowNullMain);
                //新增
                dbControler.ExecNoQuery(strSql);
                DBControl.RunLog("STORE=" + param.StoreId + " JOB=" + param.JobId + " Table=" + dt.TableName);
            }
            #endregion
          
            return "OK";
        }
        #endregion
    }
}
