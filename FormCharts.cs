using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using masterskayaAppWinForms.Data;

namespace masterskayaAppWinForms
{
    public partial class FormCharts : Form
    {
        public FormCharts()
        {
            InitializeComponent();
            LoadChartsData();
        }

        private void LoadChartsData()
        {
            using var db = new masterskayaContext();

            // 1. Столбчатая диаграмма: количество заказов по каждому сотруднику
            var empOrdersData = db.orders
                .GroupBy(o => o.id_empl)
                .Select(g => new
                {
                    EmployeeId = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var allEmployees = db.employees
                .OrderBy(e => e.LastName)
                .ToList();

            var employeeLabels = allEmployees
                .Select(e => $"{e.LastName} {e.FirstName}")
                .ToArray();

            var orderCounts = allEmployees
                .Select(e => (double)(empOrdersData.FirstOrDefault(d => d.EmployeeId == e.id_empl)?.Count ?? 0))
                .ToArray();

            chartEmployees.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Выполнено заказов",
                    Values = orderCounts
                }
            };

            chartEmployees.XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = employeeLabels,
                    LabelsRotation = 15
                }
            };

            // 2. Круговая диаграмма: распределение заказов по видам услуг
            var serviceOrdersData = db.orders
                .GroupBy(o => o.id_service)
                .Select(g => new
                {
                    ServiceId = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var allServices = db.services.ToList();

            var pieSeries = serviceOrdersData
                .Select(d =>
                {
                    var srv = allServices.FirstOrDefault(s => s.id_service == d.ServiceId);
                    string srvName = srv != null ? srv.name : $"Услуга #{d.ServiceId}";
                    return new PieSeries<double>
                    {
                        Name = srvName,
                        Values = new double[] { d.Count }
                    };
                })
                .ToArray();

            chartServices.Series = pieSeries;
            chartServices.LegendPosition = LegendPosition.Bottom;
        }
    }
}
