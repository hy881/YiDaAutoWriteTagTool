using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Interface
{
    internal interface IQRService
    {
        Task<OperationResult> ConnectQRDevice(string ip, string port);
        Task<OperationResult> ReadQRCode();
        Task CloseQRDevice();
    }
}
