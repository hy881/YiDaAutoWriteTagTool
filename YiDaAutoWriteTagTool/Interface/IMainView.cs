using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;

namespace YiDaAutoWriteTagTool
{
    internal interface IMainView
    {
        event Action<string,LineConfig> OpenExcelFile;
        event EventHandler<LineConfig> StartProductLine;
        event EventHandler StopProductLine;
        void ShowSystemInfo(string info);
        void ShowLineStatus(LineStatus lineStatus);
        void ShowLineWorkLog(LineId lineId,string message);
        void ShowLineWarnMsg(LineId lineId,string message);
        void UpdateProductNum(int sum, int sucNum, int failedNum);
        void UpdateLineBurnInfo(BurnInfo burnInfo);
        void ShowProgressDialog(string msg, bool bEnable);
        void ShowWarnDialogAndStopSystem(string msg);
        void ShowWarnDialogAndExit(string msg);
        void ShowMessageBox(string msg);
        
       
    }
}
