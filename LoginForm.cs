using System;
using System.Windows.Forms;

namespace ScottishGlen
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin1_Click(object sender, EventArgs e)
        {
            string email = txtEmail1.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email.");
                return;
            }


            Employee employee = new Employee
            {
                EmployeeID = 1,
                DepartmentID = 1,
                FirstName = "Test",
                LastName = "User",
                Email = email
            };


            Session.EmployeeID = employee.EmployeeID;
            Session.DepartmentID = employee.DepartmentID;

            // Open main system
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Hide();
        }

    }
}
