using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using System.Linq;

namespace HotelAccounting.Reports
{
    internal class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly SheetData _sheetData = new SheetData();
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath)
        {
            _filePath = filePath;
        }

        public ExcelBuilder AddHeader(string header, int colCount)
        {
            var row = new Row { RowIndex = _rowIndex };
            for (int i = 1; i <= colCount; i++)
            {
                var cell = new Cell
                {
                    CellReference = GetColumnName(i) + _rowIndex,
                    DataType = CellValues.String,
                    CellValue = new CellValue(i == 1 ? header : "")
                };
                row.AppendChild(cell);
            }
            _sheetData.AppendChild(row);
            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddTable(List<string[]> data)
        {
            foreach (var rowData in data)
            {
                var row = new Row { RowIndex = _rowIndex };
                for (int i = 0; i < rowData.Length; i++)
                {
                    var cell = new Cell
                    {
                        CellReference = GetColumnName(i + 1) + _rowIndex,
                        DataType = CellValues.String,
                        CellValue = new CellValue(rowData[i] ?? "")
                    };
                    row.AppendChild(cell);
                }
                _sheetData.AppendChild(row);
                _rowIndex++;
            }
            return this;
        }

        public void Build()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet(_sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            };
            sheets.Append(sheet);
        }

        private static string GetColumnName(int index)
        {
            int dividend = index;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = System.Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
    }
}