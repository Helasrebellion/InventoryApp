using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Forms
{
    public class MainForm : Form
    {
        private DataGridView dgvParts;
        private DataGridView dgvProducts;

        private TextBox txtSearchParts;
        private TextBox txtSearchProducts;

        private BindingSource partsSource = new BindingSource();
        private BindingSource productsSource = new BindingSource();

        public MainForm()
        {
            Text = "Inventory Management System";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1100;
            Height = 650;
            MinimumSize = new System.Drawing.Size(980, 600);

            BuildUi();
            WireEvents();
            BindData();
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(10)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var lblTitle = new Label
            {
                Text = "Inventory Management System",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold)
            };
            root.SetColumnSpan(lblTitle, 2);
            root.Controls.Add(lblTitle, 0, 0);

            // Parts panel
            root.Controls.Add(BuildPartsPanel(), 0, 1);

            // Products panel
            root.Controls.Add(BuildProductsPanel(), 1, 1);

            Controls.Add(root);
        }

        private Control BuildPartsPanel()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            panel.Controls.Add(new Label
            {
                Text = "Parts",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold)
            }, 0, 0);

            var searchRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            searchRow.Controls.Add(new Label { Text = "Search", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            txtSearchParts = new TextBox { Width = 220 };
            var btnSearchParts = new Button { Text = "Search", Width = 80, Name = "btnSearchParts" };
            searchRow.Controls.Add(txtSearchParts);
            searchRow.Controls.Add(btnSearchParts);
            searchRow.Tag = btnSearchParts;
            panel.Controls.Add(searchRow, 0, 1);

            var gridAndButtons = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            gridAndButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            gridAndButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            dgvParts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };

            var btnRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
            var btnDelete = new Button { Text = "Delete", Width = 80, Name = "btnDeletePart" };
            var btnModify = new Button { Text = "Modify", Width = 80, Name = "btnModifyPart" };
            var btnAdd = new Button { Text = "Add", Width = 80, Name = "btnAddPart" };
            btnRow.Controls.Add(btnDelete);
            btnRow.Controls.Add(btnModify);
            btnRow.Controls.Add(btnAdd);

            gridAndButtons.Controls.Add(dgvParts, 0, 0);
            gridAndButtons.Controls.Add(btnRow, 0, 1);

            panel.Controls.Add(gridAndButtons, 0, 2);

            return panel;
        }

        private Control BuildProductsPanel()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

            panel.Controls.Add(new Label
            {
                Text = "Products",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold)
            }, 0, 0);

            var searchRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            searchRow.Controls.Add(new Label { Text = "Search", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            txtSearchProducts = new TextBox { Width = 220 };
            var btnSearchProducts = new Button { Text = "Search", Width = 80, Name = "btnSearchProducts" };
            searchRow.Controls.Add(txtSearchProducts);
            searchRow.Controls.Add(btnSearchProducts);
            searchRow.Tag = btnSearchProducts;
            panel.Controls.Add(searchRow, 0, 1);

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };
            panel.Controls.Add(dgvProducts, 0, 2);

            var btnRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
            var btnExit = new Button { Text = "Exit", Width = 80, Name = "btnExit" };
            var btnDelete = new Button { Text = "Delete", Width = 80, Name = "btnDeleteProduct" };
            var btnModify = new Button { Text = "Modify", Width = 80, Name = "btnModifyProduct" };
            var btnAdd = new Button { Text = "Add", Width = 80, Name = "btnAddProduct" };
            btnRow.Controls.Add(btnExit);
            btnRow.Controls.Add(btnDelete);
            btnRow.Controls.Add(btnModify);
            btnRow.Controls.Add(btnAdd);

            panel.Controls.Add(btnRow, 0, 3);

            return panel;
        }

        private void WireEvents()
        {
            foreach (Control c in this.Flatten())
            {
                if (c is Button b)
                {
                    switch (b.Name)
                    {
                        case "btnAddPart": b.Click += (_, __) => AddPart(); break;
                        case "btnModifyPart": b.Click += (_, __) => ModifyPart(); break;
                        case "btnDeletePart": b.Click += (_, __) => DeletePart(); break;
                        case "btnSearchParts": b.Click += (_, __) => SearchParts(); break;

                        case "btnAddProduct": b.Click += (_, __) => AddProduct(); break;
                        case "btnModifyProduct": b.Click += (_, __) => ModifyProduct(); break;
                        case "btnDeleteProduct": b.Click += (_, __) => DeleteProduct(); break;
                        case "btnSearchProducts": b.Click += (_, __) => SearchProducts(); break;

                        case "btnExit": b.Click += (_, __) => Close(); break;
                    }
                }
            }

            txtSearchParts.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchParts(); };
            txtSearchProducts.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchProducts(); };
        }

        private void BindData()
        {
            partsSource.DataSource = Inventory.AllParts;
            productsSource.DataSource = Inventory.Products;

            dgvParts.DataSource = partsSource;
            dgvProducts.DataSource = productsSource;

            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private Part SelectedPart() => dgvParts.CurrentRow?.DataBoundItem as Part;
        private Product SelectedProduct() => dgvProducts.CurrentRow?.DataBoundItem as Product;

        private void AddPart()
        {
            using var f = new PartForm();
            if (f.ShowDialog(this) == DialogResult.OK)
                partsSource.ResetBindings(false);
        }

        private void ModifyPart()
        {
            var part = SelectedPart();
            if (part == null) return;

            int index = Inventory.AllParts.IndexOf(part);
            using var f = new PartForm(part, index);
            if (f.ShowDialog(this) == DialogResult.OK)
                partsSource.ResetBindings(false);
        }

        private void DeletePart()
        {
            var part = SelectedPart();
            if (part == null) return;

            // Prevent deleting a part that is associated with a product
            foreach (var prod in Inventory.Products)
            {
                if (prod.lookupAssociatedPart(part.PartID) != null)
                {
                    MessageBox.Show("This part cannot be deleted because it is associated with a product.", "Delete Blocked",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (!ValidationHelper.ConfirmDelete("part")) return;

            Inventory.deletePart(part);
            partsSource.ResetBindings(false);
        }

        private void AddProduct()
        {
            using var f = new ProductForm();
            if (f.ShowDialog(this) == DialogResult.OK)
                productsSource.ResetBindings(false);
        }

        private void ModifyProduct()
        {
            var prod = SelectedProduct();
            if (prod == null) return;

            int index = Inventory.Products.IndexOf(prod);
            using var f = new ProductForm(prod, index);
            if (f.ShowDialog(this) == DialogResult.OK)
                productsSource.ResetBindings(false);
        }

        private void DeleteProduct()
        {
            var prod = SelectedProduct();
            if (prod == null) return;

            if (!ValidationHelper.ConfirmDelete("product")) return;

            Inventory.removeProduct(prod.ProductID);
            productsSource.ResetBindings(false);
        }

        private void SearchParts()
        {
            string q = txtSearchParts.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                partsSource.DataSource = Inventory.AllParts;
                partsSource.ResetBindings(false);
                return;
            }

            if (int.TryParse(q, out int id))
            {
                var found = Inventory.lookupPart(id);
                if (found == null) { ValidationHelper.ShowNotFound("parts"); return; }
                SelectRowByObject(dgvParts, found);
                return;
            }

            var matches = new BindingList<Part>(Inventory.AllParts.Where(p => p.Name != null && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList());
            if (matches.Count == 0) { ValidationHelper.ShowNotFound("parts"); return; }

            partsSource.DataSource = matches;
            partsSource.ResetBindings(false);
        }

        private void SearchProducts()
        {
            string q = txtSearchProducts.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                productsSource.DataSource = Inventory.Products;
                productsSource.ResetBindings(false);
                return;
            }

            if (int.TryParse(q, out int id))
            {
                var found = Inventory.lookupProduct(id);
                if (found == null) { ValidationHelper.ShowNotFound("products"); return; }
                SelectRowByObject(dgvProducts, found);
                return;
            }

            var matches = new BindingList<Product>(Inventory.Products.Where(p => p.Name != null && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList());
            if (matches.Count == 0) { ValidationHelper.ShowNotFound("products"); return; }

            productsSource.DataSource = matches;
            productsSource.ResetBindings(false);
        }

        private static void SelectRowByObject(DataGridView grid, object obj)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.DataBoundItem == obj)
                {
                    row.Selected = true;
                    grid.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }
    }

    internal static class ControlExtensions
    {
        public static System.Collections.Generic.IEnumerable<Control> Flatten(this Control control)
        {
            foreach (Control c in control.Controls)
            {
                yield return c;
                foreach (var child in c.Flatten())
                    yield return child;
            }
        }
    }
}
