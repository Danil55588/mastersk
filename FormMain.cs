using masterskayaAppWinForms.Data;
using System.Data;

namespace masterskayaAppWinForms
{
    public partial class FormMain : Form
    {
        private DataTable carsTable = new DataTable();
        private DataTable clientsTable = new DataTable();
        private DataTable employeesTable = new DataTable();
        private DataTable servicesTable = new DataTable();
        private DataTable ordersTable = new DataTable();

        public FormMain()
        {
            InitializeComponent();
            ConfigureReadableColumns();
            SetupTablesSchema();
            EnsureDatabaseSeeded();
            LoadAllDataFromDb();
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

        private void SetupTablesSchema()
        {
            foreach (var dgv in new[] { dataGridViewCars, dataGridViewClients, dataGridViewEmployees, dataGridViewServices, dataGridViewOrders })
            {
                dgv.ReadOnly = false;
                dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
                dgv.EditMode = DataGridViewEditMode.EditOnEnter;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    col.ReadOnly = false;
                }
                if (dgv.Columns.Count > 0)
                    dgv.Columns[0].ReadOnly = true;
            }

            Clientid.ReadOnly = true;
            CarId.ReadOnly = true;
            Idemployee.ReadOnly = true;
            Idservice.ReadOnly = true;

            clientsTable.Columns.Add("Id", typeof(int));
            clientsTable.Columns.Add("FirstName", typeof(string));
            clientsTable.Columns.Add("LastName", typeof(string));
            clientsTable.Columns.Add("MiddleName", typeof(string));
            clientsTable.Columns.Add("Phone", typeof(string));
            dataGridViewClients.AutoGenerateColumns = false;
            dataGridViewClients.DataSource = clientsTable;

            employeesTable.Columns.Add("Id", typeof(int));
            employeesTable.Columns.Add("FirstName", typeof(string));
            employeesTable.Columns.Add("LastName", typeof(string));
            employeesTable.Columns.Add("MiddleName", typeof(string));
            employeesTable.Columns.Add("Position", typeof(string));
            employeesTable.Columns.Add("Phone", typeof(int));
            dataGridViewEmployees.AutoGenerateColumns = false;
            dataGridViewEmployees.DataSource = employeesTable;

            servicesTable.Columns.Add("Id", typeof(int));
            servicesTable.Columns.Add("Name", typeof(string));
            servicesTable.Columns.Add("Description", typeof(string));
            servicesTable.Columns.Add("Price", typeof(int));
            dataGridViewServices.AutoGenerateColumns = false;
            dataGridViewServices.DataSource = servicesTable;

            carsTable.Columns.Add("Id", typeof(int));
            carsTable.Columns.Add("Brand", typeof(string));
            carsTable.Columns.Add("ClientId", typeof(int));
            carsTable.Columns.Add("ClientName", typeof(string));
            carsTable.Columns.Add("Number", typeof(string));
            carsTable.Columns.Add("Year", typeof(int));
            carsTable.Columns.Add("Model", typeof(int));
            dataGridViewCars.AutoGenerateColumns = false;
            dataGridViewCars.DataSource = carsTable;

            ordersTable.Columns.Add("Id", typeof(int));
            ordersTable.Columns.Add("TotalPrice", typeof(int));
            ordersTable.Columns.Add("CarId", typeof(int));
            ordersTable.Columns.Add("CarName", typeof(string));
            ordersTable.Columns.Add("EmployeeId", typeof(int));
            ordersTable.Columns.Add("EmployeeName", typeof(string));
            ordersTable.Columns.Add("ServiceId", typeof(int));
            ordersTable.Columns.Add("ServiceName", typeof(string));
            dataGridViewOrders.AutoGenerateColumns = false;
            dataGridViewOrders.DataSource = ordersTable;
        }

