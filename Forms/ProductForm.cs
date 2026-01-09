using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Forms
{
    public class ProductForm : Form
    {
        private enum Mode { Add, Modify }

        private readonly Mode _mode;
        private readonly int _modifyIndex = -1;
        private readonly Product _working;

        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtInventory;
        private TextBox txtPrice;
        private TextBox txtMax;
        private TextBox txtMin;

        private TextBox txtSearch;
        private DataGridView dgvCandidate;
        private DataGridView dgvAssociated;

        private BindingSource candidateSource = new BindingSource();
        private BindingSource associatedSource = new BindingSource();

        public ProductForm()
        {
            _mode = Mode.Add;
            _working = new Product { ProductID = IdGenerator.NextProductId() };
            InitializeUi();
            PopulateFields();
            BindGrids();
        }

        public ProductForm(Product existing, int inventoryIndex)
        {
            _mode = Mode.Modify;
            _modifyIndex = inventoryIndex;

            _working = new Product
            {
                ProductID = existing.ProductID,
                Name = existing.Name,
                Price = existing.Price,
                InStock = existing.InStock,
                Min = existing.Min,
                Max = existing.Max
            };
            foreach (var p in existing.AssociatedParts) _working.addAssociatedPart(p);

            InitializeUi();
            PopulateFields();
            BindGrids();
        }

        private void InitializeUi()
        {
            Text = _mode == Mode.Add ? "Add Product" : "Modify Product";
            StartPosition = FormStartPosition.CenterParent;
            Width = 1050;
            Height = 700;
            MinimumSize = new System.Drawing.Size(980, 650);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(12)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            var lblTitle = new Label
            {
                Text = _mode == Mode.Add ? "Add Product" : "Modify Product",
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
            root.SetColumnSpan(lblTitle, 2);
            root.Controls.Add(lblTitle, 0, 0);

            // Left fields panel
            var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtId = AddRow(fields, 0, "ID", readOnly: true);
            txtName = AddRow(fields, 1, "Name");
            txtInventory = AddRow(fields, 2, "Inventory");
            txtPrice = AddRow(fields, 3, "Price");
            txtMax = AddRow(fields, 4, "Max");
            txtMin = AddRow(fields, 5, "Min");

            root.Controls.Add(fields, 0, 1);
            root.SetRowSpan(fields, 2);

            // Candidate parts (top-right)
            var candidatePanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            candidatePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            candidatePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            candidatePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var searchRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
            var btnSearch = new Button { Text = "Search", Width = 80 };
            txtSearch = new TextBox { Width = 220 };
            searchRow.Controls.Add(btnSearch);
            searchRow.Controls.Add(txtSearch);

            candidatePanel.Controls.Add(searchRow, 0, 0);
            candidatePanel.Controls.Add(new Label { Text = "All Candidate Parts", Dock = DockStyle.Fill, Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold) }, 0, 1);

            dgvCandidate = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };
            candidatePanel.Controls.Add(dgvCandidate, 0, 2);

            var btnAddPart = new Button { Text = "Add", Width = 90 };
            btnAddPart.Anchor = AnchorStyles.Right;

            var candidateFooter = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 45, WrapContents = false };
            candidateFooter.Controls.Add(btnAddPart);
            candidatePanel.Controls.Add(candidateFooter, 0, 2);
            candidateFooter.BringToFront();

            root.Controls.Add(candidatePanel, 1, 1);

            // Associated parts (bottom-right)
            var assocPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            assocPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            assocPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            assocPanel.Controls.Add(new Label { Text = "Parts Associated With This Product", Dock = DockStyle.Fill, Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold) }, 0, 0);

            dgvAssociated = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };
            assocPanel.Controls.Add(dgvAssociated, 0, 1);

            var btnDeleteAssociated = new Button { Text = "Delete", Width = 90 };
            var assocFooter = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 85, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
            assocFooter.Controls.Add(btnDeleteAssociated);

            var btnCancel = new Button { Text = "Cancel", Width = 90 };
            var btnSave = new Button { Text = "Save", Width = 90 };
            assocFooter.Controls.Add(btnCancel);
            assocFooter.Controls.Add(btnSave);

            assocPanel.Controls.Add(assocFooter, 0, 1);
            assocFooter.BringToFront();

            root.Controls.Add(assocPanel, 1, 2);

            Controls.Add(root);

            // events
            btnSearch.Click += (_, __) => SearchCandidateParts();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchCandidateParts(); };

            btnAddPart.Click += (_, __) => AddSelectedCandidatePart();
            btnDeleteAssociated.Click += (_, __) => DeleteSelectedAssociatedPart();

            btnCancel.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (_, __) => Save();
        }

        private static TextBox AddRow(TableLayoutPanel root, int rowIndex, string label, bool readOnly = false)
        {
            var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight };
            var txt = new TextBox { Dock = DockStyle.Fill, ReadOnly = readOnly };
            root.Controls.Add(lbl, 0, rowIndex);
            root.Controls.Add(txt, 1, rowIndex);
            return txt;
        }

        private void PopulateFields()
        {
            txtId.Text = _working.ProductID.ToString();
            txtName.Text = _working.Name ?? "";
            txtInventory.Text = _working.InStock == 0 ? "" : _working.InStock.ToString();
            txtPrice.Text = _working.Price == 0 ? "" : _working.Price.ToString();
            txtMax.Text = _working.Max == 0 ? "" : _working.Max.ToString();
            txtMin.Text = _working.Min == 0 ? "" : _working.Min.ToString();
        }

        private void BindGrids()
        {
            candidateSource.DataSource = Inventory.AllParts;
            associatedSource.DataSource = _working.AssociatedParts;

            dgvCandidate.DataSource = candidateSource;
            dgvAssociated.DataSource = associatedSource;

            dgvCandidate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssociated.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private Part SelectedCandidate() => dgvCandidate.CurrentRow?.DataBoundItem as Part;
        private Part SelectedAssociated() => dgvAssociated.CurrentRow?.DataBoundItem as Part;

        private void SearchCandidateParts()
        {
            string q = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                candidateSource.DataSource = Inventory.AllParts;
                candidateSource.ResetBindings(false);
                return;
            }

            if (int.TryParse(q, out int id))
            {
                var found = Inventory.lookupPart(id);
                if (found == null) { ValidationHelper.ShowNotFound("parts"); return; }
                SelectRowByObject(dgvCandidate, found);
                return;
            }

            var matches = new BindingList<Part>(Inventory.AllParts.Where(p => p.Name != null && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList());
            if (matches.Count == 0) { ValidationHelper.ShowNotFound("parts"); return; }

            candidateSource.DataSource = matches;
            candidateSource.ResetBindings(false);
        }

        private void AddSelectedCandidatePart()
        {
            var part = SelectedCandidate();
            if (part == null) return;

            if (_working.lookupAssociatedPart(part.PartID) != null)
            {
                MessageBox.Show("That part is already associated with this product.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _working.addAssociatedPart(part);
            associatedSource.ResetBindings(false);
        }

        private void DeleteSelectedAssociatedPart()
        {
            var part = SelectedAssociated();
            if (part == null) return;

            if (!ValidationHelper.ConfirmDelete("associated part")) return;

            _working.removeAssociatedPart(part.PartID);
            associatedSource.ResetBindings(false);
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return;
            }

            if (!ValidationHelper.TryGetInt(txtInventory, "Inventory", out int inv)) return;
            if (!ValidationHelper.TryGetDecimal(txtPrice, "Price", out decimal price)) return;
            if (!ValidationHelper.TryGetInt(txtMax, "Max", out int max)) return;
            if (!ValidationHelper.TryGetInt(txtMin, "Min", out int min)) return;

            if (min > max)
            {
                MessageBox.Show("Min cannot be greater than Max.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (inv < min || inv > max)
            {
                MessageBox.Show("Inventory must be between Min and Max.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _working.Name = txtName.Text.Trim();
            _working.InStock = inv;
            _working.Price = price;
            _working.Min = min;
            _working.Max = max;

            if (_mode == Mode.Add)
            {
                Inventory.addProduct(_working);
            }
            else
            {
                Inventory.updateProduct(_modifyIndex, _working);
            }

            DialogResult = DialogResult.OK;
            Close();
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
}
