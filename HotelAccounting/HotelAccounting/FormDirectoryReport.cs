using HotelAccounting.Reports;
using Unity;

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
                if (!checkBoxGuests.Checked && !checkBoxCategories.Checked
                    && !checkBoxRooms.Checked && !checkBoxServices.Checked)
                {
                    throw new Exception("Выберите хотя бы один справочник");
                }

                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Документ Word (*.docx)|*.docx",
                    DefaultExt = "docx",
                    FileName = "Справочники"
                };
                if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

                var report = _container.Resolve<DirectoryReport>();
                if (report.CreateDoc(saveFileDialog.FileName, checkBoxGuests.Checked, checkBoxCategories.Checked,
                        checkBoxRooms.Checked, checkBoxServices.Checked))
                {
                    MessageBox.Show("Отчет сформирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось сформировать отчет. Подробности в логах.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при формировании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}