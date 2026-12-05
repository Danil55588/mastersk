namespace masterskayaAppWinForms
{
    partial class FormCarAdd
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelBrand = new Label();
            textBoxBrand = new TextBox();
            labelClient = new Label();
            comboBoxClient = new ComboBox();
            labelNumber = new Label();
            textBoxNumber = new TextBox();
            labelYear = new Label();
            textBoxYear = new TextBox();
            labelModel = new Label();
            textBoxModel = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelBrand.AutoSize = true;
            labelBrand.Location = new Point(25, 20);
            labelBrand.Text = "Марка:";
            textBoxBrand.Location = new Point(150, 17);
            textBoxBrand.Name = "textBoxBrand";
            textBoxBrand.Size = new Size(200, 27);

            labelClient.AutoSize = true;
            labelClient.Location = new Point(25, 60);
            labelClient.Text = "Клиент:";
            comboBoxClient.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxClient.Location = new Point(150, 57);
            comboBoxClient.Name = "comboBoxClient";
            comboBoxClient.Size = new Size(200, 28);

            labelNumber.AutoSize = true;
            labelNumber.Location = new Point(25, 100);
            labelNumber.Text = "Гос. номер:";
            textBoxNumber.Location = new Point(150, 97);
            textBoxNumber.Name = "textBoxNumber";
            textBoxNumber.Size = new Size(200, 27);

            labelYear.AutoSize = true;
            labelYear.Location = new Point(25, 140);
            labelYear.Text = "Год выпуска:";
            textBoxYear.Location = new Point(150, 137);
            textBoxYear.Name = "textBoxYear";
            textBoxYear.Size = new Size(200, 27);

            labelModel.AutoSize = true;
            labelModel.Location = new Point(25, 180);
            labelModel.Text = "Код модели:";
            textBoxModel.Location = new Point(150, 177);
            textBoxModel.Name = "textBoxModel";
            textBoxModel.Size = new Size(200, 27);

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
            Controls.AddRange(new Control[] { labelBrand, textBoxBrand, labelClient, comboBoxClient, labelNumber, textBoxNumber, labelYear, textBoxYear, labelModel, textBoxModel, buttonSave, buttonCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCarAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление автомобиля";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelBrand, labelClient, labelNumber, labelYear, labelModel;
        public TextBox textBoxBrand, textBoxNumber, textBoxYear, textBoxModel;
        public ComboBox comboBoxClient;
        private Button buttonSave, buttonCancel;
    }
}
