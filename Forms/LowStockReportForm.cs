using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SmartPOS_System.Forms
{
    /// <summary>
    /// Displays low stock items and supports CSV export.
    /// </summary>
    public class LowStockReportForm : Form
    {
        private readonly DataGridView dgvLowStock = new DataGridView();
        private readonly NumericUpDown nudThreshold = new NumericUpDown();

        public LowStockReportForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Low Stock Report";
            StartPosition = FormStartPosition.CenterParent;
            Width = 760;
            Height = 470;

            Label lbl = new Label { Text = "Low Stock Threshold:", Left = 20, Top = 20, Width = 150 };
            nudThreshold.Left = 175; nudThreshold.Top = 18; nudThreshold.Width = 80; nudThreshold.Minimum = 1; nudThreshold.Maximum = 1000; nudThreshold.Value = 10;
            Button btnLoad = new Button { Text = "Load Report", Left = 270, Top = 16, Width = 100 };
            Button btnExport = new Button { Text = "Export CSV", Left = 380, Top = 16, Width = 100 };

            dgvLowStock.Left = 20; dgvLowStock.Top = 55; dgvLowStock.Width = 700; dgvLowStock.Height = 350;
            dgvLowStock.ReadOnly = true;
            dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.AddRange(new Control[] { lbl, nudThreshold, btnLoad, btnExport, dgvLowStock });
            Load += (s, e) => LoadLowStockData();
            btnLoad.Click += (s, e) => LoadLowStockData();
            btnExport.Click += BtnExport_Click;
        }

        private void LoadLowStockData()
        {
            using SQLiteConnection con = new SQLiteConnection("Data Source=SmartPOS.db;Version=3;");
            con.Open();
            const string query = "SELECT ProductID, ProductName, Category, Quantity, Price FROM Products WHERE Quantity <= @threshold ORDER BY Quantity ASC";
            using SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, con);
            adapter.SelectCommand.Parameters.AddWithValue("@threshold", (int)nudThreshold.Value);
            DataTable table = new DataTable();
            adapter.Fill(table);
            dgvLowStock.DataSource = table;
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (dgvLowStock.Rows.Count == 0)
            {
                MessageBox.Show("No report data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"LowStockReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < dgvLowStock.Columns.Count; i++)
            {
                sb.Append(dgvLowStock.Columns[i].HeaderText);
                if (i < dgvLowStock.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvLowStock.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i < dgvLowStock.Columns.Count; i++)
                {
                    sb.Append(row.Cells[i].Value?.ToString()?.Replace(",", " ") ?? string.Empty);
                    if (i < dgvLowStock.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            File.WriteAllText(dialog.FileName, sb.ToString());
            MessageBox.Show("Report exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
