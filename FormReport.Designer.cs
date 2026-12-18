namespace masterskayaAppWinForms
{
    partial class FormReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTitle = new Label();
            comboBoxEmployee = new ComboBox();
            buttonCreateReport = new Button();
            SuspendLayout();

            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 10F);
            labelTitle.Location = new Point(25, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(200, 23);
            labelTitle.Text = "Выберите сотрудника:";

            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.Location = new Point(25, 55);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(320, 28);

            buttonCreateReport.Location = new Point(25, 105);
            buttonCreateReport.Name = "buttonCreateReport";
            buttonCreateReport.Size = new Size(320, 38);
            buttonCreateReport.Text = "Сформировать отчёт (PDF)";
            buttonCreateReport.UseVisualStyleBackColor = true;
            buttonCreateReport.Click += buttonCreateReport_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 170);
            Controls.Add(buttonCreateReport);
            Controls.Add(comboBoxEmployee);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Формирование отчёта";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTitle;
        private ComboBox comboBoxEmployee;
        private Button buttonCreateReport;
    }
}
