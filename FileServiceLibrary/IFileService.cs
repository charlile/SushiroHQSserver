using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.IO;
using System.Data;
namespace FileServiceLibrary
{
    // NOTE: If you change the interface name "IService1" here, you must also update the reference to "IService1" in App.config.
    [ServiceContract]
    public interface IFileService
    {
        [OperationContract]
        void UploadFile(FileUploadMessage request);

        [OperationContract]
        FileStream DownloadFile(string filePath);
        // TODO: Add your service operations here
        /// <summary>
        /// 根据POS版本号获取更新包列表
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="posId"></param>
        /// <param name="posVersion"></param>
        /// <returns></returns>
        [OperationContract]
        DataSet GetUpdateFileNames(string storeId, string posId, string posVersion);
        [OperationContract]
        FileInfo DownloadFileStream(string serverfile, string path);
    }

    [MessageContract]
    public class FileUploadMessage
    {
        [MessageHeader(MustUnderstand = true)]
        public string SavePath;

        [MessageHeader(MustUnderstand = true)]
        public string FileName;

        [MessageBodyMember(Order = 1)]
        public Stream FileData;

    }

  
    [MessageContract]
    public class FileDownloadMessage
    {
        [MessageHeader(MustUnderstand = true)]
        public string FilePath;

        [MessageHeader(MustUnderstand = true)]
        public string FileName;

        [MessageBodyMember(Order = 1)]
        public Stream FileData;

    }

    [DataContract]
    public class CusFileInfo
    {
        public string filepath;

        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public long FileLength { get; set; }
        [DataMember]
        public string MapPath { get; set; }
    }
}
