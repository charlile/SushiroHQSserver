using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

namespace HQWebService
{
    // 注意: 如果更改此处的接口名称 "IHQDownloadService"，也必须更新 Web.config 中对 "IHQDownloadService" 的引用。
    [ServiceContract]
    public interface IHQDownloadService
    {
        [OperationContract]
        ResponseParameter DoWork(RequestParameter param);
    }

    [DataContract]
    public class RequestParameter
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [DataMember]
        public string UserID { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        [DataMember]
        public string Pwd { get; set; }
        //公司ID
        [DataMember]
        public string CompanyId { get; set; }

        //店铺ID
        [DataMember]
        public string StoreId { get; set; }

        //任务ID
        [DataMember]
        public string JobId { get; set; }

        //表版本号
        [DataMember]
        public DataSet dsVersion { get; set; }
    }

    [DataContract]
    public class ResponseParameter
    {
        //响应消息
        [DataMember]
        public string strMsg { get; set; }
        //下载的数据
        [DataMember]
        public DataSet dsData { get; set; }
        //配置
        [DataMember]
        public List<Config> dsConfig { get; set; }
    }
}
  