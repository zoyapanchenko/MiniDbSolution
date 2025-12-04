using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MiniDb.Core;

namespace MiniDb.Desktop
{
    public partial class EditRowForm : Form
    {
        private readonly Table _table;

        // Сюди ми складемо значення з гріда
        public Dictionary<string, object?> Values { get; } = new();

        public EditRowForm(Table table, TableRow? existingRow = null)
        {
            InitializeComponent();
            _table = table;

            this.Text = $"Edit Row - {table.Name}";

            // Заповнюємо грід полями
            gridValues.Rows.Clear();
            foreach (var field in table.Fields)
            {
                var index = gridValues.Rows.Add();
                var row = gridValues.Rows[index];

                row.Cells["colFieldName"].Value = field.Name;

                if (existingRow != null && existingRow.Values.TryGetValue(field.Name, out var v) && v != null)
                    row.Cells["colFieldValue"].Value = v.ToString();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Values.Clear();

            foreach (DataGridViewRow row in gridValues.Rows)
            {
                var nameObj = row.Cells["colFieldName"].Value;
                var valueObj = row.Cells["colFieldValue"].Value;

                var fieldName = Convert.ToString(nameObj) ?? "";
                var textValue = Convert.ToString(valueObj);

                // Порожній текст інтерпретуємо як null / пустий
                if (string.IsNullOrEmpty(textValue))
                    Values[fieldName] = null;
                else
                    Values[fieldName] = textValue;
            }
        }
    }
}
