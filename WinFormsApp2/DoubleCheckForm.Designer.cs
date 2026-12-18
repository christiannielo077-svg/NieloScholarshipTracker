namespace WinFormsApp2
{
    partial class DoubleCheckForm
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
            lblStudentNo = new Label();
            lblFullName = new Label();
            lblCourse = new Label();
            lblYearLevel = new Label();
            lblScholarship = new Label();
            lblCorFile = new Label();
            lblIncomeFile = new Label();
            lblIndigencyFile = new Label();
            btnViewCor = new Button();
            btnViewIncome = new Button();
            btnViewIndigency = new Button();
            btnBack = new Button();
            btnConfirmSave = new Button();
            SuspendLayout();
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.Location = new Point(27, 22);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(118, 20);
            lblStudentNo.TabIndex = 0;
            lblStudentNo.Text = "Student Number";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(27, 59);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(76, 20);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(27, 109);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(54, 20);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course";
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Location = new Point(27, 152);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(75, 20);
            lblYearLevel.TabIndex = 3;
            lblYearLevel.Text = "Year Level";
            // 
            // lblScholarship
            // 
            lblScholarship.AutoSize = true;
            lblScholarship.Location = new Point(27, 196);
            lblScholarship.Name = "lblScholarship";
            lblScholarship.Size = new Size(85, 20);
            lblScholarship.TabIndex = 4;
            lblScholarship.Text = "Scholarship";
            // 
            // lblCorFile
            // 
            lblCorFile.AutoSize = true;
            lblCorFile.Location = new Point(27, 238);
            lblCorFile.Name = "lblCorFile";
            lblCorFile.Size = new Size(100, 20);
            lblCorFile.TabIndex = 5;
            lblCorFile.Text = "COR filename";
            // 
            // lblIncomeFile
            // 
            lblIncomeFile.AutoSize = true;
            lblIncomeFile.Location = new Point(27, 279);
            lblIncomeFile.Name = "lblIncomeFile";
            lblIncomeFile.Size = new Size(120, 20);
            lblIncomeFile.TabIndex = 6;
            lblIncomeFile.Text = "Income filename";
            // 
            // lblIndigencyFile
            // 
            lblIndigencyFile.AutoSize = true;
            lblIndigencyFile.Location = new Point(27, 320);
            lblIndigencyFile.Name = "lblIndigencyFile";
            lblIndigencyFile.Size = new Size(135, 20);
            lblIndigencyFile.TabIndex = 7;
            lblIndigencyFile.Text = "Indigency filename";
            // 
            // btnViewCor
            // 
            btnViewCor.Location = new Point(52, 349);
            btnViewCor.Name = "btnViewCor";
            btnViewCor.Size = new Size(94, 29);
            btnViewCor.TabIndex = 8;
            btnViewCor.Text = "View COR";
            btnViewCor.UseVisualStyleBackColor = true;
            btnViewCor.Click += btnViewCor_Click;
            // 
            // btnViewIncome
            // 
            btnViewIncome.Location = new Point(353, 211);
            btnViewIncome.Name = "btnViewIncome";
            btnViewIncome.Size = new Size(143, 29);
            btnViewIncome.TabIndex = 9;
            btnViewIncome.Text = "View Income";
            btnViewIncome.UseVisualStyleBackColor = true;
            btnViewIncome.Click += btnViewIncome_Click;
            // 
            // btnViewIndigency
            // 
            btnViewIndigency.Location = new Point(402, 386);
            btnViewIndigency.Name = "btnViewIndigency";
            btnViewIndigency.Size = new Size(141, 29);
            btnViewIndigency.TabIndex = 10;
            btnViewIndigency.Text = "View Indigency";
            btnViewIndigency.UseVisualStyleBackColor = true;
            btnViewIndigency.Click += btnViewIndigency_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(265, 349);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(133, 29);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back to Edit";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnConfirmSave
            // 
            btnConfirmSave.Location = new Point(361, 297);
            btnConfirmSave.Name = "btnConfirmSave";
            btnConfirmSave.Size = new Size(149, 29);
            btnConfirmSave.TabIndex = 12;
            btnConfirmSave.Text = "Confirm & Save";
            btnConfirmSave.UseVisualStyleBackColor = true;
            btnConfirmSave.Click += btnConfirmSave_Click;
            // 
            // DoubleCheckForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirmSave);
            Controls.Add(btnBack);
            Controls.Add(btnViewIndigency);
            Controls.Add(btnViewIncome);
            Controls.Add(btnViewCor);
            Controls.Add(lblIndigencyFile);
            Controls.Add(lblIncomeFile);
            Controls.Add(lblCorFile);
            Controls.Add(lblScholarship);
            Controls.Add(lblYearLevel);
            Controls.Add(lblCourse);
            Controls.Add(lblFullName);
            Controls.Add(lblStudentNo);
            Name = "DoubleCheckForm";
            Text = "DoubleCheckForm";
            Load += DoubleCheckForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentNo;
        private Label lblFullName;
        private Label lblCourse;
        private Label lblYearLevel;
        private Label lblScholarship;
        private Label lblCorFile;
        private Label lblIncomeFile;
        private Label lblIndigencyFile;
        private Button btnViewCor;
        private Button btnViewIncome;
        private Button btnViewIndigency;
        private Button btnBack;
        private Button btnConfirmSave;
    }
}