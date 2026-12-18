
using DATALOGIC;
using ScholarshipTrackerDataLogic;
using System;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class AdminDashboardForm : Form
    {
        private string corFilePath = "";
        private string incomeFilePath = "";
        private string indigencyFilePath = "";

        private ApplicationRepository repository =
            new ApplicationRepository();

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        // Opens the file picker
        private string BrowseDocument(string documentName)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select " + documentName;

                openFileDialog.Filter =
                    "PDF Files (*.pdf)|*.pdf|" +
                    "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|" +
                    "All Files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    return openFileDialog.FileName;
                }
            }

            return "";
        }

        // Attach COR
        private void btnAttachCor_Click(object sender, EventArgs e)
        {
            string selectedFile = BrowseDocument("Certificate of Registration");

            if (selectedFile != "")
            {
                corFilePath = selectedFile;
                lblCorFile.Text = Path.GetFileName(corFilePath);
            }
        }

        // Attach Income Certificate
        private void btnAttachIncome_Click(object sender, EventArgs e)
        {
            string selectedFile = BrowseDocument("Income Certificate");

            if (selectedFile != "")
            {
                incomeFilePath = selectedFile;
                lblIncomeFile.Text = Path.GetFileName(incomeFilePath);
            }
        }

        // Attach Certificate of Indigency
        private void btnAttachIndigency_Click(object sender, EventArgs e)
        {
            string selectedFile = BrowseDocument("Certificate of Indigency");

            if (selectedFile != "")
            {
                indigencyFilePath = selectedFile;
                lblIndigencyFile.Text = Path.GetFileName(indigencyFilePath);
            }
        }

        // Save application to JSON

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check student information
            if (string.IsNullOrWhiteSpace(txtStudentNo.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(cmbCourse.Text) ||
                string.IsNullOrWhiteSpace(cmbYearLevel.Text) ||
                string.IsNullOrWhiteSpace(cmbScholarship.Text))
            {
                MessageBox.Show("Please complete all student information.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Check required documents
            if (string.IsNullOrWhiteSpace(corFilePath) ||
                string.IsNullOrWhiteSpace(incomeFilePath) ||
                string.IsNullOrWhiteSpace(indigencyFilePath))
            {
                MessageBox.Show("Please attach all three required documents.",
                    "Missing Documents",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Create application record
            ScholarshipApplication application = new ScholarshipApplication
            {
                StudentNumber = txtStudentNo.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Course = cmbCourse.Text,
                YearLevel = cmbYearLevel.Text,
                Scholarship = cmbScholarship.Text,

                CorFilePath = corFilePath,
                IncomeFilePath = incomeFilePath,
                IndigencyFilePath = indigencyFilePath,

                DateSubmitted = DateTime.Now
            };

            // Open Double Check Form
            using (DoubleCheckForm reviewForm = new DoubleCheckForm(application))
            {
                if (reviewForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Clear fields only after successful saving
                    txtStudentNo.Clear();
                    txtFullName.Clear();

                    cmbCourse.SelectedIndex = -1;
                    cmbYearLevel.SelectedIndex = -1;
                    cmbScholarship.SelectedIndex = -1;

                    corFilePath = "";
                    incomeFilePath = "";
                    indigencyFilePath = "";

                    lblCorFile.Text = "No file selected";
                    lblIncomeFile.Text = "No file selected";
                    lblIndigencyFile.Text = "No file selected";
                }
            }
        }

        private void btnManageApplications_Click(object sender, EventArgs e)
        {
            using (ApplicationManagementForm form =
                new ApplicationManagementForm())
            {
                form.ShowDialog();
            }
        }
    }
}

