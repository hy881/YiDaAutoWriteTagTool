using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool
{
    internal interface IPlcService
    {
        Task<OperationResult> ConnectToPlcAsync(string ip,int port);
        Task<OperationResult> ReadPlcSystemStatusAsync(LineId lineId);
        Task<OperationResult> SendQRResultToPlcAsync(LineId lineId, bool result);
        Task<OperationResult> SendResultToPlcAsync(LineId lineId, bool result);
        Task<OperationResult> ControlPlcSystemAsync(LineId lineId, bool bEnable);
        void DisConnectPlc();
        void ClearLineIoStatus();
    }
}
