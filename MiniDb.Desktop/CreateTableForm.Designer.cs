namespace MiniDb.Desktop
{
    partial class CreateTableForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTableName = new Label();
            txtTableName = new TextBox();
            gridFields = new DataGridView();
            colFieldName = new DataGridViewTextBoxColumn();
            colFieldType = new DataGridViewComboBoxColumn();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)gridFields).BeginInit();
            SuspendLayout();
            // 
            // lblTableName
            // 
            lblTableName.AutoSize = true;
            lblTableName.Location = new Point(10, 15);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(88, 20);
            lblTableName.TabIndex = 0;
            lblTableName.Text = "Table name:";
            // 
            // txtTableName
            // 
            txtTableName.Location = new Point(100, 12);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(350, 27);
            txtTableName.TabIndex = 1;
            // 
            // gridFields
            // 
            gridFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFields.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridFields.Columns.AddRange(new DataGridViewColumn[] { colFieldName, colFieldType });
            gridFields.Location = new Point(10, 50);
            gridFields.Name = "gridFields";
            gridFields.RowHeadersWidth = 51;
            gridFields.Size = new Size(440, 250);
            gridFields.TabIndex = 2;
            gridFields.DataError += gridFields_DataError;
            // 
            // colFieldName
            // 
            colFieldName.HeaderText = "Field name";
            colFieldName.MinimumWidth = 6;
            colFieldName.Name = "colFieldName";
            // 
            // colFieldType
            // 
            colFieldType.HeaderText = "Field type";
            colFieldType.MinimumWidth = 6;
            colFieldType.Name = "colFieldType";
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(280, 320);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 3;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(370, 320);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // CreateTableForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(482, 353);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(gridFields);
            Controls.Add(txtTableName);
            Controls.Add(lblTableName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CreateTableForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create Table";
            ((System.ComponentModel.ISupportInitialize)gridFields).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTableName;
        private TextBox txtTableName;
        private DataGridView gridFields;
        private DataGridViewTextBoxColumn colFieldName;
        private DataGridViewComboBoxColumn colFieldType;
        private Button btnOk;
        private Button btnCancel;
    }
}