using System;
using System.Data;
using System.Windows.Forms;
using SmartPOS_System.Database;
using SmartPOS_System.Models;

namespace SmartPOS_System.Forms
{
    /// <summary>
    /// Provides CRUD and search features for system users.
    /// </summary>
    public class UserManagementForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly DataGridView dgvUsers = new DataGridView();
        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly ComboBox cmbRole = new ComboBox();
        private readonly TextBox txtSearch = new TextBox();

        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "User Management";
            StartPosition = FormStartPosition.CenterParent;
            Width = 820;
            Height = 520;

            Label lblId = new Label { Text = "ID", Left = 20, Top = 20, Width = 100 };
            txtId.Left = 120; txtId.Top = 18; txtId.Width = 180; txtId.ReadOnly = true;
            Label lblUsername = new Label { Text = "Username", Left = 20, Top = 55, Width = 100 };
            txtUsername.Left = 120; txtUsername.Top = 53; txtUsername.Width = 180;
            Label lblPassword = new Label { Text = "Password", Left = 20, Top = 90, Width = 100 };
            txtPassword.Left = 120; txtPassword.Top = 88; txtPassword.Width = 180;
            Label lblRole = new Label { Text = "Role", Left = 20, Top = 125, Width = 100 };
            cmbRole.Left = 120; cmbRole.Top = 123; cmbRole.Width = 180;
            cmbRole.Items.AddRange(new object[] { "Admin", "User" });
            cmbRole.SelectedIndex = 1;

            Button btnAdd = new Button { Text = "Add", Left = 20, Top = 160, Width = 85 };
            Button btnUpdate = new Button { Text = "Update", Left = 110, Top = 160, Width = 85 };
            Button btnDelete = new Button { Text = "Delete", Left = 200, Top = 160, Width = 85 };
            Button btnClear = new Button { Text = "Clear", Left = 290, Top = 160, Width = 85 };

            Label lblSearch = new Label { Text = "Search", Left = 350, Top = 20, Width = 70 };
            txtSearch.Left = 420; txtSearch.Top = 18; txtSearch.Width = 250;
            Button btnSearch = new Button { Text = "Filter", Left = 680, Top = 16, Width = 90 };

            dgvUsers.Left = 350; dgvUsers.Top = 55; dgvUsers.Width = 420; dgvUsers.Height = 380;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.AddRange(new Control[]
            {
                lblId, txtId, lblUsername, txtUsername, lblPassword, txtPassword, lblRole, cmbRole,
                btnAdd, btnUpdate, btnDelete, btnClear, lblSearch, txtSearch, btnSearch, dgvUsers
            });

            Load += UserManagementForm_Load;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();
            btnSearch.Click += (s, e) => LoadUsers(txtSearch.Text.Trim());
            dgvUsers.CellClick += DgvUsers_CellClick;
        }

        private void UserManagementForm_Load(object? sender, EventArgs e)
        {
            userRepository.EnsureUsersTableAndSeed();
            LoadUsers();
        }

        private void LoadUsers(string search = "")
        {
            DataTable table = userRepository.GetUsers(search);
            dgvUsers.DataSource = table;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) return;
            userRepository.AddUser(new User { Username = txtUsername.Text.Trim(), Password = txtPassword.Text, Role = cmbRole.Text });
            LoadUsers();
            ClearInputs();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            int rows = userRepository.UpdateUser(new User { Id = id, Username = txtUsername.Text.Trim(), Password = txtPassword.Text, Role = cmbRole.Text });
            if (rows > 0) LoadUsers();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            DialogResult result = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            int rows = userRepository.SoftDeleteUser(id);
            if (rows > 0) LoadUsers();
            ClearInputs();
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            txtId.Text = row.Cells["Id"].Value?.ToString() ?? string.Empty;
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            cmbRole.Text = row.Cells["Role"].Value?.ToString() ?? "User";
            txtPassword.Clear();
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 1;
        }
    }
}
