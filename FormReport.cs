using FastReport;
using FastReport.Export.PdfSimple;
using masterskayaAppWinForms.Data;
using System.Diagnostics;

namespace masterskayaAppWinForms
{
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using var db = new masterskayaContext();
            var list = db.employees
                .OrderBy(e => e.LastName)
                .Select(e => new
                {
                    Id = e.id_empl,
                    FullName = $"{e.LastName} {e.FirstName} ({e.job_title})"
                })
                .ToList();

            comboBoxEmployee.DataSource = list;
            comboBoxEmployee.DisplayMember = "FullName";
            comboBoxEmployee.ValueMember = "Id";
        }

        private void buttonCreateReport_Click(object sender, EventArgs e)
        {
            if (comboBoxEmployee.SelectedValue is not int empId)
            {
                MessageBox.Show("Выберите сотрудника из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new masterskayaContext();
            var emp = db.employees.Find(empId);
            string empName = emp != null ? $"{emp.LastName} {emp.FirstName}" : "Неизвестный сотрудник";

            var cars = db.cars.ToList();
            var services = db.services.ToList();

            var reportData = db.orders
                .Where(o => o.id_empl == empId)
                .ToList()
                .Select(o =>
                {
                    var carObj = cars.FirstOrDefault(c => c.id_car == o.id_car);
                    var srvObj = services.FirstOrDefault(s => s.id_service == o.id_service);
                    return new
                    {
                        Id = o.id_order,
                        CarName = carObj != null ? $"{carObj.brand} ({carObj.number})" : $"ID: {o.id_car}",
                        ServiceName = srvObj != null ? srvObj.name : $"ID: {o.id_service}",
                        TotalPrice = o.final_price
                    };
                })
                .ToList();

            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orders_report.frx");
            if (!File.Exists(templatePath))
            {
                MessageBox.Show($"Файл шаблона не найден: {templatePath}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using Report report = new();
            report.Load(templatePath);
            report.RegisterData(reportData, "Orders");
            report.SetParameterValue("EmployeeName", empName);
            report.Prepare();

            string pdfDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pdf");
            Directory.CreateDirectory(pdfDirectory);
            string pdfPath = Path.Combine(pdfDirectory, $"{DateTime.Now:yyyy-MM-dd_HH_mm_ss}_orders_report.pdf");

            using PDFSimpleExport pdfExport = new();
            pdfExport.Export(report, pdfPath);

            MessageBox.Show($"Отчёт успешно сформирован и сохранён:\n{pdfPath}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{pdfDirectory}\"",
                UseShellExecute = true
            });
        }
    }
}
