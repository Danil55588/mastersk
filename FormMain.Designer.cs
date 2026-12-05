namespace masterskayaAppWinForms
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabCars = new TabPage();
            buttonSearchCars = new Button();
            textBoxSearchCars = new TextBox();
            label2 = new Label();
            buttonSaveCar = new Button();
            buttonDeleteCar = new Button();
            buttonAddCar = new Button();
            dataGridViewCars = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Brand = new DataGridViewTextBoxColumn();
            Clientid = new DataGridViewTextBoxColumn();
            Number = new DataGridViewTextBoxColumn();
            Year = new DataGridViewTextBoxColumn();
            Model = new DataGridViewTextBoxColumn();
            tabClients = new TabPage();
            buttonSearchClients = new Button();
            label3 = new Label();
            textBoxSearchClients = new TextBox();
            buttonSaveClient = new Button();
            buttonDeleteClient = new Button();
            buttonAddClient = new Button();
            dataGridViewClients = new DataGridView();
            Id_client = new DataGridViewTextBoxColumn();
            FirstName = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            MidName = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            tabEmployees = new TabPage();
            buttonSearchEmployees = new Button();
            textBoxSearchEmployees = new TextBox();
            label4 = new Label();
            buttonSaveEmployees = new Button();
            buttonDeleteEmployees = new Button();
            buttonAddEmployees = new Button();
            dataGridViewEmployees = new DataGridView();
            Id_employee = new DataGridViewTextBoxColumn();
            Position = new DataGridViewTextBoxColumn();
            Phonee = new DataGridViewTextBoxColumn();
            FirstNamee = new DataGridViewTextBoxColumn();
            LastNamee = new DataGridViewTextBoxColumn();
            MidNamee = new DataGridViewTextBoxColumn();
            tabServices = new TabPage();
            buttonSearchServices = new Button();
            textBoxSearchServices = new TextBox();
            label5 = new Label();
            buttonSaveService = new Button();
            buttonDeleteService = new Button();
            buttonAddService = new Button();
            dataGridViewServices = new DataGridView();
            Id_service = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            tabOrders = new TabPage();
            buttonSearchOrders = new Button();
            textBoxSearchOrders = new TextBox();
            label1 = new Label();
            buttonSaveOrder = new Button();
            buttonDeleteOrder = new Button();
            buttonAddOrder = new Button();
            dataGridViewOrders = new DataGridView();
            Id_order = new DataGridViewTextBoxColumn();
            Final_price = new DataGridViewTextBoxColumn();
            CarId = new DataGridViewTextBoxColumn();
            Idemployee = new DataGridViewTextBoxColumn();
            Idservice = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            tabControl1.SuspendLayout();
            tabCars.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCars).BeginInit();
            tabClients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).BeginInit();
            tabEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            tabServices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewServices).BeginInit();
            tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabCars);
            tabControl1.Controls.Add(tabClients);
            tabControl1.Controls.Add(tabEmployees);
            tabControl1.Controls.Add(tabServices);
            tabControl1.Controls.Add(tabOrders);
            tabControl1.Location = new Point(12, 31);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1058, 560);
            tabControl1.TabIndex = 0;
            // 
            // tabCars
            // 
            tabCars.Controls.Add(buttonSearchCars);
            tabCars.Controls.Add(textBoxSearchCars);
            tabCars.Controls.Add(label2);
            tabCars.Controls.Add(buttonSaveCar);
            tabCars.Controls.Add(buttonDeleteCar);
            tabCars.Controls.Add(buttonAddCar);
            tabCars.Controls.Add(dataGridViewCars);
            tabCars.Location = new Point(4, 29);
            tabCars.Name = "tabCars";
            tabCars.Padding = new Padding(3);
            tabCars.Size = new Size(1050, 527);
            tabCars.TabIndex = 0;
            tabCars.Text = "Автомобили";
            tabCars.UseVisualStyleBackColor = true;
            // 
            // buttonSearchCars
            // 
            buttonSearchCars.Location = new Point(733, 46);
            buttonSearchCars.Name = "buttonSearchCars";
            buttonSearchCars.Size = new Size(94, 29);
            buttonSearchCars.TabIndex = 6;
            buttonSearchCars.Text = "Найти";
            buttonSearchCars.UseVisualStyleBackColor = true;
            // 
            // textBoxSearchCars
            // 
            textBoxSearchCars.Location = new Point(590, 47);
            textBoxSearchCars.Name = "textBoxSearchCars";
            textBoxSearchCars.Size = new Size(122, 27);
            textBoxSearchCars.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(521, 49);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 4;
            label2.Text = "Поиск";
            // 
            // buttonSaveCar
            // 
            buttonSaveCar.Location = new Point(233, 37);
            buttonSaveCar.Name = "buttonSaveCar";
            buttonSaveCar.Size = new Size(120, 35);
            buttonSaveCar.TabIndex = 3;
            buttonSaveCar.Text = "Сохранить";
            buttonSaveCar.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteCar
            // 
            buttonDeleteCar.Location = new Point(117, 37);
            buttonDeleteCar.Name = "buttonDeleteCar";
            buttonDeleteCar.Size = new Size(120, 35);
            buttonDeleteCar.TabIndex = 2;
            buttonDeleteCar.Text = "Удалить";
            buttonDeleteCar.UseVisualStyleBackColor = true;
            // 
            // buttonAddCar
            // 
            buttonAddCar.Location = new Point(0, 37);
            buttonAddCar.Name = "buttonAddCar";
            buttonAddCar.Size = new Size(120, 35);
            buttonAddCar.TabIndex = 1;
            buttonAddCar.Text = "Добавить";
            buttonAddCar.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCars
            // 
            dataGridViewCars.AllowUserToAddRows = false;
            dataGridViewCars.AllowUserToDeleteRows = false;
            dataGridViewCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCars.Columns.AddRange(new DataGridViewColumn[] { Id, Brand, Clientid, Number, Year, Model });
            dataGridViewCars.Location = new Point(0, 78);
            dataGridViewCars.MultiSelect = false;
            dataGridViewCars.Name = "dataGridViewCars";
            dataGridViewCars.RowHeadersWidth = 51;
            dataGridViewCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCars.Size = new Size(1050, 468);
            dataGridViewCars.TabIndex = 0;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id машины";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            // 
            // Brand
            // 
            Brand.DataPropertyName = "Brand";
            Brand.HeaderText = "Марка";
            Brand.MinimumWidth = 6;
            Brand.Name = "Brand";
            // 
            // Clientid
            // 
            Clientid.DataPropertyName = "ClientId";
            Clientid.HeaderText = "Id клиента";
            Clientid.MinimumWidth = 6;
            Clientid.Name = "Clientid";
            // 
            // Number
            // 
            Number.DataPropertyName = "Number";
            Number.HeaderText = "Номер";
            Number.MinimumWidth = 6;
            Number.Name = "Number";
            // 
            // Year
            // 
            Year.DataPropertyName = "Year";
            Year.HeaderText = "Год";
            Year.MinimumWidth = 6;
            Year.Name = "Year";
            // 
            // Model
            // 
            Model.DataPropertyName = "Model";
            Model.HeaderText = "Модель";
            Model.MinimumWidth = 6;
            Model.Name = "Model";
            // 
            // tabClients
            // 
            tabClients.Controls.Add(buttonSearchClients);
            tabClients.Controls.Add(label3);
            tabClients.Controls.Add(textBoxSearchClients);
            tabClients.Controls.Add(buttonSaveClient);
            tabClients.Controls.Add(buttonDeleteClient);
            tabClients.Controls.Add(buttonAddClient);
            tabClients.Controls.Add(dataGridViewClients);
            tabClients.Location = new Point(4, 29);
            tabClients.Name = "tabClients";
            tabClients.Padding = new Padding(3);
            tabClients.Size = new Size(1050, 527);
            tabClients.TabIndex = 1;
            tabClients.Text = "Клиенты";
            tabClients.UseVisualStyleBackColor = true;
            // 
            // buttonSearchClients
            // 
            buttonSearchClients.Location = new Point(806, 84);
            buttonSearchClients.Name = "buttonSearchClients";
            buttonSearchClients.Size = new Size(94, 29);
            buttonSearchClients.TabIndex = 9;
            buttonSearchClients.Text = "Найти";
            buttonSearchClients.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(600, 87);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 8;
            label3.Text = "Поиск";
            // 
            // textBoxSearchClients
            // 
            textBoxSearchClients.Location = new Point(675, 84);
            textBoxSearchClients.Name = "textBoxSearchClients";
            textBoxSearchClients.Size = new Size(125, 27);
            textBoxSearchClients.TabIndex = 7;
            // 
            // buttonSaveClient
            // 
            buttonSaveClient.Location = new Point(252, 76);
            buttonSaveClient.Name = "buttonSaveClient";
            buttonSaveClient.Size = new Size(120, 35);
            buttonSaveClient.TabIndex = 4;
            buttonSaveClient.Text = "Сохранить";
            buttonSaveClient.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteClient
            // 
            buttonDeleteClient.Location = new Point(126, 76);
            buttonDeleteClient.Name = "buttonDeleteClient";
            buttonDeleteClient.Size = new Size(120, 35);
            buttonDeleteClient.TabIndex = 3;
            buttonDeleteClient.Text = "Удалить";
            buttonDeleteClient.UseVisualStyleBackColor = true;
            // 
            // buttonAddClient
            // 
            buttonAddClient.Location = new Point(0, 76);
            buttonAddClient.Name = "buttonAddClient";
            buttonAddClient.Size = new Size(120, 35);
            buttonAddClient.TabIndex = 2;
            buttonAddClient.Text = "Добавить";
            buttonAddClient.UseVisualStyleBackColor = true;
            // 
            // dataGridViewClients
            // 
            dataGridViewClients.AllowUserToAddRows = false;
            dataGridViewClients.AllowUserToDeleteRows = false;
            dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClients.Columns.AddRange(new DataGridViewColumn[] { Id_client, FirstName, LastName, MidName, Phone });
            dataGridViewClients.Location = new Point(3, 117);
            dataGridViewClients.MultiSelect = false;
            dataGridViewClients.Name = "dataGridViewClients";
            dataGridViewClients.RowHeadersWidth = 51;
            dataGridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClients.Size = new Size(1054, 389);
            dataGridViewClients.TabIndex = 0;
            // 
            // Id_client
            // 
            Id_client.DataPropertyName = "Id";
            Id_client.HeaderText = "Id клиента";
            Id_client.MinimumWidth = 6;
            Id_client.Name = "Id_client";
            // 
            // FirstName
            // 
            FirstName.DataPropertyName = "FirstName";
            FirstName.HeaderText = "Имя";
            FirstName.MinimumWidth = 6;
            FirstName.Name = "FirstName";
            // 
            // LastName
            // 
            LastName.DataPropertyName = "LastName";
            LastName.HeaderText = "Фамилия";
            LastName.MinimumWidth = 6;
            LastName.Name = "LastName";
            // 
            // MidName
            // 
            MidName.DataPropertyName = "MiddleName";
            MidName.HeaderText = "Отчество";
            MidName.MinimumWidth = 6;
            MidName.Name = "MidName";
            // 
            // Phone
            // 
            Phone.DataPropertyName = "Phone";
            Phone.HeaderText = "телефон";
            Phone.MinimumWidth = 6;
            Phone.Name = "Phone";
            // 
            // tabEmployees
            // 
            tabEmployees.Controls.Add(buttonSearchEmployees);
            tabEmployees.Controls.Add(textBoxSearchEmployees);
            tabEmployees.Controls.Add(label4);
            tabEmployees.Controls.Add(buttonSaveEmployees);
            tabEmployees.Controls.Add(buttonDeleteEmployees);
            tabEmployees.Controls.Add(buttonAddEmployees);
            tabEmployees.Controls.Add(dataGridViewEmployees);
            tabEmployees.Location = new Point(4, 29);
            tabEmployees.Name = "tabEmployees";
            tabEmployees.Padding = new Padding(3);
            tabEmployees.Size = new Size(1050, 527);
            tabEmployees.TabIndex = 2;
            tabEmployees.Text = "Сотрудники";
            tabEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonSearchEmployees
            // 
            buttonSearchEmployees.Location = new Point(799, 59);
            buttonSearchEmployees.Name = "buttonSearchEmployees";
            buttonSearchEmployees.Size = new Size(94, 29);
            buttonSearchEmployees.TabIndex = 7;
            buttonSearchEmployees.Text = "Найти";
            buttonSearchEmployees.UseVisualStyleBackColor = true;
            // 
            // textBoxSearchEmployees
            // 
            textBoxSearchEmployees.Location = new Point(671, 60);
            textBoxSearchEmployees.Name = "textBoxSearchEmployees";
            textBoxSearchEmployees.Size = new Size(122, 27);
            textBoxSearchEmployees.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(603, 63);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 5;
            label4.Text = "Поиск";
            // 
            // buttonSaveEmployees
            // 
            buttonSaveEmployees.Location = new Point(258, 56);
            buttonSaveEmployees.Name = "buttonSaveEmployees";
            buttonSaveEmployees.Size = new Size(120, 35);
            buttonSaveEmployees.TabIndex = 4;
            buttonSaveEmployees.Text = "Сохранить";
            buttonSaveEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteEmployees
            // 
            buttonDeleteEmployees.Location = new Point(132, 56);
            buttonDeleteEmployees.Name = "buttonDeleteEmployees";
            buttonDeleteEmployees.Size = new Size(120, 35);
            buttonDeleteEmployees.TabIndex = 3;
            buttonDeleteEmployees.Text = "Удалить";
            buttonDeleteEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonAddEmployees
            // 
            buttonAddEmployees.Location = new Point(6, 56);
            buttonAddEmployees.Name = "buttonAddEmployees";
            buttonAddEmployees.Size = new Size(120, 35);
            buttonAddEmployees.TabIndex = 2;
            buttonAddEmployees.Text = "Добавить";
            buttonAddEmployees.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.AllowUserToAddRows = false;
            dataGridViewEmployees.AllowUserToDeleteRows = false;
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Columns.AddRange(new DataGridViewColumn[] { Id_employee, Position, Phonee, FirstNamee, LastNamee, MidNamee });
            dataGridViewEmployees.Location = new Point(0, 97);
            dataGridViewEmployees.MultiSelect = false;
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersWidth = 51;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.Size = new Size(1050, 449);
            dataGridViewEmployees.TabIndex = 0;
            // 
            // Id_employee
            // 
            Id_employee.DataPropertyName = "Id";
            Id_employee.HeaderText = "Id сотрудника";
            Id_employee.MinimumWidth = 6;
            Id_employee.Name = "Id_employee";
            // 
            // Position
            // 
            Position.DataPropertyName = "Position";
            Position.HeaderText = "Должность";
            Position.MinimumWidth = 6;
            Position.Name = "Position";
            // 
            // Phonee
            // 
            Phonee.DataPropertyName = "Phone";
            Phonee.HeaderText = "Телефон";
            Phonee.MinimumWidth = 6;
            Phonee.Name = "Phonee";
            // 
            // FirstNamee
            // 
            FirstNamee.DataPropertyName = "FirstName";
            FirstNamee.HeaderText = "Имя";
            FirstNamee.MinimumWidth = 6;
            FirstNamee.Name = "FirstNamee";
            // 
            // LastNamee
            // 
            LastNamee.DataPropertyName = "LastName";
            LastNamee.HeaderText = "Фамилия";
            LastNamee.MinimumWidth = 6;
            LastNamee.Name = "LastNamee";
            // 
            // MidNamee
            // 
            MidNamee.DataPropertyName = "MiddleName";
            MidNamee.HeaderText = "Отчество";
            MidNamee.MinimumWidth = 6;
            MidNamee.Name = "MidNamee";
            // 
            // tabServices
            // 
            tabServices.Controls.Add(buttonSearchServices);
            tabServices.Controls.Add(textBoxSearchServices);
            tabServices.Controls.Add(label5);
            tabServices.Controls.Add(buttonSaveService);
            tabServices.Controls.Add(buttonDeleteService);
            tabServices.Controls.Add(buttonAddService);
            tabServices.Controls.Add(dataGridViewServices);
            tabServices.Location = new Point(4, 29);
            tabServices.Name = "tabServices";
            tabServices.Padding = new Padding(3);
            tabServices.Size = new Size(1050, 527);
            tabServices.TabIndex = 3;
            tabServices.Text = "Услуги";
            tabServices.UseVisualStyleBackColor = true;
            // 
            // buttonSearchServices
            // 
            buttonSearchServices.Location = new Point(785, 42);
            buttonSearchServices.Name = "buttonSearchServices";
            buttonSearchServices.Size = new Size(94, 29);
            buttonSearchServices.TabIndex = 7;
            buttonSearchServices.Text = "Найти";
            buttonSearchServices.UseVisualStyleBackColor = true;
            // 
            // textBoxSearchServices
            // 
            textBoxSearchServices.Location = new Point(632, 43);
            textBoxSearchServices.Name = "textBoxSearchServices";
            textBoxSearchServices.Size = new Size(122, 27);
            textBoxSearchServices.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(544, 41);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 5;
            label5.Text = "Поиск";
            // 
            // buttonSaveService
            // 
            buttonSaveService.Location = new Point(255, 34);
            buttonSaveService.Name = "buttonSaveService";
            buttonSaveService.Size = new Size(120, 35);
            buttonSaveService.TabIndex = 4;
            buttonSaveService.Text = "Сохранить";
            buttonSaveService.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteService
            // 
            buttonDeleteService.Location = new Point(129, 34);
            buttonDeleteService.Name = "buttonDeleteService";
            buttonDeleteService.Size = new Size(120, 35);
            buttonDeleteService.TabIndex = 3;
            buttonDeleteService.Text = "Удалить";
            buttonDeleteService.UseVisualStyleBackColor = true;
            // 
            // buttonAddService
            // 
            buttonAddService.Location = new Point(3, 34);
            buttonAddService.Name = "buttonAddService";
            buttonAddService.Size = new Size(120, 35);
            buttonAddService.TabIndex = 2;
            buttonAddService.Text = "Добавить";
            buttonAddService.UseVisualStyleBackColor = true;
            // 
            // dataGridViewServices
            // 
            dataGridViewServices.AllowUserToAddRows = false;
            dataGridViewServices.AllowUserToDeleteRows = false;
            dataGridViewServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewServices.Columns.AddRange(new DataGridViewColumn[] { Id_service, colName, Description, Price });
            dataGridViewServices.Location = new Point(0, 75);
            dataGridViewServices.MultiSelect = false;
            dataGridViewServices.Name = "dataGridViewServices";
            dataGridViewServices.RowHeadersWidth = 51;
            dataGridViewServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewServices.Size = new Size(1050, 471);
            dataGridViewServices.TabIndex = 0;
            // 
            // Id_service
            // 
            Id_service.DataPropertyName = "Id";
            Id_service.HeaderText = "ID услуги";
            Id_service.MinimumWidth = 6;
            Id_service.Name = "Id_service";
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Название";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            // 
            // Description
            // 
            Description.DataPropertyName = "Description";
            Description.HeaderText = "Описание";
            Description.MinimumWidth = 6;
            Description.Name = "Description";
            // 
            // Price
            // 
            Price.DataPropertyName = "Price";
            Price.HeaderText = "Цена";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            // 
            // tabOrders
            // 
            tabOrders.Controls.Add(buttonSearchOrders);
            tabOrders.Controls.Add(textBoxSearchOrders);
            tabOrders.Controls.Add(label1);
            tabOrders.Controls.Add(buttonSaveOrder);
            tabOrders.Controls.Add(buttonDeleteOrder);
            tabOrders.Controls.Add(buttonAddOrder);
            tabOrders.Controls.Add(dataGridViewOrders);
            tabOrders.Location = new Point(4, 29);
            tabOrders.Name = "tabOrders";
            tabOrders.Padding = new Padding(3);
            tabOrders.Size = new Size(1050, 527);
            tabOrders.TabIndex = 4;
            tabOrders.Text = "Заказы";
            tabOrders.UseVisualStyleBackColor = true;
            // 
            // buttonSearchOrders
            // 
            buttonSearchOrders.Location = new Point(764, 36);
            buttonSearchOrders.Name = "buttonSearchOrders";
            buttonSearchOrders.Size = new Size(94, 29);
            buttonSearchOrders.TabIndex = 7;
            buttonSearchOrders.Text = "Найти";
            buttonSearchOrders.UseVisualStyleBackColor = true;
            // 
            // textBoxSearchOrders
            // 
            textBoxSearchOrders.Location = new Point(625, 38);
            textBoxSearchOrders.Name = "textBoxSearchOrders";
            textBoxSearchOrders.Size = new Size(122, 27);
            textBoxSearchOrders.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(547, 35);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 5;
            label1.Text = "Поиск";
            // 
            // buttonSaveOrder
            // 
            buttonSaveOrder.Location = new Point(252, 29);
            buttonSaveOrder.Name = "buttonSaveOrder";
            buttonSaveOrder.Size = new Size(120, 35);
            buttonSaveOrder.TabIndex = 4;
            buttonSaveOrder.Text = "Сохранить";
            buttonSaveOrder.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteOrder
            // 
            buttonDeleteOrder.Location = new Point(126, 28);
            buttonDeleteOrder.Name = "buttonDeleteOrder";
            buttonDeleteOrder.Size = new Size(120, 35);
            buttonDeleteOrder.TabIndex = 3;
            buttonDeleteOrder.Text = "Удалить";
            buttonDeleteOrder.UseVisualStyleBackColor = true;
            // 
            // buttonAddOrder
            // 
            buttonAddOrder.Location = new Point(0, 28);
            buttonAddOrder.Name = "buttonAddOrder";
            buttonAddOrder.Size = new Size(120, 35);
            buttonAddOrder.TabIndex = 2;
            buttonAddOrder.Text = "Добавить";
            buttonAddOrder.UseVisualStyleBackColor = true;
            // 
            // dataGridViewOrders
            // 
            dataGridViewOrders.AllowUserToAddRows = false;
            dataGridViewOrders.AllowUserToDeleteRows = false;
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOrders.Columns.AddRange(new DataGridViewColumn[] { Id_order, Final_price, CarId, Idemployee, Idservice });
            dataGridViewOrders.Location = new Point(4, 73);
            dataGridViewOrders.MultiSelect = false;
            dataGridViewOrders.Name = "dataGridViewOrders";
            dataGridViewOrders.RowHeadersWidth = 51;
            dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOrders.Size = new Size(1050, 473);
            dataGridViewOrders.TabIndex = 0;
            // 
            // Id_order
            // 
            Id_order.DataPropertyName = "Id";
            Id_order.HeaderText = "Id заказа";
            Id_order.MinimumWidth = 6;
            Id_order.Name = "Id_order";
            // 
            // Final_price
            // 
            Final_price.DataPropertyName = "TotalPrice";
            Final_price.HeaderText = "Итоговая цена";
            Final_price.MinimumWidth = 6;
            Final_price.Name = "Final_price";
            // 
            // CarId
            // 
            CarId.DataPropertyName = "CarId";
            CarId.HeaderText = "Id машины";
            CarId.MinimumWidth = 6;
            CarId.Name = "CarId";
            // 
            // Idemployee
            // 
            Idemployee.DataPropertyName = "EmployeeId";
            Idemployee.HeaderText = "Id сотрудника";
            Idemployee.MinimumWidth = 6;
            Idemployee.Name = "Idemployee";
            // 
            // Idservice
            // 
            Idservice.DataPropertyName = "ServiceId";
            Idservice.HeaderText = "Id услуги";
            Idservice.MinimumWidth = 6;
            Idservice.Name = "Idservice";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1082, 28);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem3 });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(59, 24);
            toolStripMenuItem1.Text = "Файл";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem4 });
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(81, 24);
            toolStripMenuItem2.Text = "Справка";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(136, 26);
            toolStripMenuItem3.Text = "Выход";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(187, 26);
            toolStripMenuItem4.Text = "О программе";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 603);
            Controls.Add(menuStrip1);
            Controls.Add(tabControl1);
            MinimumSize = new Size(900, 550);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Автомастерская";
            tabControl1.ResumeLayout(false);
            tabCars.ResumeLayout(false);
            tabCars.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCars).EndInit();
            tabClients.ResumeLayout(false);
            tabClients.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClients).EndInit();
            tabEmployees.ResumeLayout(false);
            tabEmployees.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            tabServices.ResumeLayout(false);
            tabServices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewServices).EndInit();
            tabOrders.ResumeLayout(false);
            tabOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabCars;
        private TabPage tabClients;
        private TabPage tabEmployees;
        private TabPage tabServices;
        private TabPage tabOrders;
        private DataGridView dataGridViewCars;
        private DataGridView dataGridViewClients;
        private DataGridView dataGridViewEmployees;
        private DataGridView dataGridViewServices;
        private Button buttonAddCar;
        private DataGridView dataGridViewOrders;
        private Button buttonSaveCar;
        private Button buttonDeleteCar;
        private Button buttonSaveClient;
        private Button buttonDeleteClient;
        private Button buttonAddClient;
        private Button buttonSaveEmployees;
        private Button buttonDeleteEmployees;
        private Button buttonAddEmployees;
        private Button buttonSaveService;
        private Button buttonDeleteService;
        private Button buttonAddService;
        private Button buttonSaveOrder;
        private Button buttonDeleteOrder;
        private Button buttonAddOrder;
        private TextBox textBoxSearchCars;
        private Label label2;
        private Button buttonSearchCars;
        private Label label3;
        private TextBox textBoxSearchClients;
        private TextBox textBoxSearchEmployees;
        private Label label4;
        private TextBox textBoxSearchServices;
        private Label label5;
        private TextBox textBoxSearchOrders;
        private Label label1;
        private Button buttonSearchClients;
        private Button buttonSearchEmployees;
        private Button buttonSearchServices;
        private Button buttonSearchOrders;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Brand;
        private DataGridViewTextBoxColumn Clientid;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewTextBoxColumn Year;
        private DataGridViewTextBoxColumn Model;
        private DataGridViewTextBoxColumn Id_client;
        private DataGridViewTextBoxColumn FirstName;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewTextBoxColumn MidName;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Id_service;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Id_employee;
        private DataGridViewTextBoxColumn Position;
        private DataGridViewTextBoxColumn Phonee;
        private DataGridViewTextBoxColumn FirstNamee;
        private DataGridViewTextBoxColumn LastNamee;
        private DataGridViewTextBoxColumn MidNamee;
        private DataGridViewTextBoxColumn Id_order;
        private DataGridViewTextBoxColumn Final_price;
        private DataGridViewTextBoxColumn CarId;
        private DataGridViewTextBoxColumn Idemployee;
        private DataGridViewTextBoxColumn Idservice;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem4;
    }
}
