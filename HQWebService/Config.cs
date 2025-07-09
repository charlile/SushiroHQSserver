using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;

namespace HQWebService
{
    [DataContract]
    public class Config
    {
        [DataMember]
        public string job_name { get; set; }
        [DataMember]
        public string f_table_name { get; set; }
        [DataMember]
        public string f_columns { get; set; }
        [DataMember]
        public string t_columns { get; set; }
        [DataMember]
        public string t_table_name { get; set; }
        [DataMember]
        public string primary_key { get; set; }
        [DataMember]
        public string order { get; set; }
        [DataMember]
        public string limit_number { get; set; }
        [DataMember]
        public string f_sql_append { get; set; } //查询时附件条件
        [DataMember]
        public string f_by_store_id { get; set; }//无效(可扩展为是否根据门店号)
        [DataMember]
        public string f_by_version_or_update { get; set; }//无效
        [DataMember]
        public string update_column_name { get; set; }//无效
        [DataMember]
        public string store_column_name { get; set; }//无效
        [DataMember]
        public string version_column_name { get; set; }//有效变更版本号名字
        [DataMember]
        public string store_id { get; set; }
        [DataMember]
        public string exec_type { get; set; }//判断是扩展类型获取配置JOB
        [DataMember]
        public string is_complex { get; set; }//如果是主从表下载,则全部需要为1,再单独定义主表
        [DataMember]
        public string has_store_table { get; set; }
        [DataMember]
        public string UpLoad_Feild_Name { get; set; }
        [DataMember]
        public string UpLoad_DataTime_Name { get; set; }
        [DataMember]
        public string ReLoad_Is_Allowed { get; set; }  //是否允许重复上传
        [DataMember]
        public string Is_Main_Table { get; set; }  //是否是主表,如果是主从表则必须配置
        [DataMember]
        public string Main_AddConditon_table_Name { get; set; } //判断从表内容

        public Config Copy()
        {
            Config c = new Config();
            c.job_name= this.job_name;
            c.f_table_name= this.f_table_name;
            c.f_columns= this.f_columns;
            c.t_columns= this.t_columns;
            c.t_table_name= this.t_table_name;
            c.primary_key= this.primary_key;
            c.order= this.order;  
            c.limit_number= this.limit_number;
            c.f_sql_append= this.f_sql_append;
            c.f_by_store_id= this.f_by_store_id;
            c.f_by_version_or_update= this.f_by_version_or_update;
            c.update_column_name= this.update_column_name;
            c.store_column_name= this.store_column_name;
            c.version_column_name= this.version_column_name;
            c.store_id= this.store_id;
            c.exec_type= this.exec_type;
            c.is_complex= this.is_complex;
            c.has_store_table = this.has_store_table;
            c.UpLoad_Feild_Name = this.UpLoad_Feild_Name;
            c.ReLoad_Is_Allowed = this.ReLoad_Is_Allowed;
            c.UpLoad_DataTime_Name = this.UpLoad_DataTime_Name;
            c.Is_Main_Table = this.Is_Main_Table;
            c.Main_AddConditon_table_Name = this.Main_AddConditon_table_Name;
            return c;
        }
    }

}