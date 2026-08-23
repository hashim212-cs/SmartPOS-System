using System;
using System.Windows.Forms;
using SmartPOS_System.Database;

namespace SmartPOS_System.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            userRepository.EnsureUsersTableAndSeed();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = userRepository.Authenticate(txtUsername.Text.Trim(), txtPassword.Text);
            if (user == null)
            {
                MessageBox.Show("Invalid Username or Password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Login Successful! Role: {user.Role}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form1 dashboard = new Form1(user.Role);
            dashboard.Show();
            Hide();
        }
    }
}
