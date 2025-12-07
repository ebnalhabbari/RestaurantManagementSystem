using System;
using System.Windows.Forms;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly TablesControl _tablesControl;

        public MainForm(User currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;
            _tablesControl = new TablesControl();

            // Show user info on the top-right label
            lblUserInfo.Text = $"Logged in as: {_currentUser.FullName} ({_currentUser.Role})";
        }

        // Helper to show a user control inside the content panel
        private void ShowInContent(Control control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }

        // ===== Paint events (empty, just for designer) =====
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panelContent_Paint(object sender, PaintEventArgs e) { }

        // ===== Label clicks (optional) =====
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblUserInfo_Click(object sender, EventArgs e) { }

        // ===== Left menu buttons =====
        private void btnTables_Click(object sender, EventArgs e)
        {
            // Open the tables management control
            ShowInContent(_tablesControl);
        }

        // Name MUST match the designer wiring for "New Order" button
        private void button2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Here we will open the New Order screen.",
                "New Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnKitchenScreen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Here we will open the Kitchen Screen.",
                "Kitchen", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Here we will open the Menu Management screen.",
                "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Here we will open the User Management screen.",
                "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
