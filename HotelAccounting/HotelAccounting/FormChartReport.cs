using HotelAccounting.Reports;
using Unity;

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
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Документ PDF (*.pdf)|*.pdf",
                    DefaultExt = "pdf",
                    FileName = "Загрузка номеров"
                };
                if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<ChartReport>();
                if (report.CreateChart(saveFileDialog.FileName, dateTimePickerDate.Value.Date))
                {
                    MessageBox.Show("Отчет сформирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("На выбранную дату нет занятых номеров или произошла ошибка. Подробности в логах.",
                        "Отчет не сформирован", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при формировании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}