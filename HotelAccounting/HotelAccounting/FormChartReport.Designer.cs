namespace HotelAccounting
{
    partial class FormChartReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            buttonBuild = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(20, 20);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(88, 15);
            labelDate.TabIndex = 0;
            labelDate.Text = "Дата отчета";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(20, 45);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(240, 23);
            dateTimePickerDate.TabIndex = 1;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(20, 95);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(115, 30);
            buttonBuild.TabIndex = 2;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(145, 95);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(115, 30);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormChartReport
            // 
            AcceptButton = buttonBuild;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(280, 145);
            Controls.Add(buttonCancel);
            Controls.Add(buttonBuild);
            Controls.Add(dateTimePickerDate);
            Controls.Add(labelDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Button buttonBuild;
        private Button buttonCancel;
    }
}