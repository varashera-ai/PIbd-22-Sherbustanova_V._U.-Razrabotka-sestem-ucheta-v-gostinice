namespace HotelAccounting
{
    partial class FormOperationReport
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
            labelStart = new Label();
            dateTimePickerStart = new DateTimePicker();
            labelEnd = new Label();
            dateTimePickerEnd = new DateTimePicker();
            labelGuest = new Label();
            comboBoxGuest = new ComboBox();
            buttonBuild = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(20, 20);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(77, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Дата начала";
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Format = DateTimePickerFormat.Short;
            dateTimePickerStart.Location = new Point(20, 40);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(240, 23);
            dateTimePickerStart.TabIndex = 1;
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(20, 75);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(88, 15);
            labelEnd.TabIndex = 2;
            labelEnd.Text = "Дата окончания";
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Format = DateTimePickerFormat.Short;
            dateTimePickerEnd.Location = new Point(20, 95);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(240, 23);
            dateTimePickerEnd.TabIndex = 3;
            // 
            // labelGuest
            // 
            labelGuest.AutoSize = true;
            labelGuest.Location = new Point(20, 130);
            labelGuest.Name = "labelGuest";
            labelGuest.Size = new Size(37, 15);
            labelGuest.TabIndex = 4;
            labelGuest.Text = "Гость";
            // 
            // comboBoxGuest
            // 
            comboBoxGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGuest.FormattingEnabled = true;
            comboBoxGuest.Location = new Point(20, 150);
            comboBoxGuest.Name = "comboBoxGuest";
            comboBoxGuest.Size = new Size(240, 23);
            comboBoxGuest.TabIndex = 5;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(20, 200);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(115, 30);
            buttonBuild.TabIndex = 6;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(145, 200);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(115, 30);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormOperationReport
            // 
            AcceptButton = buttonBuild;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(280, 250);
            Controls.Add(buttonCancel);
            Controls.Add(buttonBuild);
            Controls.Add(comboBoxGuest);
            Controls.Add(labelGuest);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(labelEnd);
            Controls.Add(dateTimePickerStart);
            Controls.Add(labelStart);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormOperationReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по операциям (Excel)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStart;
        private DateTimePicker dateTimePickerStart;
        private Label labelEnd;
        private DateTimePicker dateTimePickerEnd;
        private Label labelGuest;
        private ComboBox comboBoxGuest;
        private Button buttonBuild;
        private Button buttonCancel;
    }
}