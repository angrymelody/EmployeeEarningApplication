using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {

        private PartTimeEmployee employee;
        public frmComputeSalary()
        
        {
            InitializeComponent();
            employee = new PartTimeEmployee();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            try
            {
                employee.FirstName = txtFName.Text;
                employee.LastName = txtLName.Text;
                employee.Department = txtDepartment.Text;
                employee.JobTitle = txtJobTitle.Text;

                int hoursWorked = Convert.ToInt32(txtboxTotalhours.Text);
                double ratePerHour = Convert.ToDouble(txtboxRate.Text);

                employee.computeSalary(hoursWorked, ratePerHour);

                txtSalary.Text = employee.getSalary().ToString();
                txtFN.Text = txtFirstName.Text;
                txtLN.Text = txtboxLastName.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

       
