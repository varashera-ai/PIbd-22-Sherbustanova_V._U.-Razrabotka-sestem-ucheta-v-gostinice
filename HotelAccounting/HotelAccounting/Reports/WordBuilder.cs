using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace HotelAccounting.Reports
{
    internal class WordBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            _filePath = filePath;
            _document = new Document();
            _body = _document.AppendChild(new Body());
        }

        /// <summary>Заголовок жирным шрифтом (размер в пунктах).</summary>
        public WordBuilder AddHeader(string header, int fontSize = 14)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(new SpacingBetweenLines { Before = "240", After = "120" }),
                new Run(
                    new RunProperties(new Bold(), new FontSize { Val = (fontSize * 2).ToString() }),
                    new Text(header)));
            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            var paragraph = new Paragraph(
                new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
            _body.AppendChild(paragraph);
            return this;
        }

        /// <summary>
        /// Таблица с заданными ширинами колонок (в twips) и границами.
        /// Первая строка данных считается заголовком таблицы.
        /// </summary>
        public WordBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (data == null || data.Count == 0) return this;
            if (data.Any(row => row.Length != widths.Length))
                throw new ArgumentException("Количество колонок в данных не совпадает с количеством заданных ширин");

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth { Type = TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 8 },
                    new BottomBorder { Val = BorderValues.Single, Size = 8 },
                    new LeftBorder { Val = BorderValues.Single, Size = 8 },
                    new RightBorder { Val = BorderValues.Single, Size = 8 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 8 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 8 }),
                new TableLayout { Type = TableLayoutValues.Fixed }));

            var grid = new TableGrid();
            foreach (var gridColumn in widths.Select(w => new GridColumn { Width = w.ToString() }))
            {
                grid.AppendChild(gridColumn);
            }
            table.AppendChild(grid);

            // Первая строка - заголовок (жирный, с заливкой), остальные - данные
            table.AppendChild(CreateRow(widths, data.First(), isHeader: true));
            foreach (var rowData in data.Skip(1))
            {
                table.AppendChild(CreateRow(widths, rowData, isHeader: false));
            }

            _body.AppendChild(table);
            _body.AppendChild(new Paragraph()); // отступ после таблицы
            return this;
        }

        public void Build()
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
        }

        private static TableRow CreateRow(int[] widths, string[] values, bool isHeader)
        {
            var row = new TableRow();
            foreach (var cell in values.Select((value, i) => CreateCell(widths[i], value, isHeader)))
            {
                row.AppendChild(cell);
            }
            return row;
        }

        private static TableCell CreateCell(int width, string? text, bool isHeader)
        {
            var cellProperties = new TableCellProperties(
                new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() });
            if (isHeader)
            {
                cellProperties.AppendChild(new Shading { Val = ShadingPatternValues.Clear, Fill = "D9D9D9" });
            }

            var runProperties = new RunProperties();
            if (isHeader) runProperties.AppendChild(new Bold());

            var run = new Run(runProperties,
                new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
            return new TableCell(cellProperties, new Paragraph(run));
        }
    }
}