using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PublicLibrary
{
    public class SystemConst
    {
        #region WebService状态
        /// <summary>
        /// WebService状态
        /// </summary>
        public static class WebServiceStatus
        {
            /// <summary>
            /// 会员无效
            /// </summary>
            public const int CusInvalid = 4;

            /// <summary>
            /// 会员卡已发放
            /// </summary>
            public const int AlreadyGrant = 3;

            /// <summary>
            /// 其他：余额不足，卡不存在，其他数据不存在
            /// </summary>
            public const int SuccNotData = 2;

            /// <summary>
            /// 成功
            /// </summary>
            public const int Succ = 1;
            /// <summary>
            /// 失败
            /// </summary>
            public const int Fail = 0;
            /// <summary>
            /// Web超时
            /// </summary>
            public const int WebTimeout = -1;
            /// <summary>
            /// POS超时
            /// </summary>
            public const int PosTimeout = -2;
            /// <summary>
            /// 礼券不存在
            /// </summary>
            public const int GiftStatus = 5;
            /// <summary>
            /// 礼券待发行
            /// </summary>
            public const int GiftIssue = 6;
            /// <summary>
            /// 礼券已使用
            /// </summary>
            public const int GiftUse = 7;
            /// <summary>
            /// 礼券已过期
            /// </summary>
            public const int GiftExpired = 8;
            /// <summary>
            /// 礼券已发行
            /// </summary>
            public const int GiftIssued = 9;
        }

        public static class WebServiceStatusDesc
        {
            /// <summary>
            /// 会员无效
            /// </summary>
            public const string CusInvalid = "会员无效";

            /// <summary>
            /// 会员卡已发放
            /// </summary>
            public const string AlreadyGrant = "会员卡已发放";

            /// <summary>
            /// 其他：余额不足，卡不存在，其他数据不存在
            /// </summary>
            public const string SuccNotData = "数据不存在";

            /// <summary>
            /// 成功
            /// </summary>
            public const string  Succ = "操作成功";
            /// <summary>
            /// 失败
            /// </summary>
            public const string  Fail = "操作失败";
            /// <summary>
            /// Web超时
            /// </summary>
            public const string  WebTimeout = "连接超时。。。";
            /// <summary>
            /// POS超时
            /// </summary>
            public const int PosTimeout = -2;
            /// <summary>
            /// 礼券不存在
            /// </summary>
            public const string GiftStatus = "礼券不存在";
            /// <summary>
            /// 礼券待发行
            /// </summary>
            public const string GiftIssue = "礼券待发行";
            /// <summary>
            /// 礼券已使用
            /// </summary>
            public const string GiftUse = "礼券已使用";
            /// <summary>
            /// 礼券已过期
            /// </summary>
            public const string GiftExpired = "礼券已过期";
            /// <summary>
            /// 礼券已发行
            /// </summary>
            public const string GiftIssued = "礼券已发行";
        }
        #endregion

        
    }
}
