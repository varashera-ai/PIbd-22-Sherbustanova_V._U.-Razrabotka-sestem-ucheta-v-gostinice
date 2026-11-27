namespace HotelAccounting
{
    partial class FormDirectoryReport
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
            checkBoxGuests = new CheckBox();
            checkBoxCategories = new CheckBox();
            checkBoxRooms = new CheckBox();
            checkBoxServices = new CheckBox();
            buttonBuild = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // checkBoxGuests
            // 
            checkBoxGuests.AutoSize = true;
            checkBoxGuests.Location = new Point(25, 20);
            checkBoxGuests.Name = "checkBoxGuests";
            checkBoxGuests.Size = new Size(53, 19);
            checkBoxGuests.TabIndex = 0;
            checkBoxGuests.Text = "Гости";
            checkBoxGuests.UseVisualStyleBackColor = true;
            // 
            // checkBoxCategories
            // 
            checkBoxCategories.AutoSize = true;
            checkBoxCategories.Location = new Point(25, 50);
            checkBoxCategories.Name = "checkBoxCategories";
            checkBoxCategories.Size = new Size(131, 19);
            checkBoxCategories.TabIndex = 1;
            checkBoxCategories.Text = "Категории номеров";
            checkBoxCategories.UseVisualStyleBackColor = true;
            // 
            // checkBoxRooms
            // 
            checkBoxRooms.AutoSize = true;
            checkBoxRooms.Location = new Point(25, 80);
            checkBoxRooms.Name = "checkBoxRooms";
            checkBoxRooms.Size = new Size(68, 19);
            checkBoxRooms.TabIndex = 2;
            checkBoxRooms.Text = "Номера";
            checkBoxRooms.UseVisualStyleBackColor = true;
            // 
            // checkBoxServices
            // 
            checkBoxServices.AutoSize = true;
            checkBoxServices.Location = new Point(25, 110);
            checkBoxServices.Name = "checkBoxServices";
            checkBoxServices.Size = new Size(64, 19);
            checkBoxServices.TabIndex = 3;
            checkBoxServices.Text = "Услуги";
            checkBoxServices.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(25, 160);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(115, 30);
            buttonBuild.TabIndex = 4;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(150, 160);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(105, 30);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormDirectoryReport
            // 
            AcceptButton = buttonBuild;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(280, 210);
            Controls.Add(buttonCancel);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxServices);
            Controls.Add(checkBoxRooms);
            Controls.Add(checkBoxCategories);
            Controls.Add(checkBoxGuests);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDirectoryReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxGuests;
        private CheckBox checkBoxCategories;
        private CheckBox checkBoxRooms;
        private CheckBox checkBoxServices;
        private Button buttonBuild;
        private Button buttonCancel;
    }
}