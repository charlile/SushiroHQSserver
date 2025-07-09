using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.IO;
using System.Data;
using System.ServiceModel.Web;
using DBController;
using System.Diagnostics;

namespace FileServiceLibrary
{
    // NOTE: If you change the class name "Service1" here, you must also update the reference to "Service1" in App.config.
    [ServiceBehavior(IncludeExceptionDetailInFaults = true, ConcurrencyMode = ConcurrencyMode.Multiple)]
    public class FileService : IFileService
    {
        public List<CusFileInfo> GetFiles()
        {
            return files;
        }
        public static List<CusFileInfo> files = new List<CusFileInfo>();
        public FileInfo DownloadFileStream(string serverfile, string path)
        {
            //CusFileInfo file = null;
            //var enumerator = files.Where((t) => t.MapPath == path + "/" + serverfile).GetEnumerator();
            //if (enumerator.MoveNext())
            //{
            //    file = enumerator.Current;
            //}
            //else
            //{
            //    throw new FaultException("非法请求。");
            //}
            FileInfo file = new FileInfo(path);
            if (file.Exists)
            {
                var incomingRequest = WebOperationContext.Current.IncomingRequest;
                var outgoingResponse = WebOperationContext.Current.OutgoingResponse;
                long offset = 0, count = file.Length;
                if (incomingRequest.Headers.AllKeys.Contains("Range"))
                {
                    var match = System.Text.RegularExpressions.Regex.Match(incomingRequest.Headers["Range"], @"(?<=bytes\b*=)(\d*)-(\d*)");
                    if (match.Success)
                    {
                        outgoingResponse.StatusCode = System.Net.HttpStatusCode.PartialContent;
                        string v1 = match.Groups[1].Value;
                        string v2 = match.Groups[2].Value;
                        if (!match.NextMatch().Success)
                        {
                            if (v1 == "" && v2 != "")
                            {
                                var r2 = long.Parse(v2);
                                offset = count - r2;
                                count = r2;
                            }
                            else if (v1 != "" && v2 == "")
                            {
                                var r1 = long.Parse(v1);
                                offset = r1;
                                count -= r1;
                            }
                            else if (v1 != "" && v2 != "")
                            {
                                var r1 = long.Parse(v1);
                                var r2 = long.Parse(v2);
                                offset = r1;
                                count -= r2 - r1 + 1;
                            }
                            else
                            {
                                outgoingResponse.StatusCode = System.Net.HttpStatusCode.OK;
                            }
                        }
                    }

                }
                outgoingResponse.ContentType = "text/xml";
                outgoingResponse.ContentLength = count;

                Console.WriteLine("开始下载：" + serverfile + "(" + offset + "--" + count + ")");
                //CusStreamReader fs = new CusStreamReader(new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read), offset, count);
                //fs.Reading += (t) =>
                //{
                //    //限速代码,实际使用时可以去掉，或者精确控制
                //    //Thread.Sleep(300);
                //    Console.WriteLine(t);
                //};
                //FileStream fs = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
                //return fs;
                FileInfo f = new FileInfo(path);
                return f;
            }
            else
            {
                throw new FaultException("没找到文件：" + serverfile);
            }

        }
       
        public void UploadFile(FileUploadMessage request)
        {
            DBControl.RunLog(new StackTrace(true), "文件上传开始");

            try
            {
                string uploadFolder = @"C:\Documents and Settings\Administrator\桌面\FileB\";
                string savaPath = request.SavePath;
                string dateString = DateTime.Now.ToShortDateString().Replace("/", "-");
                string fileName = request.FileName;
                Stream sourceStream = request.FileData;
                FileStream targetStream = null;

                if (!sourceStream.CanRead)
                {
                    throw new Exception("数据流不可读!");
                }
                if (savaPath == null) savaPath = @"Photo\";
                if (!savaPath.EndsWith("\\")) savaPath += "\\";

                uploadFolder = uploadFolder + savaPath + dateString;
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string filePath = Path.Combine(uploadFolder, fileName);
                using (targetStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    //read from the input stream in 4K chunks
                    //and save to output stream
                    const int bufferLen = 4096;
                    byte[] buffer = new byte[bufferLen];
                    int count = 0;
                    while ((count = sourceStream.Read(buffer, 0, bufferLen)) > 0)
                    {
                        targetStream.Write(buffer, 0, count);
                    }
                    targetStream.Close();
                    sourceStream.Close();
                }

                DBControl.RunLog(new StackTrace(true), "文件上传成功");

            }
            catch (Exception exp)
            {
                DBControl.RunLog(new StackTrace(true), "文件上传失败:" + exp.Message);
            }
        }

        public FileStream DownloadFile(string filePath)
        {
            DBControl.RunLog(new StackTrace(true), "文件下载开始");
            FileStream filestream = null;

            try
            {
                filestream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                DBControl.RunLog(new StackTrace(true), "文件下载成功");
            }
            catch(Exception exp)
            {
                DBControl.RunLog(new StackTrace(true), "文件下载失败:" + exp.Message);
            }
            return filestream;
        }

        /// <summary>
        /// 根据POS版本号获取更新包列表
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="posId"></param>
        /// <param name="posVersion"></param>
        /// <returns></returns>
        public DataSet GetUpdateFileNames(string storeId, string posId, string posVersion)
        {
            DataSet dsRtn = new DataSet("DS");
            DBController.DBControl DB = new DBController.DBControl();
            System.Collections.Generic.Dictionary<string, object> dict = new System.Collections.Generic.Dictionary<string, object>();
            dict.Add("@TERMINAL_ID", posId);
            dict.Add("@VERSION_ID", posVersion);
            dict.Add("@STORE_ID", storeId);
            dsRtn = DB.SearchTableDataSet("select vt.STORE_ID,vt.TERMINAL_ID,vt.VERSION_ID,vf.FILE_NAME,vf.COPY_PATH from T_TB_VERSION_TERMINAL vt join T_TB_VERSION_FILE vf on vt.VERSION_ID=vf.VERSION_ID WHERE vt.TERMINAL_ID=@TERMINAL_ID AND vt.VERSION_ID=@VERSION_ID AND vt.STORE_ID=@STORE_ID;"
                + "SELECT store_id,terminal_id,version_id,sql_id,sql_value,state,exprisetime,update_index FROM T_MS_AUTOUPDATE_SQL where STORE_ID=@STORE_ID and TERMINAL_ID=@TERMINAL_ID AND VERSION_ID=@VERSION_ID and state=0 order by update_index", dict);

            return dsRtn;
        }
    }
}