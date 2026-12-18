
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ScholarshipTrackerDataLogic;
using Microsoft.VisualBasic;

namespace WinFormsApp2
{
    public partial class ApplicationManagementForm : Form
    {
        private readonly ApplicationRepository repository =
            new ApplicationRepository();

        public ApplicationManagementForm()
        {
            InitializeComponent();

            // FORM SETTINGS
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1100, 650);
            this.MinimumSize = new Size(900, 550);
            this.Text = "Application Management";

            // STATUS OPTIONS
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Approved");
            cmbStatus.Items.Add("Not Accepted");

            // DATAGRIDVIEW SETTINGS
            dgvApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvApplications.MultiSelect = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AllowUserToDeleteRows = false;

            dgvApplications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvApplications.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvApplications.RowTemplate.Height = 35;

            dgvApplications.Font =
                new Font("Segoe UI", 9F);

            dgvApplications.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvApplications.ColumnHeadersHeight = 40;
            dgvApplications.ScrollBars = ScrollBars.Both;

            dgvApplications.AllowUserToResizeColumns = true;
            dgvApplications.AllowUserToResizeRows = true;

            // BUTTON EVENTS
            btnRefresh.Click += btnRefresh_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnUpdateStatus.Click += btnUpdateStatus_Click;

            // DOCUMENT CLICK EVENT
            dgvApplications.CellContentClick +=
                dgvApplications_CellContentClick;

            LoadApplications();
        }

        // LOAD APPLICATIONS
        private void LoadApplications()
        {
            try
            {
                dgvApplications.DataSource = null;
                dgvApplications.DataSource = repository.GetAll();

                if (dgvApplications.Columns.Count > 0)
                {
                    SetColumnWidth("ApplicationID", 80);
                    SetColumnWidth("StudentNumber", 130);
                    SetColumnWidth("FullName", 180);
                    SetColumnWidth("Course", 150);
                    SetColumnWidth("YearLevel", 100);
                    SetColumnWidth("Scholarship", 160);
                    SetColumnWidth("DateSubmitted", 140);
                    SetColumnWidth("Status", 110);

                    SetColumnWidth("CorFilePath", 250);
                    SetColumnWidth("IncomeFilePath", 250);
                    SetColumnWidth("IndigencyFilePath", 250);

                    MakeLinkColumn("CorFilePath", "View COR");
                    MakeLinkColumn("IncomeFilePath", "View Income");
                    MakeLinkColumn("IndigencyFilePath", "View Indigency");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load applications:\n" + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SET COLUMN WIDTH
        private void SetColumnWidth(string columnName, int width)
        {
            if (dgvApplications.Columns.Contains(columnName))
            {
                dgvApplications.Columns[columnName].Width = width;
            }
        }

        // MAKE DOCUMENT COLUMN CLICKABLE
        private void MakeLinkColumn(string columnName, string headerText)
        {
            if (!dgvApplications.Columns.Contains(columnName))
                return;

            int index = dgvApplications.Columns[columnName].Index;

            DataGridViewLinkColumn linkColumn =
                new DataGridViewLinkColumn();

            linkColumn.Name = columnName;
            linkColumn.DataPropertyName = columnName;
            linkColumn.HeaderText = headerText;
            linkColumn.Width = 250;
            linkColumn.TrackVisitedState = false;
            linkColumn.LinkBehavior = LinkBehavior.HoverUnderline;
            linkColumn.DefaultCellStyle.NullValue = "No attachment";

            dgvApplications.Columns.RemoveAt(index);
            dgvApplications.Columns.Insert(index, linkColumn);
        }

        // OPEN ATTACHED DOCUMENT
        private void OpenDocument(string filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    MessageBox.Show("No document is attached.");
                    return;
                }

                if (!File.Exists(filePath))
                {
                    MessageBox.Show(
                        "The attached document could not be found:\n" +
                        filePath);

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
                MessageBox.Show(
                    "Unable to open document:\n" + ex.Message);
            }
        }

        // DOCUMENT LINK CLICK
        private void dgvApplications_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvApplications.Rows[e.RowIndex].DataBoundItem
                is not ScholarshipApplication application)
                return;

            string columnName =
                dgvApplications.Columns[e.ColumnIndex].Name;

            switch (columnName)
            {
                case "CorFilePath":
                    OpenDocument(application.CorFilePath);
                    break;

                case "IncomeFilePath":
                    OpenDocument(application.IncomeFilePath);
                    break;

                case "IndigencyFilePath":
                    OpenDocument(application.IndigencyFilePath);
                    break;
            }
        }

        // GET SELECTED APPLICATION
        private ScholarshipApplication GetSelectedApplication()
        {
            if (dgvApplications.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application first.");
                return null;
            }

            return dgvApplications.SelectedRows[0].DataBoundItem
                as ScholarshipApplication;
        }

        // REFRESH
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        // EDIT APPLICATION
        private void btnEdit_Click(object sender, EventArgs e)
        {
            ScholarshipApplication application =
                GetSelectedApplication();

            if (application == null)
                return;

            string studentNumber = Interaction.InputBox(
                "Enter Student Number:",
                "Edit Application",
                application.StudentNumber);

            if (string.IsNullOrWhiteSpace(studentNumber))
                return;

            string fullName = Interaction.InputBox(
                "Enter Full Name:",
                "Edit Application",
                application.FullName);

            if (string.IsNullOrWhiteSpace(fullName))
                return;

            string course = Interaction.InputBox(
                "Enter Course:",
                "Edit Application",
                application.Course);

            if (string.IsNullOrWhiteSpace(course))
                return;

            string yearLevel = Interaction.InputBox(
                "Enter Year Level:",
                "Edit Application",
                application.YearLevel);

            if (string.IsNullOrWhiteSpace(yearLevel))
                return;

            string scholarship = Interaction.InputBox(
                "Enter Scholarship:",
                "Edit Application",
                application.Scholarship);

            if (string.IsNullOrWhiteSpace(scholarship))
                return;

            application.StudentNumber = studentNumber;
            application.FullName = fullName;
            application.Course = course;
            application.YearLevel = yearLevel;
            application.Scholarship = scholarship;

            try
            {
                repository.Update(application);

                MessageBox.Show(
                    "Application updated successfully!");

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update application:\n" + ex.Message);
            }
        }

        // DELETE APPLICATION
        private void btnDelete_Click(object sender, EventArgs e)
        {
            ScholarshipApplication application =
                GetSelectedApplication();

            if (application == null)
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this application?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(application.ApplicationID);

                MessageBox.Show(
                    "Application deleted successfully!");

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete application:\n" + ex.Message);
            }
        }

        // UPDATE STATUS
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            ScholarshipApplication application =
                GetSelectedApplication();

            if (application == null)
                return;

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select an application status.");
                return;
            }

            string status = cmbStatus.SelectedItem.ToString();

            try
            {
                repository.UpdateStatus(
                    application.ApplicationID,
                    status);

                MessageBox.Show(
                    "Application status updated successfully!");

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update status:\n" + ex.Message);
            }
        }

        private void dgvApplications_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
