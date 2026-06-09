using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool
{
    internal class IniUtil
    {
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern long GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        private static string strPath = System.AppDomain.CurrentDomain.BaseDirectory + "config.ini";

        public static long writeIniFile(string section, string key, string val)
        {
            return WritePrivateProfileString(section, key, val, strPath);
        }

        public static string readIniFileToString(string section, string key,string defaultValue)
        {
            string strValurs = "";
            StringBuilder stringBud = new StringBuilder(2048);
            long iLen = GetPrivateProfileString(section, key, "", stringBud, 2048, strPath);
            if (iLen > 0)
            {
                strValurs = stringBud.ToString();
                byte[] byteArray = System.Text.Encoding.Default.GetBytes(strValurs);
                strValurs = utf8ToGb2312(byteArray);
                return strValurs;
            }
            return defaultValue;
        }        

        public static int readIniFileToInt(string section, string key, int defaultValue)
        {
            StringBuilder retVal = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", retVal, 255, strPath);
            if(int.TryParse(retVal.ToString(), out int num))
            {
                return num;
            }           
            return defaultValue;
        }

        public static bool readIniFileToBool(string section, string key, bool defaultValue)
        {
            StringBuilder retVal = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", retVal, 255, strPath);
            if (bool.TryParse(retVal.ToString(), out bool result))
            {
                return result;
            }
            return defaultValue;
        }


        /// <summary>
        /// Utf8转换Gb2312
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static string utf8ToGb2312(byte[] buffer)
        {
            //将字节转化成汉字
            string strValus = "";
            int ilen = buffer.Length;
            if (ilen > 0)
            {
                byte[] ttyy = new byte[ilen];
                Array.Copy(buffer, 0, ttyy, 0, ilen);
                strValus = Encoding.Default.GetString(ttyy);
            }
            return strValus;
        }

    }
}
