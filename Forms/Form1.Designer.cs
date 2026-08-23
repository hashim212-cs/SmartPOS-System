using System.Windows.Forms;

namespace SmartPOS_System.Forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Main Layout Panels
        private Panel panelNav;
        private Panel panelContentContainer;

        // Navigation Buttons
        private Label lblNavTitle;
        private Button btnNavInventory;
        private Button btnNavSales;
        private Button btnNavRecords;
        private Button btnNavUsers;
        private Button btnNavReports;

        // Sub Panels (One for each section)
        private Panel panelInventory;
        private Panel panelSales;
        private Panel panelRecords;

        // --- Inventory Section Controls ---
        private Label lblInvHeader;
        private Label lblInvProductID;
        private Label lblInvProductName;
        private Label lblInvCategory;
        private Label lblInvQuantity;
        private Label lblInvPrice;
        private TextBox txtInvProductID;
        private TextBox txtInvProductName;
        private TextBox txtInvCategory;
        private TextBox txtInvQuantity;
        private TextBox txtInvPrice;
        private Button btnInvAdd;
        private Button btnInvUpdate;
        private Button btnInvDelete;
        private Button btnInvSearch;
        private Button btnInvClear;
        private DataGridView dgvInventory;

        // --- Customers/Sales Section Controls ---
        private Label lblSalesHeader;
        private Label lblSalesCustomer;
        private Label lblSalesProduct;
        private Label lblSalesQuantity;
        private Label lblSalesPrice;
        private Label lblSalesTotal;
        private TextBox txtSalesCustomer;
        private ComboBox cmbSalesProduct;
        private TextBox txtSalesQuantity;
        private TextBox txtSalesPrice;
        private TextBox txtSalesTotal;
        private Label lblSalesStock;
        private TextBox txtSalesStock;
        private Button btnSalesCalc;
        private Button btnSalesSave;
        private Button btnSalesClear;

        // --- Sales Records Section Controls ---
        private Label lblRecordsHeader;
        private DataGridView dgvSalesRecords;
        private TextBox txtRecordsSearch;
        private Button btnRecordsSearch;
        private Button btnRecordsExport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelNav = new System.Windows.Forms.Panel();
            this.lblNavTitle = new System.Windows.Forms.Label();
            this.btnNavInventory = new System.Windows.Forms.Button();
            this.btnNavSales = new System.Windows.Forms.Button();
            this.btnNavRecords = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            
            this.panelContentContainer = new System.Windows.Forms.Panel();
            
            // Sub Panels
            this.panelInventory = new System.Windows.Forms.Panel();
            this.panelSales = new System.Windows.Forms.Panel();
            this.panelRecords = new System.Windows.Forms.Panel();

            // Inventory Controls
            this.lblInvHeader = new System.Windows.Forms.Label();
            this.lblInvProductID = new System.Windows.Forms.Label();
            this.lblInvProductName = new System.Windows.Forms.Label();
            this.lblInvCategory = new System.Windows.Forms.Label();
            this.lblInvQuantity = new System.Windows.Forms.Label();
            this.lblInvPrice = new System.Windows.Forms.Label();
            this.txtInvProductID = new System.Windows.Forms.TextBox();
            this.txtInvProductName = new System.Windows.Forms.TextBox();
            this.txtInvCategory = new System.Windows.Forms.TextBox();
            this.txtInvQuantity = new System.Windows.Forms.TextBox();
            this.txtInvPrice = new System.Windows.Forms.TextBox();
            this.btnInvAdd = new System.Windows.Forms.Button();
            this.btnInvUpdate = new System.Windows.Forms.Button();
            this.btnInvDelete = new System.Windows.Forms.Button();
            this.btnInvSearch = new System.Windows.Forms.Button();
            this.btnInvClear = new System.Windows.Forms.Button();
            this.dgvInventory = new System.Windows.Forms.DataGridView();

            // Sales Controls
            this.lblSalesHeader = new System.Windows.Forms.Label();
            this.lblSalesCustomer = new System.Windows.Forms.Label();
            this.lblSalesProduct = new System.Windows.Forms.Label();
            this.lblSalesQuantity = new System.Windows.Forms.Label();
            this.lblSalesPrice = new System.Windows.Forms.Label();
            this.lblSalesTotal = new System.Windows.Forms.Label();
            this.txtSalesCustomer = new System.Windows.Forms.TextBox();
            this.cmbSalesProduct = new System.Windows.Forms.ComboBox();
            this.txtSalesQuantity = new System.Windows.Forms.TextBox();
            this.txtSalesPrice = new System.Windows.Forms.TextBox();
            this.txtSalesTotal = new System.Windows.Forms.TextBox();
            this.lblSalesStock = new System.Windows.Forms.Label();
            this.txtSalesStock = new System.Windows.Forms.TextBox();
            this.btnSalesCalc = new System.Windows.Forms.Button();
            this.btnSalesSave = new System.Windows.Forms.Button();
            this.btnSalesClear = new System.Windows.Forms.Button();

            // Sales Records Controls
            this.lblRecordsHeader = new System.Windows.Forms.Label();
            this.dgvSalesRecords = new System.Windows.Forms.DataGridView();
            this.txtRecordsSearch = new System.Windows.Forms.TextBox();
            this.btnRecordsSearch = new System.Windows.Forms.Button();
            this.btnRecordsExport = new System.Windows.Forms.Button();

            this.panelNav.SuspendLayout();
            this.panelContentContainer.SuspendLayout();
            this.panelInventory.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.panelRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesRecords)).BeginInit();
            this.SuspendLayout();

            // ==========================================
            // Left Navigation Panel
            // ==========================================
            this.panelNav.BackColor = System.Drawing.Color.FromArgb(41, 57, 85);
            this.panelNav.Controls.Add(this.lblNavTitle);
            this.panelNav.Controls.Add(this.btnNavInventory);
            this.panelNav.Controls.Add(this.btnNavSales);
            this.panelNav.Controls.Add(this.btnNavRecords);
            this.panelNav.Controls.Add(this.btnNavUsers);
            this.panelNav.Controls.Add(this.btnNavReports);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelNav.Location = new System.Drawing.Point(0, 0);
            this.panelNav.Size = new System.Drawing.Size(200, 500);

            // lblNavTitle
            this.lblNavTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNavTitle.ForeColor = System.Drawing.Color.White;
            this.lblNavTitle.Location = new System.Drawing.Point(10, 20);
            this.lblNavTitle.Size = new System.Drawing.Size(180, 40);
            this.lblNavTitle.Text = "SmartPOS";
            this.lblNavTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnNavInventory
            this.btnNavInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavInventory.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNavInventory.ForeColor = System.Drawing.Color.White;
            this.btnNavInventory.Location = new System.Drawing.Point(10, 100);
            this.btnNavInventory.Size = new System.Drawing.Size(180, 45);
            this.btnNavInventory.Text = "📦 Inventory";
            this.btnNavInventory.Click += new System.EventHandler(this.btnNavInventory_Click);

            // btnNavSales
            this.btnNavSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSales.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNavSales.ForeColor = System.Drawing.Color.White;
            this.btnNavSales.Location = new System.Drawing.Point(10, 160);
            this.btnNavSales.Size = new System.Drawing.Size(180, 45);
            this.btnNavSales.Text = "🛒 Customers/Sales";
            this.btnNavSales.Click += new System.EventHandler(this.btnNavSales_Click);

            // btnNavRecords
            this.btnNavRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRecords.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNavRecords.ForeColor = System.Drawing.Color.White;
            this.btnNavRecords.Location = new System.Drawing.Point(10, 220);
            this.btnNavRecords.Size = new System.Drawing.Size(180, 45);
            this.btnNavRecords.Text = "📊 Sales Records";
            this.btnNavRecords.Click += new System.EventHandler(this.btnNavRecords_Click);

            // btnNavUsers
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNavUsers.ForeColor = System.Drawing.Color.White;
            this.btnNavUsers.Location = new System.Drawing.Point(10, 280);
            this.btnNavUsers.Size = new System.Drawing.Size(180, 45);
            this.btnNavUsers.Text = "👤 Users";
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);

            // btnNavReports
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(10, 340);
            this.btnNavReports.Size = new System.Drawing.Size(180, 45);
            this.btnNavReports.Text = "📄 Reports";
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);

            // ==========================================
            // Right Content Container
            // ==========================================
            this.panelContentContainer.Controls.Add(this.panelInventory);
            this.panelContentContainer.Controls.Add(this.panelSales);
            this.panelContentContainer.Controls.Add(this.panelRecords);
            this.panelContentContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentContainer.Location = new System.Drawing.Point(200, 0);
            this.panelContentContainer.Size = new System.Drawing.Size(750, 500);

            // ==========================================
            // Panel 1: Inventory Section
            // ==========================================
            this.panelInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInventory.Location = new System.Drawing.Point(0, 0);
            this.panelInventory.Size = new System.Drawing.Size(750, 500);
            
            // Header
            this.lblInvHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblInvHeader.Location = new System.Drawing.Point(20, 15);
            this.lblInvHeader.Size = new System.Drawing.Size(300, 35);
            this.lblInvHeader.Text = "Product Inventory Management";

            // Labels and Inputs (X positions: Lbl=20, Input=130)
            int startY = 70;
            int gapY = 38;

            this.lblInvProductID.Text = "Product ID:";
            this.lblInvProductID.Location = new System.Drawing.Point(20, startY);
            this.lblInvProductID.Size = new System.Drawing.Size(100, 20);
            this.txtInvProductID.Location = new System.Drawing.Point(130, startY);
            this.txtInvProductID.Size = new System.Drawing.Size(180, 23);

            this.lblInvProductName.Text = "Product Name:";
            this.lblInvProductName.Location = new System.Drawing.Point(20, startY + gapY);
            this.lblInvProductName.Size = new System.Drawing.Size(100, 20);
            this.txtInvProductName.Location = new System.Drawing.Point(130, startY + gapY);
            this.txtInvProductName.Size = new System.Drawing.Size(180, 23);

            this.lblInvCategory.Text = "Category:";
            this.lblInvCategory.Location = new System.Drawing.Point(20, startY + gapY * 2);
            this.lblInvCategory.Size = new System.Drawing.Size(100, 20);
            this.txtInvCategory.Location = new System.Drawing.Point(130, startY + gapY * 2);
            this.txtInvCategory.Size = new System.Drawing.Size(180, 23);

            this.lblInvQuantity.Text = "Quantity:";
            this.lblInvQuantity.Location = new System.Drawing.Point(20, startY + gapY * 3);
            this.lblInvQuantity.Size = new System.Drawing.Size(100, 20);
            this.txtInvQuantity.Location = new System.Drawing.Point(130, startY + gapY * 3);
            this.txtInvQuantity.Size = new System.Drawing.Size(180, 23);

            this.lblInvPrice.Text = "Price:";
            this.lblInvPrice.Location = new System.Drawing.Point(20, startY + gapY * 4);
            this.lblInvPrice.Size = new System.Drawing.Size(100, 20);
            this.txtInvPrice.Location = new System.Drawing.Point(130, startY + gapY * 4);
            this.txtInvPrice.Size = new System.Drawing.Size(180, 23);

            // Action Buttons
            int btnY = startY + gapY * 5 + 10;
            this.btnInvAdd.Text = "Add";
            this.btnInvAdd.Location = new System.Drawing.Point(20, btnY);
            this.btnInvAdd.Size = new System.Drawing.Size(80, 32);
            this.btnInvAdd.Click += new System.EventHandler(this.btnInvAdd_Click);

            this.btnInvUpdate.Text = "Update";
            this.btnInvUpdate.Location = new System.Drawing.Point(110, btnY);
            this.btnInvUpdate.Size = new System.Drawing.Size(80, 32);
            this.btnInvUpdate.Click += new System.EventHandler(this.btnInvUpdate_Click);

            this.btnInvDelete.Text = "Delete";
            this.btnInvDelete.Location = new System.Drawing.Point(200, btnY);
            this.btnInvDelete.Size = new System.Drawing.Size(80, 32);
            this.btnInvDelete.Click += new System.EventHandler(this.btnInvDelete_Click);

            this.btnInvSearch.Text = "Search";
            this.btnInvSearch.Location = new System.Drawing.Point(20, btnY + 42);
            this.btnInvSearch.Size = new System.Drawing.Size(125, 32);
            this.btnInvSearch.Click += new System.EventHandler(this.btnInvSearch_Click);

            this.btnInvClear.Text = "Clear";
            this.btnInvClear.Location = new System.Drawing.Point(155, btnY + 42);
            this.btnInvClear.Size = new System.Drawing.Size(125, 32);
            this.btnInvClear.Click += new System.EventHandler(this.btnInvClear_Click);

            // DataGridView Inventory
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Location = new System.Drawing.Point(330, 70);
            this.dgvInventory.Size = new System.Drawing.Size(400, 380);
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventory_CellClick);

            // Add all inventory controls to panelInventory
            this.panelInventory.Controls.Add(this.lblInvHeader);
            this.panelInventory.Controls.Add(this.lblInvProductID);
            this.panelInventory.Controls.Add(this.txtInvProductID);
            this.panelInventory.Controls.Add(this.lblInvProductName);
            this.panelInventory.Controls.Add(this.txtInvProductName);
            this.panelInventory.Controls.Add(this.lblInvCategory);
            this.panelInventory.Controls.Add(this.txtInvCategory);
            this.panelInventory.Controls.Add(this.lblInvQuantity);
            this.panelInventory.Controls.Add(this.txtInvQuantity);
            this.panelInventory.Controls.Add(this.lblInvPrice);
            this.panelInventory.Controls.Add(this.txtInvPrice);
            this.panelInventory.Controls.Add(this.btnInvAdd);
            this.panelInventory.Controls.Add(this.btnInvUpdate);
            this.panelInventory.Controls.Add(this.btnInvDelete);
            this.panelInventory.Controls.Add(this.btnInvSearch);
            this.panelInventory.Controls.Add(this.btnInvClear);
            this.panelInventory.Controls.Add(this.dgvInventory);

            // ==========================================
            // Panel 2: Customers/Sales Section
            // ==========================================
            this.panelSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSales.Location = new System.Drawing.Point(0, 0);
            this.panelSales.Size = new System.Drawing.Size(750, 500);

            // Header
            this.lblSalesHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSalesHeader.Location = new System.Drawing.Point(20, 15);
            this.lblSalesHeader.Size = new System.Drawing.Size(300, 35);
            this.lblSalesHeader.Text = "Billing & Sales Generation";

            // Labels and Inputs
            int salesY = 80;
            int salesGap = 45;

            this.lblSalesCustomer.Text = "Customer Name:";
            this.lblSalesCustomer.Location = new System.Drawing.Point(40, salesY);
            this.lblSalesCustomer.Size = new System.Drawing.Size(120, 20);
            this.txtSalesCustomer.Location = new System.Drawing.Point(180, salesY);
            this.txtSalesCustomer.Size = new System.Drawing.Size(250, 23);

            this.lblSalesProduct.Text = "Product Name:";
            this.lblSalesProduct.Location = new System.Drawing.Point(40, salesY + salesGap);
            this.lblSalesProduct.Size = new System.Drawing.Size(120, 20);
            this.cmbSalesProduct.Location = new System.Drawing.Point(180, salesY + salesGap);
            this.cmbSalesProduct.Size = new System.Drawing.Size(250, 23);
            this.cmbSalesProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbSalesProduct.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesProduct.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesProduct.SelectedIndexChanged += new System.EventHandler(this.cmbSalesProduct_SelectedIndexChanged);

            this.lblSalesStock.Text = "Current Stock:";
            this.lblSalesStock.Location = new System.Drawing.Point(40, salesY + salesGap * 2);
            this.lblSalesStock.Size = new System.Drawing.Size(120, 20);
            this.txtSalesStock.Location = new System.Drawing.Point(180, salesY + salesGap * 2);
            this.txtSalesStock.Size = new System.Drawing.Size(250, 23);
            this.txtSalesStock.ReadOnly = true;
            this.txtSalesStock.BackColor = System.Drawing.Color.LightGray;

            this.lblSalesQuantity.Text = "Quantity to Sell:";
            this.lblSalesQuantity.Location = new System.Drawing.Point(40, salesY + salesGap * 3);
            this.lblSalesQuantity.Size = new System.Drawing.Size(120, 20);
            this.txtSalesQuantity.Location = new System.Drawing.Point(180, salesY + salesGap * 3);
            this.txtSalesQuantity.Size = new System.Drawing.Size(250, 23);

            this.lblSalesPrice.Text = "Product Price ($):";
            this.lblSalesPrice.Location = new System.Drawing.Point(40, salesY + salesGap * 4);
            this.lblSalesPrice.Size = new System.Drawing.Size(120, 20);
            this.txtSalesPrice.Location = new System.Drawing.Point(180, salesY + salesGap * 4);
            this.txtSalesPrice.Size = new System.Drawing.Size(250, 23);

            this.lblSalesTotal.Text = "Total Bill Amount:";
            this.lblSalesTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSalesTotal.Location = new System.Drawing.Point(40, salesY + salesGap * 5);
            this.lblSalesTotal.Size = new System.Drawing.Size(120, 20);
            this.txtSalesTotal.Location = new System.Drawing.Point(180, salesY + salesGap * 5);
            this.txtSalesTotal.Size = new System.Drawing.Size(250, 23);
            this.txtSalesTotal.ReadOnly = true;
            this.txtSalesTotal.BackColor = System.Drawing.Color.LightYellow;

            // Buttons
            int sBtnY = salesY + salesGap * 6 + 10;
            this.btnSalesCalc.Text = "Calculate Total";
            this.btnSalesCalc.Location = new System.Drawing.Point(40, sBtnY);
            this.btnSalesCalc.Size = new System.Drawing.Size(120, 35);
            this.btnSalesCalc.Click += new System.EventHandler(this.btnSalesCalc_Click);

            this.btnSalesSave.Text = "Save & Print Sale";
            this.btnSalesSave.Location = new System.Drawing.Point(180, sBtnY);
            this.btnSalesSave.Size = new System.Drawing.Size(130, 35);
            this.btnSalesSave.Click += new System.EventHandler(this.btnSalesSave_Click);

            this.btnSalesClear.Text = "Clear Fields";
            this.btnSalesClear.Location = new System.Drawing.Point(330, sBtnY);
            this.btnSalesClear.Size = new System.Drawing.Size(100, 35);
            this.btnSalesClear.Click += new System.EventHandler(this.btnSalesClear_Click);

            // Add all sales controls to panelSales
            this.panelSales.Controls.Add(this.lblSalesHeader);
            this.panelSales.Controls.Add(this.lblSalesCustomer);
            this.panelSales.Controls.Add(this.txtSalesCustomer);
            this.panelSales.Controls.Add(this.lblSalesProduct);
            this.panelSales.Controls.Add(this.cmbSalesProduct);
            this.panelSales.Controls.Add(this.lblSalesStock);
            this.panelSales.Controls.Add(this.txtSalesStock);
            this.panelSales.Controls.Add(this.lblSalesQuantity);
            this.panelSales.Controls.Add(this.txtSalesQuantity);
            this.panelSales.Controls.Add(this.lblSalesPrice);
            this.panelSales.Controls.Add(this.txtSalesPrice);
            this.panelSales.Controls.Add(this.lblSalesTotal);
            this.panelSales.Controls.Add(this.txtSalesTotal);
            this.panelSales.Controls.Add(this.btnSalesCalc);
            this.panelSales.Controls.Add(this.btnSalesSave);
            this.panelSales.Controls.Add(this.btnSalesClear);

            // ==========================================
            // Panel 3: Sales Records Section
            // ==========================================
            this.panelRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRecords.Location = new System.Drawing.Point(0, 0);
            this.panelRecords.Size = new System.Drawing.Size(750, 500);

            // Header
            this.lblRecordsHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRecordsHeader.Location = new System.Drawing.Point(20, 15);
            this.lblRecordsHeader.Size = new System.Drawing.Size(300, 35);
            this.lblRecordsHeader.Text = "Previous Sales History";

            // Sales Records DataGridView
            this.dgvSalesRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesRecords.Location = new System.Drawing.Point(20, 70);
            this.dgvSalesRecords.Size = new System.Drawing.Size(710, 380);
            this.dgvSalesRecords.ReadOnly = true;
            this.dgvSalesRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.txtRecordsSearch.Location = new System.Drawing.Point(360, 25);
            this.txtRecordsSearch.Size = new System.Drawing.Size(180, 23);

            this.btnRecordsSearch.Text = "Search";
            this.btnRecordsSearch.Location = new System.Drawing.Point(550, 23);
            this.btnRecordsSearch.Size = new System.Drawing.Size(80, 27);
            this.btnRecordsSearch.Click += new System.EventHandler(this.btnRecordsSearch_Click);

            this.btnRecordsExport.Text = "Export CSV";
            this.btnRecordsExport.Location = new System.Drawing.Point(640, 23);
            this.btnRecordsExport.Size = new System.Drawing.Size(90, 27);
            this.btnRecordsExport.Click += new System.EventHandler(this.btnRecordsExport_Click);

            this.panelRecords.Controls.Add(this.lblRecordsHeader);
            this.panelRecords.Controls.Add(this.txtRecordsSearch);
            this.panelRecords.Controls.Add(this.btnRecordsSearch);
            this.panelRecords.Controls.Add(this.btnRecordsExport);
            this.panelRecords.Controls.Add(this.dgvSalesRecords);

            // ==========================================
            // Form1 Settings
            // ==========================================
            this.ClientSize = new System.Drawing.Size(950, 500);
            this.Controls.Add(this.panelContentContainer);
            this.Controls.Add(this.panelNav);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartPOS - Billing & Inventory Management";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);

            this.panelNav.ResumeLayout(false);
            this.panelContentContainer.ResumeLayout(false);
            this.panelInventory.ResumeLayout(false);
            this.panelInventory.PerformLayout();
            this.panelSales.ResumeLayout(false);
            this.panelSales.PerformLayout();
            this.panelRecords.ResumeLayout(false);
            this.panelRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesRecords)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
