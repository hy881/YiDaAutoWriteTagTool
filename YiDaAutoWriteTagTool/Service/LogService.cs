using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Interface;

namespace YiDaAutoWriteTagTool.Service
{
    internal class LogService : ILogService
    {
        private string _ProductListFilePath = "";      
        private string _WorkLogFilePath = "";
        private string _TempProductListFilePath = "";

        public async Task CreateCsvLogAsync(string fileName)
        {
             await Task.Run(() =>
             {
                 try
                 {
                     string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log", fileName);
                     _WorkLogFilePath = Path.Combine(filePath, $"{fileName}_WorkFlowLog_{DateTime.Now.ToString("yyyy_MM_dd HH_mm_ss")}_Log.txt");
                     _ProductListFilePath = Path.Combine(filePath, $"{fileName}_List_Log.csv");
                     bool bCreate = CsvUtil.CreateFileIfNotExist(_ProductListFilePath);
                     if (bCreate)
                     {
                         CsvUtil.WriteCsvHeader(_ProductListFilePath, new string[] { "QRCode", "URL", "UID", "DateTime", "Result" });
                     }
                 }
                 catch (Exception ex)
                 {
                     LogManager.GetCurrentClassLogger().Error("CreateCsvLogAsync:" + ex.Message);
                 }
               
             });
           
        }       
        public async Task<Dictionary<string,string>> ReadCsvFileScanBurnModeAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    Dictionary<string,string> csvDatas = new Dictionary<string, string>();
                    List<string[]> readDatas = CsvUtil.ReadCsv(filePath, true);
                    for (int i = 0; i < readDatas.Count; i++)
                    {
                        csvDatas.Add(readDatas[i][1], readDatas[i][2]);
                    }
                    return csvDatas;
                }
                catch (Exception)
                {
                    throw; 
                }
              
            });         
        }

        public async Task<List<string>> ReadCsvFileBurnModeAsync(string filePath)
        {
            return await Task.Run(()=>
            {
                try
                {
                    List<string> csvDatas = new List<string>();
                    List<string[]> readDatas = CsvUtil.ReadCsv(filePath, true);
                    for (int i = 0; i < readDatas.Count; i++)
                    {
                        csvDatas.Add(readDatas[i][2]);
                    }                  
                    return csvDatas;
                }
                catch (Exception)
                {
                    return null;
                }
            });
        }

        public async Task WriteCsvFileAsync(BurnInfo burnInfo)
        {
            await Task.Run(() =>
            {
                try
                {
                    string[] writeData = new string[5];
                    writeData[0] = burnInfo.QRCode;
                    writeData[1] = burnInfo.Url;
                    writeData[2] = burnInfo.Uid;
                    writeData[3] = burnInfo.DateTime;
                    writeData[4] = burnInfo.BurnResult.ToString();
                    if (String.IsNullOrEmpty(_ProductListFilePath))
                    {
                        string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log", "test");
                        _ProductListFilePath = Path.Combine(filePath, $"test_List_Log_{DateTime.Now.ToString("yyyy_MM_dd")}.csv");
                    }
                    CsvUtil.WriteCsv(_ProductListFilePath, writeData);
                }
                catch (Exception ex)
                {
                    LogManager.GetCurrentClassLogger().Error("WriteCsvFileAsync:"+ex.Message);
                }
              
            });
            
        }

        public async Task WriteWorkFlowLogAsync(string log)
        {
            await Task.Run(() =>
            {
                try
                {
                    if (String.IsNullOrEmpty(_WorkLogFilePath))
                    {
                        string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log", "test");
                        _WorkLogFilePath = Path.Combine(filePath, $"test_WorkFlowLog_{DateTime.Now.ToString("yyyy_MM_dd HH_mm_ss")}_Log.txt");                        
                    }
                    LogUtil.WriteWorkLog(_WorkLogFilePath, log);
                }
                catch (Exception ex)
                {
                    LogManager.GetCurrentClassLogger().Error("WriteWorkFlowLogAsync:" + ex.Message);
                }
             
            });
        }

        public async Task<bool> JudgeHasDataInstances(string fileName)
        {
            return await Task.Run(() =>
            {
                string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log", fileName);
                _TempProductListFilePath = Path.Combine(filePath, $"{fileName}_TempProductList.csv");
                bool bCreate = CsvUtil.CreateFileIfNotExist(_TempProductListFilePath);
                return bCreate;
            });
        }
        public async Task CreateCsvFileInstances(List<string> dataList)
        {
            await Task.Run(() =>
            {
                try
                {
                    foreach (var data in dataList)
                    {
                        CsvUtil.WriteCsv(_TempProductListFilePath, new string[] { data});
                    }
                }
                catch (Exception ex)
                {
                    LogManager.GetCurrentClassLogger().Error("DeleteInstancesUsedData:" + ex.Message);
                }
            });
        }

        public async Task<List<string>> ReadInstancesDataList()
        {
            return await Task.Run(() =>
            {
                try
                {
                    List<string> csvDatas = new List<string>();
                    List<string[]> readDatas = CsvUtil.ReadCsv(_TempProductListFilePath, false);
                    for (int i = 0; i < readDatas.Count; i++)
                    {
                        csvDatas.Add(readDatas[i][0]);
                    }
                    return csvDatas;
                }
                catch (Exception)
                {
                    return null;
                }
            });
        }

        public async Task DeleteInstancesUsedData(string url)
        {
            await Task.Run(async () =>
            {
                try
                {
                    List<string> dataList = await ReadInstancesDataList();
                    dataList.RemoveAll(item => item == url);
                    CsvUtil.WriteAllCsv(_TempProductListFilePath, dataList);
                }
                catch (Exception ex)
                {
                    LogManager.GetCurrentClassLogger().Error("DeleteInstancesUsedData:" + ex.Message);
                }
              
            });
        }



        public async void UploadCheckDataCsvFile()
        {
            try
            {
                string url = IniUtil.readIniFileToString("config", "UploadUrl", "");
                if (!String.IsNullOrEmpty(url))
                {
                    FileUploader uploader = new FileUploader();
                    string response = await uploader.UploadFileAsync(url,GetCpuId(), _ProductListFilePath);
                }              
            }
            catch (Exception ex)
            {
                Console.WriteLine($"上传失败: {ex.Message}");
            }
        }

        private string GetCpuId()
        {
            var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");
            foreach (ManagementObject obj in searcher.Get())
            {
                return obj["ProcessorId"]?.ToString()?.Trim() ?? "Unknown";
            }
            return "Unknown";
        }
    }
}
