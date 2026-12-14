using masterskayaAppWinForms.Data;

namespace masterskayaAppWinForms
{
    public partial class FormOrderAdd : Form
    {
        public int OrderTotalPrice => int.TryParse(textBoxTotalPrice.Text, out int v) ? v : 0;
        public int OrderCarId => comboBoxCar.SelectedValue is int id ? id : 1;
        public int OrderEmployeeId => comboBoxEmployee.SelectedValue is int id ? id : 1;
        public int OrderServiceId => comboBoxService.SelectedValue is int id ? id : 1;

        internal FormOrderAdd(List<car> carsList, List<employee> employeesList, List<service> servicesList)
        {
            InitializeComponent();

            comboBoxCar.DataSource = carsList
                .Select(c => new { Id = c.id_car, Name = $"{c.brand} ({c.number})" })
                .ToList();
            comboBoxCar.DisplayMember = "Name";
            comboBoxCar.ValueMember = "Id";

            comboBoxEmployee.DataSource = employeesList
                .Select(e => new { Id = e.id_empl, Name = $"{e.LastName} {e.FirstName}" })
                .ToList();
            comboBoxEmployee.DisplayMember = "Name";
            comboBoxEmployee.ValueMember = "Id";

            comboBoxService.DataSource = servicesList
                .Select(s => new { Id = s.id_service, Name = s.name })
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
