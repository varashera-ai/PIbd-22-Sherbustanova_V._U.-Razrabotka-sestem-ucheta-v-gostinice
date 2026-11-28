using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace HotelAccounting.Reports
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        static PdfBuilder()
        {
            
            if (GlobalFontSettings.FontResolver == null)
            {
                GlobalFontSettings.FontResolver = new ArialFontResolver();
            }
        }

        public PdfBuilder(string filePath)
        {
            _filePath = filePath;
            _document = new Document();
            _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
            _document.AddSection();
        }

        public PdfBuilder AddHeader(string header)
        {
            var paragraph = _document.LastSection.AddParagraph(header);
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var paragraph = _document.LastSection.AddParagraph(text);
            paragraph.Format.Font.Size = 12;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.3);
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0) return this;

            var chart = new Chart(ChartType.Pie2D);
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(data.Select(x => x.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);
            chart.TopArea.AddParagraph(title);
            chart.PlotArea.LineFormat.Width = 1;
            chart.PlotArea.LineFormat.Visible = true;
            chart.TopArea.AddLegend();

            _document.LastSection.Add(chart);
            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer(true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }
    }
}