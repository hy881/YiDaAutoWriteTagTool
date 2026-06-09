using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool
{
    static class CsvUtil
    {
        /// <summary>
        /// 创建文件并自动创建路径（存在时不覆盖）
        /// </summary>
        public static bool CreateFileIfNotExist(string filePath)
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

        /// <summary>
        /// 读取CSV为字符串列表
        /// </summary>
        public static List<string[]> ReadCsv(string filePath,bool hasHeader)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }
            List<string[]> csv_dataList = new List<string[]>();
            using (StreamReader reader = new StreamReader(filePath, System.Text.Encoding.GetEncoding("UTF-8")))
            {
                string line;
                if (hasHeader)
                {
                    string header =  reader.ReadLine();//去掉第一行标题
                }
                while ((line = reader.ReadLine()) != null)
                {
                    if (line != "")
                    {
                        // 将每行的内容按逗号分隔并保存到列表中
                        string[] values = line.Split(',');
                        csv_dataList.Add(values);
                    }

                }
            }
            return csv_dataList;
        }

        public static void WriteCsv(string filePath,string[] data)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true, System.Text.Encoding.GetEncoding("UTF-8")))
            {
                // 将数组中的元素用逗号分隔写入文件
                 writer.WriteLine(string.Join(",", data));
            }
        }

        public static void WriteAllCsv(string filePath,List<string> data)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.GetEncoding("UTF-8")))
            {
                // 将数组中的元素用逗号分隔写入文件
                for (int i = 0; i < data.Count; i++)
                {
                    writer.WriteLine(data[i]);
                }
            }
        }

        public static void WriteCsvHeader(string filePath, string[] header)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true, System.Text.Encoding.GetEncoding("UTF-8")))
            {
                // 将数组中的元素用逗号分隔写入文件
                writer.WriteLine(string.Join(",", header));
            }
        }
    }
}
