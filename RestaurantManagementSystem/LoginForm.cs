using System;
using System.Windows.Forms;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepository;

        public LoginForm()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = _userRepository.GetByUsernameAndPassword(username, password);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // LOGIN SUCCESS — OPEN DASHBOARD
            var dashboard = new MainForm(user);
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // optional – can stay empty
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // optional – code when the form loads
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // optional
        }
    }
}
