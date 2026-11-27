namespace HotelAccounting
{
    partial class FormChartReport
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.Button buttonBuild;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 30);
            this.label1.Text = "Дата:";

            this.dateTimePickerDate.Location = new System.Drawing.Point(30, 50);
            this.dateTimePickerDate.Size = new System.Drawing.Size(200, 23);
            this.dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.buttonBuild.Location = new System.Drawing.Point(30, 100);
            this.buttonBuild.Size = new System.Drawing.Size(220, 30);
            this.buttonBuild.Text = "Сформировать";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.buttonBuild_Click);

            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.dateTimePickerDate);
            this.Controls.Add(this.label1);
            this.Text = "Диаграмма (PDF)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}