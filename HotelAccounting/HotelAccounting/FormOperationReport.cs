using HotelAccounting.Reports;
using Unity;
using System;
using System.Windows.Forms;

namespace HotelAccounting
{
    public partial class FormOperationReport : Form
    {
        private readonly IUnityContainer _container;

        public FormOperationReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (dateTimePickerStart.Value >= dateTimePickerEnd.Value)
                    throw new Exception("Дата начала должна быть раньше даты окончания");

                var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<OperationReport>();
                if (report.CreateReport(sfd.FileName, dateTimePickerStart.Value, dateTimePickerEnd.Value))
                    MessageBox.Show("Отчет сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Ошибка. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}