        private void EnsureDatabaseSeeded()
        {
            using var db = new masterskayaContext();
            db.Database.EnsureCreated();

            if (!db.clients.Any())
            {
                db.clients.AddRange(
                    new client { FirstName = "Иван", LastName = "Иванов", MidName = "Иванович", telephone = "89991112233" },
                    new client { FirstName = "Петр", LastName = "Петров", MidName = "Петрович", telephone = "89992223344" },
                    new client { FirstName = "Алексей", LastName = "Сидоров", MidName = "Алексеевич", telephone = "89993334455" }
                );
                db.SaveChanges();
            }

            if (!db.employees.Any())
            {
                db.employees.AddRange(
                    new employee { FirstName = "Андрей", LastName = "Смирнов", MidName = "Игоревич", job_title = "Механик", telephone = 899444556 },
                    new employee { FirstName = "Дмитрий", LastName = "Козлов", MidName = "Сергеевич", job_title = "Автоэлектрик", telephone = 899555667 },
                    new employee { FirstName = "Сергей", LastName = "Волков", MidName = "Андреевич", job_title = "Мастер", telephone = 899666778 }
                );
                db.SaveChanges();
            }

            if (!db.services.Any())
            {
                db.services.AddRange(
                    new service { name = "Замена масла", description = "Замена моторного масла", price = 2500 },
                    new service { name = "Диагностика", description = "Компьютерная диагностика автомобиля", price = 1500 },
                    new service { name = "Замена тормозных колодок", description = "Замена передних тормозных колодок", price = 4000 }
                );
                db.SaveChanges();
            }

            if (!db.cars.Any())
            {
                int firstClientId = db.clients.First().id_client;
                db.cars.AddRange(
                    new car { brand = "Toyota", id_client = firstClientId, number = "А123АА", year = 2020, model = 1 },
                    new car { brand = "BMW", id_client = firstClientId, number = "В456ВВ", year = 2019, model = 2 }
                );
                db.SaveChanges();
            }

            if (!db.orders.Any())
            {
                int firstCarId = db.cars.First().id_car;
                int firstEmpId = db.employees.First().id_empl;
                int firstSrvId = db.services.First().id_service;
                db.orders.Add(
                    new order { final_price = 2500, id_car = firstCarId, id_empl = firstEmpId, id_service = firstSrvId }
                );
                db.SaveChanges();
            }
        }

        private void LoadAllDataFromDb()
        {
            using var db = new masterskayaContext();

            var dbClients = db.clients.ToList();
            var dbEmployees = db.employees.ToList();
            var dbServices = db.services.ToList();
            var dbCars = db.cars.ToList();
            var dbOrders = db.orders.ToList();

            clientsTable.Rows.Clear();
            foreach (var c in dbClients)
                clientsTable.Rows.Add(c.id_client, c.FirstName, c.LastName, c.MidName, c.telephone);

            employeesTable.Rows.Clear();
            foreach (var e in dbEmployees)
                employeesTable.Rows.Add(e.id_empl, e.FirstName, e.LastName, e.MidName, e.job_title, e.telephone);

            servicesTable.Rows.Clear();
            foreach (var s in dbServices)
                servicesTable.Rows.Add(s.id_service, s.name, s.description, s.price);

            carsTable.Rows.Clear();
            foreach (var c in dbCars)
            {
                var owner = dbClients.FirstOrDefault(cl => cl.id_client == c.id_client);
                string ownerName = owner != null ? $"{owner.LastName} {owner.FirstName}" : $"ID: {c.id_client}";
                carsTable.Rows.Add(c.id_car, c.brand, c.id_client, ownerName, c.number, c.year, c.model);
            }

            ordersTable.Rows.Clear();
            foreach (var o in dbOrders)
            {
                var foundCar = dbCars.FirstOrDefault(c => c.id_car == o.id_car);
                var foundEmp = dbEmployees.FirstOrDefault(e => e.id_empl == o.id_empl);
                var foundSrv = dbServices.FirstOrDefault(s => s.id_service == o.id_service);

                string carTitle = foundCar != null ? $"{foundCar.brand} ({foundCar.number})" : $"ID: {o.id_car}";
                string empTitle = foundEmp != null ? $"{foundEmp.LastName} {foundEmp.FirstName}" : $"ID: {o.id_empl}";
                string srvTitle = foundSrv != null ? foundSrv.name : $"ID: {o.id_service}";

                ordersTable.Rows.Add(o.id_order, o.final_price, o.id_car, carTitle, o.id_empl, empTitle, o.id_service, srvTitle);
            }
        }

