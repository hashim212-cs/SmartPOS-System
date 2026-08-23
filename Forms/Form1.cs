using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SmartPOS_System.Database;
using SmartPOS_System.Forms;

namespace SmartPOS_System.Forms
{
    public partial class Form1 : Form
    {
        // Simple SQLite Database connection string
        private readonly string connectionString = "Data Source=SmartPOS.db;Version=3;";
        private readonly string currentUserRole;

        public Form1(string userRole = "Admin")
        {
            InitializeComponent();
            currentUserRole = userRole;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Create database file and tables on first run
            InitializeDatabase();

            // Open with Inventory Panel visible by default
            ShowPanel(panelInventory);

            // Load data into both DataGridViews
            LoadInventoryData();
            LoadSalesRecords();

            // Load products into sales ComboBox
            LoadProductsIntoComboBox();

            // Role-based access: only admins can open user management.
            btnNavUsers.Enabled = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        // ==========================================
        // Database & Setup Operations
        // ==========================================
        private void InitializeDatabase()
        {
            // Auto create database file if it doesn't exist
            if (!File.Exists("SmartPOS.db"))
            {
                SQLiteConnection.CreateFile("SmartPOS.db");
            }

            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();

                // 1. Create Products Table
                string createProductsTable = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductName TEXT NOT NULL,
                        ProductID TEXT NOT NULL UNIQUE,
                        Category TEXT,
                        Quantity INTEGER,
                        Price REAL
                    );";

                // 2. Create Sales Table
                string createSalesTable = @"
                    CREATE TABLE IF NOT EXISTS Sales (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CustomerName TEXT,
                        ProductName TEXT,
                        Quantity INTEGER,
                        TotalAmount REAL,
                        SaleDate TEXT
                    );";

                using (SQLiteCommand cmd = new SQLiteCommand(createProductsTable, con))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(createSalesTable, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            new UserRepository().EnsureUsersTableAndSeed();
        }

        // ==========================================
        // Navigation Logics (Hiding & Showing Panels)
        // ==========================================
        private void ShowPanel(Panel panelToShow)
        {
            // Hide all sub panels
            panelInventory.Visible = false;
            panelSales.Visible = false;
            panelRecords.Visible = false;

            // Make chosen panel visible and bring to front
            panelToShow.Visible = true;
            panelToShow.BringToFront();
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            ShowPanel(panelInventory);
            LoadInventoryData(); // Refresh inventory data view
        }

        private void btnNavSales_Click(object sender, EventArgs e)
        {
            ShowPanel(panelSales);
            LoadProductsIntoComboBox();
        }

        private void btnNavRecords_Click(object sender, EventArgs e)
        {
            ShowPanel(panelRecords);
            LoadSalesRecords(); // Refresh sales history records
        }

        // ==========================================
        // 📦 Inventory Section Logic
        // ==========================================
        private void LoadInventoryData()
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM Products";
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvInventory.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInvAdd_Click(object sender, EventArgs e)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(txtInvProductID.Text) || string.IsNullOrWhiteSpace(txtInvProductName.Text))
            {
                MessageBox.Show("Product ID and Product Name cannot be empty!", "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO Products (ProductName, ProductID, Category, Quantity, Price) VALUES (@name, @id, @category, @qty, @price)";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtInvProductName.Text);
                        cmd.Parameters.AddWithValue("@id", txtInvProductID.Text);
                        cmd.Parameters.AddWithValue("@category", txtInvCategory.Text);
                        cmd.Parameters.AddWithValue("@qty", int.TryParse(txtInvQuantity.Text, out int qty) ? qty : 0);
                        cmd.Parameters.AddWithValue("@price", double.TryParse(txtInvPrice.Text, out double price) ? price : 0.0);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("New Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadInventoryData();
                btnInvClear_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInvUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvProductID.Text))
            {
                MessageBox.Show("Please specify the Product ID to update.", "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE Products SET ProductName = @name, Category = @category, Quantity = @qty, Price = @price WHERE ProductID = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtInvProductID.Text);
                        cmd.Parameters.AddWithValue("@name", txtInvProductName.Text);
                        cmd.Parameters.AddWithValue("@category", txtInvCategory.Text);
                        cmd.Parameters.AddWithValue("@qty", int.TryParse(txtInvQuantity.Text, out int qty) ? qty : 0);
                        cmd.Parameters.AddWithValue("@price", double.TryParse(txtInvPrice.Text, out double price) ? price : 0.0);

                        int rowsUpdated = cmd.ExecuteNonQuery();
                        if (rowsUpdated > 0)
                        {
                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadInventoryData();
                            btnInvClear_Click(this, EventArgs.Empty);
                        }
                        else
                        {
                            MessageBox.Show("Product ID not found in database.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInvDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvProductID.Text))
            {
                MessageBox.Show("Please enter the Product ID to delete.", "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM Products WHERE ProductID = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtInvProductID.Text);

                        int rowsDeleted = cmd.ExecuteNonQuery();
                        if (rowsDeleted > 0)
                        {
                            MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadInventoryData();
                            btnInvClear_Click(this, EventArgs.Empty);
                        }
                        else
                        {
                            MessageBox.Show("Product ID not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInvSearch_Click(object sender, EventArgs e)
        {
            // Allow search by ProductID OR ProductName
            if (string.IsNullOrWhiteSpace(txtInvProductID.Text) && string.IsNullOrWhiteSpace(txtInvProductName.Text))
            {
                MessageBox.Show("Please enter a Product ID or Product Name to search.", "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM Products WHERE ProductID = @id OR ProductName LIKE @name";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtInvProductID.Text);
                        cmd.Parameters.AddWithValue("@name", "%" + txtInvProductName.Text + "%");

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtInvProductID.Text = reader["ProductID"]?.ToString() ?? "";
                                txtInvProductName.Text = reader["ProductName"]?.ToString() ?? "";
                                txtInvCategory.Text = reader["Category"]?.ToString() ?? "";
                                txtInvQuantity.Text = reader["Quantity"]?.ToString() ?? "";
                                txtInvPrice.Text = reader["Price"]?.ToString() ?? "";
                                MessageBox.Show("Product matched and loaded!", "Search Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("No matching products found.", "No Match", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInvClear_Click(object sender, EventArgs e)
        {
            txtInvProductID.Clear();
            txtInvProductName.Clear();
            txtInvCategory.Clear();
            txtInvQuantity.Clear();
            txtInvPrice.Clear();
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Selected row fills inputs
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                txtInvProductID.Text = row.Cells["ProductID"].Value?.ToString() ?? "";
                txtInvProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
                txtInvCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
                txtInvQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
                txtInvPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
            }
        }

        // ==========================================
        // 🛒 Customers/Sales Section Logic
        // ==========================================
        private void LoadProductsIntoComboBox()
        {
            try
            {
                cmbSalesProduct.Items.Clear();
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ProductName FROM Products";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbSalesProduct.Items.Add(reader["ProductName"]?.ToString() ?? "");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSalesProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSalesProduct.SelectedItem == null)
            {
                txtSalesStock.Clear();
                txtSalesPrice.Clear();
                return;
            }

            string selectedProduct = cmbSalesProduct.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrEmpty(selectedProduct)) return;

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Quantity, Price FROM Products WHERE ProductName = @name LIMIT 1";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", selectedProduct);
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtSalesStock.Text = reader["Quantity"].ToString();
                                txtSalesPrice.Text = reader["Price"].ToString();
                                txtSalesTotal.Clear(); // Clear old calculation
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalesCalc_Click(object sender, EventArgs e)
        {
            // Simple bill formula logic: Quantity * Price
            if (string.IsNullOrWhiteSpace(txtSalesQuantity.Text))
            {
                MessageBox.Show("Please enter the Quantity first.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSalesProduct.SelectedItem == null || string.IsNullOrWhiteSpace(txtSalesPrice.Text))
            {
                MessageBox.Show("Please select a Product first to load the price.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int quantity = int.Parse(txtSalesQuantity.Text);
                if (quantity <= 0)
                {
                    MessageBox.Show("Quantity must be a positive number greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double price = double.Parse(txtSalesPrice.Text);
                double total = quantity * price;

                txtSalesTotal.Text = total.ToString("0.00");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid numeric values for Quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalesSave_Click(object sender, EventArgs e)
        {
            // Prevent empty fields
            if (string.IsNullOrWhiteSpace(txtSalesCustomer.Text))
            {
                MessageBox.Show("Please enter Customer Name.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSalesProduct.SelectedItem == null || string.IsNullOrWhiteSpace(cmbSalesProduct.Text))
            {
                MessageBox.Show("Please select a Product from the dropdown.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSalesQuantity.Text))
            {
                MessageBox.Show("Please enter Quantity.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent negative/invalid quantity
            if (!int.TryParse(txtSalesQuantity.Text, out int quantitySold) || quantitySold <= 0)
            {
                MessageBox.Show("Quantity must be a positive number greater than zero.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string productName = cmbSalesProduct.Text;
                double price = 0.0;
                int currentStock = 0;
                bool productExists = false;

                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();

                    // Check if stock quantity exists
                    string findProductQuery = "SELECT Quantity, Price FROM Products WHERE ProductName = @name LIMIT 1";
                    using (SQLiteCommand findCmd = new SQLiteCommand(findProductQuery, con))
                    {
                        findCmd.Parameters.AddWithValue("@name", productName);
                        using (SQLiteDataReader reader = findCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentStock = Convert.ToInt32(reader["Quantity"]);
                                price = Convert.ToDouble(reader["Price"]);
                                productExists = true;
                            }
                        }
                    }

                    if (!productExists)
                    {
                        MessageBox.Show("Product not found in Inventory database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Check if stock quantity exists
                    // If sale quantity > available quantity: Show MessageBox: "Insufficient Stock"
                    if (quantitySold > currentStock)
                    {
                        MessageBox.Show("Insufficient Stock", "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Calculate Total
                    double totalAmount = quantitySold * price;
                    txtSalesTotal.Text = totalAmount.ToString("0.00");
                    string saleDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    // Save sale record normally
                    string insertSaleQuery = @"
                        INSERT INTO Sales (CustomerName, ProductName, Quantity, TotalAmount, SaleDate)
                        VALUES (@custName, @prodName, @qty, @total, @date)";

                    using (SQLiteCommand cmd = new SQLiteCommand(insertSaleQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@custName", txtSalesCustomer.Text);
                        cmd.Parameters.AddWithValue("@prodName", productName);
                        cmd.Parameters.AddWithValue("@qty", quantitySold);
                        cmd.Parameters.AddWithValue("@total", totalAmount);
                        cmd.Parameters.AddWithValue("@date", saleDate);

                        cmd.ExecuteNonQuery();
                    }

                    // Automatically reduce inventory quantity
                    string deductStockQuery = "UPDATE Products SET Quantity = Quantity - @qty WHERE ProductName = @name";
                    using (SQLiteCommand deductCmd = new SQLiteCommand(deductStockQuery, con))
                    {
                        deductCmd.Parameters.AddWithValue("@qty", quantitySold);
                        deductCmd.Parameters.AddWithValue("@name", productName);
                        deductCmd.ExecuteNonQuery();
                    }
                }

                // Show Receipt/Success Box
                string billDetails = "--- CUSTOMER RECEIPT ---\n\n" +
                                     "Customer: " + txtSalesCustomer.Text + "\n" +
                                     "Product: " + productName + "\n" +
                                     "Quantity: " + quantitySold + "\n" +
                                     "Total Paid: $" + (quantitySold * price).ToString("0.00") + "\n" +
                                     "------------------------\n" +
                                     "Sale saved successfully!";

                MessageBox.Show(billDetails, "Bill Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Auto Refresh:
                // - Inventory DataGridView updates automatically after sale
                // - Sales Record updates automatically
                LoadInventoryData();
                LoadSalesRecords();
                LoadProductsIntoComboBox(); // Refresh stock in dropdown list too

                btnSalesClear_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalesClear_Click(object sender, EventArgs e)
        {
            txtSalesCustomer.Clear();
            cmbSalesProduct.SelectedIndex = -1;
            cmbSalesProduct.Text = "";
            txtSalesStock.Clear();
            txtSalesQuantity.Clear();
            txtSalesPrice.Clear();
            txtSalesTotal.Clear();
        }


        // ==========================================
        // 📊 Sales Records Section Logic
        // ==========================================
        private void LoadSalesRecords(string searchText = "")
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    // Maps columns nicely to match requested labels: Bill Number (Id), Customer Name, Product Name, Quantity, Total Amount, Date
                    string query = "SELECT Id AS [Bill Number], CustomerName AS [Customer Name], ProductName AS [Product Name], Quantity AS [Quantity Sold], TotalAmount AS [Total Amount], SaleDate AS [Date] FROM Sales";
                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        query += " WHERE CustomerName LIKE @search OR ProductName LIKE @search";
                    }

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchText + "%");
                        }
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvSalesRecords.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load sales history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            using UserManagementForm form = new UserManagementForm();
            form.ShowDialog(this);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            using LowStockReportForm form = new LowStockReportForm();
            form.ShowDialog(this);
        }

        private void btnRecordsSearch_Click(object sender, EventArgs e)
        {
            LoadSalesRecords(txtRecordsSearch.Text.Trim());
        }

        private void btnRecordsExport_Click(object sender, EventArgs e)
        {
            if (dgvSalesRecords.Rows.Count == 0)
            {
                MessageBox.Show("No records available for export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"SalesRecords_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < dgvSalesRecords.Columns.Count; i++)
            {
                sb.Append(dgvSalesRecords.Columns[i].HeaderText);
                if (i < dgvSalesRecords.Columns.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvSalesRecords.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i < dgvSalesRecords.Columns.Count; i++)
                {
                    sb.Append(row.Cells[i].Value?.ToString()?.Replace(",", " ") ?? string.Empty);
                    if (i < dgvSalesRecords.Columns.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.AppendLine();
            }

            File.WriteAllText(dialog.FileName, sb.ToString());
            MessageBox.Show("Sales records exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Shut down entire app when dashboard is closed
        }
    }
}
