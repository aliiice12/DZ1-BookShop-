namespace DZ1_BookShop_
{
    partial class EditBookForm
    {
        private System.ComponentModel.IContainer components = null;
        // <param name = "disposing" > true if managed resources should be disposed; otherwise, false.</param>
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
            this.textBoxTitle = new System.Windows.Forms.TextBox();
            this.comboBoxAuthor = new System.Windows.Forms.ComboBox();
            this.comboBoxGenre = new System.Windows.Forms.ComboBox();
            this.checkBoxDiscount = new System.Windows.Forms.CheckBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //textBoxTitle
            this.textBoxTitle.Location = new System.Drawing.Point(12, 12);
            this.textBoxTitle.Name = "textBoxTitle";
            this.textBoxTitle.Size = new System.Drawing.Size(200, 22);
            this.textBoxTitle.TabIndex = 0;
            //comboBoxAuthor
            this.comboBoxAuthor.DisplayMember = "Name";
            this.comboBoxAuthor.FormattingEnabled = true;
            this.comboBoxAuthor.Location = new System.Drawing.Point(12, 38);
            this.comboBoxAuthor.Name = "comboBoxAuthor";
            this.comboBoxAuthor.Size = new System.Drawing.Size(200, 24);
            this.comboBoxAuthor.TabIndex = 1;
            this.comboBoxAuthor.ValueMember = "Id";
            //comboBoxGenre
            this.comboBoxGenre.DisplayMember = "Name";
            this.comboBoxGenre.FormattingEnabled = true;
            this.comboBoxGenre.Location = new System.Drawing.Point(12, 65);
            this.comboBoxGenre.Name = "comboBoxGenre";
            this.comboBoxGenre.Size = new System.Drawing.Size(200, 24);
            this.comboBoxGenre.TabIndex = 2;
            this.comboBoxGenre.ValueMember = "Id";
            //checkBoxDiscount
            this.checkBoxDiscount.AutoSize = true;
            this.checkBoxDiscount.Location = new System.Drawing.Point(12, 92);
            this.checkBoxDiscount.Name = "checkBoxDiscount";
            this.checkBoxDiscount.Size = new System.Drawing.Size(109, 20);
            this.checkBoxDiscount.TabIndex = 3;
            this.checkBoxDiscount.Text = "Есть скидка";
            this.checkBoxDiscount.UseVisualStyleBackColor = true;
            //buttonSave
            this.buttonSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonSave.Location = new System.Drawing.Point(12, 115);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 23);
            this.buttonSave.TabIndex = 4;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //EditBookForm
            this.AcceptButton = this.buttonSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(229, 152);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.checkBoxDiscount);
            this.Controls.Add(this.comboBoxGenre);
            this.Controls.Add(this.comboBoxAuthor);
            this.Controls.Add(this.textBoxTitle);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditBookForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Меню";
            this.Load += new System.EventHandler(this.EditBookForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}