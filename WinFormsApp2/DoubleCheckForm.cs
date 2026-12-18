
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ScholarshipTrackerDataLogic;

namespace WinFormsApp2
{
    public partial class DoubleCheckForm : Form
    {
        private ScholarshipApplication application;

        private ApplicationRepository repository =
            new ApplicationRepository();

        public DoubleCheckForm(ScholarshipApplication app)
        {
            InitializeComponent();

            application = app;

            lblStudentNo.Text = application.StudentNumber;
            lblFullName.Text = application.FullName;
            lblCourse.Text = application.Course;
            lblYearLevel.Text = application.YearLevel;
            lblScholarship.Text = application.Scholarship;

            lblCorFile.Text = Path.GetFileName(application.CorFilePath);
            lblIncomeFile.Text = Path.GetFileName(application.IncomeFilePath);
            lblIndigencyFile.Text = Path.GetFileName(application.IndigencyFilePath);
        }

        private void OpenDocument(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("The selected document could not be found.");
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open document: " + ex.Message);
            }
        }

        private void btnViewCor_Click(object sender, EventArgs e)
        {
            OpenDocument(application.CorFilePath);
        }

        private void btnViewIncome_Click(object sender, EventArgs e)
        {
            OpenDocument(application.IncomeFilePath);
        }

        private void btnViewIndigency_Click(object sender, EventArgs e)
        {
            OpenDocument(application.IndigencyFilePath);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConfirmSave_Click(object sender, EventArgs e)
        {
            try
            {
                repository.Save(application);

                MessageBox.Show(
                    "Application successfully saved!",
                    "Save Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save application:\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DoubleCheckForm_Load(object sender, EventArgs e)
        {
        }
    }
}
