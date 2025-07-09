using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace HQWebService
{
    public class Consts
    {
        //public class TableName
        //{ 
        //    public const string plu = "T_TB_PLU";
        //    public const string PLUsStore = "T_TB_PLU_STORE";
        //}

        //public class JobName
        //{
        //    /// <summary>
        //    /// 紧急下发
        //    /// </summary>
        //    public const string DownNow = "DownNow";
        //    public const string PLUs = "PLUs";
        //    public const string PLUsStore = "PLUsStore";
        //    public const string SingleTables = "SingleTables";
        //}
        public static string TIME_FORMAT = "yyyy-MM-dd HH:mm:ss"; //日期格式
        public static string HQ_STORE_ID = ConfigurationManager.AppSettings["HQ_STORE_ID"].ToString();
        public static string FIRST_JOB = ConfigurationManager.AppSettings["FIRST_JOB"].ToString();

        public class JobExecType
        {
            /// <summary>
            /// 隔天下发
            /// </summary>
            public const string DownloadNormal = "0";
            /// <summary>
            /// 紧急下发
            /// </summary>
            public const string DownloadUrgent = "1";
            /// <summary>
            /// 上传
            /// </summary>
            public const string Upload = "2";

            public const string FirstJob = "99";

        }

        public class IsComplex
        {
            public const string NotComplex = "0";

            public const string Complex = "1";
        }


        public class ResponseMessage
        {
            public const string OK = "OK";

            public const string None = "None";

            public const string Error = "Error";
        }
    }
}