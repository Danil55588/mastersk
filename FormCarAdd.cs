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
    public partial class FormCarAdd : Form
    {
        public string CarBrand => textBoxBrand.Text;
        public int ClientId => comboBoxClient.SelectedValue is int id ? id : 1;
        public string ClientDisplayName => comboBoxClient.Text;
        public string CarNumber => textBoxNumber.Text;
        public int CarYear => int.TryParse(textBoxYear.Text, out int v) ? v : 2024;
        public int CarModel => int.TryParse(textBoxModel.Text, out int v) ? v : 1;

        public FormCarAdd(DataTable clientsTable)
        {
            InitializeComponent();

            var items = clientsTable.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Select(r => new
                {
                    Id = r.Field<int>("Id"),
                    FullName = $"{r["LastName"]} {r["FirstName"]}"
                }).ToList();

            comboBoxClient.DataSource = items;
            comboBoxClient.DisplayMember = "FullName";
            comboBoxClient.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxBrand.Text) || string.IsNullOrWhiteSpace(textBoxNumber.Text))
            {
                MessageBox.Show("Заполните марку и номер автомобиля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
