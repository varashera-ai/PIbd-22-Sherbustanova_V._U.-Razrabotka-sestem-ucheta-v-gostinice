using HotelAccounting.Reports;
using HotelAccounting.Repositories.Interfaces;
using Unity;

namespace HotelAccounting
{
    public partial class FormOperationReport : Form
    {
        private readonly IUnityContainer _container;

        public FormOperationReport(IUnityContainer container, IGuestRepository guestRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            ArgumentNullException.ThrowIfNull(guestRepository);

            // По умолчанию - текущий месяц
            var today = DateTime.Today;
            dateTimePickerStart.Value = new DateTime(today.Year, today.Month, 1);
            dateTimePickerEnd.Value = today;

            // Первый пункт списка - «Все гости» (Id = 0 означает отсутствие фильтра)
            comboBoxGuest.DataSource = guestRepository.ReadGuests()
                .Select(g => new KeyValuePair<int, string>(g.Id, g.FullName))
                .Prepend(new KeyValuePair<int, string>(0, "Все гости"))
                .ToList();
            comboBoxGuest.DisplayMember = "Value";
            comboBoxGuest.ValueMember = "Key";
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                // Сравниваем только даты, чтобы можно было выбрать один день
                if (dateTimePickerStart.Value.Date > dateTimePickerEnd.Value.Date)
                    throw new Exception("Дата начала не может быть позже даты окончания");

                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Книга Excel (*.xlsx)|*.xlsx",
                    DefaultExt = "xlsx",
                    FileName = "Операции"
                };
                if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

                int? guestId = comboBoxGuest.SelectedValue is int id && id != 0 ? id : null;

                var report = _container.Resolve<OperationReport>();
                if (report.CreateReport(saveFileDialog.FileName, dateTimePickerStart.Value.Date,
                        dateTimePickerEnd.Value.Date, guestId))
                {
                    MessageBox.Show("Отчет сформирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Нет операций за выбранный период или произошла ошибка. Подробности в логах.",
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