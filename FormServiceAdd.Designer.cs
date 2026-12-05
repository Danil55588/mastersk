namespace masterskayaAppWinForms
{
    partial class FormServiceAdd
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelName = new Label();
            textBoxName = new TextBox();
            labelDescription = new Label();
            textBoxDescription = new TextBox();
            labelPrice = new Label();
            textBoxPrice = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelName.AutoSize = true;
            labelName.Location = new Point(25, 20);
            labelName.Text = "Название:";
            textBoxName.Location = new Point(150, 17);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(200, 27);

            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(25, 60);
            labelDescription.Text = "Описание:";
            textBoxDescription.Location = new Point(150, 57);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(200, 27);

            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(25, 100);
            labelPrice.Text = "Цена (руб.):";
            textBoxPrice.Location = new Point(150, 97);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(200, 27);

            buttonSave.Location = new Point(140, 155);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 32);
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;

            buttonCancel.Location = new Point(250, 155);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 32);
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 210);
            Controls.AddRange(new Control[] { labelName, textBoxName, labelDescription, textBoxDescription, labelPrice, textBoxPrice, buttonSave, buttonCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormServiceAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление услуги";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelName, labelDescription, labelPrice;
        public TextBox textBoxName, textBoxDescription, textBoxPrice;
        private Button buttonSave, buttonCancel;
    }
}
