using masterskayaAppWinForms.Data;

namespace masterskayaAppWinForms
{
    public partial class FormCarAdd : Form
    {
        public string CarBrand => textBoxBrand.Text.Trim();
        public int ClientId => comboBoxClient.SelectedValue is int id ? id : 1;
        public string CarNumber => textBoxNumber.Text.Trim();
        public int CarYear => int.TryParse(textBoxYear.Text, out int v) ? v : 2024;
        public int CarModel => int.TryParse(textBoxModel.Text, out int v) ? v : 1;

        internal FormCarAdd(List<client> clientsList)
        {
            InitializeComponent();

            var items = clientsList.Select(c => new
            {
                Id = c.id_client,
                FullName = $"{c.LastName} {c.FirstName}"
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
