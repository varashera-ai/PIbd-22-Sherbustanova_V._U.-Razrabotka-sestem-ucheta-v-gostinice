using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;

namespace HotelAccounting.Reports
{
    internal class ExcelBuilder
    {
        // Индексы форматов ячеек из CreateStylesheet()
        private const uint StyleDefault = 0;
        private const uint StyleTitle = 1;
        private const uint StyleTableHeader = 2;
        private const uint StyleTableCell = 3;
        private const uint StyleTotal = 4;
        private const uint StyleCellInteger = 5;
        private const uint StyleCellDecimal = 6;
        private const uint StyleTotalInteger = 7;
        private const uint StyleTotalDecimal = 8;

        private readonly string _filePath;
        private readonly SheetData _sheetData = new SheetData();
        private readonly Dictionary<int, int> _columnLengths = new();
        private HashSet<int> _numericColumns = new();
        private uint _rowIndex = 1;
        private int _tableColumnCount;

        public ExcelBuilder(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>Заголовок отчета (жирный, крупный шрифт).</summary>
        public ExcelBuilder AddHeader(string header, int colCount)
        {
            var values = Enumerable.Range(0, Math.Max(1, colCount))
                .Select(i => i == 0 ? header : string.Empty)
                .ToArray();
            AppendRow(values, StyleTitle, trackWidth: false);
            return this;
        }

        /// <summary>Обычная строка текста.</summary>
        public ExcelBuilder AddText(string text)
        {
            AppendRow(new[] { text }, StyleDefault, trackWidth: false);
            return this;
        }

        public ExcelBuilder AddEmptyRow()
        {
            _rowIndex++;
            return this;
        }

        /// <summary>
        /// Таблица: первая строка - заголовок колонок, остальные - данные.
        /// numericColumns - номера колонок (с нуля), значения которых записываются как числа.
        /// </summary>
        public ExcelBuilder AddTable(List<string[]> data, int[]? numericColumns = null)
        {
            if (data == null || data.Count == 0)
                throw new ArgumentException("Нет данных для таблицы", nameof(data));

            _tableColumnCount = data.First().Length;
            if (data.Any(row => row.Length != _tableColumnCount))
                throw new ArgumentException("Количество колонок в строках таблицы не совпадает");

            _numericColumns = numericColumns?.ToHashSet() ?? new HashSet<int>();
            if (_numericColumns.Any(i => i < 0 || i >= _tableColumnCount))
                throw new ArgumentException("Номер числовой колонки выходит за границы таблицы", nameof(numericColumns));

            AppendRow(data.First(), StyleTableHeader, trackWidth: true);
            foreach (var row in data.Skip(1))
            {
                AppendRow(row, StyleTableCell, trackWidth: true, useNumericColumns: true);
            }
            return this;
        }

        /// <summary>Строка «Итого» (жирный шрифт, границы).</summary>
        public ExcelBuilder AddTotalRow(string[] values)
        {
            if (values.Length != _tableColumnCount)
                throw new ArgumentException("Количество колонок в строке итогов не совпадает с таблицей");

            AppendRow(values, StyleTotal, trackWidth: true, isTotal: true, useNumericColumns: true);
            return this;
        }

        public void Build()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            if (_columnLengths.Count > 0)
            {
                var columns = new Columns();
                foreach (var pair in _columnLengths.OrderBy(x => x.Key))
                {
                    columns.AppendChild(new Column
                    {
                        Min = (uint)pair.Key + 1,
                        Max = (uint)pair.Key + 1,
                        Width = (double)Math.Min(60, pair.Value + 4),
                        CustomWidth = true
                    });
                }
                worksheetPart.Worksheet = new Worksheet(columns, _sheetData);
            }
            else
            {
                worksheetPart.Worksheet = new Worksheet(_sheetData);
            }

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });
        }

        private void AppendRow(string[] values, uint style, bool trackWidth,
            bool isTotal = false, bool useNumericColumns = false)
        {
            var row = new Row { RowIndex = _rowIndex };
            for (int i = 0; i < values.Length; i++)
            {
                var text = values[i] ?? string.Empty;
                var isNumeric = useNumericColumns && _numericColumns.Contains(i);
                row.AppendChild(CreateCell(i, text, style, isNumeric, isTotal));

                if (trackWidth)
                {
                    _columnLengths[i] = Math.Max(_columnLengths.GetValueOrDefault(i), text.Length);
                }
            }
            _sheetData.AppendChild(row);
            _rowIndex++;
        }

        private Cell CreateCell(int columnIndex, string text, uint textStyle, bool isNumeric, bool isTotal)
        {
            var reference = GetColumnName(columnIndex + 1) + _rowIndex;

            // Числа пишем как настоящие числа (можно суммировать, выравниваются вправо)
            if (isNumeric && decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var number))
            {
                var hasFraction = text.Contains(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                var numberStyle = isTotal
                    ? (hasFraction ? StyleTotalDecimal : StyleTotalInteger)
                    : (hasFraction ? StyleCellDecimal : StyleCellInteger);

                return new Cell
                {
                    CellReference = reference,
                    DataType = CellValues.Number,
                    StyleIndex = numberStyle,
                    CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture))
                };
            }

            return new Cell
            {
                CellReference = reference,
                DataType = CellValues.InlineString,
                StyleIndex = textStyle,
                InlineString = new InlineString(new Text(text))
            };
        }

        private static Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Arial" }));

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));

            var borders = new Borders(
                new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
                new Border(
                    new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()));

            var cellFormats = new CellFormats(
                // 0 - обычный
                new CellFormat(),
                // 1 - заголовок отчета
                new CellFormat { FontId = 2U, ApplyFont = true },
                // 2 - заголовок колонок таблицы: жирный, по центру, границы
                new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true })
                { FontId = 1U, BorderId = 1U, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
                // 3 - текстовая ячейка таблицы: границы, по левому краю
                new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center })
                { FontId = 0U, BorderId = 1U, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
                // 4 - текстовая ячейка строки «Итого»: жирный, границы
                new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center })
                { FontId = 1U, BorderId = 1U, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
                // 5 - целое число (формат 0), по правому краю
                CreateNumberFormat(numberFormatId: 1U, fontId: 0U),
                // 6 - число с копейками (формат 0.00), по правому краю
                CreateNumberFormat(numberFormatId: 2U, fontId: 0U),
                // 7 - целое число в строке «Итого», жирное
                CreateNumberFormat(numberFormatId: 1U, fontId: 1U),
                // 8 - число с копейками в строке «Итого», жирное
                CreateNumberFormat(numberFormatId: 2U, fontId: 1U));

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        private static CellFormat CreateNumberFormat(uint numberFormatId, uint fontId)
        {
            return new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center })
            {
                NumberFormatId = numberFormatId,
                FontId = fontId,
                BorderId = 1U,
                ApplyNumberFormat = true,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
        }

        private static string GetColumnName(int index)
        {
            int dividend = index;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
    }
}