using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YiDaAutoWriteTagTool
{
    static class LogUtil
    {
        public static bool CreateLogFileIfNotExist(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory); // 自动创建路径
            }

            if (!File.Exists(filePath))
            {
                // 创建空文件
                using (File.Create(filePath))
                {
                    return true;
                }
            }
            return false;
        }

        public static void WriteWorkLog(string path,string msg)
        {
            using (StreamWriter writer = new StreamWriter(path, true, System.Text.Encoding.GetEncoding("UTF-8")))
            {
                writer.WriteLine(msg);
            }
        }
    }
}
