
using System;
using System.Windows.Forms;
using ScholarshipTrackerSystem.BusinessLogic;

namespace WinFormsApp2
{
    public partial class LoginForm : Form
    {
        private AdminAuthenticationLogic adminAuth =
            new AdminAuthenticationLogic();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (adminAuth.Login(username, password))
            {
                MessageBox.Show(
                    "Login successful! Welcome, Admin.",
                    "Login Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                AdminDashboardForm dashboard = new AdminDashboardForm();
                dashboard.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "This system is restricted to administrators.",
                "Admin Access Only",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
