using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace HotelAccounting.Reports
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        public PdfBuilder(string filePath)
        {
            _filePath = filePath;
            _document = new Document();
        }

        public PdfBuilder AddHeader(string header)
        {
            var section = _document.AddSection();
            var paragraph = section.AddParagraph(header);
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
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
            chart.XAxis.MajorTickMark = TickMarkType.Outside;
            chart.YAxis.MajorTickMark = TickMarkType.Outside;
            //chart.YAxis.HasMajorGridLines = true;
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