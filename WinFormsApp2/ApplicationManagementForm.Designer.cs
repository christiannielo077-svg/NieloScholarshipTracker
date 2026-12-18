namespace WinFormsApp2
{
    partial class ApplicationManagementForm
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
            dgvApplications = new DataGridView();
            btnRefresh = new Button();
            btnUpdateStatus = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            cmbStatus = new ComboBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();
            // 
            // dgvApplications
            // 
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvApplications.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Dock = DockStyle.Fill;
            dgvApplications.Location = new Point(0, 0);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.RowHeadersWidth = 51;
            dgvApplications.RowTemplate.Height = 35;
            dgvApplications.RowTemplate.ReadOnly = true;
            dgvApplications.Size = new Size(1082, 603);
            dgvApplications.TabIndex = 0;
            dgvApplications.CellContentClick += dgvApplications_CellContentClick_1;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(738, 537);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(526, 537);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(189, 29);
            btnUpdateStatus.TabIndex = 2;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(838, 538);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(207, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Application";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(217, 538);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit Application";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(345, 538);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(81, 538);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ApplicationManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 603);
            Controls.Add(btnBack);
            Controls.Add(cmbStatus);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdateStatus);
            Controls.Add(btnRefresh);
            Controls.Add(dgvApplications);
            MinimumSize = new Size(900, 550);
            Name = "ApplicationManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApplicationManagementForm";
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvApplications;
        private Button btnRefresh;
        private Button btnUpdateStatus;
        private Button btnDelete;
        private Button btnEdit;
        private ComboBox cmbStatus;
        private Button btnBack;
    }
}