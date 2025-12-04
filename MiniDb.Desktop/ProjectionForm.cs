using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MiniDb.Core;

namespace MiniDb.Desktop
{
    public partial class ProjectionForm : Form
    {
        public string NewTableName => txtTableName.Text.Trim();
        public List<string> SelectedFields { get; } = new();

        public ProjectionForm(Table table)
        {
            InitializeComponent();

            this.Text = $"Projection - {table.Name}";
            txtTableName.Text = table.Name + "_proj";

            checkedFields.Items.Clear();
            foreach (var field in table.Fields)
            {
                // за замовчуванням усі відмічені
                checkedFields.Items.Add(field.Name, true);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SelectedFields.Clear();

            if (string.IsNullOrWhiteSpace(NewTableName))
            {
                MessageBox.Show("New table name cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            foreach (var item in checkedFields.CheckedItems)
            {
                SelectedFields.Add(item.ToString()!);
            }

            if (SelectedFields.Count == 0)
            {
                MessageBox.Show("Select at least one field.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
