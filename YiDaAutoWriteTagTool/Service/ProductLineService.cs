using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Interface;

namespace YiDaAutoWriteTagTool.Service
{
    public enum WorkMode
    {
        Test_Mode,
        ScanAndBurn_Mode,
        Burn_Mode,
        Check_Mode
    }
    internal class ProductLineService : IProductLineService
    {
        private Dictionary<LineId, ILineDeviceService> _LineList;
        private readonly IPlcService _plcService;
        private readonly LogService _logService;

        public event EventHandler<LineStatus> LineStatusChanged;

        public event EventHandler<string> ErrorMessageReport;

        public event EventHandler<BurnInfo> BurnInfoUpdate;

        public event Action<string> SystemMessageReport;

        public event Action<LineId,string> ProductLineMessageReport;

        public event Action<LineId,string> ProductLineWarnReport;

        public event Action<int,int, int> ProductNumReport;
        public ProductInfo _productInfo = new ProductInfo();

        //private int _sumNum = 0;
        //private int _sucNum = 0;
        //private int _failNum = 0;

        private LineConfig _lineConfig;
        public ProductLineService() 
        { 
            _plcService = new PlcService();
            _logService = new LogService();
        }
      
        //连接PLC和产线设备
        public async Task<OperationResult> InitProductLine()
        {
            StringBuilder log= new StringBuilder();
            try
            {
                //1.先读取Ini配置文件
                log.AppendLine("开始读取Ini配置文件");
                string plcIpStr = IniUtil.readIniFileToString("config", "PlcIp", "");
                string plcPortStr = IniUtil.readIniFileToString("config", "PlcPort", "");
                log.AppendLine($"读取Plc Ip:{plcIpStr},Port{plcPortStr}");
                if (plcIpStr.Length.Equals(0)||String.IsNullOrEmpty(plcPortStr))
                {
                    log.AppendLine("Ini配置文件Plc参数错误");
                    return OperationResult.Failure(-1,"Ini配置文件Plc参数错误",log.ToString());
                }
                //连接PLC
                log.AppendLine("开始连接Plc");
                OperationResult result = await _plcService.ConnectToPlcAsync(plcIpStr, Convert.ToInt16(plcPortStr));
                log.AppendLine(result.Log);
                if (!result.IsSuccess)
                {
                    log.AppendLine("连接Plc失败");
                    return OperationResult.Failure(-1,result.ErrorMessage,log.ToString());
                }
                log.AppendLine("Plc连接成功");
                //读取产线的参数,判断Ini配置文件是否正确
                log.AppendLine("读取产线配置参数");
                DeviceParams lineAParams = await ReadIniConfigFile("LineA");
                DeviceParams lineBParams = await ReadIniConfigFile("LineB");
                if (lineAParams.ReaderIp.Length.Equals(0) ||
                    lineBParams.ReaderIp.Length.Equals(0) ||
                    lineAParams.QRDeviceIp.Length.Equals(0) ||
                    lineBParams.QRDeviceIp.Length.Equals(0))
                {
                    log.AppendLine("Ini配置文件产线参数错误");
                    return OperationResult.Failure(-1, "Ini配置文件产线参数错误", log.ToString());
                }
                //连接两条产线
                _LineList = new Dictionary<LineId, ILineDeviceService>
                {
                    {LineId.LineA,new LineDeviceService(lineAParams)},
                    {LineId.LineB,new LineDeviceService(lineBParams)}
                };
                log.AppendLine("开始连接产线设备");
                OperationResult taskA = await _LineList[LineId.LineA].InitDevice();
                OperationResult taskB = await _LineList[LineId.LineB].InitDevice();
               // await Task.WhenAll(taskA,taskB);
                if (!taskA.IsSuccess)
                {
                    log.AppendLine(taskA.Log);
                    log.AppendLine("LineA:设备连接失败");
                    return OperationResult.Failure(-1, taskA.ErrorMessage, log.ToString());
                }
                else
                {
                    log.AppendLine("LineA:设备连接成功");
                }
                if (!taskB.IsSuccess)
                {
                    log.AppendLine(taskB.Log);
                    log.AppendLine("LineB:设备连接失败");
                    return OperationResult.Failure(-1, taskB.ErrorMessage, log.ToString());
                }
                else
                {
                    log.AppendLine("LineB:设备连接成功");
                }
                log.AppendLine("产线连接成功");
                return OperationResult.Success(log.ToString());
            }
            catch (Exception ex)
            {
                log.AppendLine($"初始化产线失败:{ex.Message}");
                return OperationResult.Failure(-1, $"初始化产线失败:{ex.Message}", log.ToString());
            }           
        }
        //读取Ini配置文件
        private async Task ReadIniConfigFile()
        {
            await Task.Run(() =>
            {
                _lineConfig.Key = IniUtil.readIniFileToString("config", "Key", "");
                _lineConfig.CrcKey = IniUtil.readIniFileToString("config", "CRCKey", "");
                _lineConfig.PrivateKey = IniUtil.readIniFileToString("config", "PrivateKey", "");
            });
        }

