using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace YiDaAutoWriteTagTool
{
    static class TranfUtil
    {
        public static string HexToString(byte[] hexFrame, int start, int len)
        {
            string str = "";
            int i = 0;
            for (i = 0; i < len; i++)
            {
                str += hexFrame[start + i].ToString("X").PadLeft(2, '0');
            }

            return str;
        }

        public static string HexToString(byte[] hexFrame)
        {
            string str = "";
            int i = 0;
            for (i = 0; i < hexFrame.Length; i++)
            {
                str += hexFrame[i].ToString("X").PadLeft(2, '0');
            }

            return str;
        }



        /// <summary>
        /// 16进制字符串转成byte[]
        /// </summary>
        /// <param name="hexString">0004000100020003</param>
        /// <returns></returns>
        public static byte[] strToHexByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        public static bool checkHexString(string info)
        {
            if (info.Length % 2 != 0)
            {
                return false;
            }
            bool result = Regex.IsMatch(info, @"^[0-9A-Fa-f]");
            return result;
        }

        /// <summary>
        /// 文本转ascii
        /// </summary>
        /// <param name="codeStr"></param>
        /// <returns></returns>
        public static string asciiChange(string codeStr)
        {
            string asciiStr = "";
            if (codeStr != null)
            {
                byte[] data = System.Text.Encoding.ASCII.GetBytes(codeStr);
                for (int i = 0; i < data.Length; i++)
                {
                    int asciiCode = (int)data[i];
                    asciiStr += Convert.ToString(asciiCode, 16);
                }
            }
            return asciiStr;
        }

        public static string byteToAscii(byte[] code)
        {
            return Encoding.ASCII.GetString(code);
        }

        public static byte[] asciiToByte(string code)
        {
            return System.Text.Encoding.ASCII.GetBytes(code);
        }

        public static string getCurrentTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static bool areArraysEqual(byte[] array1, byte[] array2)
        {
            if (array1 == null || array2 == null)
                return false;
            if (array1.Length != array2.Length)
                return false;
            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] != array2[i])
                    return false;
            }
            return true;
        }

        public static bool areArraysEqual(byte[] array1, byte[] array2,int len)
        {
            bool result = false;
            for (int i = 0; i < len; i++)
            {
                if (array1[i].Equals(array2[i]) == false)
                {
                    return result;
                }
            }
            return true;
        }

        public static byte[] SubArray(byte[] sourceArray,int startIndex,int length)
        {
            byte[] result = new byte[length];
            Array.Copy(sourceArray, startIndex, result, 0, length);
            return result;
        }

        /// <summary>
        /// 大端模式 int转byte数组
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] IntToBytesBigEndian(int value)
        {
            byte[] bytes = new byte[3];
          //  bytes[0] = (byte)((value >> 24) & 0xFF);  // 取最高位
            bytes[0] = (byte)((value >> 16) & 0xFF);
            bytes[1] = (byte)((value >> 8) & 0xFF);
            bytes[2] = (byte)(value & 0xFF);          // 取最低位
            return bytes;
        }
        /// <summary>
        /// 小端模式 int转byte数组
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] IntToBytesLittleEndian(int value)
        {
            byte[] bytes = new byte[3];
           // bytes[3] = (byte)((value >> 24) & 0xFF);  // 最高位放在数组末尾
            bytes[2] = (byte)((value >> 16) & 0xFF);
            bytes[1] = (byte)((value >> 8) & 0xFF);
            bytes[0] = (byte)(value & 0xFF);          // 最低位放在数组开头
            return bytes;
        }
    }
}
