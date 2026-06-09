using DocumentFormat.OpenXml.Office.CustomUI;
using Modbus.Device;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;

namespace YiDaAutoWriteTagTool
{
   
    internal interface ILineControl
    {
        bool RfidPreviousState { get; set; }
        bool QRPreviousState { get; set; }
        ushort[] ReadLineStatus(ModbusIpMaster master);
        void ControlLineSystem(ModbusIpMaster master,ushort value);
        void SendResultToLineSystem(ModbusIpMaster master,ushort value);
        void SendQRResultToLineSystem(ModbusIpMaster master,ushort value);
        void ClearIoStatus();
    }

    internal class LineAModbusControler : ILineControl
    {
        byte slaveId = 1;

        private bool _rfidPreviousState = false;
        private bool _qrPreviousState = false;
        public bool RfidPreviousState { get => _rfidPreviousState; set => _rfidPreviousState = value; }
        public bool QRPreviousState { get => _qrPreviousState; set => _qrPreviousState = value; }

        public void ClearIoStatus()
        {
            _rfidPreviousState = false;
            _qrPreviousState = false;
        }

        public void ControlLineSystem(ModbusIpMaster master, ushort value)
        {
            try
            {
                master.WriteSingleRegister(slaveId, 0x0000, value);
            }
            catch (Exception)
            {

                throw;
            }
            
        } 
        public ushort[] ReadLineStatus(ModbusIpMaster master)
        {
            return master.ReadHoldingRegisters(slaveId,0x000A, 3);
        }

        public void SendQRResultToLineSystem(ModbusIpMaster master, ushort value)
        {
            master.WriteSingleRegister(slaveId, 0x0004, value);
        }

        public void SendResultToLineSystem(ModbusIpMaster master, ushort value)
        {
            master.WriteSingleRegister(slaveId,0x0003, value);
        }
       
    }

    internal class LineBModbusControler : ILineControl
    {
        byte slaveId = 1;
        private bool _rfidPreviousState = false;
        private bool _qrPreviousState = false;
        public bool RfidPreviousState { get => _rfidPreviousState; set => _rfidPreviousState = value; }
        public bool QRPreviousState { get => _qrPreviousState; set => _qrPreviousState = value; }
        public void ControlLineSystem(ModbusIpMaster master, ushort value)
        {
            master.WriteSingleRegister(slaveId,0x0005, value);
        }
        public ushort[] ReadLineStatus(ModbusIpMaster master)
        {
            return master.ReadHoldingRegisters(slaveId, 0x000F, 3);
        }

        public void SendQRResultToLineSystem(ModbusIpMaster master, ushort value)
        {
            master.WriteSingleRegister(slaveId, 0x0009, value);
        }

        public void SendResultToLineSystem(ModbusIpMaster master, ushort value)
        {
            master.WriteSingleRegister(slaveId, 0x0008, value);
        }
        public void ClearIoStatus()
        {
            _rfidPreviousState = false;
            _qrPreviousState = false;
        }
    }


    internal class PlcService:IPlcService
    {
        private ModbusIpMaster master;
        private TcpClient tcpClient;
        private readonly Dictionary<LineId, ILineControl> _lines;

        public PlcService()
        {
            _lines = new Dictionary<LineId, ILineControl>
            {
                { LineId.LineA,new LineAModbusControler()},
                { LineId.LineB,new LineBModbusControler()}
            }; 
        }

        /// <summary>
        /// 连接PLC
        /// </summary>
        /// <param name="ipStr"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public async Task<OperationResult> ConnectToPlcAsync(string ipStr, int port)
        {
            StringBuilder sb=new StringBuilder();
            return await Task.Run(() =>
            {
                try
                {
                    sb.AppendLine($"连接PLC，IP:{ipStr},Port:{port}");
                    tcpClient = new TcpClient(ipStr, port);
                    tcpClient.SendTimeout = 1000;
                    master = ModbusIpMaster.CreateIp(tcpClient);
                    sb.AppendLine("PLC连接成功");
                    return OperationResult.Success(sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"连接PLC失败:{ex.Message}");
                    return OperationResult.Failure(-1, $"连接PLC失败:{ex.Message}",sb.ToString());
                }
            });           
        }

