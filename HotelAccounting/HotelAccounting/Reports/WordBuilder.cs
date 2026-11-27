using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections.Generic;
using System.Linq;
using System.IO;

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

        public WordBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());

            run.AppendChild(new RunProperties(new Bold()));
            run.AppendChild(new Text(header));
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text));
            return this;
        }

        public WordBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (data == null || data.Count == 0) return this;

            var table = new Table();

            var tableProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 12 },
                    new BottomBorder { Val = BorderValues.Single, Size = 12 },
                    new LeftBorder { Val = BorderValues.Single, Size = 12 },
                    new RightBorder { Val = BorderValues.Single, Size = 12 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 12 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 12 }
                )
            );
            table.AppendChild(tableProps);

            foreach (var rowData in data)
            {
                var row = new TableRow();
                for (int i = 0; i < rowData.Length; i++)
                {
                    var cell = new TableCell();
                    var cellProps = new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[i].ToString() });
                    cell.AppendChild(cellProps);

                    var paragraph = new Paragraph(new Run(new Text(rowData[i] ?? "")));
                    cell.AppendChild(paragraph);
                    row.AppendChild(cell);
                }
                table.AppendChild(row);
            }

            _body.AppendChild(table);
            return this;
        }

        public void Build()
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
        }
    }
}
