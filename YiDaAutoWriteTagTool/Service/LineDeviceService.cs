using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Interface;

namespace YiDaAutoWriteTagTool.Service
{
    public class LineDeviceService : ILineDeviceService
    {
        private readonly IReaderService _readerService;
        private readonly IQRService _qrService;
        private readonly DeviceParams _deviceParams;
        private readonly BurnParams _burnParams;
        public LineDeviceService(DeviceParams deviceParams)
        {
            _readerService = new ReaderService();
            _qrService = new QRService();
            _deviceParams = deviceParams;
        }
                     
        /// <summary>
        /// 写码流程
        /// </summary>
        /// <returns></returns>
        public async Task<OperationResult> BurnTag(string url, string key,string crcKey,string privateKey, bool bLock)
        {
            if (_deviceParams.ReaderMode == 0)
            {
                
                return await _readerService.BurnFM13HS01TagAsync(url, key, crcKey,privateKey, bLock);
            }
            else
            {
                return await _readerService.BurnNtag213TagAsync(url, bLock);
            }
        }

        public async Task CloseDevice()
        {
            try
            {
                Task readerTask = _readerService.CloseReaderAsync();
                Task qrTask = _qrService.CloseQRDevice();
                await Task.WhenAll(readerTask, qrTask);
            }
            catch (Exception)
            {
                
            }
           
        }

        public  async Task<OperationResult> InitDevice()
        {
            Task<OperationResult> readerTask = InitReader(_deviceParams.ReaderIp,_deviceParams.ReaderPort);
            Task<OperationResult> qrTask = InitQR(_deviceParams.QRDeviceIp,_deviceParams.QRDevicePort);
            await Task.WhenAll(readerTask, qrTask).ConfigureAwait(false);
            OperationResult readerResult = await readerTask;
            OperationResult qrResult = await qrTask;
            StringBuilder log = new StringBuilder();
            log.AppendLine(readerResult.Log).AppendLine(qrResult.Log);
            if (!readerResult.IsSuccess)
            {
                log.AppendLine($"初始化产线设备失败:{readerResult.ErrorMessage}");
                return OperationResult.Failure(-1, "初始化产线设备失败", log.ToString());
            }
            else if(!qrResult.IsSuccess)
            {
                log.AppendLine($"初始化产线设备失败:{qrResult.ErrorMessage}");
                return OperationResult.Failure(-1, "初始化产线设备失败", log.ToString());
            }
            log.AppendLine( "设备初始化成功\r\n");
            return OperationResult.Success(log.ToString());
        }

        private async Task<OperationResult> InitReader(string ipStr,string port)
        {
            StringBuilder log= new StringBuilder();
            //加载DLL
            OperationResult result = await _readerService.InitReaderAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                log.AppendLine($"初始化Reader失败:{result.ErrorMessage}");
                return OperationResult.Failure(-1, $"初始化Reader失败:{result.ErrorMessage}", log.ToString());
            }
            //打开设备
            log.AppendLine($"连接Reader,IP:{ipStr},Port:{port}");
            result = await _readerService.OpenReaderAsync(ipStr,port);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                log.AppendLine($"初始化Reader失败:{result.ErrorMessage}");
                return OperationResult.Failure(-1, $"初始化Reader失败:{result.ErrorMessage}", log.ToString());
            }
            //获取设备版本
            result = await _readerService.GetReaderVersionAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                log.AppendLine($"初始化Reader失败:{result.ErrorMessage}");
                return OperationResult.Failure(-1, $"初始化Reader失败:{result.ErrorMessage}", log.ToString());
            }
            //配置设备
            //result = await _readerService.SetReaderConfigAsync(mode);
            //log.AppendLine(result.Log);
            //if (!result.IsSuccess)
            //{
            //    log.AppendLine($"初始化Reader失败:{result.ErrorMessage}");
            //    return OperationResult.Failure(-1, $"初始化Reader失败:{result.ErrorMessage}", log.ToString());
            //}          
            return OperationResult.Success(log.ToString());
        }

        private async Task<OperationResult> InitQR(string ipStr,string port)
        {
            return await _qrService.ConnectQRDevice(ipStr, port);
        }
        public async Task<OperationResult> ScanQr()
        {
            return await _qrService.ReadQRCode();
        }

        public async Task<OperationResult> GetUid()
        {
            if (_deviceParams.ReaderMode == 0)
            {
                return await _readerService.GetUidFor15693Async();
            }
            else
            {
                await _readerService.ControlRfAsync(2);
                return await _readerService.GetUidForNtagAsync();
            }
        }

        public async Task<OperationResult> CheckTag(string password)
        {
            return await _readerService.CheckFM13HS01TagAsync(password);
        }

        public async Task<OperationResult> ChangeReaderMode(int mode)
        {
            _deviceParams.ReaderMode = mode;
            return await _readerService.SetReaderConfigAsync(mode);
        }
    }
}
