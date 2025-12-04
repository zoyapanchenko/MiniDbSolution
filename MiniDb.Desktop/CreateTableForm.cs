using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MiniDb.Core;

namespace MiniDb.Desktop
{
    public partial class CreateTableForm : Form
    {
        public string TableName => txtTableName.Text.Trim();

        public List<FieldDefinition> Fields { get; } = new();

        public CreateTableForm()
        {
            InitializeComponent();

            var comboColumn = (DataGridViewComboBoxColumn)gridFields.Columns["colFieldType"];

            // важливо: працюємо ЗІ СТРОКАМИ, а не з enum-об’єктами
            comboColumn.Items.Clear();
            comboColumn.Items.AddRange(new object[]
            {
        "Integer",
        "Real",
        "Char",
        "String",
        "HtmlFile",
        "StringInvl"
            });

            // На всяк випадок:
            comboColumn.ValueType = typeof(string);
        }


        private void btnOk_Click(object sender, EventArgs e)
        {
            // Валідація назви таблиці
            if (string.IsNullOrWhiteSpace(TableName))
            {
                MessageBox.Show("Table name cannot be empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // не закривати форму
                return;
            }

            Fields.Clear();

            // Зчитуємо всі рядки з gridFields
            foreach (DataGridViewRow row in gridFields.Rows)
            {
                if (row.IsNewRow) continue;

                var nameCell = row.Cells["colFieldName"].Value;
                var typeCell = row.Cells["colFieldType"].Value;

                var fieldName = Convert.ToString(nameCell)?.Trim();
                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    MessageBox.Show("Field name cannot be empty.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }

                if (typeCell == null)
                {
                    MessageBox.Show($"Field '{fieldName}': type must be selected.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }

                if (!Enum.TryParse<FieldType>(typeCell.ToString(), out var fieldType))
                {
                    MessageBox.Show($"Field '{fieldName}': invalid type.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }

                Fields.Add(new FieldDefinition(fieldName, fieldType));
            }

            if (Fields.Count == 0)
            {
                MessageBox.Show("Table must have at least one field.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            // Перевірка на унікальність імен полів
            var duplicate = Fields
                .GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(g => g.Count() > 1);

            if (duplicate != null)
            {
                MessageBox.Show($"Duplicate field name: '{duplicate.Key}'.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            // якщо все ок — форма закриється з DialogResult.OK
        }

        private void gridFields_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }
    }
}
