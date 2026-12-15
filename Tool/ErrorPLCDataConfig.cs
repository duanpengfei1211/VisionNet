using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision.Tool
{
    /// <summary>
    ///机台报警数据配置类
    /// </summary>

    class ErrorPLCDataConfig
    {

        private string ExcelPath = Path.Combine(Application.StartupPath, "BaseConfig", "ErrorData.xlsx");
        //private string TxtPath = Path.Combine(Application.StartupPath, "BaseConfig", "Error.txt");
        //单例对象
        public static ErrorPLCDataConfig thisConfig;

        /// <summary>
        /// 单例模式
        /// </summary>
        public static ErrorPLCDataConfig GetInstance()
        {
            if (thisConfig == null)
            {
                thisConfig = new ErrorPLCDataConfig();
            }
            return thisConfig;
        }
        private ErrorPLCDataConfig()
        {
        }

        /// <summary>
        /// 从 Excel 加载报警配置
        /// Excel 格式：第1列=地址，第2列=报警名称，第1行为表头
        /// </summary>
        public void LoadFromExcel()
        {
            if (!File.Exists(ExcelPath))
                throw new FileNotFoundException("报警配置文件不存在", ExcelPath);

            _map.Clear();

            using (var doc = SpreadsheetDocument.Open(ExcelPath, false))
            {
                var workbook = doc.WorkbookPart;
                var sheet = workbook.Workbook.Sheets.Elements<Sheet>().FirstOrDefault();
                if (sheet == null) return;

                var worksheet = (WorksheetPart)workbook.GetPartById(sheet.Id);
                var rows = worksheet.Worksheet.Descendants<Row>();

                bool isHeader = true;

                foreach (var row in rows)
                {
                    if (isHeader) { isHeader = false; continue; } // 跳过表头

                    var cells = row.Elements<Cell>().ToList();
                    if (cells.Count < 2) continue;

                    string address = GetCellValue(workbook, cells[0]);
                    string name = GetCellValue(workbook, cells[1]);

                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        _map.TryAdd(address.Trim(), name?.Trim() ?? "未定义报警");
                    }
                }
            }
        }

        //public void LoadFromTxt()
        //{
        //    string[] data = File.ReadAllLines(TxtPath).Where(item => !string.IsNullOrWhiteSpace(item)).ToArray();
        //    _mapText.Clear();
        //    foreach (var line in data)
        //    {
        //        string[] lineData = line.Split(',');
        //        _mapText.TryAdd(lineData[0].Trim(), lineData[1].Trim());
        //    }
        //}

        /// <summary>
        /// 获取单元格真实值（支持共享字符串）
        /// </summary>
        private string GetCellValue(WorkbookPart workbook, Cell cell)
        {

            if (cell == null || cell.CellValue == null)
                return string.Empty;

            string value = cell.CellValue.InnerText;
            if (cell.DataType != null &&
                cell.DataType.Value == CellValues.SharedString)
            {
                var sharedStrings = workbook.SharedStringTablePart;
                if (sharedStrings != null)
                {
                    int index = int.Parse(value);
                    return sharedStrings.SharedStringTable
                        .Elements<SharedStringItem>()
                        .ElementAt(index).Text.InnerText;
                }
            }

            return value;
        }

        /// <summary>
        /// 获取报警描述
        /// </summary>
        public string Get(string address)
        {
            return _map.TryGetValue(address, out var name)
                ? name
                : $"未知报警({address})";
        }
        //异常配置Map
        public readonly ConcurrentDictionary<string, string> _map = new ConcurrentDictionary<string, string>();
        public readonly ConcurrentDictionary<string, string> _mapText = new ConcurrentDictionary<string, string>();


    }
}
