using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data;

namespace masterskayaAppWinForms
{
    public partial class FormOrderAdd : Form
    {
        public int OrderTotalPrice => int.TryParse(textBoxTotalPrice.Text, out int v) ? v : 0;
        public int OrderCarId => comboBoxCar.SelectedValue is int id ? id : 1;
        public string OrderCarName => comboBoxCar.Text;
        public int OrderEmployeeId => comboBoxEmployee.SelectedValue is int id ? id : 1;
        public string OrderEmployeeName => comboBoxEmployee.Text;
        public int OrderServiceId => comboBoxService.SelectedValue is int id ? id : 1;
        public string OrderServiceName => comboBoxService.Text;

        public FormOrderAdd(DataTable carsTable, DataTable employeesTable, DataTable servicesTable)
        {
            InitializeComponent();

            comboBoxCar.DataSource = carsTable.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => new { Id = r.Field<int>("Id"), Name = $"{r["Brand"]} ({r["Number"]})" })
                .ToList();
            comboBoxCar.DisplayMember = "Name";
            comboBoxCar.ValueMember = "Id";

            comboBoxEmployee.DataSource = employeesTable.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => new { Id = r.Field<int>("Id"), Name = $"{r["LastName"]} {r["FirstName"]}" })
                .ToList();
            comboBoxEmployee.DisplayMember = "Name";
            comboBoxEmployee.ValueMember = "Id";

            comboBoxService.DataSource = servicesTable.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => new { Id = r.Field<int>("Id"), Name = $"{r["Name"]}" })
                .ToList();
            comboBoxService.DisplayMember = "Name";
            comboBoxService.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTotalPrice.Text))
            {
                MessageBox.Show("Укажите итоговую цену заказа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
