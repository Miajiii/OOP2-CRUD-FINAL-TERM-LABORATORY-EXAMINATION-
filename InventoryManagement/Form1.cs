using System;
using System.Data;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class Form1 : Form
    {
        private readonly InventoryService inventoryService;
        private int selectedProductID = 0;

        public Form1()
        {
            InitializeComponent();
            inventoryService = new InventoryService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProductsData();
            cmbStatus.SelectedIndex = 0;
        }

        // ==========================================
        // READ: Fetch all products from Service
        // ==========================================
        private void LoadProductsData()
        {
            try
            {
                DataTable dt = inventoryService.GetInventoryRecords();
                dgvProducts.DataSource = dt;

                if (dgvProducts.Columns["ProductID"] != null)
                    dgvProducts.Columns["ProductID"].HeaderText = "ID";
                if (dgvProducts.Columns["ProductName"] != null)
                    dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
                if (dgvProducts.Columns["Category"] != null)
                    dgvProducts.Columns["Category"].HeaderText = "Category";
                if (dgvProducts.Columns["Quantity"] != null)
                    dgvProducts.Columns["Quantity"].HeaderText = "Quantity";
                if (dgvProducts.Columns["UnitPrice"] != null)
                    dgvProducts.Columns["UnitPrice"].HeaderText = "Price (Tk)";
                if (dgvProducts.Columns["Supplier"] != null)
                    dgvProducts.Columns["Supplier"].HeaderText = "Supplier";
                if (dgvProducts.Columns["Status"] != null)
                    dgvProducts.Columns["Status"].HeaderText = "Stock Status";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SAVE (INSERT OR UPDATE via Service)
        // ==========================================
        private void btnInsert_Click(object sender, EventArgs e)
        {
            ValidationResult validation = InventoryValidator.Validate(
                txtProductName.Text,
                cmbCategory.SelectedIndex,
                txtQuantity.Text,
                txtUnitPrice.Text
            );

            if (!validation.IsValid)
            {
                MessageBox.Show(validation.ErrorMessage, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Product product = new Product
                {
                    ProductID = selectedProductID,
                    ProductName = txtProductName.Text.Trim(),
                    Category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : "",
                    Quantity = int.Parse(txtQuantity.Text.Trim()),
                    UnitPrice = decimal.Parse(txtUnitPrice.Text.Trim()),
                    Supplier = txtSupplier.Text.Trim(),
                    Status = cmbStatus.SelectedItem != null ? cmbStatus.SelectedItem.ToString() : "In Stock"
                };

                bool success = inventoryService.SaveProduct(product);

                if (success)
                {
                    string message = selectedProductID > 0 
                        ? "Product details updated successfully!" 
                        : "Product added to inventory successfully!";

                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadProductsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing operation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // UPDATE: Redirects to Save logic
        // ==========================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Please select a product from the table first!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnInsert_Click(sender, e);
        }

        // ==========================================
        // DELETE: Remove product from inventory
        // ==========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Please select a product from the table to delete!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                bool deleted = inventoryService.RemoveProduct(selectedProductID);
                if (deleted)
                {
                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadProductsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // DataGridView Click: Select and populate
        // ==========================================
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                selectedProductID = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
                cmbCategory.SelectedItem = row.Cells["Category"].Value?.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString();
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value?.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value?.ToString();
                cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString();

                btnInsert.Text = "Update";
            }
        }

        // ==========================================
        // SEARCH: Live filter
        // ==========================================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchKeyword = txtSearch.Text.Trim();
                DataTable dt = inventoryService.SearchInventory(searchKeyword);
                dgvProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search error: " + ex.Message);
            }
        }

        // ==========================================
        // Helper Functions
        // ==========================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedProductID = 0;
            txtProductName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            txtSupplier.Clear();
            cmbStatus.SelectedIndex = 0;
            txtSearch.Clear();
            btnInsert.Text = "Add";
            txtProductName.Focus();
        }
    }
}
