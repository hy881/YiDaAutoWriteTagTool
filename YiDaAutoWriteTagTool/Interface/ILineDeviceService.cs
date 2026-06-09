using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;

namespace YiDaAutoWriteTagTool.Interface
{
    interface ILineDeviceService
    {
        Task<OperationResult> InitDevice();
        Task<OperationResult> ChangeReaderMode(int mode);
        Task<OperationResult> GetUid();
        Task<OperationResult> BurnTag(string url, string key, string crcKey, string privateKey, bool bLock);
        Task<OperationResult> ScanQr();

        Task<OperationResult> CheckTag(string password);

        Task CloseDevice();

    }
}