        private void BindEvents()
        {
            var menuCharts = new ToolStripMenuItem("Диаграммы");
            menuCharts.Click += (s, e) =>
            {
                using var chartsForm = new FormCharts();
                chartsForm.ShowDialog(this);
            };
            menuStrip1.Items.Add(menuCharts);
            var menuReport = new ToolStripMenuItem("Отчёты");
            menuReport.Click += (s, e) =>
            {
                using var reportForm = new FormReport();
                reportForm.ShowDialog(this);
            };
            menuStrip1.Items.Add(menuReport);


            toolStripMenuItem3.Click += (s, e) => Application.Exit();
            toolStripMenuItem4.Click += (s, e) =>
            {
                using var about = new FormAbout();
                about.ShowDialog(this);
            };

            buttonAddCar.Click += ButtonAddCar_Click;
            buttonSaveCar.Click += ButtonSaveCar_Click;
            buttonDeleteCar.Click += ButtonDeleteCar_Click;
            buttonSearchCars.Click += (s, e) => FilterTable(carsTable, textBoxSearchCars.Text, "Brand", "ClientName", "Number");

            buttonAddClient.Click += ButtonAddClient_Click;
            buttonSaveClient.Click += ButtonSaveClient_Click;
            buttonDeleteClient.Click += ButtonDeleteClient_Click;
            buttonSearchClients.Click += (s, e) => FilterTable(clientsTable, textBoxSearchClients.Text, "FirstName", "LastName", "MiddleName", "Phone");
            buttonAddEmployees.Click += ButtonAddEmployee_Click;
            buttonSaveEmployees.Click += ButtonSaveEmployee_Click;
            buttonDeleteEmployees.Click += ButtonDeleteEmployee_Click;
            buttonSearchEmployees.Click += (s, e) => FilterTable(employeesTable, textBoxSearchEmployees.Text, "FirstName", "LastName", "Position", "Phone");
            buttonAddService.Click += ButtonAddService_Click;
            buttonSaveService.Click += ButtonSaveService_Click;
            buttonDeleteService.Click += ButtonDeleteService_Click;
            buttonSearchServices.Click += (s, e) => FilterTable(servicesTable, textBoxSearchServices.Text, "Name", "Description");
            buttonAddOrder.Click += ButtonAddOrder_Click;
            buttonSaveOrder.Click += ButtonSaveOrder_Click;
            buttonDeleteOrder.Click += ButtonDeleteOrder_Click;
            buttonSearchOrders.Click += (s, e) => FilterTable(ordersTable, textBoxSearchOrders.Text, "CarName", "EmployeeName", "ServiceName", "TotalPrice");
        }
        private void FlushGridEdit(DataGridView dgv)
        {
            if (dgv.IsCurrentCellInEditMode && dgv.CurrentCell != null && dgv.EditingControl != null)
            {
                string rawText = dgv.EditingControl.Text;
                if (dgv.CurrentCell.ValueType == typeof(int) && int.TryParse(rawText, out int num))
                    dgv.CurrentCell.Value = num;
                else
                    dgv.CurrentCell.Value = rawText;
            }
            dgv.EndEdit();
            if (dgv.CurrentRow?.DataBoundItem is DataRowView drv)
                drv.EndEdit();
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
        private int? GetSelectedId(DataGridView dgv, string entityName)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.DataBoundItem is not DataRowView rowView)
            {
                MessageBox.Show($"Выберите {entityName} в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return Convert.ToInt32(rowView["Id"]);
        }
        private void ButtonAddCar_Click(object? sender, EventArgs e)
        {
            using var db = new masterskayaContext();
            using var form = new FormCarAdd(db.clients.ToList());
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                db.cars.Add(new car
                {
                    brand = form.CarBrand,
                    id_client = form.ClientId,
                    number = form.CarNumber,
                    year = form.CarYear,
                    model = form.CarModel
                });
                db.SaveChanges();
                LoadAllDataFromDb();
            }
        }
        private void ButtonSaveCar_Click(object? sender, EventArgs e)
        {
            FlushGridEdit(dataGridViewCars);
            using var db = new masterskayaContext();
            foreach (DataRow row in carsTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["Id"]);
                var entity = db.cars.Find(id);
                if (entity != null)
                {
                    entity.brand = row["Brand"]?.ToString() ?? "";
                    entity.number = row["Number"]?.ToString() ?? "";
                    entity.year = Convert.ToInt32(row["Year"]);
                    entity.model = Convert.ToInt32(row["Model"]);
                }
            }
            db.SaveChanges();
            LoadAllDataFromDb();
            MessageBox.Show("Изменения по автомобилям сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ButtonDeleteCar_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedId(dataGridViewCars, "автомобиль");
            if (id == null) return;
            if (MessageBox.Show("Удалить выбранный автомобиль из БД?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var db = new masterskayaContext();
                var entity = db.cars.Find(id.Value);
                if (entity != null)
                {
                    db.cars.Remove(entity);
                    db.SaveChanges();
                    LoadAllDataFromDb();
                }
            }
        }
        private void ButtonAddClient_Click(object? sender, EventArgs e)
        {
            using var form = new FormClientAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                using var db = new masterskayaContext();
                db.clients.Add(new client
                {
                    FirstName = form.ClientFirstName,
                    LastName = form.ClientLastName,
                    MidName = form.ClientMiddleName,
                    telephone = form.ClientPhone
                });
                db.SaveChanges();
                LoadAllDataFromDb();
            }
        }
        private void ButtonSaveClient_Click(object? sender, EventArgs e)
        {
            FlushGridEdit(dataGridViewClients);
            using var db = new masterskayaContext();
            foreach (DataRow row in clientsTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["Id"]);
                var entity = db.clients.Find(id);
                if (entity != null)
                {
                    entity.FirstName = row["FirstName"]?.ToString() ?? "";
                    entity.LastName = row["LastName"]?.ToString() ?? "";
                    entity.MidName = row["MiddleName"]?.ToString() ?? "";
                    entity.telephone = row["Phone"]?.ToString() ?? "";
                }
            }
            db.SaveChanges();
            LoadAllDataFromDb();
            MessageBox.Show("Изменения по клиентам сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ButtonDeleteClient_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedId(dataGridViewClients, "клиента");
            if (id == null) return;
            if (MessageBox.Show("Удалить выбранного клиента из БД?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var db = new masterskayaContext();
                var entity = db.clients.Find(id.Value);
                if (entity != null)
                {
                    db.clients.Remove(entity);
                    db.SaveChanges();
                    LoadAllDataFromDb();
                }
            }
        }
        private void ButtonAddEmployee_Click(object? sender, EventArgs e)
        {
            using var form = new FormEmployeeAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                using var db = new masterskayaContext();
                int.TryParse(form.EmpPhone, out int phoneNum);
                db.employees.Add(new employee
                {
                    FirstName = form.EmpFirstName,
                    LastName = form.EmpLastName,
                    MidName = form.EmpMiddleName,
                    job_title = form.EmpPosition,
                    telephone = phoneNum
                });
                db.SaveChanges();
                LoadAllDataFromDb();
            }
        }
        private void ButtonSaveEmployee_Click(object? sender, EventArgs e)
        {
            FlushGridEdit(dataGridViewEmployees);
            using var db = new masterskayaContext();
            foreach (DataRow row in employeesTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["Id"]);
                var entity = db.employees.Find(id);
                if (entity != null)
                {
                    entity.FirstName = row["FirstName"]?.ToString() ?? "";
                    entity.LastName = row["LastName"]?.ToString() ?? "";
                    entity.MidName = row["MiddleName"]?.ToString() ?? "";
                    entity.job_title = row["Position"]?.ToString() ?? "";
                    entity.telephone = Convert.ToInt32(row["Phone"]);
                }
            }
            db.SaveChanges();
            LoadAllDataFromDb();
            MessageBox.Show("Изменения по сотрудникам сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ButtonDeleteEmployee_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedId(dataGridViewEmployees, "сотрудника");
            if (id == null) return;
            if (MessageBox.Show("Удалить выбранного сотрудника из БД?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var db = new masterskayaContext();
                var entity = db.employees.Find(id.Value);
                if (entity != null)
                {
                    db.employees.Remove(entity);
                    db.SaveChanges();
                    LoadAllDataFromDb();
                }
            }
        }
        private void ButtonAddService_Click(object? sender, EventArgs e)
        {
            using var form = new FormServiceAdd();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                using var db = new masterskayaContext();
                db.services.Add(new service
                {
                    name = form.ServiceName,
                    description = form.ServiceDescription,
                    price = form.ServicePrice
                });
                db.SaveChanges();
                LoadAllDataFromDb();
            }
        }
        private void ButtonSaveService_Click(object? sender, EventArgs e)
        {
            FlushGridEdit(dataGridViewServices);
            using var db = new masterskayaContext();
            foreach (DataRow row in servicesTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["Id"]);
                var entity = db.services.Find(id);
                if (entity != null)
                {
                    entity.name = row["Name"]?.ToString() ?? "";
                    entity.description = row["Description"]?.ToString() ?? "";
                    entity.price = Convert.ToInt32(row["Price"]);
                }
            }
            db.SaveChanges();
            LoadAllDataFromDb();
            MessageBox.Show("Изменения по услугам сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ButtonDeleteService_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedId(dataGridViewServices, "услугу");
            if (id == null) return;
            if (MessageBox.Show("Удалить выбранную услугу из БД?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var db = new masterskayaContext();
                var entity = db.services.Find(id.Value);
                if (entity != null)
                {
                    db.services.Remove(entity);
                    db.SaveChanges();
                    LoadAllDataFromDb();
                }
            }
        }
        private void ButtonAddOrder_Click(object? sender, EventArgs e)
        {
            using var db = new masterskayaContext();
            using var form = new FormOrderAdd(db.cars.ToList(), db.employees.ToList(), db.services.ToList());
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                db.orders.Add(new order
                {
                    final_price = form.OrderTotalPrice,
                    id_car = form.OrderCarId,
                    id_empl = form.OrderEmployeeId,
                    id_service = form.OrderServiceId
                });
                db.SaveChanges();
                LoadAllDataFromDb();
            }
        }
        private void ButtonSaveOrder_Click(object? sender, EventArgs e)
        {
            FlushGridEdit(dataGridViewOrders);
            using var db = new masterskayaContext();
            foreach (DataRow row in ordersTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row["Id"]);
                var entity = db.orders.Find(id);
                if (entity != null)
                {
                    entity.final_price = Convert.ToInt32(row["TotalPrice"]);
                }
            }
            db.SaveChanges();
            LoadAllDataFromDb();
            MessageBox.Show("Изменения по заказам сохранены в БД!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void ButtonDeleteOrder_Click(object? sender, EventArgs e)
        {
            int? id = GetSelectedId(dataGridViewOrders, "заказ");
            if (id == null) return;
            if (MessageBox.Show("Удалить выбранный заказ из БД?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var db = new masterskayaContext();
                var entity = db.orders.Find(id.Value);
                if (entity != null)
                {
                    db.orders.Remove(entity);
                    db.SaveChanges();
                    LoadAllDataFromDb();
                }
            }
        }
    }
}