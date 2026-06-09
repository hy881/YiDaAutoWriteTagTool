using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using YiDaAutoWriteTagTool.Interface;

namespace YiDaAutoWriteTagTool.Service
{
    public class QRService : IQRService
    {
        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;
        private Task _receiveTask;
        private readonly BlockingCollection<string> _sendQueue = new BlockingCollection<string>();
        public async Task CloseQRDevice()
        {
            try
            {
                if (_stream != null)
                {
                    await _stream.FlushAsync();
                    _stream.Close();
                    _stream = null;
                }

                // 关闭 TcpClient
                if (_tcpClient != null)
                {
                    _tcpClient.Close();
                    _tcpClient = null;
                }
            }
            catch (Exception)
            {

            }

        }

        public async Task<OperationResult> ConnectQRDevice(string ip,string port)
        {
            StringBuilder sb=new StringBuilder();
            try
            {
                sb.AppendLine($"连接扫码头，IP:{ip},Port:{port}");
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(ip, Convert.ToInt16(port));
                sb.AppendLine($"IP:{ip},Port:{port}连接成功");
                _stream = _tcpClient.GetStream();
                _stream.ReadTimeout = 1000;
                _cts = new CancellationTokenSource();
                return OperationResult.Success(sb.ToString());
            }
            catch (Exception ex)
            {
                sb.AppendLine($"扫码头连接失败:{ex.Message}");
                return OperationResult.Failure(-1, $"扫码头连接失败:{ex.Message}",sb.ToString());
            }
        }

        public async Task<OperationResult> ReadQRCode()
        {
            StringBuilder sb = new StringBuilder();
            byte[] buffer = new byte[1024];
            try
            {
                sb.AppendLine("QR开始扫码");
                byte[] txFrame = TranfUtil.strToHexByte("7E01303030302353434E545247313B03");
                await _stream.WriteAsync(txFrame, 0, txFrame.Length);
              
                byte[] rxFrame = ReceiveAsync();
                if (rxFrame.Length == 0)
                {
                    sb.AppendLine("扫码结束，读取数据长度为0");
                    return OperationResult.Failure(-1, "没有读取到数据");
                }
                byte[] qrData=new byte[rxFrame.Length-17-2];
                Array.Copy(rxFrame, 17, qrData, 0, qrData.Length);
                string receivedData = Encoding.UTF8.GetString(qrData);
                sb.AppendLine($"扫码结束，读取数据:{receivedData}");
                return OperationResult.Success(receivedData,sb.ToString());
            }         
            catch (Exception ex)
            {
                sb.AppendLine($"扫码结束，未知错误:{ex.Message}");
                return OperationResult.Failure(-1, "扫码超时",sb.ToString());
            }
        }

        private byte[] ReceiveAsync()
        {
            int offset = 0;
            byte[] rxFrame = new byte[1024];
            while (true)
            {
                byte[] buffer = new byte[255];
                int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                if (bytesRead <= 0)
                {
                    return Array.Empty<byte>();
                }
                Array.Copy(buffer, 0, rxFrame, offset, bytesRead);
                offset += bytesRead;
                if (offset > 17 && rxFrame[offset - 2] == 0x0D && rxFrame[offset - 1] == 0x0A)
                {
                    break;
                }
            }
            byte[] result = new byte[offset];
            Array.Copy(rxFrame, result, offset);
            return result;
        }
    }
}
