using System;
using System.Windows.Forms;
using Unity;

namespace HotelAccounting
{
    public partial class MainForm : Form
    {
        private readonly IUnityContainer _container;

        public MainForm(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));

            var reportsMenu = this.menuStripMain.Items["отчетыToolStripMenuItem"] as ToolStripMenuItem;
            if (reportsMenu != null)
            {
                var directoryReportItem = new ToolStripMenuItem("Выгрузка справочников");
                directoryReportItem.Click += (sender, e) =>
                {
                    try
                    {
                        _container.Resolve<FormDirectoryReport>().ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                reportsMenu.DropDownItems.Add(directoryReportItem);

                var operationReportItem = new ToolStripMenuItem("Отчет по операциям (Excel)");
                operationReportItem.Click += (s, e) => _container.Resolve<FormOperationReport>().ShowDialog();
                reportsMenu.DropDownItems.Add(operationReportItem);

                var chartReportItem = new ToolStripMenuItem("Диаграмма (PDF)");
                chartReportItem.Click += (s, e) => _container.Resolve<FormChartReport>().ShowDialog();
                reportsMenu.DropDownItems.Add(chartReportItem);
            }
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void категорииНомеровToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormRoomCategories>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void номераToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormRooms>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void гостиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormGuests>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void услугиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormServices>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void бронированияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormBookings>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void заселенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try { _container.Resolve<FormStays>().ShowDialog(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка при открытии", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}