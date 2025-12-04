namespace MiniDb.Desktop
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            menuFileNew = new ToolStripMenuItem();
            menuFileOpen = new ToolStripMenuItem();
            menuFileSave = new ToolStripMenuItem();
            menuFileExit = new ToolStripMenuItem();
            tableToolStripMenuItem = new ToolStripMenuItem();
            menuTableCreate = new ToolStripMenuItem();
            menuTableDelete = new ToolStripMenuItem();
            menuRows = new ToolStripMenuItem();
            menuRowAdd = new ToolStripMenuItem();
            menuRowEdit = new ToolStripMenuItem();
            menuRowDelete = new ToolStripMenuItem();
            splitContainer1 = new SplitContainer();
            listTables = new ListBox();
            dataGridRows = new DataGridView();
            menuTableProjection = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridRows).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, tableToolStripMenuItem, menuRows });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuFileNew, menuFileOpen, menuFileSave, menuFileExit });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // menuFileNew
            // 
            menuFileNew.Name = "menuFileNew";
            menuFileNew.Size = new Size(195, 26);
            menuFileNew.Text = "New Database";
            menuFileNew.Click += menuFileNew_Click;
            // 
            // menuFileOpen
            // 
            menuFileOpen.Name = "menuFileOpen";
            menuFileOpen.Size = new Size(195, 26);
            menuFileOpen.Text = "Open Database";
            menuFileOpen.Click += menuFileOpen_Click;
            // 
            // menuFileSave
            // 
            menuFileSave.Name = "menuFileSave";
            menuFileSave.Size = new Size(195, 26);
            menuFileSave.Text = "Save Database";
            menuFileSave.Click += menuFileSave_Click;
            // 
            // menuFileExit
            // 
            menuFileExit.Name = "menuFileExit";
            menuFileExit.Size = new Size(195, 26);
            menuFileExit.Text = "Exit";
            menuFileExit.Click += menuFileExit_Click;
            // 
            // tableToolStripMenuItem
            // 
            tableToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuTableCreate, menuTableDelete, menuTableProjection });
            tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            tableToolStripMenuItem.Size = new Size(58, 24);
            tableToolStripMenuItem.Text = "Table";
            // 
            // menuTableCreate
            // 
            menuTableCreate.Name = "menuTableCreate";
            menuTableCreate.Size = new Size(224, 26);
            menuTableCreate.Text = "Create Table";
            menuTableCreate.Click += menuTableCreate_Click;
            // 
            // menuTableDelete
            // 
            menuTableDelete.Name = "menuTableDelete";
            menuTableDelete.Size = new Size(224, 26);
            menuTableDelete.Text = "Delete Table";
            menuTableDelete.Click += menuTableDelete_Click;
            // 
            // menuRows
            // 
            menuRows.DropDownItems.AddRange(new ToolStripItem[] { menuRowAdd, menuRowEdit, menuRowDelete });
            menuRows.Name = "menuRows";
            menuRows.Size = new Size(58, 24);
            menuRows.Text = "Rows";
            // 
            // menuRowAdd
            // 
            menuRowAdd.Name = "menuRowAdd";
            menuRowAdd.Size = new Size(230, 26);
            menuRowAdd.Text = "Add Row";
            menuRowAdd.Click += menuRowAdd_Click;
            // 
            // menuRowEdit
            // 
            menuRowEdit.Name = "menuRowEdit";
            menuRowEdit.Size = new Size(230, 26);
            menuRowEdit.Text = "Edit Selected Row";
            menuRowEdit.Click += menuRowEdit_Click;
            // 
            // menuRowDelete
            // 
            menuRowDelete.Name = "menuRowDelete";
            menuRowDelete.Size = new Size(230, 26);
            menuRowDelete.Text = "Delete Selected Row";
            menuRowDelete.Click += menuRowDelete_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 28);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(listTables);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridRows);
            splitContainer1.Size = new Size(982, 525);
            splitContainer1.SplitterDistance = 200;
            splitContainer1.TabIndex = 1;
            // 
            // listTables
            // 
            listTables.Dock = DockStyle.Fill;
            listTables.FormattingEnabled = true;
            listTables.Location = new Point(0, 0);
            listTables.Name = "listTables";
            listTables.Size = new Size(200, 525);
            listTables.TabIndex = 0;
            listTables.SelectedIndexChanged += listTables_SelectedIndexChanged;
            // 
            // dataGridRows
            // 
            dataGridRows.AllowUserToAddRows = false;
            dataGridRows.AllowUserToDeleteRows = false;
            dataGridRows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridRows.Dock = DockStyle.Fill;
            dataGridRows.Location = new Point(0, 0);
            dataGridRows.Name = "dataGridRows";
            dataGridRows.ReadOnly = true;
            dataGridRows.RowHeadersWidth = 51;
            dataGridRows.Size = new Size(778, 525);
            dataGridRows.TabIndex = 0;
            // 
            // menuTableProjection
            // 
            menuTableProjection.Name = "menuTableProjection";
            menuTableProjection.Size = new Size(224, 26);
            menuTableProjection.Text = "Projection";
            menuTableProjection.Click += menuTableProjection_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniDb";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridRows).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem menuFileNew;
        private ToolStripMenuItem menuFileOpen;
        private ToolStripMenuItem menuFileSave;
        private ToolStripMenuItem menuFileExit;
        private ToolStripMenuItem tableToolStripMenuItem;
        private ToolStripMenuItem menuTableCreate;
        private ToolStripMenuItem menuTableDelete;
        private SplitContainer splitContainer1;
        private ListBox listTables;
        private DataGridView dataGridRows;
        private ToolStripMenuItem menuRows;
        private ToolStripMenuItem menuRowAdd;
        private ToolStripMenuItem menuRowEdit;
        private ToolStripMenuItem menuRowDelete;
        private ToolStripMenuItem menuTableProjection;
    }
}
