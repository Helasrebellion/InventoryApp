using System;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Forms
{
    public class PartForm : Form
    {
        private enum Mode { Add, Modify }

        private readonly Mode _mode;
        private readonly int _modifyIndex = -1;
        private readonly Part _original;

        private RadioButton rbInHouse;
        private RadioButton rbOutsourced;

        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtInventory;
        private TextBox txtPrice;
        private TextBox txtMax;
        private TextBox txtMin;
        private TextBox txtMachineOrCompany;

        private Label lblMachineOrCompany;

        public PartForm()
        {
            _mode = Mode.Add;
            InitializeUi();
            PopulateForAdd();
        }

        public PartForm(Part existingPart, int inventoryIndex)
        {
            _mode = Mode.Modify;
            _original = existingPart;
            _modifyIndex = inventoryIndex;

            InitializeUi();
            PopulateForModify(existingPart);
        }

        private void InitializeUi()
        {
            Text = _mode == Mode.Add ? "Add Part" : "Modify Part";
            StartPosition = FormStartPosition.CenterParent;
            Width = 520;
            Height = 520;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(12)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var lblTitle = new Label
            {
                Text = _mode == Mode.Add ? "Add Part" : "Modify Part",
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
            root.SetColumnSpan(lblTitle, 2);
            root.Controls.Add(lblTitle, 0, 0);

            var rbPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            rbInHouse = new RadioButton { Text = "In-House", AutoSize = true };
            rbOutsourced = new RadioButton { Text = "Outsourced", AutoSize = true };
            rbPanel.Controls.Add(rbInHouse);
            rbPanel.Controls.Add(rbOutsourced);
            root.SetColumnSpan(rbPanel, 2);
            root.Controls.Add(rbPanel, 0, 1);

            txtId = AddRow(root, 2, "ID", readOnly: true);
            txtName = AddRow(root, 3, "Name");
            txtInventory = AddRow(root, 4, "Inventory");
            txtPrice = AddRow(root, 5, "Price / Cost");
            txtMax = AddRow(root, 6, "Max");
            txtMin = AddRow(root, 7, "Min");

            lblMachineOrCompany = new Label { Text = "Machine ID", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight };
            txtMachineOrCompany = new TextBox { Dock = DockStyle.Fill };
            root.Controls.Add(lblMachineOrCompany, 0, 8);
            root.Controls.Add(txtMachineOrCompany, 1, 8);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
            var btnCancel = new Button { Text = "Cancel", Width = 90 };
            var btnSave = new Button { Text = "Save", Width = 90 };
            btnPanel.Controls.Add(btnCancel);
            btnPanel.Controls.Add(btnSave);
            root.SetColumnSpan(btnPanel, 2);
            root.Controls.Add(btnPanel, 0, 9);

            Controls.Add(root);

            rbInHouse.CheckedChanged += (_, __) => UpdateMachineCompanyLabel();
            rbOutsourced.CheckedChanged += (_, __) => UpdateMachineCompanyLabel();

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

        private void PopulateForAdd()
        {
            rbInHouse.Checked = true;
            txtId.Text = IdGenerator.NextPartId().ToString();
            UpdateMachineCompanyLabel();
        }

        private void PopulateForModify(Part p)
        {
            txtId.Text = p.PartID.ToString();
            txtName.Text = p.Name;
            txtInventory.Text = p.InStock.ToString();
            txtPrice.Text = p.Price.ToString();
            txtMax.Text = p.Max.ToString();
            txtMin.Text = p.Min.ToString();

            if (p is Inhouse ih)
            {
                rbInHouse.Checked = true;
                txtMachineOrCompany.Text = ih.MachineID.ToString();
            }
            else if (p is Outsourced os)
            {
                rbOutsourced.Checked = true;
                txtMachineOrCompany.Text = os.CompanyName;
            }

            UpdateMachineCompanyLabel();
        }

        private void UpdateMachineCompanyLabel()
        {
            lblMachineOrCompany.Text = rbOutsourced.Checked ? "Company Name" : "Machine ID";
        }

        private void Save()
        {
            // Required validation: numeric checks
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return;
            }

            if (!ValidationHelper.TryGetInt(txtInventory, "Inventory", out int inv)) return;
            if (!ValidationHelper.TryGetDecimal(txtPrice, "Price / Cost", out decimal price)) return;
            if (!ValidationHelper.TryGetInt(txtMax, "Max", out int max)) return;
            if (!ValidationHelper.TryGetInt(txtMin, "Min", out int min)) return;

            // Required validation: min/max and inventory bounds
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

            int id = int.Parse(txtId.Text);

            Part created;
            if (rbInHouse.Checked)
            {
                if (!ValidationHelper.TryGetInt(txtMachineOrCompany, "Machine ID", out int machineId)) return;
                created = new Inhouse
                {
                    PartID = id,
                    Name = txtName.Text.Trim(),
                    InStock = inv,
                    Price = price,
                    Min = min,
                    Max = max,
                    MachineID = machineId
                };
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtMachineOrCompany.Text))
                {
                    MessageBox.Show("Company Name is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMachineOrCompany.Focus();
                    return;
                }

                created = new Outsourced
                {
                    PartID = id,
                    Name = txtName.Text.Trim(),
                    InStock = inv,
                    Price = price,
                    Min = min,
                    Max = max,
                    CompanyName = txtMachineOrCompany.Text.Trim()
                };
            }

            if (_mode == Mode.Add)
            {
                Inventory.addPart(created);
            }
            else
            {
                Inventory.updatePart(_modifyIndex, created);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
