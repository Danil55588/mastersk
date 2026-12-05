using System.Data;

namespace masterskayaAppWinForms
{
    public partial class FormMain : Form
    {
        private DataTable cars = new DataTable();
        private DataTable clients = new DataTable();
        private DataTable employees = new DataTable();
        private DataTable services = new DataTable();
        private DataTable orders = new DataTable();

        public FormMain()
        {
            InitializeComponent();
            ConfigureReadableColumns();

            InitializeClients();
            InitializeEmployees();
            InitializeServices();
            InitializeCars();
            InitializeOrders();

            BindEvents();
        }

        private void ConfigureReadableColumns()
        {
            Clientid.HeaderText = "Клиент";
            Clientid.DataPropertyName = "ClientName";

            CarId.HeaderText = "Автомобиль";
            CarId.DataPropertyName = "CarName";

            Idemployee.HeaderText = "Сотрудник";
            Idemployee.DataPropertyName = "EmployeeName";

            Idservice.HeaderText = "Услуга";
            Idservice.DataPropertyName = "ServiceName";
        }

        private void BindEvents()
        {
            toolStripMenuItem3.Click += (s, e) => Application.Exit();
            toolStripMenuItem4.Click += (s, e) =>
            {
                using var about = new FormAbout();
                about.ShowDialog(this);
            };

            buttonAddCar.Click += ButtonAddCar_Click;
            buttonDeleteCar.Click += (s, e) => DeleteSelectedRow(dataGridViewCars, "автомобиль");
            buttonSaveCar.Click += (s, e) => ShowDemoSaveMessage();
            buttonSearchCars.Click += (s, e) => FilterTable(cars, textBoxSearchCars.Text, "Brand", "ClientName", "Number");

            buttonAddClient.Click += ButtonAddClient_Click;
            buttonDeleteClient.Click += (s, e) => DeleteSelectedRow(dataGridViewClients, "клиента");
            buttonSaveClient.Click += (s, e) => ShowDemoSaveMessage();
            buttonSearchClients.Click += (s, e) => FilterTable(clients, textBoxSearchClients.Text, "FirstName", "LastName", "MiddleName", "Phone");

            buttonAddEmployees.Click += ButtonAddEmployee_Click;
            buttonDeleteEmployees.Click += (s, e) => DeleteSelectedRow(dataGridViewEmployees, "сотрудника");
            buttonSaveEmployees.Click += (s, e) => ShowDemoSaveMessage();
            buttonSearchEmployees.Click += (s, e) => FilterTable(employees, textBoxSearchEmployees.Text, "FirstName", "LastName", "Position", "Phone");

            buttonAddService.Click += ButtonAddService_Click;
            buttonDeleteService.Click += (s, e) => DeleteSelectedRow(dataGridViewServices, "услугу");
            buttonSaveService.Click += (s, e) => ShowDemoSaveMessage();
            buttonSearchServices.Click += (s, e) => FilterTable(services, textBoxSearchServices.Text, "Name", "Description");

            buttonAddOrder.Click += ButtonAddOrder_Click;
            buttonDeleteOrder.Click += (s, e) => DeleteSelectedRow(dataGridViewOrders, "заказ");
            buttonSaveOrder.Click += (s, e) => ShowDemoSaveMessage();
            buttonSearchOrders.Click += (s, e) => FilterTable(orders, textBoxSearchOrders.Text, "CarName", "EmployeeName", "ServiceName", "TotalPrice");
        }

