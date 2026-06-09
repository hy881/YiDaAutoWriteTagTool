using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;

#region 定义结构
[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct HFREADER_OPRESULT
{
    public uint srcAddr;
    public uint targetAddr;
    public uint flag;
    public uint errType;
    public uint t;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct HFREADER_CONFIG
{
    public HFREADER_OPRESULT result;
    public uint workMode;
    public uint readerAddr;
    public uint cmdMode;
    public uint afiCtrl;
    public uint uidSendMode;
    public uint tagStatus;
    public uint baudrate;
    public uint beepStatus;
    public uint afi;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct HFREADER_VERSION
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
    public Byte[] type;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
    public Byte[] sv;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
    public Byte[] hv;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct HFREADER_IO
{
    public HFREADER_OPRESULT result;
    public uint out1State;
    public uint out1Frequent;
    public uint out1Cycle;
    public uint out2State;
    public uint out2Frequent;
    public uint out2Cycle;
    public uint relayState;
    public uint relayFrequent;
    public uint relayCycle;
    public uint in1;
    public uint in2;
    public uint in3;
    public uint in4;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_UID
{
    public uint type;
    public uint len;
    public uint sak;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
    public Byte[] uid;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_UIDPARAM
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
    public ISO14443A_UID[] uid;

    public uint remainNum;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_BLOCKPARAM
{
    public HFREADER_OPRESULT result;
    public ISO14443A_UID uid;
    public uint keyType;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
    public Byte[] key;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 13 * 16)]
    public Byte[] block;

    public uint addr;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_IMPARAM
{
    public HFREADER_OPRESULT result;
    public ISO14443A_UID uid;
    public uint antNum;
    public uint antWorkTime;
    public uint opMode;
    public uint opTimeout;
    public uint blockAddr;
    public uint blockNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
    public Byte[] block;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_IMINFO
{
    public int opMode;
    public int blockIndex;
    public int uidLen;
    public int tempr;
    public int paTempr;
    public int noise;
    public int signal;
    public int sofLv;
    public int antIndex;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_VALUEPARAM
{
    public HFREADER_OPRESULT result;
    public ISO14443A_UID uid;
    public uint keyType;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
    public Byte[] key;

    public uint opCode;
    public uint blockAddr;
    public uint transAddr;
    public int value;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_OPPARAM
{
    public HFREADER_OPRESULT result;
    public ISO14443A_UID uid;
    public uint keyType;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
    public Byte[] key;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint rxLen;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443A_DTU
{
    public HFREADER_OPRESULT result;
    public ISO14443A_UID uid;
    public uint txBit;
    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint rxBit;
    public uint rxLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint timeout;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_BLOCKPARAM
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32 * 4)]
    public Byte[] block;

    public uint addr;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_UIDPARAM
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 25 * 8)]
    public Byte[] uid;

    public uint remainNum;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_TAGPARAM
{
    public HFREADER_OPRESULT result;
    public uint infoFlag;
    public uint dsfid;
    public uint afi;
    public uint blockNum;
    public uint blockSize;
    public uint ic;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_DTU
{
    public HFREADER_OPRESULT result;
    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint rxLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint timeout;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_IMOP
{
    public HFREADER_OPRESULT result;
    public uint antNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
    public Byte[] antAddr;

    public uint mode;
    public uint tagNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256 * 8)]
    public Byte[] uid;

    public uint blockNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
    public Byte[] blockAddr;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
    public Byte[] opBlockResult;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256 * 8 * 4)]
    public Byte[] block;

    public uint timeout;
    public uint rfuFlag;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_IMOPEX
{
    public HFREADER_OPRESULT result;
    public uint antNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
    public Byte[] antAddr;

    public uint mode;
    public uint tagNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256 * 8)]
    public Byte[] uid;

    public uint blockNum;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
    public Byte[] blockAddr;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
    public Byte[] opBlockResult;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256 * 8 * 4)]
    public Byte[] block;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
    public Byte[] tagAnt;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
    public Byte[] tagRssi;

    public uint rspFlag;

    public uint timeout;
    public uint rfuFlag;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443B_INFO
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
    public Byte[] pupi;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
    public Byte[] appField;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
    public Byte[] protocol;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO14443B_DTU
{
    public HFREADER_OPRESULT result;
    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint rxLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint timeout;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct HFREADER_DTUFRAME
{
    public Byte cmd;
    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint rxLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint timeout;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct FELICA_DTU
{
    public HFREADER_OPRESULT result;
    public uint txLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] txFrame;

    public uint rxLen;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
    public Byte[] rxFrame;

    public uint timeout;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct FELICA_UIDPARAM
{
    public HFREADER_OPRESULT result;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10 * 16)]
    public Byte[] uid;

    public uint remainNum;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
public struct ISO15693_GATEUIDPARAM
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256 * 8)]
    public Byte[] uid;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
    public uint[] rssi;

    public uint ant;
    public uint num;
};

[StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
struct TEST_INVENTORY
{
    public uint CounterInventory;    //发送Inventory次数
    public uint CounterSof;
    public uint CounterEof;
    public uint CounterUid;         //解析正确Inventory响应帧次数
    public uint inventoryTagNum;     //一次Inventory获取标签次数
    public uint CounterCollision;
    public uint CounterErrorSof;
    public uint nbs;
    public uint mode;
    //噪声
    public uint noise;
    //噪声离散值
    public uint sofLevel;
    //信号强度
    public uint signal;
};
#endregion

namespace YiDaAutoWriteTagTool
{
    internal class hfReaderDll
    {
        #region 声明变量
        public const int HFREADER_LONG_BUFFER_MAX = 4096;
        public const int HFREADER_VERSION_SIZE = 50;

        public const int ISO15693_IMOP_RSP_FLAG_ANT = 0x80;
        public const int ISO15693_IMOP_RSP_FLAG_RSSI = 0x40;

        public const int ISO15693_IMOP_RFU_FLAG_REMAIN = 0x80;

        //public const int HFREADER_BUFFER_MAX = 255;
        public const Byte HFREADER_FRAME_HEAD1 = 0x7E;

        public const Byte HFREADER_FRAME_HEAD2 = 0x55;

        public const ushort HFREADER_USB_PID = 0x5050;
        public const ushort HFREADER_USB_VID = 0x0505;

        public const Byte HFREADER_FRAME_POS_HEAD1 = 0;
        public const Byte HFREADER_FRAME_POS_HEAD2 = 1;
        public const Byte HFREADER_FRAME_POS_LEN = 2;
        public const Byte HFREADER_FRAME_POS_SRCAddr = 3;
        public const Byte HFREADER_FRAME_POS_DESTADDR = 5;
        public const Byte HFREADER_FRAME_POS_CMD = 7;
        public const Byte HFREADER_FRAME_POS_RFU = 8;
        public const Byte HFREADER_FRAME_POS_PAR = 9;

        //
        public const Byte HFREADER_ANT_MAX_NUM = 6;

        public const Byte HFREADER_IO_MAX_NUM = 8;

        public const Byte HFREADER_ISO14443A_LEN_MAX_UID = 10;
        public const Byte HFREADER_ISO14443A_LEN_SIGNAL_UID = 4;
        public const Byte HFREADER_ISO14443A_LEN_DOUBLE_UID = 7;
        public const Byte HFREADER_ISO14443A_LEN_TRIPLE_UID = 10;
        public const Byte HFREADER_ISO14443A_LEN_M1_KEY = 6;
        public const Byte HFREADER_ISO14443A_LEN_M1BLOCK = 16;
        public const Byte HFREADER_ISO14443A_LEN_M1VALUE = 4;
        public const Byte HFREADER_ISO14443A_LEN_M1SECTOR = 4;
        public const Byte HFREADER_ISO14443A_LEN_M0KEY = 4;
        public const Byte HFREADER_ISO14443A_LEN_M0PCK = 2;
        public const Byte HFREADER_ISO14443A_LEN_M0BLOCK = 4;
        public const Byte HFREADER_ISO14443A_LEN_M0CNT = 3;
        public const Byte HFREADER_ISO14443A_LEN_M0SIG = 32;
        public const Byte HFREADER_ISO14443A_M0U2KEY_LEN = 16;
        public const Byte HFREADER_ISO14443A_TOPAZ_BLOCK_LEN = 8;
        public const Byte HFREADER_ISO14443A_TOPAZ_UID_LEN = 7;

        public const Byte HFREADER_ISO14443A_UID_MAX_NUM = 15;
        public const Byte HFREADER_ISO14443A_MOBLOCKNUM_MAX = 52;
        public const Byte HFREADER_ISO14443A_M1BLOCKNUM_MAX = 13;
        public const Byte HFREADER_ISO14443A_TOPAZBLOCKNUM_MAX = 26;

        public const Byte HFREADER_ISO14443A_IMMODE_UID = 0;
        public const Byte HFREADER_ISO14443A_IMMODE_RB = 1;
        public const Byte HFREADER_ISO14443A_IMMODE_WB = 2;

        public const Byte HFREADER_ISO14443B_MAX_PUPI_SIZE = 0x04;
        public const Byte HFREADER_ISO14443B_MAX_APPLI_SIZE = 0x04;
        public const Byte HFREADER_ISO14443B_MAX_PROTOCOL_SIZE = 0x04;
        public const Byte HFREADER_ISO14443B_SIZE_IDCARD_UID = 8;

        public const Byte HFREADER_FELICA_UID_MAX_NUM = 10;
        public const Byte HFREADER_FELICA_UID_LEN = 16;
        public const Byte HFREADER_FELICA_BLOCK_LEN = 16;

        public const Byte HFREADER_ISO14443A_KEY_A = 0x60;  //AUTHENT A command
        public const Byte HFREADER_ISO14443A_KEY_B = 0x61;   //AUTHENT B command

        public const Byte HFREADER_ISO14443A_REQIDLE = 0x26;  //REQUEST IDLE command
        public const Byte HFREADER_ISO14443A_REQALL = 0x52;   //REQUEST ALL command

        public const Byte HFREADER_ISO14443A_VALUE_INCREMENT = 0xC1;   //INCREMENT command
        public const Byte HFREADER_ISO14443A_VALUE_DECREMENT = 0xC0;   //DECREMENT command
        public const Byte HFREADER_ISO14443A_VALUE_RESTORE = 0xC2;   //RESTORE command

        public const Byte HFREADER_ISO14443A_CMD_ACTIVE_SUID = 0x15;
        public const Byte HFREADER_ISO14443A_CMD_READ_UID = 0x16;

        public const Byte HFREADER_ISO14443A_CMD_AUTHRB = 0x70;
        public const Byte HFREADER_ISO14443A_CMD_AUTHWB = 0x71;
        public const Byte HFREADER_ISO14443A_CMD_AUTHRV = 0x72;
        public const Byte HFREADER_ISO14443A_CMD_AUTHWV = 0x73;
        public const Byte HFREADER_ISO14443A_CMD_AUTHV = 0x74;
        public const Byte HFREADER_ISO14443A_CMD_RM0BLOCK = 0x75;
        public const Byte HFREADER_ISO14443A_CMD_WM0BLOCK = 0x76;
        public const Byte HFREADER_ISO14443A_CMD_RATS = 0x77;
        public const Byte HFREADER_ISO14443A_CMD_PCTRLESAM = 0x78;  //ESAM控制
        public const Byte HFREADER_ISO14443A_CMD_APDU = 0x7A;
        public const Byte HFREADER_ISO14443A_CMD_HALT = 0x7B;
        public const Byte HFREADER_ISO14443A_CMD_DESEL = 0x7C;
        public const Byte HFREADER_ISO14443A_CMD_DTU = 0x7F;

        //NTag定制命令
        public const Byte HFREADER_ISO14443A_CMD_RM0SIG = 0x80;

        public const Byte HFREADER_ISO14443A_CMD_M0AUTH = 0x81;
        public const Byte HFREADER_ISO14443A_CMD_RM0CNT = 0x82;

        public const Byte HFREADER_ISO14443A_SIZE_UID = 14;

        public const Byte HFREADER_ISO15693_CMD_ACTIVE_SUID = 0x10;
        public const Byte HFREADER_ISO15693_CMD_READ_UID = 0x11;
        public const Byte HFREADER_ISO15693_CMD_ACTIVE_EAS = 0x13;

        //
        public const Byte HFREADER_ISO15693_CMD_READ_MBLOCK = 0x22;

        public const Byte HFREADER_ISO15693_CMD_WRITE_MBLOCK = 0x23;
        public const Byte HFREADER_ISO15693_CMD_LOCK_BLOCK = 0x2C;

        public const Byte HFREADER_ISO15693_CMD_WRITE_AFI = 0x24;
        public const Byte HFREADER_ISO15693_CMD_LOCK_AFI = 0x25;
        public const Byte HFREADER_ISO15693_CMD_WRITE_DSFID = 0x26;
        public const Byte HFREADER_ISO15693_CMD_LOCK_DSFID = 0x27;
        public const Byte HFREADER_ISO15693_CMD_READ_TAGINF = 0x28;
        public const Byte HFREADER_ISO15693_CMD_SET_EAS = 0x29;
        public const Byte HFREADER_ISO15693_CMD_RESET_EAS = 0x2A;
        public const Byte HFREADER_ISO15693_CMD_LOCK_EAS = 0x2B;
        public const Byte HFREADER_ISO15693_CMD_DTU = 0x2F;
        public const Byte HFREADER_FRAME_MAX_NUM = 64;

        public const Byte HFREADER_ISO15693_IM_WMOD_AFI = 0;       //写AFI
        public const Byte HFREADER_ISO15693_IM_WMOD_DSFID = 1;       //写DSFID
        public const Byte HFREADER_ISO15693_IM_WMOD_LAFI = 2;       //LOCK AFI
        public const Byte HFREADER_ISO15693_IM_WMOD_LDSFID = 3;       //LOCK DSFID
        public const Byte HFREADER_ISO15693_IM_WMOD_LBLOCK = 4;       //LOCK BLOCK
        public const Byte HFREADER_ISO15693_IM_WMOD_SEAS = 5;       //SET EAS
        public const Byte HFREADER_ISO15693_IM_WMOD_REAS = 6;       //RESET EAS
        public const Byte HFREADER_ISO15693_IM_WMOD_LEAS = 7;       //LOCK EAS

        public const Byte HFREADER_ISO15693_IM_RMOD_AFI = 0;       //读AFI
        public const Byte HFREADER_ISO15693_IM_RMOD_DSFID = 1;      //读DSFID
        public const Byte HFREADER_ISO15693_IM_RMOD_TINFO = 2;       //读标签信息

        public const Byte HFREADER_ISO15693_MAX_BLOCK_NUM = 32;
        public const Byte HFREADER_ISO15693_MAX_UID_NUM = 25;

        public const Byte HFREADER_ISO15693_SIZE_BLOCK = 4;
        public const Byte HFREADER_ISO15693_SIZE_UID = 8;

        public const int HFREADER_ISO15693_GATE_ALARM_UID_NUM = 256;

        public const Byte HFREADER_FRAME_CMD_SET_CFG = 0xF4;
        public const Byte HFREADER_FRAME_CMD_GET_CFG = 0xF5;
        public const Byte HFREADER_FRAME_CMD_RF_CTRL = 0xF0;
        public const Byte HFREADER_FRAME_CMD_TRIGGLE_CTRL = 0xF1;
        public const Byte HFREADER_FRAME_CMD_SET_IO = 0xE9;
        public const Byte HFREADER_FRAME_CMD_GET_I = 0xE6;
        public const Byte HFREADER_FRAME_CMD_CFG_IO = 0xEA;

        public const Byte HFREADER_CFG_WM_EAS = 1;
        public const Byte HFREADER_CFG_WM_INVENTORY = 2;
        public const Byte HFREADER_CFG_WM_MASK = 0x0F;
        public const Byte HFREADER_CFG_TYPE_ISO15693 = 0x00;
        public const Byte HFREADER_CFG_TYPE_ISO14443A = 0x10;
        public const Byte HFREADER_CFG_TYPE_ISO14443B = 0x20;
        public const Byte HFREADER_CFG_TYPE_FELICA = 0x30;
        public const Byte HFREADER_CFG_TYPE_NFC = 0xE0;
        public const Byte HFREADER_CFG_TYPE_CARDEMUL = 0xF0;
        public const Byte HFREADER_CFG_TYPE_MASK = 0xF0;

        public const Byte HFREADER_CFG_BAUDRATE9600 = 5;
        public const Byte HFREADER_CFG_BAUDRATE38400 = 7;
        public const Byte HFREADER_CFG_BAUDRATE115200 = 11;

        public const Byte HFREADER_CFG_TAG_QUIET = 0;
        public const Byte HFREADER_CFG_TAG_NOQUIET = 1;

        public const Byte HFREADER_CFG_UID_ACTIVE = 0;
        public const Byte HFREADER_CFG_UID_POSITIVE = 1;

        public const Byte HFREADER_CFG_AFI_DISABLE = 0;
        public const Byte HFREADER_CFG_AFI_ENABLE = 1;

        public const Byte HFREADER_CFG_INVENTORY_AUTO = 0;
        public const Byte HFREADER_CFG_INVENTORY_TRIGGER = 1;

        public const Byte HFREADER_CFG_QUERY_ENABLE = 0;
        public const Byte HFREADER_CFG_QUERY_DISABLE = 1;

        public const Byte HFREADER_CFG_BUZZER_ENABLE = 1;
        public const Byte HFREADER_CFG_BUZZER_DISABLE = 0;

        public const Byte HFREADER_RF_CLOSE = 0;
        public const Byte HFREADER_RF_OPEN = 1;
        public const Byte HFREADER_RF_RESET = 2;

        public const Byte HFREADER_READ_UID_NORMAL = 0x00;
        public const Byte HFREADER_READ_UID_REPEAT = 0x01;

        public const Byte HFREADER_TRG_INVENTORY = 0x01;
        public const Byte HFREADER_TRG_NO = 0x00;

        public const Byte HFREADER_NFC_UID_LEN = 16;
        public const Byte HFREADER_NFC_INFO_LEN = 16;

        public const Byte HFREADER_ISO15693_IM_BLOCK_NUM = 32;
        public const Byte HFREADER_ISO15693_IM_UID_NUM = 128;
        public const Byte HFREADER_ISO15693_IM_MODE_RUID = 0x01;
        public const Byte HFREADER_ISO15693_IM_MODE_RBLOCK = 0x03;
        public const Byte HFREADER_ISO15693_IM_MODE_WBLOCK = 0x04;

        public const int HFREADER_PRINT_TXT_LEN = 6;
        public const int HFREADER_PRINT_LONG_KEY_LEN = 6;
        public const int HFREADER_PRINT_SHORT_KEY_LEN = 4;

        public const int HFREADER_NDEF_LEN_MAX = 1024;
        #endregion
        public static void PrintLfsrInit(Byte[] lfsr, Byte[] token)
        {
            int z = 0, k = 0;
            Byte[] key = new Byte[hfReaderDll.HFREADER_PRINT_TXT_LEN];
            //备份初始密钥流
            Array.Copy(token, key, hfReaderDll.HFREADER_PRINT_TXT_LEN);
            //把R2和R3的结果加载进移位寄存器
            for (z = 0; z < hfReaderDll.HFREADER_PRINT_TXT_LEN; z++)
            {
                for (k = 0; k < 8; k++)
                {
                    if (((key[z] << k) & 0x80) == 0)
                    {
                        lfsr[47 - (k + z * 8)] = 0;
                    }
                    else
                    {
                        lfsr[47 - (k + z * 8)] = 1;
                    }
                }
            }
        }

        public static Byte PrintLfsrFm458(Byte[] lfsr)  //length 这里是byte
        {
            int j = 0;
            Byte temp = 0;
            Byte temp1 = 0;

            temp1 = lfsr[47];
            temp = (Byte)(lfsr[47] ^ lfsr[27] ^ lfsr[26] ^ lfsr[0]);
            for (j = 46; j >= 0; j--)
            {
                lfsr[j + 1] = lfsr[j];
            }
            lfsr[0] = temp;

            return temp1;
        }

        public static void PrintCalcTxBuf(Byte[] lfsr, Byte[] txBuf, int len)
        {
            int i = 0, y = 0;
            int round = 0;
            Byte[] temp = new Byte[8];
            Byte[] temp1 = new Byte[8];
            Byte[] encry = new Byte[64];
            Byte[] senddata = new Byte[16];

            round = len * 8;

            for (y = 0; y < round; y++)
            {
                encry[y] = PrintLfsrFm458(lfsr);
            }


            for (y = 0; y < len; y++)
            {
                for (i = 0; i < 8; i++)
                {
                    temp[i] = (Byte)((txBuf[y] >> i) & 0x01);
                }

                //发送的byte按位异或  加密
                for (i = 0; i < 8; i++)
                {
                    temp1[i] = (Byte)(temp[i] ^ encry[i + y * 8]); //异或就是和密码流进行加密
                }

                txBuf[y] = 0;
                for (i = 0; i < 8; i++)
                {
                    temp1[i] <<= i;
                    txBuf[y] = (Byte)(txBuf[y] | temp1[i]);
                }
            }
        }

        public static void PrintCalcRxBuf(Byte[] lfsr, Byte[] rxBuf, int len)
        {
            Byte[] encry = new Byte[128];
            int i = 0, y = 0;
            Byte[] temp = new Byte[8];
            Byte[] temp1 = new Byte[8];
            Byte[] recvdata = new Byte[16];
            int round = 0;

            round = (len) * 8;

            if (len == 0x01)   //该添加为了类似写指令回发ACK等4bit的加密流方法。
            {
                round = round / 2;

                for (y = 0; y < round; y++)
                {
                    encry[y] = PrintLfsrFm458(lfsr);
                }

                //已经有了加密数据，就要想办法进行异或操作
                for (y = 0; y < len; y++)
                {
                    for (i = 0; i < 8; i++)
                    {
                        temp[i] = (Byte)((rxBuf[y] >> i) & 0x01);
                    }

                    //发送的byte按位异或加密
                    for (i = 0; i < 4; i++)
                    {
                        temp1[i] = (Byte)(temp[i] ^ encry[i + y * 8]); //异或就是和密码流进行加密
                    }

                    rxBuf[y] = 0;
                    for (i = 0; i < 8; i++)
                    {
                        temp1[i] <<= i;
                        rxBuf[y] = (Byte)(rxBuf[y] | temp1[i]);
                    }
                }
            }
            else
            {
                for (y = 0; y < round; y++)
                {
                    encry[y] = PrintLfsrFm458(lfsr);
                }

                //已经有了加密数据，就要想办法进行异或操作
                for (y = 0; y < len; y++)
                {
                    for (i = 0; i < 8; i++)
                    {
                        temp[i] = (Byte)((rxBuf[y] >> i) & 0x01);
                    }

                    //发送的byte按位异或加密
                    for (i = 0; i < 8; i++)
                    {
                        temp1[i] = (Byte)(temp[i] ^ encry[i + y * 8]); //异或就是和密码流进行加密
                    }

                    rxBuf[y] = 0;
                    for (i = 0; i < 8; i++)
                    {
                        temp1[i] <<= i;
                        rxBuf[y] = (Byte)(rxBuf[y] | temp1[i]);
                    }
                }
            }

        }

        public static int Iso14443aPrintReadM0Block(int h, ushort targetAddr, ref ISO14443A_BLOCKPARAM iso1443ABlock, Byte[] lfsr)
        {
            int blkNum = 0;
            int i = 0;
            ISO14443A_DTU iso14443ADtu = new ISO14443A_DTU();
            Byte[] buf = new Byte[256];
            int len = 0;
            string txStr = "";

            iso1443ABlock.result.flag = 0;

            iso14443ADtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
            iso14443ADtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
            iso14443ADtu.uid.uid = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_MAX_UID];
            for (i = 0; i < iso1443ABlock.num; i += 4)
            {
                len = 0;
                buf[len++] = 0x30;
                buf[len++] = (Byte)(i + iso1443ABlock.addr);

                PrintCalcTxBuf(lfsr, buf, len);
                txStr = hfReaderDll.HexToString(buf, 0, (uint)len);
                int rlt = hfReaderDll.Iso14443aCommand(h, targetAddr, ref iso14443ADtu, txStr, 0, true, null, null);
                if (rlt > 0 && iso14443ADtu.rxLen == 18)
                {
                    PrintCalcRxBuf(lfsr, iso14443ADtu.rxFrame, (int)iso14443ADtu.rxLen - 2);
                    Array.Copy(iso14443ADtu.rxFrame, 0, iso1443ABlock.block, i * 16, 16);
                    blkNum++;
                }
                else
                {
                    blkNum = 0;
                    break;
                }
            }

            return blkNum;
        }

        public static int Iso14443aPrintWriteM0Block(int h, ushort targetAddr, ref ISO14443A_BLOCKPARAM iso1443ABlock, Byte[] lfsr)
        {
            int blkNum = 0;
            int i = 0;
            ISO14443A_DTU iso14443ADtu = new ISO14443A_DTU();
            Byte[] buf = new Byte[256];
            int len = 0;
            string txStr = "";

            iso1443ABlock.result.flag = 0;

            iso14443ADtu.txFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
            iso14443ADtu.rxFrame = new Byte[hfReaderDll.HFREADER_LONG_BUFFER_MAX];
            iso14443ADtu.uid.uid = new Byte[hfReaderDll.HFREADER_ISO14443A_LEN_MAX_UID];
            for (i = 0; i < iso1443ABlock.num; i += 1)
            {
                len = 0;
                buf[len++] = 0xA2;
                buf[len++] = (Byte)(i + iso1443ABlock.addr);
                Array.Copy(iso1443ABlock.block, i * 4, buf, len, 4);
                len += 4;

                PrintCalcTxBuf(lfsr, buf, len);
                txStr = hfReaderDll.HexToString(buf, 0, (uint)len);
                int rlt = hfReaderDll.Iso14443aCommand(h, targetAddr, ref iso14443ADtu, txStr, 0, true, null, null);
                if (rlt > 0 && iso14443ADtu.rxLen == 1)
                {
                    PrintCalcRxBuf(lfsr, iso14443ADtu.rxFrame, (int)iso14443ADtu.rxLen);
                    if (iso14443ADtu.rxFrame[0] == 0x0A)
                    {
                        blkNum++;
                    }
                    else
                    {
                        blkNum = 0;
                        break;
                    }

                }
                else
                {
                    blkNum = 0;
                    break;
                }
            }

            return blkNum;
        }

        public static int Iso14443aCommand(int h, ushort targetAddr, ref ISO14443A_DTU iso14443ADtu, string txStr, uint txLastBit, bool bTxCrc, Byte[] sendBuf, Byte[] rcvBuf, uint to = 50000)
        {
            int rlt = 0;

            iso14443ADtu.rxLen = 0;
            iso14443ADtu.timeout = to;
            iso14443ADtu.txBit = txLastBit;
            iso14443ADtu.txLen = (uint)hfReaderDll.StringToHex(txStr, iso14443ADtu.txFrame, 0);
            if (bTxCrc)
            {
                int crc = hfReaderDll.CalIso14443ACrc(iso14443ADtu.txFrame, (int)iso14443ADtu.txLen);
                iso14443ADtu.txFrame[iso14443ADtu.txLen++] = (Byte)((crc >> 0) & 0xFF);
                iso14443ADtu.txFrame[iso14443ADtu.txLen++] = (Byte)((crc >> 8) & 0xFF);
            }
            rlt = hfReaderDll.iso14443ADtu(h, 0, targetAddr, ref iso14443ADtu, sendBuf, rcvBuf);
            return rlt;
        }

        public static int Iso15693Command(int h, ushort targetAddr, ref ISO15693_DTU iso15693Dtu, string txStr, Byte[] sendBuf, Byte[] rcvBuf, uint to = 50000)
        {
            int rlt = 0;

            iso15693Dtu.rxLen = 0;
            iso15693Dtu.timeout = to;
            iso15693Dtu.txLen = (uint)hfReaderDll.StringToHex(txStr, iso15693Dtu.txFrame, 0);
            rlt = hfReaderDll.iso15693Dtu(h, 0, targetAddr, ref iso15693Dtu, sendBuf, rcvBuf);
            return rlt;
        }

        public static bool TranceviceFrame(int h, Byte cmd, ushort targetAddr, Byte txLongFrame, Byte[] paramsBuf, ref int paransLen, ref int errCode, Byte[] rspFrameBuf, ref int rspLen, int to = 2000)
        {
            bool b = false;
            Byte[] txFrame = new Byte[4096];
            int txFrameLen = 0;
            Byte[] rxFrame = new Byte[4096];
            int rxFrameLen = 0;

            txFrameLen = hfReaderDll.hfReaderFormatFrame(0, (ushort)targetAddr, cmd, 0, txLongFrame, paramsBuf, paransLen, txFrame);
            if (txFrameLen > 0)
            {
                Thread.Sleep(to);
                hfReaderDll.hfReaderTransFrame(h, txFrame, (uint)txFrameLen);
                rxFrameLen = hfReaderDll.hfReaderReceiveFrame(h, rxFrame, to);
            }
            if (rxFrameLen > 0)
            {
                if (rxFrame[hfReaderDll.HFREADER_FRAME_POS_LEN] > 0)
                {
                    paransLen = rxFrame[hfReaderDll.HFREADER_FRAME_POS_LEN] + 3 - 14;
                    Array.Copy(rxFrame, hfReaderDll.HFREADER_FRAME_POS_PAR + 1, paramsBuf, 0, paransLen);
                    errCode = rxFrame[rxFrameLen - 3];
                }
                else
                {
                    paransLen = rxFrame[hfReaderDll.HFREADER_FRAME_POS_PAR + 1] + rxFrame[hfReaderDll.HFREADER_FRAME_POS_PAR + 2] * 256;
                    Array.Copy(rxFrame, hfReaderDll.HFREADER_FRAME_POS_PAR + 3, paramsBuf, 0, paransLen);
                }
                if (rspFrameBuf != null)
                {
                    rspLen = rxFrameLen;
                    Array.Copy(rxFrame, rspFrameBuf, rspLen);
                }
                b = true;
            }
            return b;
        }


        public static int StringToHex(string str, byte[] hexFrame, int hexStart)
        {
            int len = str.Length / 2;
            if (str.Length >= len * 2)
            {
                string strSub = "";
                int i = 0;
                for (i = 0; i < len; i++)
                {
                    strSub = str.Substring(i * 2, 2);
                    hexFrame[hexStart + i] = Convert.ToByte(strSub, 16);
                }
            }

            return len;
        }

        public static string HexToString(byte[] hexFrame, int start, uint len)
        {
            string str = "";
            int i = 0;
            for (i = 0; i < len; i++)
            {
                str += hexFrame[start + i].ToString("X").PadLeft(2, '0');
            }

            return str;
        }

        public static void HexClear(byte[] hexFrame, int start, int len, byte v)
        {
            int i = 0;
            for (i = start; i < start + len; i++)
            {
                hexFrame[i] = v;
            }
        }

        public static int CalIso14443ACrc(byte[] pFrame, int len)
        {
            const int POLYNOMIAL = 0x8408;
            const int PRESET_VALUE = 0x6363;

            int crc = 0;
            int temp = 0;
            int i = 0, j = 0;
            crc = PRESET_VALUE;
            for (i = 0; i < len; i++)
            {
                temp = (int)(pFrame[i]);
                temp &= 0xFF;
                crc = (crc ^ temp);
                crc &= 0xFFFF;
                for (j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) == 0x0001)
                    {
                        crc = (crc >> 1) ^ POLYNOMIAL;
                    }
                    else
                    {
                        crc = (crc >> 1);
                    }
                }
                crc &= 0xFFFF;
            }

            return crc;
        }

        //         public const Byte HFREADER_TIMEOUT = 200;

        //public static int hr2000Device;
        ///<summary>
        /// API LoadLibrary
        ///</summary>
        [DllImport("Kernel32")]
        public static extern int LoadLibrary(String funcname);

        ///<summary>
        /// API GetProcAddress
        ///</summary>
        [DllImport("Kernel32")]
        public static extern int GetProcAddress(int handle, String funcname);

        ///<summary>
        /// API FreeLibrary
        ///</summary>
        [DllImport("Kernel32")]
        public static extern int FreeLibrary(int handle);

        ///<summary>
        ///通过非托管函数名转换为对应的委托, by jingzhongrong
        ///</summary>
        ///<param name="dllModule">通过LoadLibrary获得的DLL句柄</param>
        ///<param name="functionName">非托管函数名</param>
        ///<param name="t">对应的委托类型</param>
        ///<returns>委托实例，可强制转换为适当的委托类型</returns>
        public static Delegate GetFunctionAddress(int dllModule, string functionName, Type t)
        {
            int address = GetProcAddress(dllModule, functionName);
            if (address == 0)
            {
                return null;
            }
            else
            {
                return Marshal.GetDelegateForFunctionPointer(new IntPtr(address), t);
            }
        }

        ///<summary>
        ///将表示函数地址的IntPtr实例转换成对应的委托
        ///</summary>
        public static Delegate GetDelegateFromIntPtr(IntPtr address, Type t)
        {
            if (address == IntPtr.Zero)
            {
                return null;
            }
            else
            {
                return Marshal.GetDelegateForFunctionPointer(address, t);
            }
        }

        ///<summary>
        ///将表示函数地址的int转换成对应的委托
        ///</summary>
        public static Delegate GetDelegateFromIntPtr(int address, Type t)
        {
            if (address == 0)
            {
                return null;
            }
            else
            {
                return Marshal.GetDelegateForFunctionPointer(new IntPtr(address), t);
            }
        }

        [DllImport("HFReader.dll", EntryPoint = "hfReaderEnableLog")]
        public static extern void hfReaderEnableLog(bool b);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderOpenSocket")]
        public static extern int hfReaderOpenSocket(String ip, ushort port);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderCloseSocket")]
        public static extern int hfReaderCloseSocket(int h);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderOpenPort")]
        public static extern int hfReaderOpenPort(String name, String baudrate);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderClosePort")]
        public static extern int hfReaderClosePort(int h);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderScanUsbList")]
        public static extern int hfReaderScanUsbList(ushort vid, ushort pid, int[] handleList);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderOpenUsb")]
        public static extern int hfReaderOpenUsb(ushort vid, ushort pid);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetUsbFeature")]
        public static extern int hfReaderSetUsbFeature(int h, Byte[] reportBuffer, int len);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderGetUsbFeature")]
        public static extern int hfReaderGetUsbFeature(int h, Byte[] reportBuffer, int len);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderCloseUsb")]
        public static extern int hfReaderCloseUsb(int h);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderPrintCipher")]
        public static extern void hfReaderPrintCipher(Byte[] pCiphertext, Byte[] pLongkey, Byte[] pShortkey);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetIm")]
        public static extern int hfReaderSetIm(int h, ushort srcAddr, ushort targetAddr, Byte idleTime, ushort to, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetConfig")]
        public static extern int hfReaderSetConfig(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_CONFIG pConfig, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderGetConfig")]
        public static extern int hfReaderGetConfig(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_CONFIG pConfig, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderDefaultConfig")]
        public static extern int hfReaderDefaultConfig(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_CONFIG pConfig, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderCtrlRf")]
        public static extern int hfReaderCtrlRf(int h, ushort srcAddr, ushort targetAddr, Byte rfCtrl, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetOverValue")]
        public static extern int hfReaderSetOverValue(int h, ushort srcAddr, ushort targetAddr, Byte antIdleTimes, ushort timeout, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetIo")]
        public static extern int hfReaderSetIo(int h, ushort srcAddr, ushort targetAddr, Byte[] pOutState, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderGetIo")]
        public static extern int hfReaderGetIo(int h, ushort srcAddr, ushort targetAddr, Byte[] pInState, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderCfgIo")]
        public static extern int hfReaderCfgIo(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_IO pIo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderFormatFrame")]
        public static extern int hfReaderFormatFrame(ushort srcAddr, ushort targetAddr, Byte cmd, Byte rspFrame, Byte longFrame, Byte[] pParam, int len, Byte[] pFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderFmtSpcFrame")]
        public static extern int hfReaderFmtSpcFrame(ushort srcAddr, ushort targetAddr, Byte cmd, Byte rspFrame, Byte longFrame, Byte rfuByt, Byte[] pParam, int len, Byte[] pFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderReceiveFrame")]
        public static extern int hfReaderReceiveFrame(int h, Byte[] pBuffer, int timeout);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderTransFrame")]
        public static extern int hfReaderTransFrame(int h, Byte[] pBuffer, uint len);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderGetVersion")]
        public static extern int hfReaderGetVersion(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_VERSION pVersion, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetVersion")]
        public static extern int hfReaderSetVersion(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_VERSION pVersion, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSelectAnt")]
        public static extern int hfReaderSelectAnt(int h, ushort srcAddr, ushort targetAddr, int antNum, Byte[] pAnt, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetSubAnt")]
        public static extern int hfReaderSetSubAnt(int h, ushort srcAddr, ushort targetAddr, int antNum, Byte[] pSubAntNum, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderGetSubAnt")]
        public static extern int hfReaderGetSubAnt(int h, ushort srcAddr, ushort targetAddr, int antNum, Byte[] pSubAntNum, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderSetPower")]
        public static extern int hfReaderSetPower(int h, ushort srcAddr, ushort targetAddr, Byte ant, Byte power, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderDtu")]
        public static extern int hfReaderDtu(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_DTUFRAME pDtu, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "emulNfcType2SetUID")]
        public static extern int emulNfcType2SetUID(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_UID pUid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "emulNfcType2GetUID")]
        public static extern int emulNfcType2GetUID(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_UID pUid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "emulNfcType2WriteBlock")]
        public static extern int emulNfcType2WriteBlock(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "emulNfcType2ReadBlock")]
        public static extern int emulNfcType2ReadBlock(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "hfReaderTestMode")]
        public static extern int hfReaderTestMode(int h, ushort srcAddr, ushort targetAddr, Byte[] pParam, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);


        #region ISO15693
        [DllImport("HFReader.dll", EntryPoint = "iso15693GetUid")]
        public static extern int iso15693GetUid(int h, ushort srcAddr, ushort targetAddr, Byte mode, ref ISO15693_UIDPARAM pUid, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ReadBlock")]
        public static extern int iso15693ReadBlock(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref ISO15693_BLOCKPARAM pReadBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693WriteBlock")]
        public static extern int iso15693WriteBlock(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref ISO15693_BLOCKPARAM pWriteBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693LockBlock")]
        public static extern int iso15693LockBlock(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, Byte blockAddr, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693WriteAfi")]
        public static extern int iso15693WriteAfi(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, Byte afi, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693LockAfi")]
        public static extern int iso15693LockAfi(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693WriteDsfid")]
        public static extern int iso15693WriteDsfid(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, Byte defid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693LockDsfid")]
        public static extern int iso15693LockDsfid(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ReadTagInfo")]
        public static extern int iso15693ReadTagInfo(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref ISO15693_TAGPARAM pTagInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693SetEas")]
        public static extern int iso15693SetEas(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, Byte cmd, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693Dtu")]
        public static extern int iso15693Dtu(int h, ushort srcAddr, ushort targetAddr, ref ISO15693_DTU pDtu, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ImOp")]
        public static extern int iso15693ImOp(int h, ushort srcAddr, ushort targetAddr, ref ISO15693_IMOP pImOpParams, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ImOpEx")]
        public static extern int iso15693ImOpEx(int h, ushort srcAddr, ushort targetAddr, ref ISO15693_IMOPEX pImOpParams, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ImOpWBlocks")]
        public static extern int iso15693ImOpWBlocks(int h, ushort srcAddr, ushort targetAddr, ref ISO15693_IMOP pImOpParams, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693SetDirOpTimeout")]
        public static extern int iso15693SetDirOpTimeout(int iOut);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ReadDishTags")]
        public static extern int iso15693ReadDishTags(int h, ushort srcAddr, ushort targetAddr, Byte[] addr, Byte num, Byte[] pUid, Byte[] pBlock, Byte waitTime, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsRUidAndBlock")]
        public static extern int iso15693OpTagsRUidAndBlock(int h, ushort srcAddr, ushort targetAddr, Byte[] addr, Byte num, Byte[] pUid, Byte[] pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsWriteBlock")]
        public static extern int iso15693OpTagsWriteBlock(int h, ushort srcAddr, ushort targetAddr, ushort tagRspTimeMin, ushort tagRspTimeMax, Byte tagNum, Byte[] pUid, Byte blockNum, Byte[] pBlockAddr, Byte[] pBlock, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsRUidAndWBlock")]
        public static extern int iso15693OpTagsRUidAndWBlock(int h, ushort srcAddr, ushort targetAddr, ushort tagRspTimeMin, ushort tagRspTimeMax, Byte[] tagNum, Byte[] pUid, Byte blockNum, Byte[] pBlockAddr, Byte[] pBlock, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagRUidAndBlock")]
        public static extern int iso15693OpTagRUidAndBlock(int h, ushort srcAddr, ushort targetAddr, Byte[] addr, Byte num, Byte[] pUid, Byte[] pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagRUidAndWBlock")]
        public static extern int iso15693OpTagRUidAndWBlock(int h, ushort srcAddr, ushort targetAddr, ushort tagRspTimeMin, ushort tagRspTimeMax, Byte[] tagNum, Byte[] pUid, Byte blockNum, Byte[] pBlockAddr, Byte[] pBlock, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsWriteAfi")]
        public static extern int iso15693OpTagsWriteAfi(int h, ushort srcAddr, ushort targetAddr, ushort tagRspTimeMin, ushort tagRspTimeMax, Byte tagNum, Byte[] pUid, Byte afi, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsReadAfi")]
        public static extern int iso15693OpTagsReadAfi(int h, ushort srcAddr, ushort targetAddr, Byte tagNum, Byte[] pUid, Byte[] pAfiValue, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsWriteMem")]
        public static extern int iso15693OpTagsWriteMem(int h, ushort srcAddr, ushort targetAddr, ushort tagRspTimeMin, ushort tagRspTimeMax, Byte tagNum, Byte[] pUid, Byte mode, Byte value, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693OpTagsReadMem")]
        public static extern int iso15693OpTagsReadMem(int h, ushort srcAddr, ushort targetAddr, Byte tagNum, Byte[] pUid, Byte mode, Byte[] pValue, Byte[] pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693EnableGateMode")]
        public static extern int iso15693EnableGateMode(int h, ushort srcAddr, ushort targetAddr, Byte state, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693SetScanAnts")]
        public static extern int iso15693SetScanAnts(int h, ushort srcAddr, ushort targetAddr, Byte ant, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693GetGateAlarmUid")]
        public static extern int iso15693GetGateAlarmUid(int h, ushort srcAddr, ushort targetAddr, ref ISO15693_GATEUIDPARAM pGateTagInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso15693ScanLayerAnts")]
        public static extern int iso15693ScanLayerAnts(int h, ushort srcAddr, ushort targetAddr, int layerNum, ISO15693_IMOP[] pImOpParams, Byte[] pTxFrame, Byte[] pRxFrame);
        #endregion

        #region ISO14443

        [DllImport("HFReader.dll", EntryPoint = "iso14443AGetUID")]
        public static extern int iso14443AGetUID(int h, ushort srcAddr, ushort targetAddr, Byte mode, ref ISO14443A_UIDPARAM pUid, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthReadM1Block")]
        public static extern int iso14443AAuthReadM1Block(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthWriteM1Block")]
        public static extern int iso14443AAuthWriteM1Block(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthReadM1Value")]
        public static extern int iso14443AAuthReadM1Value(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_VALUEPARAM pValue, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthWriteM1Value")]
        public static extern int iso14443AAuthWriteM1Value(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_VALUEPARAM pValue, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthOpM1Value")]
        public static extern int iso14443AAuthOpM1Value(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_VALUEPARAM pValue, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AReadM0Block")]
        public static extern int iso14443AReadM0Block(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AWriteM0Block")]
        public static extern int iso14443AWriteM0Block(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AReadTopazBlock")]
        public static extern int iso14443AReadTopazBlock(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AWriteTopazBlock")]
        public static extern int iso14443AWriteTopazBlock(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_BLOCKPARAM pBlock, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443ARats")]
        public static extern int iso14443ARats(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443APps")]
        public static extern int iso14443APps(int h, ushort srcAddr, ushort targetAddr, Byte index, uint[] pTxRxLen, Byte[] pPPSBuf, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443ASelEsamBr")]
        public static extern int iso14443ASelEsamBr(int h, ushort srcAddr, ushort targetAddr, Byte index, Byte br, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443ACtrlEsam")]
        public static extern int iso14443ACtrlEsam(int h, ushort srcAddr, ushort targetAddr, Byte index, Byte state, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AApdu")]
        public static extern int iso14443AApdu(int h, ushort srcAddr, ushort targetAddr, Byte index, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AHalt")]
        public static extern int iso14443AHalt(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443ADsel")]
        public static extern int iso14443ADsel(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443ADtu")]
        public static extern int iso14443ADtu(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_DTU pDtu, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AReadM0Cnt")]
        public static extern int iso14443AReadM0Cnt(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AReadM0Sig")]
        public static extern int iso14443AReadM0Sig(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthM0")]
        public static extern int iso14443AAuthM0(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_OPPARAM pOpInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443AAuthUltralightC")]
        public static extern int iso14443AAuthUltralightC(int h, ushort srcAddr, ushort targetAddr, Byte[] pKey, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        public delegate void iso14443aCallbackDelegate(ref ISO14443A_IMINFO pImInfo);

        public static iso14443aCallbackDelegate imCallback;

        [DllImport("HFReader.dll", EntryPoint = "iso14443AImOperation")]
        public static extern int iso14443AImOperation(int h, ushort srcAddr, ushort targetAddr, ref ISO14443A_IMPARAM pIm, iso14443aCallbackDelegate imCallback, Byte[] pTxFrame, Byte[] pRxFrame);


        [DllImport("HFReader.dll", EntryPoint = "iso14443BSelect")]
        public static extern int iso14443BSelect(int h, ushort srcAddr, ushort targetAddr, Byte mode, ref ISO14443B_INFO pInfo, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443BGetIDCardUid")]
        public static extern int iso14443BGetIDCardUid(int h, ushort srcAddr, ushort targetAddr, Byte[] pUid, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443BHalt")]
        public static extern int iso14443BHalt(int h, ushort srcAddr, ushort targetAddr, ref HFREADER_OPRESULT pResult, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "iso14443BDtu")]
        public static extern int iso14443BDtu(int h, ushort srcAddr, ushort targetAddr, ref ISO14443B_DTU pDtu, Byte[] pTxFrame, Byte[] pRxFrame);
        #endregion

        #region 其他接口
        [DllImport("HFReader.dll", EntryPoint = "felicaGetUID")]
        public static extern int felicaGetUID(int h, ushort srcAddr, ushort targetAddr, Byte mode, ref FELICA_UIDPARAM pUid, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "felicaDtu")]
        public static extern int felicaDtu(int h, ushort srcAddr, ushort targetAddr, ref FELICA_DTU pDtu, Byte[] pTxFrame, Byte[] pRxFrame);

        [DllImport("HFReader.dll", EntryPoint = "nfcGetTagType")]
        public static extern int nfcGetTagType(int h, ushort srcAddr, ushort targetAddr, Byte[] type, Byte[] uidLen, Byte[] uid, Byte[] info, Byte[] pTxFrame, Byte[] pRxFrame);
        #endregion

        #region boot接口
        [DllImport("HFReader.dll", EntryPoint = "Boot_Reset")]
        public static extern int Boot_Reset(int h, ushort srcAddr, ushort targetAddr);

        [DllImport("HFReader.dll", EntryPoint = "Boot_End")]
        public static extern int Boot_End2(int h, ushort srcAddr, ushort targetAddr);

        [DllImport("HFReader.dll", EntryPoint = "Boot_Erase")]
        public static extern int Boot_Erase(int h, ushort srcAddr, ushort targetAddr, uint addr);

        [DllImport("HFReader.dll", EntryPoint = "Boot_Start")]
        public static extern int Boot_Start(int h, ushort srcAddr, ushort targetAddr);

        [DllImport("HFReader.dll", EntryPoint = "Boot_Download")]
        public static extern int Boot_Download(int h, ushort srcAddr, ushort targetAddr, byte checkMode, uint addr, uint size, Byte[] info);
        #endregion
    }
}