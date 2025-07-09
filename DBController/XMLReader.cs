using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
namespace DBController
{
    public class XMLReader
    {
        /// <summary>
        /// 读取XML信息
        /// </summary>
        /// <param name="xmlFile">xml文件名</param>
        /// <returns></returns>
        //public List<BizXML> readXML(string xmlFile)
        //{
        //    List<BizXML> XMLList = new List<BizXML>();
        //    XmlDocument doc = new XmlDocument();
        //    doc.Load(xmlFile);
        //    XmlNodeList storeNodeList = doc.GetElementsByTagName("store");

        //    foreach (XmlNode xn in storeNodeList)
        //    {
        //        BizXML xmlChild = new BizXML();
        //        xmlChild.ShopCode = xn.Attributes["ID"].Value.ToString();
        //        xmlChild.DBConnction = xn.ChildNodes[0].InnerXml.ToString();
        //        XMLList.Add(xmlChild);
        //    }

        //    return XMLList;
        //}
    }
}
