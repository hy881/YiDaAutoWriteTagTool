using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Interface
{
    internal interface IReaderService
    {
        Task<OperationResult> InitReaderAsync();
        Task<OperationResult> OpenReaderAsync(string ipStr, string port);
        Task<OperationResult> GetReaderVersionAsync();
        Task<OperationResult> SetReaderConfigAsync(int type);
        Task<OperationResult> GetUidForNtagAsync();
        Task<OperationResult> GetUidFor15693Async();
        Task<OperationResult> BurnFM13HS01TagAsync(string url, string password, string crcKey, string privateKey, bool bLock);
        Task<OperationResult> BurnNtag213TagAsync(string url,bool bLock);
        Task ControlRfAsync(int mode);
        Task CloseReaderAsync();
        Task<OperationResult> CheckFM13HS01TagAsync(string password);
    }
}
