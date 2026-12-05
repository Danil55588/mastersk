namespace masterskayaAppWinForms
{
    partial class FormAbout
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
            labelInfo = new Label();
            buttonClose = new Button();
            SuspendLayout();

            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.Location = new Point(25, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(340, 28);
            labelTitle.Text = "ИС «Автомастерская»";

            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(25, 70);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(320, 80);
            labelInfo.Text = "Версия: 1.0 (Практическая работа № 3)\nРазработчик: Казырбаев Д.В.\nГруппа: НМТ-163901 (УрФУ)\nГод разработки: 2026";

            buttonClose.Location = new Point(265, 175);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(100, 32);
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 225);
            Controls.Add(buttonClose);
            Controls.Add(labelInfo);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTitle;
        private Label labelInfo;
        private Button buttonClose;
    }
}
