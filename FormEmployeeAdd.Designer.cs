namespace masterskayaAppWinForms
{
    partial class FormEmployeeAdd
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelLastName = new Label();
            textBoxLastName = new TextBox();
            labelFirstName = new Label();
            textBoxFirstName = new TextBox();
            labelMiddleName = new Label();
            textBoxMiddleName = new TextBox();
            labelPosition = new Label();
            textBoxPosition = new TextBox();
            labelPhone = new Label();
            textBoxPhone = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(25, 20);
            labelLastName.Text = "Фамилия:";
            textBoxLastName.Location = new Point(150, 17);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(200, 27);

            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(25, 60);
            labelFirstName.Text = "Имя:";
            textBoxFirstName.Location = new Point(150, 57);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(200, 27);

            labelMiddleName.AutoSize = true;
            labelMiddleName.Location = new Point(25, 100);
            labelMiddleName.Text = "Отчество:";
            textBoxMiddleName.Location = new Point(150, 97);
            textBoxMiddleName.Name = "textBoxMiddleName";
            textBoxMiddleName.Size = new Size(200, 27);

            labelPosition.AutoSize = true;
            labelPosition.Location = new Point(25, 140);
            labelPosition.Text = "Должность:";
            textBoxPosition.Location = new Point(150, 137);
            textBoxPosition.Name = "textBoxPosition";
            textBoxPosition.Size = new Size(200, 27);

            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(25, 180);
            labelPhone.Text = "Телефон:";
            textBoxPhone.Location = new Point(150, 177);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(200, 27);

            buttonSave.Location = new Point(140, 230);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 32);
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;

            buttonCancel.Location = new Point(250, 230);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 32);
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 285);
            Controls.AddRange(new Control[] { labelLastName, textBoxLastName, labelFirstName, textBoxFirstName, labelMiddleName, textBoxMiddleName, labelPosition, textBoxPosition, labelPhone, textBoxPhone, buttonSave, buttonCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEmployeeAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление сотрудника";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelLastName, labelFirstName, labelMiddleName, labelPosition, labelPhone;
        public TextBox textBoxLastName, textBoxFirstName, textBoxMiddleName, textBoxPosition, textBoxPhone;
        private Button buttonSave, buttonCancel;
    }
}