        private async Task<DeviceParams> ReadIniConfigFile(string lineName)
        {
            return await Task.Run(() =>
            {
                DeviceParams deviceParams = new DeviceParams();
                deviceParams.ReaderMode = IniUtil.readIniFileToInt("config", "TagType", 0);
                deviceParams.ReaderIp = IniUtil.readIniFileToString(lineName, "ReaderIp", "");
                deviceParams.ReaderPort = IniUtil.readIniFileToString(lineName, "ReaderPort", "");
                deviceParams.QRDeviceIp = IniUtil.readIniFileToString(lineName, "QRIp", "");
                deviceParams.QRDevicePort = IniUtil.readIniFileToString(lineName, "QRPort", "");
                return deviceParams;
            });

        }
 
        private CancellationTokenSource _listeningCts;
        //启动PLC 开始生产
        public async Task StartProductLineAsync(LineConfig lineConfig)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                if (_productInfo.TotalProduction==0 && lineConfig.ProductMode!=WorkMode.Test_Mode)
                {
                    ErrorMessageReport?.Invoke(this,"导入数据不足,请重新导入");
                    return;
                }
                else if (_productInfo.TotalProduction==_productInfo.SumProduction && lineConfig.ProductMode != WorkMode.Test_Mode)
                {
                    ErrorMessageReport?.Invoke(this, "文件已生产结束");
                    return;
                }
                _plcService.ClearLineIoStatus();
                //先启动PLC
                sb.AppendLine("开始启动PLC");
                Task<OperationResult> taskA = _plcService.ControlPlcSystemAsync(LineId.LineA,true);
                Task<OperationResult> taskB = _plcService.ControlPlcSystemAsync(LineId.LineB,true);
                var controlResults = await Task.WhenAll(taskA, taskB).ConfigureAwait(false);
                sb.AppendLine(controlResults[0].Log).AppendLine(controlResults[1].Log);
                if (!controlResults[0].IsSuccess)
                {
                    sb.AppendLine($"LineA:产线启动失败:{controlResults[0].ErrorMessage}");
                    ErrorMessageReport?.Invoke(this, $"LineA:产线启动失败:{controlResults[0].ErrorMessage}");
                    return;
                }
                if (!controlResults[1].IsSuccess)
                {
                    sb.AppendLine($"LineB:产线启动失败:{controlResults[0].ErrorMessage}");
                    ErrorMessageReport?.Invoke(this, $"LineB:产线启动失败:{controlResults[0].ErrorMessage}");
                    return;
                }
                _lineConfig= lineConfig;
                if (_lineConfig.ProductNum>0)
                {
                    _productInfo.RatedProduction = _lineConfig.ProductNum;
                }
                await ReadIniConfigFile();
                Task<OperationResult> taskA1 = _LineList[LineId.LineA].ChangeReaderMode(_lineConfig.TagType);
                Task<OperationResult> taskB1 = _LineList[LineId.LineB].ChangeReaderMode(_lineConfig.TagType);
                var rlt=await Task.WhenAll(taskA1 , taskB1).ConfigureAwait(false);
                sb.AppendLine(rlt[0].Log).AppendLine(rlt[1].Log);
                if (!rlt[0].IsSuccess)
                {
                    sb.AppendLine($"{LineId.LineA}:产线启动失败:{rlt[0].ErrorMessage}");
                    ErrorMessageReport?.Invoke(this,$"{LineId.LineA}:产线启动失败:{rlt[0].ErrorMessage}");
                    return;
                }
                if (!rlt[1].IsSuccess)
                {
                    sb.AppendLine($"{LineId.LineB}:产线启动失败:{rlt[0].ErrorMessage}");
                    ErrorMessageReport?.Invoke(this, $"{LineId.LineB}:产线启动失败:{rlt[0].ErrorMessage}");
                    return;
                }
                //开始监听产线信息
                sb.AppendLine("产线启动成功");
                _listeningCts = new CancellationTokenSource();
                _ = Task.Run(() => StartLineListening(_listeningCts.Token));
            }
            catch (Exception ex)
            {
                sb.AppendLine($"产线启动失败:{ex.Message}");
                ErrorMessageReport?.Invoke(this, $"产线启动失败:{ex.Message}");
                return;
            }
        }
        //停止PLC 停止生产
        public async Task<OperationResult> StopProductLine()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                StopLineListening();
                sb.AppendLine("正在停止所有产线");
                Task<OperationResult> taskA = _plcService.ControlPlcSystemAsync(LineId.LineA, false);
                Task<OperationResult> taskB = _plcService.ControlPlcSystemAsync(LineId.LineB, false);              
                var controlResults = await Task.WhenAll(taskA, taskB).ConfigureAwait(false);
                if (!controlResults[0].IsSuccess)
                {
                    sb.AppendLine("LineA:停止失败");
                    sb.AppendLine(controlResults[0].ErrorMessage);
                }
                else
                {
                    sb.AppendLine($"LineA:停止成功");
                }
                if (!controlResults[1].IsSuccess)
                {
                    sb.AppendLine("LineB:停止失败");
                    sb.AppendLine(controlResults[1].ErrorMessage);
                }
                else
                {
                    sb.AppendLine($"LineB:停止成功");
                }
                if (!controlResults[0].IsSuccess || !controlResults[1].IsSuccess)
                {
                    return OperationResult.Failure(-1, "PLC停止失败", sb.ToString());
                }
                sb.AppendLine("所有产线停止成功");
                _logService.UploadCheckDataCsvFile();
                sb.AppendLine("上传生产日志");
                return OperationResult.Success(sb.ToString());
            }
            catch (Exception ex)
            {
                sb.AppendLine($"PLC未知错误:{ex.Message}");
                return OperationResult.Failure(-1, ex.Message, sb.ToString());
            }
        }
        private async Task StartLineListening(CancellationToken token)
        {
            var tasks = new[]
            {
                 StartSingleLine(LineId.LineA, token),
                 StartSingleLine(LineId.LineB, token)
            };
            await Task.WhenAll(tasks);

        }   
        private void StopLineListening()
        {
            _listeningCts?.Cancel();
            _listeningCts?.Dispose();
            _listeningCts = null;
        }     
       

        ConcurrentQueue<BurnInfo> qrQueue = new ConcurrentQueue<BurnInfo>();
        #region 单个产线工作
        //启动单产线
        private async Task StartSingleLine(LineId lineId, CancellationToken token)
        {
            var channel = Channel.CreateUnbounded<LineStatus>();
            var task = new[]
            {
                MonitorLineStatusAsync(lineId,channel.Writer,token),
                HandleLineStatusAsync(lineId,channel.Reader,token)
            };
            await Task.WhenAll(task);
        }
        //单产线监控IO状态
        private async Task MonitorLineStatusAsync(LineId lineId,ChannelWriter<LineStatus> statusOut, CancellationToken token)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                bool bCheck = false;
                while (!token.IsCancellationRequested)
                {
                    sb.Clear();
                    sb.AppendLine($"{lineId}:读取产线状态");
                    var statusResult = await _plcService.ReadPlcSystemStatusAsync(lineId);
                    sb.AppendLine(statusResult.Log);
                    if (!statusResult.IsSuccess)
                    {
                        //报警
                        ErrorMessageReport?.Invoke(this,$"PLC错误:{statusResult.ErrorMessage}");
                        continue;
                    }
                    LineStatus lineStatus = (LineStatus)statusResult.Data;
                    if (!bCheck)
                    {
                        if (lineStatus.TagInPlace)
                        {
                            throw new Exception("请清理产线标签");                          
                        }
                        bCheck = true;
                    }
                    if (lineStatus.SystemError)
                    {
                        // throw new Exception($"{lineId}:排废位置故障");
                        ProductLineWarnReport?.Invoke(lineId, "排废位置故障");
                    }
                    await statusOut.WriteAsync(lineStatus);
                    LineStatusChanged?.Invoke(this, lineStatus);
                    ProductLineMessageReport?.Invoke(lineId, sb.ToString());
                    await _logService.WriteWorkFlowLogAsync(sb.ToString());
                }
            }
            catch (OperationCanceledException)
            {
                sb.AppendLine($"{lineId}:监听停止");
                ProductLineMessageReport?.Invoke(lineId,sb.ToString());
            }
            catch (Exception ex)
            {
                ErrorMessageReport?.Invoke(this, $"错误:{ex.Message}");
            }
            finally
            {
                statusOut.Complete();
            }

        }
        //处理IO状态
        private async Task HandleLineStatusAsync(LineId lineId,ChannelReader<LineStatus> statusIn,CancellationToken token)
        {
            try
            {             
                while (await statusIn.WaitToReadAsync(token))
                {
                    while (statusIn.TryRead(out var status))
                    {
                        StringBuilder sb=new StringBuilder();
                        if (status.QRInPlace)
                        {
                            sb.AppendLine("扫码IO触发");
                            _ = Task.Run(async () =>
                            {
                                await ScanTaskAsync(lineId, _lineConfig.ProductMode);
                            });
                        }
                        if (status.TagInPlace)
                        {
                            sb.AppendLine("烧录IO触发");
                            _ = Task.Run(async () =>
                            {
                                await BurnTaskAsync(lineId, _lineConfig.ProductMode);
                            });
                        }
                        //日志送出
                        ProductLineMessageReport?.Invoke(lineId, sb.ToString());
                        await _logService.WriteWorkFlowLogAsync(sb.ToString());
                    }
                }
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                LogManager.GetCurrentClassLogger().Error($"HandleLineStatusAsync:{lineId}:{ex.Message}");
                ErrorMessageReport?.Invoke(this, $"错误:{ex.Message}");
            }
        }
        
        //扫码
        private async Task ScanTaskAsync(LineId lineId,WorkMode mode)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"{lineId}:IO1触发");
                BurnInfo burnInfo = new BurnInfo(lineId);
                if (mode == WorkMode.Test_Mode)
                {
                    sb.AppendLine($"{lineId}:开始扫码");
                    OperationResult qrResult = await _LineList[lineId].ScanQr();
                    if (!qrResult.IsSuccess)
                    {
                        burnInfo.BurnResult = false;
                        sb.AppendLine($"{lineId}:扫码失败,{qrResult.ErrorMessage}");
                    }
                    else
                    {
                        burnInfo.BurnResult = true;
                        sb.AppendLine($"{lineId}:扫码成功,qr={qrResult.Data.ToString()}");
                        burnInfo.QRCode = qrResult.Data.ToString();                        
                    }
                }
                else if (mode == WorkMode.ScanAndBurn_Mode)
                {
                    sb.AppendLine($"{lineId}:开始扫码");
                    OperationResult qrResult = await _LineList[lineId].ScanQr();
                    if (!qrResult.IsSuccess)
                    {
                        burnInfo.BurnResult = false;
                        sb.AppendLine($"{lineId}:扫码失败,{qrResult.ErrorMessage}");
                    }
                    else
                    {
                        sb.AppendLine($"{lineId}:扫码成功,qr={qrResult.Data.ToString()}");
                        //找寻URL
                        burnInfo.QRCode = qrResult.Data.ToString();
                        var datalist = (lineId == LineId.LineA) ? _LineAData : _LineBData;
                        if (datalist.ContainsKey(burnInfo.QRCode))
                        {
                            burnInfo.Url = datalist[burnInfo.QRCode];
                            sb.AppendLine($"{lineId}:查询数据={burnInfo.Url}");
                            burnInfo.BurnResult = true;
                        }
                        else
                        {
                            sb.AppendLine("没有查询到数据");
                            burnInfo.BurnResult = false;
                        }                        
                    }
                }
                else if (mode == WorkMode.Burn_Mode)
                {
                    burnInfo.BurnResult = true;
                }
                else
                {
                    //读模式
                    burnInfo.BurnResult = true;
                }
                qrQueue.Enqueue(burnInfo);
                sb.AppendLine($"{lineId}:发送扫码结果到PLC,result={burnInfo.BurnResult}");
                await _plcService.SendQRResultToPlcAsync(lineId, burnInfo.BurnResult);
                ProductLineMessageReport?.Invoke(lineId, sb.ToString());
                await _logService.WriteWorkFlowLogAsync(sb.ToString());
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                LogManager.GetCurrentClassLogger().Error($"ScanTaskAsync:{lineId}:{ex.Message}");
                ErrorMessageReport?.Invoke(this, $"错误:{ex.Message}");
            }
           

        }
        //烧录
        private async Task BurnTaskAsync(LineId lineId, WorkMode mode)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                BurnInfo burnInfo = new BurnInfo();
                sb.AppendLine($"{lineId}:开始读卡");
                qrQueue.TryDequeue(out var qrQueue_burnInfo);
                burnInfo.LineId = qrQueue_burnInfo.LineId;
                burnInfo.QRCode = qrQueue_burnInfo.QRCode;
                burnInfo.Url = qrQueue_burnInfo.Url;
                burnInfo.BurnResult = qrQueue_burnInfo.BurnResult;
                if (mode == WorkMode.Test_Mode)
                {
                    if (!burnInfo.BurnResult)
                    {
                        sb.AppendLine("扫码阶段错误，丢弃");
                        //扫码失败的直接丢弃
                        burnInfo.Message = "扫码失败";
                        await _plcService.SendResultToPlcAsync(lineId, false);
                    }
                    else
                    {
                        //开始读取UID
                        var burnResult = await _LineList[lineId].GetUid();
                        sb.AppendLine(burnResult.Log);
                        if (!burnResult.IsSuccess)
                        {
                            burnInfo.Message = "读卡失败";
                            burnInfo.BurnResult = false;
                            sb.AppendLine($"{lineId}:读取失败,{burnResult.ErrorMessage}");
                            Interlocked.Increment(ref _productInfo.FailProduction);
                        }
                        else
                        {
                            burnInfo.Message = "读卡成功";
                            burnInfo.BurnResult = true;
                            burnInfo.Uid = burnResult.Data.ToString();
                            Interlocked.Increment(ref _productInfo.CurrentProduction);
                            sb.AppendLine($"{lineId}:读取成功，UID={burnResult.Data}");
                        }
                        burnInfo.DateTime = TranfUtil.getCurrentTime();
                    }
                }
                else if (mode == WorkMode.ScanAndBurn_Mode)
                {
                    var burnResult = await _LineList[lineId].BurnTag(burnInfo.Url,
                        _lineConfig.Key, _lineConfig.CrcKey, _lineConfig.PrivateKey, _lineConfig.IsLock);
                    
                    sb.AppendLine(burnResult.Log);
                    if (!burnResult.IsSuccess)
                    {
                        burnInfo.Message = "烧录失败";
                        burnInfo.BurnResult = false;
                        sb.AppendLine($"{lineId}:烧录失败,{burnResult.ErrorMessage}");
                        Interlocked.Increment(ref _productInfo.FailProduction);
                    }
                    else
                    {
                        burnInfo.Message = "烧录成功";
                        Interlocked.Increment(ref _productInfo.CurrentProduction);
                        Interlocked.Increment(ref _productInfo.SumProduction);
                        burnInfo.BurnResult = true;
                        BurnData burnData=(BurnData)burnResult.Data;
                        burnInfo.Uid = burnData.Uid;
                        burnInfo.Url = burnData.Url;
                        burnInfo.DateTime = TranfUtil.getCurrentTime();
                        sb.AppendLine($"{lineId}:烧录成功，UID={burnResult.Data},URL={burnInfo.Url}");
                    }
                    burnInfo.DateTime = TranfUtil.getCurrentTime();
                }
                else if (mode == WorkMode.Burn_Mode)
                {
                    _shareQueue.TryDequeue(out string url);
                    if (!string.IsNullOrEmpty(url))
                    {
                        var burnResult = await _LineList[lineId].BurnTag(url,
                       _lineConfig.Key, _lineConfig.CrcKey, _lineConfig.PrivateKey, _lineConfig.IsLock);
                        //  var burnResult = await _LineList[lineId].GetUid();
                        if (!burnResult.IsSuccess)
                        {
                            burnInfo.Message = "烧录失败";
                            burnInfo.BurnResult = false;
                            sb.AppendLine($"{lineId}:烧录失败,{burnResult.ErrorMessage}");
                            Interlocked.Increment(ref _productInfo.FailProduction);
                            lock (_lockData)
                            {
                                _shareQueue.Enqueue(url);
                            }
                        }
                        else
                        {
                            burnInfo.Message = "烧录成功";
                            Interlocked.Increment(ref _productInfo.CurrentProduction);
                            Interlocked.Increment(ref _productInfo.SumProduction);
                            burnInfo.BurnResult = true;
                            BurnData burnData = (BurnData)burnResult.Data;
                            burnInfo.Uid = burnData.Uid;
                           // burnInfo.Uid = burnResult.Data.ToString();
                            burnInfo.Url = burnData.Url;
                            burnInfo.DateTime = TranfUtil.getCurrentTime();
                            sb.AppendLine($"{lineId}:烧录成功，UID={burnResult.Data},URL={burnInfo.Url}");
                            await _logService.DeleteInstancesUsedData(url);
                        }
                    }
                }
                else
                {
                    var checkResult = await _LineList[lineId].CheckTag(_lineConfig.Key);
                    sb.AppendLine(checkResult.Log);
                    if (!checkResult.IsSuccess)
                    {
                        burnInfo.Message = "检验失败";
                        burnInfo.BurnResult = false;
                        sb.AppendLine($"{lineId}:检验失败,{checkResult.ErrorMessage}");
                        Interlocked.Increment(ref _productInfo.FailProduction);
                    }
                    else
                    {
                        burnInfo.Message = "检验成功";
                        Interlocked.Increment(ref _productInfo.CurrentProduction);
                        burnInfo.BurnResult = true;
                        var data = (Tuple<string, string>)checkResult.Data;
                        burnInfo.Uid = data.Item1;
                        burnInfo.Url = data.Item2;
                        sb.AppendLine($"{lineId}:烧录成功，UID={burnInfo.Uid},URL={burnInfo.Url}");
                    }
                }
               
                sb.AppendLine($"{lineId}:发送PLC结果={burnInfo.BurnResult}");
                await _plcService.SendResultToPlcAsync(lineId, burnInfo.BurnResult);
                ProductLineMessageReport?.Invoke(lineId, sb.ToString());
                await _logService.WriteWorkFlowLogAsync(sb.ToString());
                await SaveBurnResult(burnInfo);
                
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {   
                LogManager.GetCurrentClassLogger().Error($"BurnTaskAsync:{lineId}:{ex.Message}");
                ErrorMessageReport?.Invoke(this, $"错误:{ex.Message}");
            }

        }      
        //保存生产日志
        private async Task SaveBurnResult(BurnInfo burnInfo)
        {
            await _logService.WriteCsvFileAsync(burnInfo);
            ProductNumReport?.Invoke(_productInfo.TotalProduction, _productInfo.SumProduction, _productInfo.FailProduction);
            BurnInfoUpdate?.Invoke(this, burnInfo);
            if (_lineConfig.ProductMode == WorkMode.ScanAndBurn_Mode )
            {
                if (_productInfo.RatedProduction == _productInfo.CurrentProduction)
                {
                    clearProductNum();
                    ErrorMessageReport?.Invoke(this, "生产结束");
                }
            }
            else if (_lineConfig.ProductMode == WorkMode.Burn_Mode)
            {
                if (_productInfo.CurrentProduction ==_productInfo.RatedProduction)
                {
                    clearProductNum();
                    ErrorMessageReport?.Invoke(this, "生产结束");

                }
                else if (_shareQueue.IsEmpty)
                {
                    ErrorMessageReport?.Invoke(this, "数据已用完");
                }
            }
            
        }

        #endregion

        #region 导入文件
        private Dictionary<string, string> _LineAData = new Dictionary<string, string>();
        private Dictionary<string, string> _LineBData = new Dictionary<string, string>();
        private ConcurrentQueue<string> _shareQueue = new ConcurrentQueue<string>();
        //  private List<string> _LineShareData= new List<string>();
        //  private int _currentDataIndex = 0;
        private readonly object _lockData = new object();

        public async Task OpenCsvFile(string filePath,LineConfig lineConfig)
        {
            try
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                if (lineConfig.ProductMode == WorkMode.ScanAndBurn_Mode)
                {
                    Dictionary<string, string> csvDatas = await _logService.ReadCsvFileScanBurnModeAsync(filePath);
                    if (csvDatas.Count > 0)
                    {
                        if (lineConfig.ProductNum > csvDatas.Count)
                        {
                            ErrorMessageReport?.Invoke(this, $"错误:额定数目不能大于导入文件数目");
                            return;
                        }
                        SetProductDataListForScanAndBurnMode(csvDatas,lineConfig.ProductNum);
                    }
                    else
                    {
                        ErrorMessageReport?.Invoke(this, $"错误:无效的导入文件");
                        return;
                    }
                }
                else if (lineConfig.ProductMode == WorkMode.Burn_Mode)
                {
                    List<string> csvDatas = new List<string>();
                    //判断是否有副本
                    bool bExit = await _logService.JudgeHasDataInstances(fileName);
                    if (!bExit)
                    {
                        csvDatas = await _logService.ReadInstancesDataList();
                    }
                    else
                    {
                        csvDatas = await _logService.ReadCsvFileBurnModeAsync(filePath);
                        //创建副本
                        await _logService.CreateCsvFileInstances(csvDatas);
                    }
                    if (csvDatas.Count > 0)
                    {
                        if (lineConfig.ProductNum > csvDatas.Count)
                        {
                            ErrorMessageReport?.Invoke(this, "错误:额定数目不能大于导入文件数目");
                            return;
                        }
                        SetProductDataListForBurnMode(csvDatas, lineConfig.ProductNum );
                    }
                    else
                    {
                        ErrorMessageReport?.Invoke(this, "错误:无效的导入文件");
                        return;
                    }
                }

                await _logService.CreateCsvLogAsync(fileName);
            }
            catch (Exception ex)
            {
                ErrorMessageReport?.Invoke(this, $"错误:{ex.Message}");
            }

        }

        //给产线设置写码数据
        private void SetProductDataListForScanAndBurnMode(Dictionary<string, string> csvDatas,int setNum)
        {
            _LineAData.Clear();
            _LineBData.Clear();
            _productInfo.TotalProduction = csvDatas.Count;
            foreach (var p in csvDatas)
            {
                _LineAData.Add(p.Key, p.Value);
                _LineBData.Add(p.Key, p.Value);
            }
            if (setNum == 0)
            {
                //_sumNum = csvDatas.Count;
                _productInfo.RatedProduction = csvDatas.Count;
            }
            else
            {
                //_sumNum = setNum;
                _productInfo.RatedProduction = setNum;
            }
            _productInfo.SumProduction = 0;
            _productInfo.CurrentProduction = 0;
            _productInfo.FailProduction = 0;
            //_sucNum = 0;
            //_failNum = 0;
            ProductNumReport?.Invoke(_productInfo.TotalProduction, _productInfo.SumProduction, _productInfo.FailProduction);
        }

        private void SetProductDataListForBurnMode(List<string> csvDatas,int setNum)
        {
            _shareQueue = new ConcurrentQueue<string>();
            _productInfo.TotalProduction = csvDatas.Count;
            if (setNum == 0)
            {
                //_sumNum = csvDatas.Count;
                _productInfo.RatedProduction = csvDatas.Count;
            }
            else
            {
                //_sumNum = setNum;
                _productInfo.RatedProduction = setNum;
            }
            for (int i = 0; i < csvDatas.Count; i++)
            {
                _shareQueue.Enqueue(csvDatas[i]);
            }
            _productInfo.SumProduction = 0;
            _productInfo.CurrentProduction = 0;
            _productInfo.FailProduction = 0;
            //_sucNum = 0;
            //_failNum = 0;
            ProductNumReport?.Invoke(_productInfo.TotalProduction, _productInfo.SumProduction, _productInfo.FailProduction);
        }

        private void clearProductNum()
        {
            _productInfo.CurrentProduction = 0;
        }
        #endregion


    }
}