        /// <summary>
        /// 控制产线启动或停止
        /// </summary>
        /// <param name="lineId"></param>
        /// <param name="bEnable"></param>
        /// <returns></returns>
        public async Task<OperationResult> ControlPlcSystemAsync(LineId lineId,bool bEnable)
        {
            StringBuilder sb=new StringBuilder();
            return await Task.Run(() =>
            {                
                try
                {
                    ushort value = 0;
                    if (bEnable)
                    {
                        value = 1;
                    }
                    _lines[lineId].ControlLineSystem(master, value);
                    sb.AppendLine($"Line{lineId}:控制系统,value={value}");
                    return OperationResult.Success(sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"Line{lineId}:控制系统失败,{ex.Message}");
                    return OperationResult.Failure(-1, $"Line{lineId}:控制系统失败,{ex.Message}",sb.ToString());
                }
            });
          
        }

        /// <summary>
        /// 断开PLC连接
        /// </summary>
        public void DisConnectPlc()
        {
            try
            {
                master?.Dispose();
                tcpClient?.Close();
            }
            catch (Exception)
            {
                
            }
        }

        /// <summary>
        /// 读取PLC系统状态
        /// </summary>
        /// <param name="lineId"></param>
        /// <returns></returns>
        public async Task<OperationResult> ReadPlcSystemStatusAsync(LineId lineId)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    ushort[] data = new ushort[3];
                    data = _lines[lineId].ReadLineStatus(master);
                    LineStatus lineStatus = new LineStatus(lineId);
                    if (data[0] == 0)
                    {
                        lineStatus.SystemStatus = "空闲";
                    }
                    else
                    {
                        lineStatus.SystemStatus = "系统运行";
                    }
                    if (data[1] == 0)
                    {
                        lineStatus.SystemError = false;
                        lineStatus.ErrorMessage = "无故障";
                    }
                    else
                    {
                        lineStatus.SystemError = true;
                        lineStatus.ErrorMessage = "排废位置故障";
                    }
                    bool currentRfidState = false;
                    bool currentQrState = false;
                    if ((data[2]&0x01)==1)
                    {
                        currentQrState = true;
                    }
                    else
                    {
                        currentQrState = false;
                    }
                    if ((data[2] >> 1 & 0x01) == 1)
                    {
                        currentRfidState = true;
                    }
                    else
                    {
                        currentRfidState = false;
                    }
                    sb.AppendLine($"pQR={_lines[lineId].QRPreviousState},cQR={currentQrState}," +
                        $"pRf={_lines[lineId].RfidPreviousState},cRf={currentRfidState}");
                    if (!_lines[lineId].QRPreviousState && currentQrState)
                    {
                        lineStatus.QRInPlace = true;
                    }
                    else
                    {
                        lineStatus.QRInPlace = false;
                    }
                    if (!_lines[lineId].RfidPreviousState&& currentRfidState)
                    {
                        lineStatus.TagInPlace = true;
                    }
                    else
                    {
                        lineStatus.TagInPlace = false;
                    }
                    _lines[lineId].RfidPreviousState = currentRfidState;
                    _lines[lineId].QRPreviousState = currentQrState;
                    sb.AppendLine($"Line{lineId}:读系统状态成功");
                    return OperationResult.Success(lineStatus,sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"Line{lineId}:读系统状态失败:{ex.Message}");
                    return OperationResult.Failure(-1, $"Line{lineId}:读系统状态失败:{ex.Message}", sb.ToString());
                }
            });
           
        }

        /// <summary>
        /// 向PLC发送最终结果
        /// </summary>
        /// <param name="lineId"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public async Task<OperationResult> SendResultToPlcAsync(LineId lineId,bool result) 
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    ushort value = 1;
                    if (!result)
                    {
                        value = 3;
                    }
                    _lines[lineId].SendResultToLineSystem(master, value);
                    sb.AppendLine($"Line{lineId}:上报PLC结果成功,value={value}");
                    return OperationResult.Success(sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"Line{lineId}:上报PLC结果失败:{ex.Message}");
                    return OperationResult.Failure(-1, ex.Message, sb.ToString());
                }
            });
            
        }

        /// <summary>
        /// 向PLC发送QR结果
        /// </summary>
        /// <param name="lineId"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public async Task<OperationResult> SendQRResultToPlcAsync(LineId lineId, bool result)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    ushort value = 1;
                    if (!result)
                    {
                        value = 3;
                    }
                    _lines[lineId].SendQRResultToLineSystem(master, value);
                    sb.AppendLine($"Line{lineId}:上报PLC QR结果成功,value={value}");
                    return OperationResult.Success(sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"Line{lineId}:上报PLC QR结果失败:{ex.Message}");
                    return OperationResult.Failure(-1, ex.Message, sb.ToString());
                }
            });
        }

        /// <summary>
        /// 清除产线IO状态
        /// </summary>
        public void ClearLineIoStatus()
        {
            _lines[LineId.LineA].ClearIoStatus();
            _lines[LineId.LineB].ClearIoStatus();
        }
    }
}
