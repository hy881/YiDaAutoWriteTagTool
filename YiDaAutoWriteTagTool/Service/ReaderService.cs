using DocumentFormat.OpenXml.EMMA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Interface;

namespace YiDaAutoWriteTagTool.Service
{
    public class ReaderService : IReaderService
    {
        private int _TagType = 0;
        private int hSerial = -1;
        private byte[] uid = new byte[8];
        private byte[] uidReverse = new byte[8];

        private string[] NDEF_URI_PREFIXS = {
                                        "",
                                        "http://www.",
                                        "https://www.",
                                        "http://",
                                        "https://",
                                        "tel:",
                                        "mailto:",
                                        "ftp://anonymous:anonymous@",
                                        "ftp://ftp.",
                                        "ftps://",
                                        "sftp://",
                                        "smb://",
                                        "nfs://",
                                        "ftp://",
                                        "dav://",
                                        "news:",
                                        "telnet://",
                                        "imap:",
                                        "rtsp://",
                                        "urn:",
                                        "pop:",
                                        "sip:",
                                        "sips:",
                                        "tftp:",
                                        "btspp://",
                                        "btl2cap://",
                                        "btgoep://",
                                        "tcpobex://",
                                        "irdaobex://",
                                        "file://",
                                        "urn:epc:id:",
                                        "urn:epc:tag:",
                                        "urn:epc:pat:",
                                        "urn:epc:raw:",
                                        "urn:epc:",
                                        "urn:nfc:"
        };

        public async Task CloseReaderAsync()
        {
            await Task.Run(() =>
            {
                hfReaderDll.hfReaderClosePort(hSerial);
            });           
        }

        public async Task ControlRfAsync(int mode)
        {
            await Task.Run(() =>
            {
                HFREADER_OPRESULT pResult = new HFREADER_OPRESULT();
                hfReaderDll.hfReaderCtrlRf(hSerial, 0, 1, (byte)mode, ref pResult, null, null);
            });          
        }
      
        public async Task<OperationResult> GetUidFor15693Async()
        {
            return await Task.Run(() =>
            {
                string uidStr = "";
                int rlt = 0;
                HFREADER_OPRESULT pResult = new HFREADER_OPRESULT();
                ISO15693_UIDPARAM iso15693Uid = new ISO15693_UIDPARAM();
                iso15693Uid.uid = new Byte[25 * 8];
                hfReaderDll.hfReaderCtrlRf(hSerial, 0, 1, hfReaderDll.HFREADER_RF_OPEN, ref pResult, null, null);       //RF复位                                                                                                                      //Thread.Sleep(10);
                rlt = hfReaderDll.iso15693GetUid(hSerial, 0, 1, 0, ref iso15693Uid, null, null);                  //获取UID
                if (rlt > 0 && iso15693Uid.result.flag == 0)
                {
                    if (iso15693Uid.num > 0)
                    {
                        uidStr = TranfUtil.HexToString(iso15693Uid.uid, 0, hfReaderDll.HFREADER_ISO15693_SIZE_UID);
                        Array.Copy(iso15693Uid.uid, 0, uid, 0, 8);
                        Array.Copy(uid, 0, uidReverse, 0, 8);
                        Array.Reverse(uidReverse);
                        return OperationResult.Success(uidStr,"读卡成功");
                    }
                    else
                    {
                        return OperationResult.Failure(-1, "无标签");
                    }

                }
                else
                {
                    return OperationResult.Failure(-1, "读写器通信失败");
                }
            });         
        }

        public async Task<OperationResult> GetUidForNtagAsync()
        {
            return await Task.Run(() =>
            {
                string log = "Step:GetNtagUid\r\n";
                ISO14443A_UIDPARAM iso14443AUid = new ISO14443A_UIDPARAM();
                int rlt = hfReaderDll.iso14443AGetUID(hSerial, 0, 1, 0, ref iso14443AUid, null, null);
                if (rlt <= 0)
                {
                    log += "GetNtagUid:Fail\r\n";
                    return OperationResult.Failure(-1, "Communication failure", log);
                }
                if (rlt > 0 && iso14443AUid.result.flag == 0)
                {
                    if (iso14443AUid.num > 0)
                    {
                        string uidStr = TranfUtil.HexToString(iso14443AUid.uid[0].uid, 0,
                            (int)iso14443AUid.uid[0].len);
                        log += $"UID={uidStr}\r\n";
                        log += "GetNtagUid:success\r\n";
                        return OperationResult.Success(uidStr, log);
                    }
                    else
                    {
                        log += "GetNtagUid:Fail\r\n";
                        return OperationResult.Failure(-1, "no Tag", log);
                    }
                }
                log += "GetNtagUid:Fail\r\n";
                return OperationResult.Failure(-1, "GetNtagUid:Fail", log);
            });
          
        }

        public async Task<OperationResult> InitReaderAsync()
        {
            return await Task.Run(() =>
            {
                string log = "Step:InitReader\r\n";
                int hHFREADERDLLModule = 0;
                log += "InitReader:Load HFREADER.DLL\r\n";
                hHFREADERDLLModule = hfReaderDll.LoadLibrary("HFREADER.dll");
                if (hHFREADERDLLModule > 0)
                {
                    log += "InitReader:success\r\n";
                    return OperationResult.Success(log);
                }
                else
                {
                    log += "InitReader:fail\r\n";
                    return OperationResult.Failure(-1, "没有搜寻到HFReader.DLL", log);
                }
            });
           
        }

