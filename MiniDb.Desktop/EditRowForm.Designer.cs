namespace MiniDb.Desktop
{
    partial class EditRowForm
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
            gridValues = new DataGridView();
            colFieldName = new DataGridViewTextBoxColumn();
            colFieldValue = new DataGridViewTextBoxColumn();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)gridValues).BeginInit();
            SuspendLayout();
            // 
            // gridValues
            // 
            gridValues.AllowUserToAddRows = false;
            gridValues.AllowUserToDeleteRows = false;
            gridValues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridValues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridValues.Columns.AddRange(new DataGridViewColumn[] { colFieldName, colFieldValue });
            gridValues.Location = new Point(10, 10);
            gridValues.Name = "gridValues";
            gridValues.RowHeadersWidth = 51;
            gridValues.Size = new Size(460, 300);
            gridValues.TabIndex = 0;
            // 
            // colFieldName
            // 
            colFieldName.HeaderText = "Field";
            colFieldName.MinimumWidth = 6;
            colFieldName.Name = "colFieldName";
            colFieldName.ReadOnly = true;
            // 
            // colFieldValue
            // 
            colFieldValue.HeaderText = "Value";
            colFieldValue.MinimumWidth = 6;
            colFieldValue.Name = "colFieldValue";
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(280, 320);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 1;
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
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // EditRowForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(482, 353);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(gridValues);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditRowForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Row";
            ((System.ComponentModel.ISupportInitialize)gridValues).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView gridValues;
        private DataGridViewTextBoxColumn colFieldName;
        private DataGridViewTextBoxColumn colFieldValue;
        private Button btnOk;
        private Button btnCancel;
    }
}