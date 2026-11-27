using HotelAccounting.Reports;
using Unity;
using System;
using System.Windows.Forms;

namespace HotelAccounting
{
    public partial class FormChartReport : Form
    {
        private readonly IUnityContainer _container;

        public FormChartReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                var sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<ChartReport>();
                if (report.CreateChart(sfd.FileName, dateTimePickerDate.Value))
                    MessageBox.Show("Отчет сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Ошибка. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}