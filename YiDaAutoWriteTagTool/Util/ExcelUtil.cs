using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ntag424DNAWriteTool.Util
{
    static class ExcelUtil
    {
       
        private static string _excelPath = "";
        public static void SetExcelPath(string path)
        {
            _excelPath = path;
        }
      
        public static string ReadXlsx(int row,int column)
        {
            using (var workbook = new XLWorkbook(_excelPath))
            {
                var worksheet = workbook.Worksheet(1); // 获取第一个工作表
                var range = worksheet.RangeUsed();     // 获取实际使用区域
                return range.Row(row).Cell(column).Value.GetText();     
                
            }
        }

        public static KeyValuePair<string,string> ReadXlsx(int keyRow, int keyColumn,int valueRow,int valueColumn)
        {
            using (var workbook = new XLWorkbook(_excelPath))
            {
                var worksheet = workbook.Worksheet(1); // 获取第一个工作表
                var range = worksheet.RangeUsed();     // 获取实际使用区域
                string keyStr = range.Row(keyRow).Cell(keyColumn).Value.GetText();
                string valueStr=range.Row(valueRow).Cell(valueColumn).Value.GetText();
                return new KeyValuePair<string,string>(keyStr, valueStr);
            }
        }

        //public static List<RowData> ReadNdefFromXlsx(int startRow,int keyCell,int valueCell,out int num)
        //{
        //    num = 0;
        //    using (var workbook = new XLWorkbook(_excelPath))
        //    {
        //        var worksheet = workbook.Worksheet(1); // 获取第一个工作表
        //        var range = worksheet.RangeUsed();     // 获取实际使用区域
        //        List<RowData> ndefList = new List<RowData>();
        //        foreach (var row in range.Rows())
        //        {                   
        //            if (row.RowNumber() < startRow)
        //            {
        //                continue;
        //            }
        //            string uniCode = row.Cell(keyCell).Value.GetText();
        //            string url = row.Cell(valueCell).Value.GetText();                   
        //            string uid = row.Cell(valueCell+1).GetFormattedString();
        //            if (!string.IsNullOrEmpty(uid))
        //            {
        //                num++;
        //            }
        //            string address = row.Cell(valueCell+1).Address.ToString();
        //            ndefList.Add(new RowData(uniCode,url,address,uid));
        //        }
        //        return ndefList;
        //    }
        //}


        public static void WriteXlsx(int row, int column,string value)
        {
            using (var workbook = new XLWorkbook(_excelPath))
            {
                var worksheet = workbook.Worksheet(1); // 第一个工作表

                // 设置单元格的值
                worksheet.Cell(row, column).Value = value;
     
                // 保存到原文件（可另存为其他文件避免覆盖）
                workbook.SaveAs(_excelPath);

                Console.WriteLine($"已将第{row}行第{column}列的单元格更新为：{value}");
            }
        }

        public static void UpdateCellByKeyword(string address,string data)
        {
            using (var workbook = new XLWorkbook(_excelPath))
            {
                var worksheet = workbook.Worksheet(1); // 第一个工作表

                // 设置单元格的值
                var cell = worksheet.Cell(address);
                cell.Value = data;
                //cell.DataType = XLDataType.Text;
                // 保存到原文件（可另存为其他文件避免覆盖）
                workbook.SaveAs(_excelPath);
                
            }
        }

    }
}