        private int GetNextId(DataTable table)
        {
            int maxId = 0;
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted && row["Id"] is int id && id > maxId)
                    maxId = id;
            }
            return maxId + 1;
        }

        private void DeleteSelectedRow(DataGridView dgv, string entityName)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Выберите {entityName} в таблице для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Вы действительно хотите удалить выбранную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes && dgv.SelectedRows[0].DataBoundItem is DataRowView rowView)
            {
                rowView.Row.Delete();
            }
        }

        private void ShowDemoSaveMessage()
        {
            MessageBox.Show("Данные успешно сохранены (демонстрационный режим без БД).", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FilterTable(DataTable table, string query, params string[] columns)
        {
            string trimmed = query.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(trimmed))
            {
                table.DefaultView.RowFilter = string.Empty;
                return;
            }

            var conditions = columns.Select(col => $"CONVERT([{col}], 'System.String') LIKE '%{trimmed}%'");
            table.DefaultView.RowFilter = string.Join(" OR ", conditions);
        }

        private void ButtonAddCar_Click(object? sender, EventArgs e)
        {
            using var form = new FormCarAdd(clients);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                cars.Rows.Add(GetNextId(cars), form.CarBrand, form.ClientId, form.ClientDisplayName, form.CarNumber, form.CarYear, form.CarModel);
            }
        }

        private void ButtonAddClient_Click(object? sender, EventArgs e)
        {
            using var form = new FormClientAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                clients.Rows.Add(GetNextId(clients), form.ClientFirstName, form.ClientLastName, form.ClientMiddleName, form.ClientPhone);
            }
        }

        private void ButtonAddEmployee_Click(object? sender, EventArgs e)
        {
            using var form = new FormEmployeeAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                employees.Rows.Add(GetNextId(employees), form.EmpFirstName, form.EmpLastName, form.EmpMiddleName, form.EmpPosition, form.EmpPhone);
            }
        }

        private void ButtonAddService_Click(object? sender, EventArgs e)
        {
            using var form = new FormServiceAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                services.Rows.Add(GetNextId(services), form.ServiceName, form.ServiceDescription, form.ServicePrice);
            }
        }

        private void ButtonAddOrder_Click(object? sender, EventArgs e)
        {
            using var form = new FormOrderAdd(cars, employees, services);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                orders.Rows.Add(GetNextId(orders), form.OrderTotalPrice, form.OrderCarId, form.OrderCarName, form.OrderEmployeeId, form.OrderEmployeeName, form.OrderServiceId, form.OrderServiceName);
            }
        }

        private void InitializeClients()
        {
            clients.Columns.Add("Id", typeof(int));
            clients.Columns.Add("FirstName", typeof(string));
            clients.Columns.Add("LastName", typeof(string));
            clients.Columns.Add("MiddleName", typeof(string));
            clients.Columns.Add("Phone", typeof(string));

            clients.Rows.Add(1, "Иван", "Иванов", "Иванович", "89991112233");
            clients.Rows.Add(2, "Петр", "Петров", "Петрович", "89992223344");
            clients.Rows.Add(3, "Алексей", "Сидоров", "Алексеевич", "89993334455");

            dataGridViewClients.AutoGenerateColumns = false;
            dataGridViewClients.DataSource = clients;
        }

        private void InitializeEmployees()
        {
            employees.Columns.Add("Id", typeof(int));
            employees.Columns.Add("FirstName", typeof(string));
            employees.Columns.Add("LastName", typeof(string));
            employees.Columns.Add("MiddleName", typeof(string));
            employees.Columns.Add("Position", typeof(string));
            employees.Columns.Add("Phone", typeof(string));

            employees.Rows.Add(1, "Андрей", "Смирнов", "Игоревич", "Механик", "89994445566");
            employees.Rows.Add(2, "Дмитрий", "Козлов", "Сергеевич", "Автоэлектрик", "89995556677");
            employees.Rows.Add(3, "Сергей", "Волков", "Андреевич", "Мастер", "89996667788");

            dataGridViewEmployees.AutoGenerateColumns = false;
            dataGridViewEmployees.DataSource = employees;
        }

        private void InitializeServices()
        {
            services.Columns.Add("Id", typeof(int));
            services.Columns.Add("Name", typeof(string));
            services.Columns.Add("Description", typeof(string));
            services.Columns.Add("Price", typeof(int));

            services.Rows.Add(1, "Замена масла", "Замена моторного масла", 2500);
            services.Rows.Add(2, "Диагностика", "Компьютерная диагностика автомобиля", 1500);
            services.Rows.Add(3, "Замена тормозных колодок", "Замена передних тормозных колодок", 4000);

            dataGridViewServices.AutoGenerateColumns = false;
            dataGridViewServices.DataSource = services;
        }

        private void InitializeCars()
        {
            cars.Columns.Add("Id", typeof(int));
            cars.Columns.Add("Brand", typeof(string));
            cars.Columns.Add("ClientId", typeof(int));
            cars.Columns.Add("ClientName", typeof(string));
            cars.Columns.Add("Number", typeof(string));
            cars.Columns.Add("Year", typeof(int));
            cars.Columns.Add("Model", typeof(int));

            cars.Rows.Add(1, "Toyota", 1, "Иванов Иван", "А123АА", 2020, 1);
            cars.Rows.Add(2, "BMW", 2, "Петров Петр", "В456ВВ", 2019, 2);
            cars.Rows.Add(3, "Kia", 1, "Иванов Иван", "С789СС", 2022, 3);

            dataGridViewCars.AutoGenerateColumns = false;
            dataGridViewCars.DataSource = cars;
        }

        private void InitializeOrders()
        {
            orders.Columns.Add("Id", typeof(int));
            orders.Columns.Add("TotalPrice", typeof(int));
            orders.Columns.Add("CarId", typeof(int));
            orders.Columns.Add("CarName", typeof(string));
            orders.Columns.Add("EmployeeId", typeof(int));
            orders.Columns.Add("EmployeeName", typeof(string));
            orders.Columns.Add("ServiceId", typeof(int));
            orders.Columns.Add("ServiceName", typeof(string));

            orders.Rows.Add(1, 2500, 1, "Toyota (А123АА)", 1, "Смирнов Андрей", 1, "Замена масла");
            orders.Rows.Add(2, 1500, 2, "BMW (В456ВВ)", 2, "Козлов Дмитрий", 2, "Диагностика");
            orders.Rows.Add(3, 4000, 3, "Kia (С789СС)", 3, "Волков Сергей", 3, "Замена тормозных колодок");

            dataGridViewOrders.AutoGenerateColumns = false;
            dataGridViewOrders.DataSource = orders;
        }
    }
}
