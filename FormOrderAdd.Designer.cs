namespace masterskayaAppWinForms
{
    partial class FormOrderAdd
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTotalPrice = new Label();
            textBoxTotalPrice = new TextBox();
            labelCar = new Label();
            comboBoxCar = new ComboBox();
            labelEmployee = new Label();
            comboBoxEmployee = new ComboBox();
            labelService = new Label();
            comboBoxService = new ComboBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelTotalPrice.AutoSize = true;
            labelTotalPrice.Location = new Point(25, 20);
            labelTotalPrice.Text = "Итоговая цена:";
            textBoxTotalPrice.Location = new Point(155, 17);
            textBoxTotalPrice.Name = "textBoxTotalPrice";
            textBoxTotalPrice.Size = new Size(195, 27);

            labelCar.AutoSize = true;
            labelCar.Location = new Point(25, 60);
            labelCar.Text = "Автомобиль:";
            comboBoxCar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCar.Location = new Point(155, 57);
            comboBoxCar.Name = "comboBoxCar";
            comboBoxCar.Size = new Size(195, 28);

            labelEmployee.AutoSize = true;
            labelEmployee.Location = new Point(25, 100);
            labelEmployee.Text = "Сотрудник:";
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.Location = new Point(155, 97);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(195, 28);

            labelService.AutoSize = true;
            labelService.Location = new Point(25, 140);
            labelService.Text = "Услуга:";
            comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxService.Location = new Point(155, 137);
            comboBoxService.Name = "comboBoxService";
            comboBoxService.Size = new Size(195, 28);

            buttonSave.Location = new Point(140, 190);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 32);
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;

            buttonCancel.Location = new Point(250, 190);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 32);
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 245);
            Controls.AddRange(new Control[] { labelTotalPrice, textBoxTotalPrice, labelCar, comboBoxCar, labelEmployee, comboBoxEmployee, labelService, comboBoxService, buttonSave, buttonCancel });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormOrderAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление заказа";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTotalPrice, labelCar, labelEmployee, labelService;
        public TextBox textBoxTotalPrice;
        public ComboBox comboBoxCar, comboBoxEmployee, comboBoxService;
        private Button buttonSave, buttonCancel;
    }
}
