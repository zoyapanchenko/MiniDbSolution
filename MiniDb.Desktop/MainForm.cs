using MiniDb.Core;
using System.Data;

namespace MiniDb.Desktop
{
    public partial class MainForm : Form
    {
        private Database? _db;
        private string? _currentDbPath;

        public MainForm()
        {
            InitializeComponent();
            UpdateTitle();
        }


        private void UpdateTitle()
        {
            if (_db == null)
                this.Text = "MiniDb - [no database]";
            else
                this.Text = $"MiniDb - {_db.Name}" +
                            (_currentDbPath != null ? $" ({_currentDbPath})" : "");
        }
        private void menuFileNew_Click(object sender, EventArgs e)
        {
            // Створюємо нову порожню базу з простою назвою
            _db = new Database("NewDatabase");
            _currentDbPath = null;

            RefreshTablesList();
            dataGridRows.DataSource = null;
            UpdateTitle();
        }
        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "MiniDb files (*.mdbjson)|*.mdbjson|All files (*.*)|*.*";
            ofd.Title = "Open database file";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _db = Database.LoadFromFile(ofd.FileName);
                    _currentDbPath = ofd.FileName;

                    RefreshTablesList();
                    dataGridRows.DataSource = null;
                    UpdateTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open database:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuFileSave_Click(object sender, EventArgs e)
        {
            if (_db == null)
            {
                MessageBox.Show("No database to save.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_currentDbPath == null)
            {
                using var sfd = new SaveFileDialog();
                sfd.Filter = "MiniDb files (*.mdbjson)|*.mdbjson|All files (*.*)|*.*";
                sfd.Title = "Save database as";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                _currentDbPath = sfd.FileName;
            }

            try
            {
                _db.SaveToFile(_currentDbPath);
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save database:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RefreshTablesList()
        {
            listTables.Items.Clear();

            if (_db == null)
                return;

            foreach (var table in _db.Tables)
            {
                listTables.Items.Add(table.Name);
            }
        }

        private void listTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_db == null) return;
            if (listTables.SelectedItem is not string tableName) return;

            try
            {
                var table = _db.GetTable(tableName);
                ShowTableRows(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load table:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowTableRows(Table table)
        {
            var dt = new DataTable();

            // Створюємо колонки згідно полів таблиці
            foreach (var field in table.Fields)
            {
                dt.Columns.Add(field.Name, typeof(string)); // для відображення все як текст
            }

            // Додаємо рядки
            foreach (var row in table.Rows)
            {
                var values = new object[table.Fields.Count];
                for (int i = 0; i < table.Fields.Count; i++)
                {
                    var field = table.Fields[i];
                    var value = row.Values.TryGetValue(field.Name, out var v) ? v : null;
                    values[i] = value?.ToString() ?? string.Empty;
                }
                dt.Rows.Add(values);
            }

            dataGridRows.DataSource = dt;
        }

        private void menuTableCreate_Click(object sender, EventArgs e)
        {
            if (_db == null)
            {
                MessageBox.Show("Create or open a database first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new CreateTableForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _db.CreateTable(dlg.TableName, dlg.Fields);
                    RefreshTablesList();

                    // вибрати щойно створену таблицю
                    listTables.SelectedItem = dlg.TableName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to create table:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuTableDelete_Click(object sender, EventArgs e)
        {
            if (_db == null)
            {
                MessageBox.Show("No database loaded.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (listTables.SelectedItem is not string tableName)
            {
                MessageBox.Show("Select a table to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete table '{tableName}'?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _db.DropTable(tableName);
                RefreshTablesList();
                dataGridRows.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete table:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private Table? GetSelectedTable()
        {
            if (_db == null) return null;
            if (listTables.SelectedItem is not string tableName) return null;

            try
            {
                return _db.GetTable(tableName);
            }
            catch
            {
                return null;
            }
        }

        private void menuRowAdd_Click(object sender, EventArgs e)
        {
            var table = GetSelectedTable();
            if (table == null)
            {
                MessageBox.Show("Select a table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new EditRowForm(table);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    table.CreateRow(dlg.Values);
                    ShowTableRows(table);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add row:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuRowEdit_Click(object sender, EventArgs e)
        {
            var table = GetSelectedTable();
            if (table == null)
            {
                MessageBox.Show("Select a table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridRows.CurrentCell == null)
            {
                MessageBox.Show("Select a row to edit.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dataGridRows.CurrentCell.RowIndex;
            if (rowIndex < 0 || rowIndex >= table.Rows.Count)
            {
                MessageBox.Show("Invalid row selected.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var existingRow = table.Rows[rowIndex];

            using var dlg = new EditRowForm(table, existingRow);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    table.UpdateRow(rowIndex, dlg.Values);
                    ShowTableRows(table);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to edit row:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuRowDelete_Click(object sender, EventArgs e)
        {
            var table = GetSelectedTable();
            if (table == null)
            {
                MessageBox.Show("Select a table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridRows.CurrentCell == null)
            {
                MessageBox.Show("Select a row to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dataGridRows.CurrentCell.RowIndex;
            if (rowIndex < 0 || rowIndex >= table.Rows.Count)
            {
                MessageBox.Show("Invalid row selected.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show($"Delete row #{rowIndex + 1}?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            table.Rows.RemoveAt(rowIndex);
            ShowTableRows(table);
        }

        private void menuTableProjection_Click(object sender, EventArgs e)
        {
            var table = GetSelectedTable();
            if (table == null)
            {
                MessageBox.Show("Select a table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new ProjectionForm(table);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var projected = table.Project(dlg.NewTableName, dlg.SelectedFields);
                    _db!.AddTable(projected);

                    RefreshTablesList();
                    listTables.SelectedItem = projected.Name;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to create projection:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

}
