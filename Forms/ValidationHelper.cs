using System;
using System.Windows.Forms;

namespace InventoryApp.Forms
{
    internal static class ValidationHelper
    {
        public static bool TryGetInt(TextBox box, string fieldName, out int value)
        {
            if (!int.TryParse(box.Text.Trim(), out value))
            {
                MessageBox.Show($"{fieldName} must be a whole number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                box.Focus();
                box.SelectAll();
                return false;
            }
            return true;
        }

        public static bool TryGetDecimal(TextBox box, string fieldName, out decimal value)
        {
            if (!decimal.TryParse(box.Text.Trim(), out value))
            {
                MessageBox.Show($"{fieldName} must be a number (e.g., 12.34).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                box.Focus();
                box.SelectAll();
                return false;
            }
            return true;
        }

        public static bool ConfirmDelete(string itemName)
        {
            var result = MessageBox.Show($"Are you sure you want to delete this {itemName}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            return result == DialogResult.Yes;
        }

        public static void ShowNotFound(string what)
        {
            MessageBox.Show($"No matching {what} found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
