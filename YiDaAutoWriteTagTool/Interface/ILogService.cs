using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;

namespace YiDaAutoWriteTagTool.Interface
{
    internal interface ILogService
    {
        Task<Dictionary<string, string>> ReadCsvFileScanBurnModeAsync(string filePath);
        Task<List<string>> ReadCsvFileBurnModeAsync(string filePath);

        Task CreateCsvLogAsync(string fileName);

        Task WriteCsvFileAsync(BurnInfo burnInfo);

        Task WriteWorkFlowLogAsync(string log);
        void UploadCheckDataCsvFile();
    }
}
