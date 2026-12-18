using LiveChartsCore.SkiaSharpView.WinForms;

namespace masterskayaAppWinForms
{
    partial class FormCharts
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelBarTitle = new Label();
            labelPieTitle = new Label();
            chartEmployees = new CartesianChart();
            chartServices = new PieChart();
            SuspendLayout();

            labelBarTitle.AutoSize = true;
            labelBarTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelBarTitle.Location = new Point(25, 15);
            labelBarTitle.Name = "labelBarTitle";
            labelBarTitle.Size = new Size(340, 25);
            labelBarTitle.Text = "Количество заказов по сотрудникам";

            labelPieTitle.AutoSize = true;
            labelPieTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelPieTitle.Location = new Point(485, 15);
            labelPieTitle.Name = "labelPieTitle";
            labelPieTitle.Size = new Size(340, 25);
            labelPieTitle.Text = "Распределение заказов по услугам";

            chartEmployees.Location = new Point(25, 50);
            chartEmployees.Name = "chartEmployees";
            chartEmployees.Size = new Size(430, 380);
            chartEmployees.TabIndex = 0;

            chartServices.Location = new Point(485, 50);
            chartServices.Name = "chartServices";
            chartServices.Size = new Size(430, 380);
            chartServices.TabIndex = 1;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 460);
            Controls.Add(chartServices);
            Controls.Add(chartEmployees);
            Controls.Add(labelPieTitle);
            Controls.Add(labelBarTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormCharts";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Аналитика и диаграммы — ИС «Автомастерская»";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelBarTitle;
        private Label labelPieTitle;
        private CartesianChart chartEmployees;
        private PieChart chartServices;
    }
}