        public async Task<OperationResult> OpenReaderAsync(string ipStr, string port)
        {
            return await Task.Run(() =>
            {
                string log = "Step:OpenReader\r\n";
                hSerial = hfReaderDll.hfReaderOpenSocket(ipStr, Convert.ToUInt16(port));
                //hSerial = hfReaderDll.hfReaderOpenUsb(0x0505, 0x5050);
                if (hSerial > 0)
                {
                    log += "OpenReader:success\r\n";
                    return OperationResult.Success(log);
                }
                else
                {
                    log += "OpenReader:fail\r\n";
                    return OperationResult.Failure(-1, "OpenReader:fail", log);
                }
            });
     
        }

        public async Task<OperationResult> SetReaderConfigAsync(int type)
        {
            return await Task.Run(() =>
            {
                string log = "Step:SetReaderConfig\r\n";
                ushort[] addrArray = { 0x0000, 0x0001 };
                Byte WorkMode = 0;
                HFREADER_CONFIG pReaderConfig = new HFREADER_CONFIG();
                if (type == 1)
                {
                    WorkMode |= hfReaderDll.HFREADER_CFG_TYPE_ISO14443A | hfReaderDll.HFREADER_CFG_WM_INVENTORY;
                }
                else
                {
                    WorkMode |= hfReaderDll.HFREADER_CFG_TYPE_ISO15693 | hfReaderDll.HFREADER_CFG_WM_INVENTORY;
                }
                _TagType = type;
                pReaderConfig.workMode = WorkMode;
                pReaderConfig.cmdMode = hfReaderDll.HFREADER_CFG_INVENTORY_TRIGGER;
                pReaderConfig.uidSendMode = hfReaderDll.HFREADER_CFG_UID_POSITIVE;
                pReaderConfig.beepStatus = hfReaderDll.HFREADER_CFG_BUZZER_DISABLE;
                pReaderConfig.afiCtrl = hfReaderDll.HFREADER_CFG_AFI_DISABLE;
                pReaderConfig.tagStatus = hfReaderDll.HFREADER_CFG_TAG_NOQUIET;
                pReaderConfig.baudrate = hfReaderDll.HFREADER_CFG_BAUDRATE38400;
                pReaderConfig.afi = 0x00;
                pReaderConfig.readerAddr = (ushort)(addrArray[1]);
                int rlt = hfReaderDll.hfReaderSetConfig(hSerial, 0, 1, ref pReaderConfig, null, null);
                if (rlt > 0)
                {
                    log += "SetReaderConfig:success\r\n";
                    return OperationResult.Success(log);
                }
                else
                {
                    log += "SetReaderConfig:fail\r\n";
                    return OperationResult.Failure(-1, "SetReaderConfig:fail", log);
                }
            });
            
        }

