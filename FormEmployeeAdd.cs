using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace masterskayaAppWinForms
{
    public partial class FormEmployeeAdd : Form
    {
        public string EmpLastName => textBoxLastName.Text;
        public string EmpFirstName => textBoxFirstName.Text;
        public string EmpMiddleName => textBoxMiddleName.Text;
        public string EmpPosition => textBoxPosition.Text;
        public string EmpPhone => textBoxPhone.Text;

        public FormEmployeeAdd()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName.Text) || string.IsNullOrWhiteSpace(textBoxPosition.Text))
            {
                MessageBox.Show("Введите фамилию и должность сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
