using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Data;

namespace HQWebService
{
    // 注意: 使用“重构”菜单上的“重命名”命令，可以同时更改代码和配置文件中的接口名“IHQUploadService”。
    [ServiceContract]
    public interface IHQUploadService
    {
        [OperationContract]
        UploadResponse DoWork(UploadParam param);
    }

    [DataContract]
    public class UploadParam
    {
        // 上传数据 主从表 按照从表主表顺序处理
        // principal and subordinate 主从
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
        /// <summary>
        /// 店铺ID
        /// </summary>
        [DataMember]
        public string StoreId { get; set; }
        /// <summary>
        /// 主表名称
        /// </summary>
        [DataMember]
        public string JobId { get; set; }
        /// <summary>
        /// 上传数据
        /// </summary>
        [DataMember]
        public DataSet dsData { get; set; }
    }

    [DataContract]
    public class UploadResponse
    {
        //响应消息
        [DataMember]
        public string strMsg { get; set; }
      
    }
}
