using System;
using System.Drawing;
using System.Windows.Forms;
using ScholarshipTrackerSystem.BusinessLogic;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private readonly AuthenticationLogic _authLogic = new AuthenticationLogic();
        private readonly ScholarshipRequirementLogic _reqLogic = new ScholarshipRequirementLogic();
        private readonly ApplicationStatusLogic _statusLogic = new ApplicationStatusLogic();

        private TextBox txtStudentNo = null!;
        private ComboBox cmbProgram = null!;
        private TextBox txtGwa = null!;
        private TextBox txtIncome = null!;
        private CheckBox chkCor = null!;
        private CheckBox chkGrades = null!;
        private CheckBox chkIndigency = null!;
        private RichTextBox rtbOutput = null!;

        public Form1()
        {
            InitializeComponent();
            BuildCleanForm();
        }

        private void BuildCleanForm()
        {
            this.Text = "PUP Scholarship Application Tracker";
            this.Size = new Size(800, 540);
            this.MinimumSize = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = Color.White;

            // Student Number
            Label lblStudent = new Label { Text = "Student Number:", Location = new Point(24, 24), AutoSize = true };
            txtStudentNo = new TextBox { Location = new Point(150, 20), Width = 210, PlaceholderText = "2024-00001-BN-0 or ADMIN" };

            Button btnRequirements = new Button { Text = "View Requirements", Location = new Point(372, 19), Size = new Size(145, 28) };
            Button btnCheckStatus = new Button { Text = "Check Status", Location = new Point(525, 19), Size = new Size(115, 28) };
            Button btnAdminAll = new Button
            {
                Text = "Admin: All Apps",
                Location = new Point(648, 19),
                Size = new Size(115, 28),
                Font = new Font("Segoe UI", 8.5F)
            };

            // Scholarship Program
            Label lblProgram = new Label { Text = "Program:", Location = new Point(24, 62), AutoSize = true };
            cmbProgram = new ComboBox
            {
                Location = new Point(150, 58),
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProgram.Items.AddRange(new object[]
            {
                "1 - Academic Excellence Grant",
                "2 - Student Assistance Program"
            });
            cmbProgram.SelectedIndex = 0;

            // GWA & Monthly Income
            Label lblGwa = new Label { Text = "GWA:", Location = new Point(24, 100), AutoSize = true };
            txtGwa = new TextBox { Location = new Point(150, 96), Width = 100, PlaceholderText = "1.50" };

            Label lblIncome = new Label { Text = "Monthly Income (₱):", Location = new Point(275, 100), AutoSize = true };
            txtIncome = new TextBox { Location = new Point(405, 96), Width = 135, PlaceholderText = "15000" };

            // Checklist
            Label lblChecklist = new Label { Text = "Requirements:", Location = new Point(24, 138), AutoSize = true };
            chkCor = new CheckBox { Text = "COR", Location = new Point(150, 136), AutoSize = true };
            chkGrades = new CheckBox { Text = "Copy of Grades", Location = new Point(225, 136), AutoSize = true };
            chkIndigency = new CheckBox { Text = "Indigency / Income", Location = new Point(355, 136), AutoSize = true };

            // Action Buttons
            Button btnSubmit = new Button
            {
                Text = "Submit / Update Application",
                Location = new Point(150, 174),
                Size = new Size(210, 32),
                BackColor = Color.FromArgb(128, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button btnClear = new Button
            {
                Text = "Clear",
                Location = new Point(372, 174),
                Size = new Size(80, 32)
            };

            // Output Box (sumasabay sa paglaki kapag naka-full screen)
            rtbOutput = new RichTextBox
            {
                Location = new Point(24, 222),
                Size = new Size(this.ClientSize.Width - 48, this.ClientSize.Height - 246),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F)
            };

            // Events
            btnRequirements.Click += BtnRequirements_Click;
            btnCheckStatus.Click += BtnCheckStatus_Click;
            btnSubmit.Click += BtnSubmit_Click;
            btnAdminAll.Click += BtnAdminAll_Click;
            btnClear.Click += (_, _) => rtbOutput.Clear();

            this.Controls.AddRange(new Control[]
            {
                lblStudent, txtStudentNo, btnRequirements, btnCheckStatus, btnAdminAll,
                lblProgram, cmbProgram,
                lblGwa, txtGwa, lblIncome, txtIncome,
                lblChecklist, chkCor, chkGrades, chkIndigency,
                btnSubmit, btnClear,
                rtbOutput
            });
        }

        private int SelectedProgramType => cmbProgram.SelectedIndex == 1 ? 2 : 1;

        private bool TryGetAuthenticatedStudent(out string studentNo)
        {
            studentNo = (txtStudentNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            if (!_authLogic.IsStudentNumberCorrect(studentNo))
            {
                rtbOutput.Text = "[Authentication Failed] Ilagay ang valid student number (hal. 2024-00001-BN-0).";
                return false;
            }
            return true;
        }

        private void BtnRequirements_Click(object? sender, EventArgs e)
        {
            rtbOutput.Text = "--- SCHOLARSHIP REQUIREMENTS ---\n" +
                             _reqLogic.GetRequirements(SelectedProgramType);
        }

        private void BtnCheckStatus_Click(object? sender, EventArgs e)
        {
            if (!TryGetAuthenticatedStudent(out string studentNo)) return;

            rtbOutput.Text = "--- MY APPLICATION STATUS ---\n" +
                             _statusLogic.CheckStatus(studentNo, SelectedProgramType);
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            if (!TryGetAuthenticatedStudent(out string studentNo)) return;

            if (!double.TryParse(txtGwa.Text.Trim(), out double gwa) || gwa <= 0)
            {
                rtbOutput.Text = "[Error] Ilagay ang valid na GWA (hal. 1.50).";
                return;
            }

            if (!double.TryParse(txtIncome.Text.Trim(), out double income) || income < 0)
            {
                rtbOutput.Text = "[Error] Ilagay ang valid na monthly income (hal. 15000).";
                return;
            }

            string result = _statusLogic.SubmitOrUpdateApplication(
                studentNo,
                SelectedProgramType,
                gwa,
                income,
                chkCor.Checked,
                chkGrades.Checked,
                chkIndigency.Checked);

            rtbOutput.Text = result + "\n\n" + _statusLogic.CheckStatus(studentNo, SelectedProgramType);
        }

        private void BtnAdminAll_Click(object? sender, EventArgs e)
        {
            string input = (txtStudentNo.Text ?? string.Empty).Trim().ToUpperInvariant();
            if (input != "ADMIN")
            {
                rtbOutput.Text = "[Admin Only] I-type ang ADMIN sa Student Number box para makita ang lahat ng applications.";
                return;
            }

            rtbOutput.Text = _statusLogic.GetAllApplicationsReport();
        }
    }
}