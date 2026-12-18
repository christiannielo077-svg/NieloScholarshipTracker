
namespace WinFormsApp2
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardForm));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            txtStudentNo = new TextBox();
            lblStudentNumber = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            cmbCourse = new ComboBox();
            cmbYearLevel = new ComboBox();
            cmbScholarship = new ComboBox();
            lblCourse = new Label();
            lblYearLevel = new Label();
            lblScholarship = new Label();
            label8 = new Label();
            label9 = new Label();
            btnAttachCor = new Button();
            lblCorFile = new Label();
            lblIncomeTitle = new Label();
            btnAttachIncome = new Button();
            lblIncomeFile = new Label();
            lblIndigencyFile = new Label();
            btnAttachIndigency = new Button();
            lblIndigencyTitle = new Label();
            btnSave = new Button();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            btnManageApplications = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(-2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 137);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(162, 12);
            label1.Name = "label1";
            label1.Size = new Size(376, 41);
            label1.TabIndex = 1;
            label1.Text = "Nielo Scholarship Tracker";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(171, 53);
            label2.Name = "label2";
            label2.Size = new Size(173, 20);
            label2.TabIndex = 2;
            label2.Text = "Welcome, Administrator!";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkRed;
            panel1.Location = new Point(140, 76);
            panel1.Name = "panel1";
            panel1.Size = new Size(775, 10);
            panel1.TabIndex = 3;
            // 
            // txtStudentNo
            // 
            txtStudentNo.Location = new Point(147, 18);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(253, 27);
            txtStudentNo.TabIndex = 4;
            // 
            // lblStudentNumber
            // 
            lblStudentNumber.AutoSize = true;
            lblStudentNumber.BackColor = Color.Transparent;
            lblStudentNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentNumber.ForeColor = SystemColors.ButtonHighlight;
            lblStudentNumber.Location = new Point(10, 20);
            lblStudentNumber.Name = "lblStudentNumber";
            lblStudentNumber.Size = new Size(131, 20);
            lblStudentNumber.TabIndex = 5;
            lblStudentNumber.Text = "Student Number:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.ForeColor = SystemColors.ButtonHighlight;
            lblFullName.Location = new Point(15, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(84, 20);
            lblFullName.TabIndex = 6;
            lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(145, 60);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(255, 27);
            txtFullName.TabIndex = 7;
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(145, 105);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(151, 28);
            cmbCourse.TabIndex = 8;
            // 
            // cmbYearLevel
            // 
            cmbYearLevel.FormattingEnabled = true;
            cmbYearLevel.Location = new Point(683, 21);
            cmbYearLevel.Name = "cmbYearLevel";
            cmbYearLevel.Size = new Size(151, 28);
            cmbYearLevel.TabIndex = 9;
            // 
            // cmbScholarship
            // 
            cmbScholarship.FormattingEnabled = true;
            cmbScholarship.Location = new Point(683, 97);
            cmbScholarship.Name = "cmbScholarship";
            cmbScholarship.Size = new Size(151, 28);
            cmbScholarship.TabIndex = 10;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.BackColor = Color.Transparent;
            lblCourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCourse.ForeColor = SystemColors.ButtonHighlight;
            lblCourse.Location = new Point(15, 105);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(61, 20);
            lblCourse.TabIndex = 11;
            lblCourse.Text = "Course:";
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.BackColor = Color.Transparent;
            lblYearLevel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblYearLevel.ForeColor = SystemColors.ButtonHighlight;
            lblYearLevel.Location = new Point(528, 29);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(83, 20);
            lblYearLevel.TabIndex = 12;
            lblYearLevel.Text = "Year Level:";
            // 
            // lblScholarship
            // 
            lblScholarship.AutoSize = true;
            lblScholarship.BackColor = Color.Transparent;
            lblScholarship.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblScholarship.ForeColor = SystemColors.ButtonHighlight;
            lblScholarship.Location = new Point(503, 100);
            lblScholarship.Name = "lblScholarship";
            lblScholarship.Size = new Size(154, 20);
            lblScholarship.TabIndex = 13;
            lblScholarship.Text = "Scholarship Program";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label8.ForeColor = Color.DarkRed;
            label8.Location = new Point(23, 297);
            label8.Name = "label8";
            label8.Size = new Size(238, 31);
            label8.TabIndex = 14;
            label8.Text = "Required Documents";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            label9.Location = new Point(28, 15);
            label9.Name = "label9";
            label9.Size = new Size(221, 25);
            label9.TabIndex = 15;
            label9.Text = "Certificate of Registration:";
            // 
            // btnAttachCor
            // 
            btnAttachCor.BackColor = Color.Transparent;
            btnAttachCor.Location = new Point(159, 58);
            btnAttachCor.Name = "btnAttachCor";
            btnAttachCor.Size = new Size(94, 29);
            btnAttachCor.TabIndex = 16;
            btnAttachCor.Text = "Browse";
            btnAttachCor.UseVisualStyleBackColor = false;
            btnAttachCor.Click += btnAttachCor_Click;
            // 
            // lblCorFile
            // 
            lblCorFile.AutoSize = true;
            lblCorFile.BackColor = Color.Transparent;
            lblCorFile.Location = new Point(28, 63);
            lblCorFile.Name = "lblCorFile";
            lblCorFile.Size = new Size(113, 20);
            lblCorFile.TabIndex = 17;
            lblCorFile.Text = "No file selected";
            // 
            // lblIncomeTitle
            // 
            lblIncomeTitle.AutoSize = true;
            lblIncomeTitle.BackColor = Color.Transparent;
            lblIncomeTitle.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblIncomeTitle.Location = new Point(341, 15);
            lblIncomeTitle.Name = "lblIncomeTitle";
            lblIncomeTitle.Size = new Size(157, 25);
            lblIncomeTitle.TabIndex = 20;
            lblIncomeTitle.Text = "Income Certificate";
            // 
            // btnAttachIncome
            // 
            btnAttachIncome.BackColor = Color.Transparent;
            btnAttachIncome.Location = new Point(460, 58);
            btnAttachIncome.Name = "btnAttachIncome";
            btnAttachIncome.Size = new Size(94, 29);
            btnAttachIncome.TabIndex = 19;
            btnAttachIncome.Text = "Browse";
            btnAttachIncome.UseVisualStyleBackColor = false;
            btnAttachIncome.Click += btnAttachIncome_Click;
            // 
            // lblIncomeFile
            // 
            lblIncomeFile.AutoSize = true;
            lblIncomeFile.BackColor = Color.Transparent;
            lblIncomeFile.Location = new Point(341, 63);
            lblIncomeFile.Name = "lblIncomeFile";
            lblIncomeFile.Size = new Size(113, 20);
            lblIncomeFile.TabIndex = 18;
            lblIncomeFile.Text = "No file selected";
            // 
            // lblIndigencyFile
            // 
            lblIndigencyFile.AutoSize = true;
            lblIndigencyFile.BackColor = Color.Transparent;
            lblIndigencyFile.Location = new Point(610, 62);
            lblIndigencyFile.Name = "lblIndigencyFile";
            lblIndigencyFile.Size = new Size(113, 20);
            lblIndigencyFile.TabIndex = 23;
            lblIndigencyFile.Text = "No file selected";
            // 
            // btnAttachIndigency
            // 
            btnAttachIndigency.BackColor = Color.Transparent;
            btnAttachIndigency.Location = new Point(740, 58);
            btnAttachIndigency.Name = "btnAttachIndigency";
            btnAttachIndigency.Size = new Size(94, 29);
            btnAttachIndigency.TabIndex = 22;
            btnAttachIndigency.Text = "Browse";
            btnAttachIndigency.UseVisualStyleBackColor = false;
            btnAttachIndigency.Click += btnAttachIndigency_Click;
            // 
            // lblIndigencyTitle
            // 
            lblIndigencyTitle.AutoSize = true;
            lblIndigencyTitle.BackColor = Color.Transparent;
            lblIndigencyTitle.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblIndigencyTitle.Location = new Point(610, 15);
            lblIndigencyTitle.Name = "lblIndigencyTitle";
            lblIndigencyTitle.Size = new Size(196, 25);
            lblIndigencyTitle.TabIndex = 21;
            lblIndigencyTitle.Text = "Certificate of Indigency";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkRed;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ButtonHighlight;
            btnSave.Location = new Point(433, 540);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(119, 29);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkRed;
            panel2.Location = new Point(-2, 131);
            panel2.Name = "panel2";
            panel2.Size = new Size(11, 469);
            panel2.TabIndex = 25;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkRed;
            panel3.Controls.Add(btnManageApplications);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(lblStudentNumber);
            panel3.Controls.Add(lblFullName);
            panel3.Controls.Add(lblCourse);
            panel3.Controls.Add(lblYearLevel);
            panel3.Controls.Add(lblScholarship);
            panel3.Controls.Add(txtStudentNo);
            panel3.Controls.Add(txtFullName);
            panel3.Controls.Add(cmbCourse);
            panel3.Controls.Add(cmbScholarship);
            panel3.Controls.Add(cmbYearLevel);
            panel3.Location = new Point(1, 134);
            panel3.Name = "panel3";
            panel3.Size = new Size(914, 160);
            panel3.TabIndex = 26;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Location = new Point(471, 21);
            panel4.Name = "panel4";
            panel4.Size = new Size(5, 112);
            panel4.TabIndex = 14;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.AppWorkspace;
            panel5.Controls.Add(label9);
            panel5.Controls.Add(btnAttachIndigency);
            panel5.Controls.Add(lblIndigencyFile);
            panel5.Controls.Add(lblCorFile);
            panel5.Controls.Add(btnAttachCor);
            panel5.Controls.Add(lblIndigencyTitle);
            panel5.Controls.Add(lblIncomeTitle);
            panel5.Controls.Add(btnAttachIncome);
            panel5.Controls.Add(lblIncomeFile);
            panel5.Location = new Point(1, 331);
            panel5.Name = "panel5";
            panel5.Size = new Size(925, 184);
            panel5.TabIndex = 27;
            // 
            // panel6
            // 
            panel6.BackColor = Color.DarkRed;
            panel6.Location = new Point(1, 590);
            panel6.Name = "panel6";
            panel6.Size = new Size(928, 10);
            panel6.TabIndex = 4;
            // 
            // btnManageApplications
            // 
            btnManageApplications.Location = new Point(341, 118);
            btnManageApplications.Name = "btnManageApplications";
            btnManageApplications.Size = new Size(94, 29);
            btnManageApplications.TabIndex = 15;
            btnManageApplications.Text = "Manage Application";
            btnManageApplications.UseVisualStyleBackColor = true;
            btnManageApplications.Click += btnManageApplications_Click;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(panel6);
            Controls.Add(btnSave);
            Controls.Add(label8);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel5);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminDashboardForm";
            Text = "Nielo Scholarship Tracker";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private TextBox txtStudentNo;
        private Label lblStudentNumber;
        private Label lblFullName;
        private TextBox txtFullName;
        private ComboBox cmbCourse;
        private ComboBox cmbYearLevel;
        private ComboBox cmbScholarship;
        private Label lblCourse;
        private Label lblYearLevel;
        private Label lblScholarship;
        private Label label8;
        private Label label9;
        private Button btnAttachCor;
        private Label lblCorFile;
        private Label lblIncomeTitle;
        private Button btnAttachIncome;
        private Label lblIncomeFile;
        private Label lblIndigencyFile;
        private Button btnAttachIndigency;
        private Label lblIndigencyTitle;
        private Button btnSave;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Button btnManageApplications;
    }
}
