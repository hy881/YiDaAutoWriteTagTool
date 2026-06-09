using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Interface;
using YiDaAutoWriteTagTool.Service;

namespace YiDaAutoWriteTagTool.Persenter
{
    internal class TagTestPersenter
    {
        private readonly IReaderService _readerService;

        public TagTestPersenter()
        {
            _readerService = new ReaderService();
            InitReader();
        }

        private async void InitReader()
        {
             await Task.Run(async () =>
            {
                await InitReader("", "", 1);
            });
             
        }

        public async Task BurnTag()
        {
            OperationResult rlt = await _readerService.BurnFM13HS01TagAsync("https://nfc.kolonsport.com.cn/24a/?id=_24K7ifasVZlLqjF",
                "0123456789ABCDEFFEDCBA9876543210",
                "11223344", "11223344", true);
            Console.WriteLine(rlt.Log);
        }

        public async Task BurnNtag()
        {
            OperationResult rlt = await _readerService.BurnNtag213TagAsync("https://nfc.kolonsport.com.cn/24a/?id=_24K7ifasVZlLqjF", false);
            Console.WriteLine(rlt.Log);
        }

        private async Task<OperationResult> InitReader(string ipStr, string port, int mode)
        {
            StringBuilder log = new StringBuilder();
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
            result = await _readerService.OpenReaderAsync(ipStr, port);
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
            result = await _readerService.SetReaderConfigAsync(mode);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                log.AppendLine($"初始化Reader失败:{result.ErrorMessage}");
                return OperationResult.Failure(-1, $"初始化Reader失败:{result.ErrorMessage}", log.ToString());
            }
            return OperationResult.Success(log.ToString());
        }


    }
}