        public async Task<OperationResult> GetReaderVersionAsync()
        {
            return await Task.Run(() =>
            {
                string log = "Step:GetReaderVersion\r\n";
                Byte[] buffer = new Byte[255];
                ushort[] addrArray = new ushort[2];
                string deviceTypeStr = "";
                HFREADER_VERSION pVersion = new HFREADER_VERSION();
                pVersion.type = new byte[hfReaderDll.HFREADER_VERSION_SIZE];
                pVersion.sv = new byte[hfReaderDll.HFREADER_VERSION_SIZE];
                pVersion.hv = new byte[hfReaderDll.HFREADER_VERSION_SIZE];
                int rlt = hfReaderDll.hfReaderGetVersion(hSerial, 0x0000, 0xFFFF, ref pVersion, null, null);
                if (rlt > 0 && pVersion.result.flag == 0)
                {
                    log += "GetReaderVersion:success\r\n";
                    deviceTypeStr = System.Text.Encoding.Default.GetString(pVersion.type).Replace("\0", "");
                    deviceTypeStr += "  sv:" + System.Text.Encoding.Default.GetString(pVersion.sv).Replace("\0", "");
                    deviceTypeStr += "  hv:" + System.Text.Encoding.Default.GetString(pVersion.hv).Replace("\0", "");
                    log += $"GetReaderVersion:DeviceVersion={deviceTypeStr}\r\n";
                    return OperationResult.Success(deviceTypeStr, log);
                }
                log += "GetReaderVersion:Fail\r\n";
                return OperationResult.Failure(-1, "GetReaderVersion:fail", log);
            });
          
        }
        private byte[] UrlToByteArray(string ndefStr)
        {
            int i = 0;
            int uriType = 0;
            for (i = 1; i < NDEF_URI_PREFIXS.Length; i++)       //第一个是空的
            {
                if (ndefStr.IndexOf(NDEF_URI_PREFIXS[i]) == 0)
                {
                    uriType = i;
                    ndefStr = ndefStr.Replace(NDEF_URI_PREFIXS[i], "");
                    break;
                }
            }
            int index = 0;
            byte[] block = new byte[1024];
            if (_TagType == 0)//HS01
            {
                block[index++] = 0xE1;
                block[index++] = 0x40;
                block[index++] = 0x18;
                block[index++] = 0x00;

                block[index++] = 0x03;
                block[index++] = 0xB9;
                block[index++] = 0xD1;
                block[index++] = 0x01;
                block[index++] = (byte)(block[5] - 4);
            }
            else//Ntag213
            {
                block[index++] = 0xE1;
                block[index++] = 0x10;
                block[index++] = 0x60;
                block[index++] = 0x00;
                block[index++] = 0x03;
                block[index++] = (byte)(5 + ndefStr.Length);//L
                block[index++] = 0xD1;//Ndef StatusByte
                block[index++] = 0x01;//Type_Length
                block[index++] = (byte)(ndefStr.Length + 1);//Payload_Length
            }
           
            block[index++] = 0x55;//TYPE
            block[index++] = (byte)uriType;//ID
            byte[] urlArray = System.Text.Encoding.ASCII.GetBytes(ndefStr);   //string转换的字母.Substring(NDEF_URI_PREFIXS[uriType].Length)
            Array.Copy(urlArray, 0, block, index, urlArray.Length);
            index += urlArray.Length;
            byte[] data = new byte[index];
            Array.Copy(block, 0, data, 0, index);
            return data;
        }
        public async Task<OperationResult> BurnFM13HS01TagAsync(string url,string password,
            string crcKey,string privateKey,bool bLock)
        {
            StringBuilder log = new StringBuilder();
            BurnData burnData= new BurnData();
            //0.打开射频
            log.AppendLine("打开射频");
            await ControlRfAsync(2);
            //1.先读取UID
            OperationResult result = await GetUidFor15693Async();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            burnData.Uid = result.Data.ToString();
            log.AppendLine("UID=" + uid);
            //2.查看标签是否已经发行
            result = await CheckTagIsInitModeAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1,result.ErrorMessage, log.ToString());
            }
            else if ((bool)result.Data)
            {
                return OperationResult.Failure(-1, "标签已发行", log.ToString());
            }
            log.AppendLine($"获取URL：{url}");
            //2.写URL
            byte[] data = UrlToByteArray(url);
            result = await WriteFM13HS01NdefDataAsync(data);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //3.Check
            result = await CheckFM13HS01NdefDataAsync(data);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            burnData.Url = result.Data.ToString();
            //4.写标签配置
            result = await WriteTagConfigAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //加密密钥
            log.AppendLine("SM4加密密钥："+password);
            string encryptKey = GetSM4Password(burnData.Uid, password);
            log.AppendLine($"encryptKey={encryptKey}");
            password = encryptKey.Substring(0, 20);
            //5.写密钥
            result = await WritePasswordAsync(password);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //6.检验密钥
            result=await ReadPasswordAsync(password);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //7.锁密钥
            result = await LockPasswordAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //8.锁配置区
            result=await LockTagConfigAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //9.锁CRC16
            result=await LockCrc16Async(crcKey);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //10.锁私有模式口令
            result = await SetPrivateModePinAsync(privateKey);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //11.退出初始化模式
            result=await QuitFastInitModeAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //12.锁Block
            if (bLock)
            {
                result = await LockUserBlockAsync();
                log.AppendLine(result.Log);
                if (!result.IsSuccess)
                {
                    return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
                }
            }
            return OperationResult.Success(burnData,log.ToString());
        }

        public async Task<OperationResult> CheckFM13HS01TagAsync(string password)
        {
            StringBuilder log = new StringBuilder();
            string uid = "";
            //0.打开射频
            log.AppendLine("打开射频");
            await ControlRfAsync(2);
            //1.先读取UID
            OperationResult result = await GetUidFor15693Async();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            uid = result.Data.ToString();
            //2.查看标签是否已经发行
            result = await CheckTagIsInitModeAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            else if (!(bool)result.Data)
            {
                return OperationResult.Failure(-1, "标签未发行", log.ToString());
            }
            //标签认证
            log.AppendLine("SM4加密密钥：" + password);
            string encryptKey = GetSM4Password(uid, password);
            log.AppendLine($"encryptKey={encryptKey}");
            password = encryptKey.Substring(0, 20);
            result = await PrintAuthTagAsync(password);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }else if (!(bool)result.Data)
            {
                return OperationResult.Failure(-1, "认证失败", log.ToString());
            }
            result = await ReadNdefData();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            log.AppendLine("校验成功");
            return OperationResult.Success(new Tuple<string,string>(uid,(string)result.Data), log.ToString());
        }

        public async Task<OperationResult> BurnNtag213TagAsync(string url, bool bLock)
        {
            StringBuilder log = new StringBuilder();
            string uid = "";
            //0.打开射频
            log.AppendLine("打开射频");
            await ControlRfAsync(2);
            //1.先读取UID
            OperationResult result = await GetUidForNtagAsync();
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            uid = result.Data.ToString();
            //2.写URL
            byte[] data = UrlToByteArray(url);
            result = await WriteNtag213NdefData(data);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //3.Check
            result = await CheckNtag213NdefData(data);
            log.AppendLine(result.Log);
            if (!result.IsSuccess)
            {
                return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
            }
            //4.LockBlock
            if (bLock)
            {
                result = await LockNtag213();
                log.AppendLine(result.Log);
                if (!result.IsSuccess)
                {
                    return OperationResult.Failure(-1, result.ErrorMessage, log.ToString());
                }
            }
            return OperationResult.Success(uid, log.ToString());
        }

        private async Task<OperationResult> CheckTagIsInitModeAsync()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("检测标签是否已发行");
                ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                string txFrameStr = "22C31D" + TranfUtil.HexToString(uidReverse, 0, 8) + "0F";
                int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                if (rlt > 0 && iso15693Dtu.rxLen > 0)
                {
                    bool bInit = false;
                    if (iso15693Dtu.rxFrame[0] == 1)
                    {
                        bInit = true;
                        sb.AppendLine("标签已发行");
                    }
                    else
                    {
                        sb.AppendLine("标签未发行");
                    }
                    return OperationResult.Success(bInit,sb.ToString());
                }
                sb.AppendLine("通信失败");
                return OperationResult.Failure(-1, "通信失败", sb.ToString());
            });
        }

        private async Task<OperationResult> WriteFM13HS01NdefDataAsync(byte[] data)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine($"NdefData={TranfUtil.HexToString(data, 0, data.Length)}");
                    int rlt = -1;
                    ISO15693_BLOCKPARAM iso15693BlockParams = new ISO15693_BLOCKPARAM();
                    iso15693BlockParams.block = new Byte[32 * 4];
                    byte[] ndefData = new byte[128];
                    for (int i = 0; i < 128; i++)
                    {
                        ndefData[i] = 0x30;
                    }
                    Array.Copy(data, 0, ndefData, 0, data.Length);
                    iso15693BlockParams.addr = 0;
                    iso15693BlockParams.num = 1;                
                    for (int j = 0; j < 32; j += 16)
                    {
                        iso15693BlockParams.addr = (uint)j;
                        iso15693BlockParams.num = 16;
                        Array.Copy(ndefData, j * 4, iso15693BlockParams.block, 0, iso15693BlockParams.num * 4);
                        rlt = hfReaderDll.iso15693WriteBlock(hSerial, 0, 1, uid, ref iso15693BlockParams, null, null);
                        if (rlt > 0 && iso15693BlockParams.result.flag == 0)
                        {
                            Thread.Sleep(10);
                        }
                        else
                        {
                            sb.AppendLine("写URL失败");
                            return OperationResult.Failure(-1, "写URL失败", sb.ToString());
                        }
                    }
                    return OperationResult.Success(sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"错误:{ex.Message}");
                    return OperationResult.Failure(-2, ex.Message,sb.ToString());
                }
              
            });
        }

        private async Task<OperationResult> CheckFM13HS01NdefDataAsync(byte[] data)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    byte[] ndefData = new byte[128];
                    for (int i = 0; i < 128; i++)
                    {
                        ndefData[i] = 0x30;
                    }
                    Array.Copy(data, 0, ndefData, 0, data.Length);
                    sb.AppendLine($"sourceData={TranfUtil.HexToString(data)}");
                    int rlt = -1;
                    ISO15693_BLOCKPARAM iso15693BlockParams = new ISO15693_BLOCKPARAM();
                    iso15693BlockParams.block = new Byte[48 * 4];
                    byte[] checkData = new byte[48 * 4];
                    iso15693BlockParams.addr = 0;
                    iso15693BlockParams.num = 1;       
                    for (int i = 0; i < 48; i += 16)
                    {
                        iso15693BlockParams.addr = (uint)i;
                        iso15693BlockParams.num = 16;
                        rlt = hfReaderDll.iso15693ReadBlock(hSerial, 0, 1, uid, ref iso15693BlockParams, null, null);
                        if (rlt > 0 && iso15693BlockParams.result.flag == 0)
                        {
                            Array.Copy(iso15693BlockParams.block, 0, checkData, i * 4, iso15693BlockParams.num * 4);
                            Thread.Sleep(10);
                        }
                        else
                        {
                            return OperationResult.Failure(-1, "读数据失败", sb.ToString());
                        }
                    }
                    sb.AppendLine($"CheckData={TranfUtil.HexToString(checkData)}");
                    byte[] checkTemp = new byte[128];
                    Array.Copy(checkData, 0, checkTemp, 0, 128);
                    bool bEqual= ndefData.SequenceEqual(checkTemp);
                    if (!bEqual)
                    {
                       sb.AppendLine("校验URL错误");
                        return OperationResult.Failure(-1,"校验URL错误",sb.ToString());

                    }
                    sb.AppendLine("校验URL成功");
                    return OperationResult.Success(ByteArrayToUrl(checkData), sb.ToString());
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"错误:{ex.Message}");
                    return OperationResult.Failure(-2, ex.Message, sb.ToString());
                }

            });
        }

        private string ByteArrayToUrl(byte[] data)
        {
            byte[] ndefData=new byte[data.Length-12];
            Array.Copy(data, 11, ndefData, 0, data.Length - 12);
            string url = NDEF_URI_PREFIXS[data[10]] + TranfUtil.byteToAscii(ndefData);
            return url;
        }

        private async Task<OperationResult> WriteTagConfigAsync()
        {
            return await Task.Run(() =>
            {
                try
                {                                                                    
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("写入配置");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    string txFrameStr = "22D01D" + TranfUtil.HexToString(uidReverse, 0, 8) + "105F";
                    sb.AppendLine("发送:"+txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收:" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("配置标签成功");
                            return OperationResult.Success(sb.ToString());
                        }
                        else
                        {
                            sb.AppendLine("配置标签失败");
                            return OperationResult.Failure(-1,"配置标签失败",sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1,"通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private string GetSM4Password(string uidStr,string srcPassword)
        {
            byte[] uid = TranfUtil.strToHexByte(uidStr);
            Array.Reverse(uid);
            byte[] nUid = new byte[uid.Length];
            //对UID进行取反操作
            for (int i = 0; i < uid.Length; i++)
            {
                nUid[i] = (byte)~uid[i];
            }
            byte[] explainData = uid.Concat(nUid).ToArray();
            byte[] keyData = TranfUtil.strToHexByte(srcPassword);
            SM4Util sM4Util = new SM4Util();
            sM4Util.secretKey = srcPassword;
            sM4Util.hexString = true;
            string code = sM4Util.Encrypt_ECB(TranfUtil.HexToString(explainData, 0, explainData.Length));
            code = code.Substring(0, 32);
            return code;
        }

        private async Task<OperationResult> WritePasswordAsync(string passwordStr)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine("开始写密钥：" + passwordStr);
                    byte[] password = TranfUtil.strToHexByte(passwordStr);
                    byte[] keyA = new byte[4];
                    Array.Copy(password, 0, keyA, 0, 4);
                    byte[] keyB = new byte[4];
                    Array.Copy(password, 4, keyB, 0, 4);
                    byte[] fx = new byte[4];
                    Array.Copy(password, 8, fx, 0, 2);
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    string txFrameStr = "22C21D" + TranfUtil.HexToString(uidReverse, 0, 8);
                    sb.AppendLine("发送：" + "10" + TranfUtil.HexToString(keyA, 0, 4));
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "10" + TranfUtil.HexToString(keyA, 0, 4), null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0x00)
                        {
                            sb.AppendLine("发送：" + "11" + TranfUtil.HexToString(keyB, 0, 4));
                            rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "11" + TranfUtil.HexToString(keyB, 0, 4), null, null);
                            if (rlt > 0 && iso15693Dtu.rxLen > 1)
                            {
                                sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                if (iso15693Dtu.rxFrame[0] == 0x00)
                                {
                                    sb.AppendLine("发送：" + "12" + TranfUtil.HexToString(fx, 0, 4));
                                    rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "12" + TranfUtil.HexToString(fx, 0, 4), null, null);
                                    if (rlt > 0 && iso15693Dtu.rxLen > 1)
                                    {
                                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                        if (iso15693Dtu.rxFrame[0] == 0x00)
                                        {
                                            sb.AppendLine("写密钥成功");
                                            return OperationResult.Success(sb.ToString());
                                        }
                                    }
                                }
                            }
                        }
                    }
                    sb.AppendLine("写密钥失败");
                    return OperationResult.Failure(-1, "写密钥失败",sb.ToString());
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> ReadPasswordAsync(string passwordStr)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine("密钥校验");
                    byte[] keyA = new byte[4];
                    byte[] keyB = new byte[4];
                    byte[] fx = new byte[2];
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    string txFrameStr = "22C31D" + TranfUtil.HexToString(uidReverse, 0, 8);
                    sb.AppendLine("发送：" + txFrameStr + "10");
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "10", null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 1)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0x00)
                        {
                            Array.Copy(iso15693Dtu.rxFrame, 1, keyA, 0, keyA.Length);                   
                            sb.AppendLine("11" + txFrameStr + "11");
                            rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "11", null, null);
                            if (rlt > 0 && iso15693Dtu.rxLen > 1)
                            {
                                sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                if (iso15693Dtu.rxFrame[0] == 0x00)
                                {
                                    Array.Copy(iso15693Dtu.rxFrame, 1, keyB, 0, keyB.Length);
                            
                                    sb.AppendLine("12" + txFrameStr + "12");
                                    rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr + "12", null, null);
                                    if (rlt > 0 && iso15693Dtu.rxLen > 1)
                                    {
                                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                        if (iso15693Dtu.rxFrame[0] == 0x00)
                                        {
                                            Array.Copy(iso15693Dtu.rxFrame, 1, fx, 0, fx.Length);
                              
                                            byte[] readPasswordArray = keyA.Concat(keyB).Concat(fx).ToArray();
                                            //    Array.Reverse(readPasswordArray);
                                            string readPassword = TranfUtil.HexToString(readPasswordArray, 0, (int)readPasswordArray.Length);
                                            //再判断密钥是否正确
                                            sb.AppendLine("读密钥成功 readPassword=" + readPassword);
                                            if (readPassword == passwordStr)
                                            {
                                                sb.AppendLine("密钥校验成功");
                                                return OperationResult.Success(sb.ToString());
                                            }
                                            else
                                            {
                                                sb.AppendLine("密钥校验错误");
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                    sb.AppendLine("密钥校验失败");
                    return OperationResult.Failure(-1, "密钥校验失败", sb.ToString());
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> LockPasswordAsync()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb=new StringBuilder();
                try
                {
                    sb.AppendLine("锁定密钥");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];

                    string txFrameStr = "22C41D" + TranfUtil.HexToString(uidReverse, 0, 8) + "10";
                    sb.AppendLine("发送：" + txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("锁密钥成功");
                            return OperationResult.Success(sb.ToString());
                        }
                        else
                        {
                            sb.AppendLine("锁密钥失败");
                            return OperationResult.Failure(-1, "锁密钥失败", sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败",sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> LockTagConfigAsync()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb= new StringBuilder();
                try
                {
                    sb.AppendLine("锁定标签配置");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    string txFrameStr = "22D01D" + TranfUtil.HexToString(uidReverse, 0, 8) + "805F";
                    sb.AppendLine("发送：" + txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("锁定成功");
                            return OperationResult.Success(sb.ToString());
                        }
                        else
                        {
                            sb.AppendLine("锁定失败");
                            return OperationResult.Failure(-1, "锁标签配置失败", sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> LockCrc16Async(string crcKey)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb= new StringBuilder();
                try
                {
                    sb.AppendLine("锁定CRC16参数");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    Byte[] pinBuf = new Byte[4];
                    //取随机数
                    string txFrameStr = "22B21D" + TranfUtil.HexToString(uidReverse, 0, 8);
                    sb.AppendLine("发送：" + txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("获取随机数：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 1, (int)2));
                            pinBuf[0] ^= iso15693Dtu.rxFrame[1]; pinBuf[1] ^= iso15693Dtu.rxFrame[2]; pinBuf[2] ^= iso15693Dtu.rxFrame[1]; pinBuf[3] ^= iso15693Dtu.rxFrame[2];
                            sb.AppendLine("获取口令：" + TranfUtil.HexToString(pinBuf, 0, (int)4));
                            sb.AppendLine("口令校验");
                            string txFrameStr2 = "22B31D" + TranfUtil.HexToString(uidReverse, 0, 8) + "20" + TranfUtil.HexToString(pinBuf, 0, 4);
                            sb.AppendLine("发送：" + txFrameStr2);
                            rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr2, null, null);
                            if (rlt > 0 && iso15693Dtu.rxLen > 1 && iso15693Dtu.rxFrame[0] == 0x00)
                            {
                                sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                sb.AppendLine("口令校验成功");
                                
                                sb.AppendLine("写入口令：" + crcKey);
                                string txFrameStr3 = "22B41D" + TranfUtil.HexToString(uidReverse, 0, 8) + "20" + crcKey;
                                rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr3, null, null);
                                if (rlt > 0 && iso15693Dtu.rxLen > 1 && iso15693Dtu.rxFrame[0] == 0x00)
                                {
                                    sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                    sb.AppendLine("口令修改成功");
                                    return OperationResult.Success(sb.ToString());
                                }
                                else
                                {
                                    sb.AppendLine("口令修改失败");
                                    return OperationResult.Failure(-1, "口令修改失败",sb.ToString());
                                }
                            }
                            else
                            {
                                sb.AppendLine("口令校验失败");
                                return OperationResult.Failure(-1, "口令校验失败",sb.ToString());
                            }
                        }
                        else
                        {
                            sb.AppendLine("取随机数错误");
                            return OperationResult.Failure(-1, "取随机数错误",sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败",sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> SetPrivateModePinAsync(string privateKey)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine("设置私有模式口令");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    Byte[] pinBuf = new Byte[4];
                    //取随机数
                    string txFrameStr = "22B21D" + TranfUtil.HexToString(uidReverse, 0, 8);
                    sb.AppendLine("发送：" + txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("获取随机数：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 1, (int)2));
                            pinBuf[0] ^= iso15693Dtu.rxFrame[1]; pinBuf[1] ^= iso15693Dtu.rxFrame[2]; pinBuf[2] ^= iso15693Dtu.rxFrame[1]; pinBuf[3] ^= iso15693Dtu.rxFrame[2];
                            sb.AppendLine("获取口令：" + TranfUtil.HexToString(pinBuf, 0, (int)4));
                            sb.AppendLine("口令校验");
                            string txFrameStr2 = "22B31D" + TranfUtil.HexToString(uidReverse, 0, 8) + "0F" + TranfUtil.HexToString(pinBuf, 0, 4);
                            sb.AppendLine("发送：" + txFrameStr2);
                            rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr2, null, null);
                            if (rlt > 0 && iso15693Dtu.rxLen > 1 && iso15693Dtu.rxFrame[0] == 0x00)
                            {
                                sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                sb.AppendLine("口令校验成功");
                                
                                sb.AppendLine("写入口令：" + privateKey);
                                string txFrameStr3 = "22B41D" + TranfUtil.HexToString(uidReverse, 0, 8) + "0F" + privateKey;
                                rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr3, null, null);
                                if (rlt > 0 && iso15693Dtu.rxLen > 1 && iso15693Dtu.rxFrame[0] == 0x00)
                                {
                                    sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                                    sb.AppendLine("口令修改成功");
                                    return OperationResult.Success(sb.ToString());
                                }
                                else
                                {
                                    sb.AppendLine("口令修改失败");
                                    return OperationResult.Failure(-1, "口令修改失败",sb.ToString());
                                }
                            }
                            else
                            {
                                sb.AppendLine("口令校验失败");
                                return OperationResult.Failure(-1, "口令校验失败",sb.ToString());
                            }
                        }
                        else
                        {
                            sb.AppendLine("取随机数错误");
                            return OperationResult.Failure(-1, "取随机数错误", sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }
        private async Task<OperationResult> QuitFastInitModeAsync()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb=new StringBuilder();
                try
                {
                    sb.AppendLine("退出快速初始化模式");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    string txFrameStr = "22C21D" + TranfUtil.HexToString(uidReverse, 0, 8) + "0F000020DF";
                    sb.AppendLine("发送：" + txFrameStr);
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                        if (iso15693Dtu.rxFrame[0] == 0)
                        {
                            sb.AppendLine("退出成功");
                            return OperationResult.Success(sb.ToString());
                        }
                        else
                        {
                            sb.AppendLine("退出失败");
                            return OperationResult.Failure(-1, "退出失败", sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> LockUserBlockAsync()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine("锁定User区数据");
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    bool result = true;
                    for (int i = 0; i < 32; i++)
                    {
                        string txFrameStr = "2222" + TranfUtil.HexToString(uidReverse, 0, 8) + i.ToString("x").PadLeft(2, '0');
                        sb.AppendLine("发送：" + txFrameStr);
                        int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                        if (rlt > 0 && iso15693Dtu.rxLen > 0)
                        {
                            sb.AppendLine("接收：" + TranfUtil.HexToString(iso15693Dtu.rxFrame, 0, (int)iso15693Dtu.rxLen));
                            if (iso15693Dtu.rxFrame[0] == 0)
                            {
                                sb.AppendLine("锁" + i + "块成功");
                            }
                            else
                            {
                                sb.AppendLine("锁" + i + "块失败");
                                result = false;
                                break;
                            }
                        }
                        else
                        {
                            sb.AppendLine("通信失败");
                            result = false;

                            break;
                        }
                    }
                    if (result)
                    {
                        sb.AppendLine("锁块结束");
                        return OperationResult.Success(sb.ToString());
                    }
                    else
                    {
                        sb.AppendLine("锁块失败");
                        return OperationResult.Failure(-1, "锁块失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> PrintAuthTagAsync(string password)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb=new StringBuilder();
                try
                {
                    string info = "\r\n";
                    sb.AppendLine("单向认证标签");
                    sb.AppendLine("password=" + password);
                    ISO15693_DTU iso15693Dtu = new ISO15693_DTU();
                    iso15693Dtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    iso15693Dtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
                    Byte[] cipherTxt = new byte[hfReaderDll.HFREADER_PRINT_TXT_LEN];
                    string txFrameStr = "22C71D" + TranfUtil.HexToString(uidReverse, 0, 8) + "11223344";
                    info += "发送：" + txFrameStr + "\r\n";
                    int rlt = hfReaderDll.Iso15693Command(hSerial, 1, ref iso15693Dtu, txFrameStr, null, null);
                    if (rlt > 0 && iso15693Dtu.rxLen > 0)
                    {
                        if (iso15693Dtu.rxFrame[0] == 0x00)
                        {
                            cipherTxt[0] = iso15693Dtu.rxFrame[1 + 5];
                            cipherTxt[1] = iso15693Dtu.rxFrame[1 + 4];
                            cipherTxt[2] = iso15693Dtu.rxFrame[1 + 3];
                            cipherTxt[3] = iso15693Dtu.rxFrame[1 + 2];
                            cipherTxt[4] = iso15693Dtu.rxFrame[1 + 1];
                            cipherTxt[5] = iso15693Dtu.rxFrame[1 + 0];
                            byte[] longKey = new byte[6];
                            byte[] shortKey = new byte[4];
                            byte[] passwordArray = TranfUtil.strToHexByte(password);
                            Array.Reverse(passwordArray);
                            Array.Copy(passwordArray, 0, longKey, 0, 6);
                            Array.Copy(passwordArray, 6, shortKey, 0, 4);
                            hfReaderDll.hfReaderPrintCipher(cipherTxt, longKey, shortKey);
                            if (cipherTxt[5] == 0x11 && cipherTxt[4] == 0x22 && cipherTxt[3] == 0x33 && cipherTxt[2] == 0x44)
                            {
                                sb.AppendLine("认证成功");
                                return OperationResult.Success(true,sb.ToString());
                            }
                            else
                            {
                                sb.AppendLine("认证失败");
                                return OperationResult.Success(false, sb.ToString());
                            }
                        }
                        else
                        {
                            sb.AppendLine("认证失败");
                            return OperationResult.Success(false, sb.ToString());
                        }
                    }
                    else
                    {
                        sb.AppendLine("通信失败");
                        return OperationResult.Failure(-1, "通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {
                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }

        private async Task<OperationResult> ReadNdefData()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine("读取URL");
                    int rlt = -1;
                    ISO15693_BLOCKPARAM iso15693BlockParams = new ISO15693_BLOCKPARAM();
                    iso15693BlockParams.block = new Byte[48 * 4];
                    byte[] blockData = new byte[192];
                    for (int i = 0; i < 48; i += 16)
                    {
                        iso15693BlockParams.addr = (uint)i;
                        iso15693BlockParams.num = 16;
                        rlt = hfReaderDll.iso15693ReadBlock(hSerial, 0, 1, uid, ref iso15693BlockParams, null, null);
                        if (rlt > 0 && iso15693BlockParams.result.flag == 0)
                        {
                            Array.Copy(iso15693BlockParams.block, 0, blockData, i * 4, iso15693BlockParams.num * 4); ;
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (rlt > 0)
                    {
                        int len = blockData[8] - 4;
                        byte[] ndefData = new byte[len];
                        Array.Copy(blockData, 11, ndefData, 0, len);
                        string url = Encoding.ASCII.GetString(ndefData);
                        int urlType = blockData[10];
                        url = NDEF_URI_PREFIXS[urlType] + url;                       
                        return OperationResult.Success(url, sb.ToString());
                    }
                    else
                    {
                        return OperationResult.Failure(-1, "通信失败", sb.ToString());
                    }
                }
                catch (Exception ex)
                {

                    return OperationResult.Failure(-2, ex.Message);
                }
            });
        }
        private async Task<OperationResult> WriteNtag213NdefData(byte[] data)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();             
                sb.AppendLine($"NdefData={TranfUtil.HexToString(data)}");
                int rlt = -1;
                int len = data.Length / 4;
                if (data.Length % 4 > 0)
                {
                    len += 1;//不足一个块数目的数据补零
                }
                ISO14443A_BLOCKPARAM iso14443ABlock = new ISO14443A_BLOCKPARAM();
                iso14443ABlock.block = new Byte[1024];
                iso14443ABlock.key = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_M1_KEY];
                iso14443ABlock.uid = new ISO14443A_UID();
                iso14443ABlock.uid.uid = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_MAX_UID];
                iso14443ABlock.keyType = 0;
                iso14443ABlock.uid.len = 0;
                iso14443ABlock.addr = 0x03;
                iso14443ABlock.num = (uint)len;
                Array.Copy(data, 0, iso14443ABlock.block, 0, data.Length);
                rlt = hfReaderDll.iso14443AWriteM0Block(hSerial, 0, 1, ref iso14443ABlock, null, null);
                if (rlt > 0 && iso14443ABlock.result.flag == 0)
                {
                    sb.AppendLine("写URL成功");
                    return OperationResult.Success(sb.ToString());
                }
                else
                {
                    return OperationResult.Failure(-1, "写URL失败", sb.ToString());
                }
            });
           
        }

        private async Task<OperationResult> CheckNtag213NdefData(byte[] data)
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("CheckNdefData");
                sb.AppendLine($"sourceData={TranfUtil.HexToString(data)}");
                int rlt = -1;
                int len = data.Length / 4;
                if (data.Length % 4 > 0)
                {
                    len += 1;
                }
                byte[] blockBuffer = new byte[len * 4];
                ISO14443A_BLOCKPARAM iso14443ABlock = new ISO14443A_BLOCKPARAM();
                iso14443ABlock.block = new Byte[13 * hfReaderDll.HFREADER_ISO14443A_LEN_M1BLOCK];
                iso14443ABlock.key = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_M1_KEY];
                iso14443ABlock.uid = new ISO14443A_UID();
                iso14443ABlock.uid.uid = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_MAX_UID];
                iso14443ABlock.keyType = 0;
                iso14443ABlock.uid.len = 0;
                iso14443ABlock.addr = 0x03;
                iso14443ABlock.num = (uint)len;
                rlt = hfReaderDll.iso14443AReadM0Block(hSerial, 0, 1, ref iso14443ABlock, null, null);
                if (rlt > 0 && iso14443ABlock.result.flag == 0)
                {
                    Array.Copy(iso14443ABlock.block, 0, blockBuffer, 0, len * 4);
                    sb.AppendLine($"读Page成功,data={TranfUtil.HexToString(blockBuffer)}");
                }
                else
                {
                    sb.AppendLine("读Page失败");
                    return OperationResult.Failure(-1, "读Page失败", sb.ToString());
                }
                sb.AppendLine("开始check");
                if (TranfUtil.areArraysEqual(data, blockBuffer, data.Length))
                {
                    return OperationResult.Success(sb.ToString());
                }
                else
                {
                    sb.AppendLine("校验数据不一致");
                    return OperationResult.Failure(-1, "check失败", sb.ToString());
                }
            });
           
        }

        private async Task<OperationResult> LockNtag213()
        {
            return await Task.Run(() =>
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"LockBlock");
                byte[] data = TranfUtil.strToHexByte("0000FFFF");
                int rlt = -1;             
                ISO14443A_BLOCKPARAM iso14443ABlock = new ISO14443A_BLOCKPARAM();
                iso14443ABlock.block = new Byte[1024];
                iso14443ABlock.key = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_M1_KEY];
                iso14443ABlock.uid = new ISO14443A_UID();
                iso14443ABlock.uid.uid = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_MAX_UID];
                iso14443ABlock.keyType = 0;
                iso14443ABlock.uid.len = 0;
                iso14443ABlock.addr = 0x02;
                iso14443ABlock.num = (uint)1;
                Array.Copy(data, 0, iso14443ABlock.block, 0, data.Length);
                rlt = hfReaderDll.iso14443AWriteM0Block(hSerial, 0, 1, ref iso14443ABlock, null, null);
                if (rlt > 0 && iso14443ABlock.result.flag == 0)
                {
                    sb.AppendLine("LockBlock成功");
                    return OperationResult.Success(sb.ToString());
                }
                else
                {
                    return OperationResult.Failure(-1, "LockBlock失败", sb.ToString());
                }
            });
        }

      
    }
}
