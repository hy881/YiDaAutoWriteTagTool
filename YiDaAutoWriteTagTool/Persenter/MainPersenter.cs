using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Interface;
using YiDaAutoWriteTagTool.Service;

namespace YiDaAutoWriteTagTool
{
    public enum LineId
    {
        LineA = 0,
        LineB = 1
    }
    internal class MainPersenter
    {
        private readonly IProductLineService _productLineService;
        private readonly IMainView _mainView;

        public MainPersenter(IMainView mainView)
        {            
            _mainView = mainView;
            _mainView.StartProductLine += OnControlPlcStart;
            _mainView.StopProductLine += OnControlPlcStop;
            _mainView.OpenExcelFile += OnCsvFileOpen;

            _productLineService= new ProductLineService();
            _productLineService.ErrorMessageReport += OnProductLineWarningAndStop;
            _productLineService.LineStatusChanged += OnSysStatusUpdate;
            _productLineService.ProductLineMessageReport += ShowWorkLog;
            _productLineService.BurnInfoUpdate += OnLineBurnInfoUpdate;
            _productLineService.ProductLineWarnReport += OnProductLineWarning;
            _productLineService.ProductNumReport += OnLineProductNumUpdate;
            InitApp();
        }

        private async void InitApp()
        {
            _mainView.ShowProgressDialog("正在初始化系统", true);
            OperationResult result = await _productLineService.InitProductLine();
            _mainView.ShowProgressDialog("正在初始化系统", false);
            if (!result.IsSuccess)
            {
                _mainView.ShowSystemInfo(result.Log);
                _mainView.ShowWarnDialogAndExit(result.ErrorMessage);
            }
            else
            {
                _mainView.ShowSystemInfo(result.Log);
            }
            //  _mainView.ShowSystemInfo(result.Log);
        }

        private async void OnCsvFileOpen(string path,LineConfig config)
        {
            try
            {
                _mainView.ShowProgressDialog("读取文件中", true);
                await _productLineService.OpenCsvFile(path,config);
                _mainView.ShowProgressDialog("读取文件中", false);
            }
            catch (Exception ex)
            {

            }
        }

        private void OnControlPlcStart(object sender,LineConfig config)
        {
             _productLineService.StartProductLineAsync(config);
        }

        private void OnControlPlcStop(object sender,EventArgs args)
        {
            _productLineService.StopProductLine();
        }

        private void OnSysStatusUpdate(object sender,LineStatus status)
        {
            _mainView.ShowLineStatus(status);
        }

        private void OnLineBurnInfoUpdate(object sender,BurnInfo info)
        {
            _mainView.UpdateLineBurnInfo(info);
        }
     
        private void OnLineProductNumUpdate(int sumNum,int sucNum,int failedNum)
        {
            _mainView.UpdateProductNum(sumNum, sucNum, failedNum);
        }

        private async void OnProductLineWarningAndStop(object sender, string warnMsg)
        {
            //停止产线
            await _productLineService.StopProductLine();
            //界面弹窗
            _mainView.ShowWarnDialogAndStopSystem(warnMsg);
        }
        
        private void OnProductLineWarning(LineId lineId, string warnMsg)
        {
            _mainView.ShowLineWarnMsg(lineId, warnMsg);
        }

        private void ShowErrorMessage(object sender,string message)
        {
            _mainView.ShowMessageBox(message);
        }

        private void ShowWorkLog(LineId lineId,string log)
        {
            _mainView.ShowLineWorkLog(lineId,log);    
        }

    }
}
