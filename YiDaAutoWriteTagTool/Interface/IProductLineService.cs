using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;

namespace YiDaAutoWriteTagTool.Interface
{
    internal interface IProductLineService
    {
        Task<OperationResult> InitProductLine();
        Task StartProductLineAsync(LineConfig lineConfig);
        Task<OperationResult> StopProductLine();
        Task OpenCsvFile(string filePath, LineConfig lineConfig);

        event EventHandler<LineStatus> LineStatusChanged;
        event EventHandler<string> ErrorMessageReport;
        event EventHandler<BurnInfo> BurnInfoUpdate;
        event Action<string> SystemMessageReport;
        event Action<LineId, string> ProductLineMessageReport;
        event Action<LineId,string> ProductLineWarnReport;
        event Action<int,int,int> ProductNumReport;
    }
}
