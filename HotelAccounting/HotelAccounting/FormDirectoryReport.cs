using HotelAccounting.Reports;
using Unity;
using System;
using System.Windows.Forms;

namespace HotelAccounting
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxGuests.Checked && !checkBoxCategories.Checked)
                    throw new Exception("Выберите хотя бы один справочник");

                var sfd = new SaveFileDialog { Filter = "Word Files|*.docx" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<DirectoryReport>();
                if (report.CreateDoc(sfd.FileName, checkBoxGuests.Checked, checkBoxCategories.Checked))
                    MessageBox.Show("Отчет сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Ошибка. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}