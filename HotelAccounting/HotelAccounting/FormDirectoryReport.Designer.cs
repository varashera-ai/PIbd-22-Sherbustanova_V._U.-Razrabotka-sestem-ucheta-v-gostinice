namespace HotelAccounting
{
    partial class FormDirectoryReport
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.CheckBox checkBoxGuests;
        private System.Windows.Forms.CheckBox checkBoxCategories;
        private System.Windows.Forms.Button buttonBuild;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.checkBoxGuests = new System.Windows.Forms.CheckBox();
            this.checkBoxCategories = new System.Windows.Forms.CheckBox();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // checkBoxGuests
            this.checkBoxGuests.AutoSize = true;
            this.checkBoxGuests.Location = new System.Drawing.Point(30, 30);
            this.checkBoxGuests.Name = "checkBoxGuests";
            this.checkBoxGuests.Size = new System.Drawing.Size(100, 20);
            this.checkBoxGuests.TabIndex = 0;
            this.checkBoxGuests.Text = "Гости";
            this.checkBoxGuests.UseVisualStyleBackColor = true;

            // checkBoxCategories
            this.checkBoxCategories.AutoSize = true;
            this.checkBoxCategories.Location = new System.Drawing.Point(30, 70);
            this.checkBoxCategories.Name = "checkBoxCategories";
            this.checkBoxCategories.Size = new System.Drawing.Size(150, 20);
            this.checkBoxCategories.TabIndex = 1;
            this.checkBoxCategories.Text = "Категории номеров";
            this.checkBoxCategories.UseVisualStyleBackColor = true;

            // buttonBuild
            this.buttonBuild.Location = new System.Drawing.Point(30, 120);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(150, 30);
            this.buttonBuild.TabIndex = 2;
            this.buttonBuild.Text = "Сформировать";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.buttonBuild_Click);

            // FormDirectoryReport
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 200);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.checkBoxCategories);
            this.Controls.Add(this.checkBoxGuests);
            this.Name = "FormDirectoryReport";
            this.Text = "Выгрузка справочников";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}