
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using DATALOGIC;

namespace ScholarshipTrackerDataLogic
{
    public class ApplicationRepository
    {
        private readonly DatabaseConnection database =
            new DatabaseConnection();

        // GET ALL APPLICATIONS
        public List<ScholarshipApplication> GetAll()
        {
            List<ScholarshipApplication> applications =
                new List<ScholarshipApplication>();

            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        s.StudentNumber,
                        s.FullName,
                        s.Course,
                        s.YearLevel,
                        a.ApplicationID,
                        a.Scholarship,
                        a.DateSubmitted,
                        a.Status,
                        d.DocumentType,
                        d.FilePath
                    FROM ScholarshipApplications a
                    INNER JOIN Students s
                        ON a.StudentID = s.StudentID
                    LEFT JOIN ApplicationDocuments d
                        ON a.ApplicationID = d.ApplicationID
                    ORDER BY a.ApplicationID;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Dictionary<int, ScholarshipApplication> records =
                        new Dictionary<int, ScholarshipApplication>();

                    while (reader.Read())
                    {
                        int applicationID = reader.GetInt32(4);

                        if (!records.ContainsKey(applicationID))
                        {
                            ScholarshipApplication application =
                                new ScholarshipApplication
                                {
                                    ApplicationID = applicationID,
                                    StudentNumber = reader.GetString(0),
                                    FullName = reader.GetString(1),
                                    Course = reader.GetString(2),
                                    YearLevel = reader.GetString(3),
                                    Scholarship = reader.GetString(5),
                                    DateSubmitted = reader.GetDateTime(6),
                                    Status = reader.GetString(7)
                                };

                            records.Add(applicationID, application);
                        }

                        if (!reader.IsDBNull(8) &&
                            !reader.IsDBNull(9))
                        {
                            string documentType = reader.GetString(8);
                            string filePath = reader.GetString(9);

                            ScholarshipApplication application =
                                records[applicationID];

                            switch (documentType)
                            {
                                case "COR":
                                    application.CorFilePath = filePath;
                                    break;

                                case "Income":
                                    application.IncomeFilePath = filePath;
                                    break;

                                case "Indigency":
                                    application.IndigencyFilePath = filePath;
                                    break;
                            }
                        }
                    }

                    applications.AddRange(records.Values);
                }
            }

            return applications;
        }

        // SAVE NEW APPLICATION
        public void Save(ScholarshipApplication application)
        {
            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int studentID;

                        string studentQuery = @"
                            SELECT StudentID
                            FROM Students
                            WHERE StudentNumber = @StudentNumber;";

                        using (SqlCommand command =
                            new SqlCommand(studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@StudentNumber", application.StudentNumber);

                            object result = command.ExecuteScalar();

                            if (result != null)
                            {
                                studentID = Convert.ToInt32(result);

                                string updateQuery = @"
                                    UPDATE Students
                                    SET FullName = @FullName,
                                        Course = @Course,
                                        YearLevel = @YearLevel
                                    WHERE StudentID = @StudentID;";

                                using (SqlCommand updateCommand =
                                    new SqlCommand(updateQuery, connection, transaction))
                                {
                                    updateCommand.Parameters.AddWithValue(
                                        "@FullName", application.FullName);

                                    updateCommand.Parameters.AddWithValue(
                                        "@Course", application.Course);

                                    updateCommand.Parameters.AddWithValue(
                                        "@YearLevel", application.YearLevel);

                                    updateCommand.Parameters.AddWithValue(
                                        "@StudentID", studentID);

                                    updateCommand.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                string insertStudent = @"
                                    INSERT INTO Students
                                    (StudentNumber, FullName, Course, YearLevel)
                                    VALUES
                                    (@StudentNumber, @FullName, @Course, @YearLevel);

                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand insertCommand =
                                    new SqlCommand(insertStudent, connection, transaction))
                                {
                                    insertCommand.Parameters.AddWithValue(
                                        "@StudentNumber", application.StudentNumber);

                                    insertCommand.Parameters.AddWithValue(
                                        "@FullName", application.FullName);

                                    insertCommand.Parameters.AddWithValue(
                                        "@Course", application.Course);

                                    insertCommand.Parameters.AddWithValue(
                                        "@YearLevel", application.YearLevel);

                                    studentID = (int)insertCommand.ExecuteScalar();
                                }
                            }
                        }

                        string applicationQuery = @"
                            INSERT INTO ScholarshipApplications
                            (StudentID, Scholarship, DateSubmitted, Status)
                            VALUES
                            (@StudentID, @Scholarship, @DateSubmitted, @Status);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int applicationID;

                        using (SqlCommand command =
                            new SqlCommand(applicationQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@StudentID", studentID);

                            command.Parameters.AddWithValue(
                                "@Scholarship", application.Scholarship);

                            command.Parameters.AddWithValue(
                                "@DateSubmitted", application.DateSubmitted);

                            command.Parameters.AddWithValue(
                                "@Status",
                                string.IsNullOrWhiteSpace(application.Status)
                                    ? "Pending"
                                    : application.Status);

                            applicationID = (int)command.ExecuteScalar();
                        }

                        SaveDocument(connection, transaction, applicationID,
                            "COR", application.CorFilePath);

                        SaveDocument(connection, transaction, applicationID,
                            "Income", application.IncomeFilePath);

                        SaveDocument(connection, transaction, applicationID,
                            "Indigency", application.IndigencyFilePath);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // UPDATE APPLICATION DETAILS
        public void Update(ScholarshipApplication application)
        {
            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Students
                    SET StudentNumber = @StudentNumber,
                        FullName = @FullName,
                        Course = @Course,
                        YearLevel = @YearLevel
                    WHERE StudentID =
                    (
                        SELECT StudentID
                        FROM ScholarshipApplications
                        WHERE ApplicationID = @ApplicationID
                    );

                    UPDATE ScholarshipApplications
                    SET Scholarship = @Scholarship
                    WHERE ApplicationID = @ApplicationID;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ApplicationID", application.ApplicationID);

                    command.Parameters.AddWithValue(
                        "@StudentNumber", application.StudentNumber);

                    command.Parameters.AddWithValue(
                        "@FullName", application.FullName);

                    command.Parameters.AddWithValue(
                        "@Course", application.Course);

                    command.Parameters.AddWithValue(
                        "@YearLevel", application.YearLevel);

                    command.Parameters.AddWithValue(
                        "@Scholarship", application.Scholarship);

                    command.ExecuteNonQuery();
                }
            }
        }

        // UPDATE APPLICATION STATUS
        public void UpdateStatus(int applicationID, string status)
        {
            if (status != "Approved" &&
                status != "Pending" &&
                status != "Not Accepted")
            {
                throw new ArgumentException("Invalid application status.");
            }

            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE ScholarshipApplications
                    SET Status = @Status
                    WHERE ApplicationID = @ApplicationID;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);

                    command.Parameters.AddWithValue(
                        "@ApplicationID", applicationID);

                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE APPLICATION
        public void Delete(int applicationID)
        {
            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        string deleteDocuments = @"
                            DELETE FROM ApplicationDocuments
                            WHERE ApplicationID = @ApplicationID;";

                        using (SqlCommand command =
                            new SqlCommand(deleteDocuments, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ApplicationID", applicationID);

                            command.ExecuteNonQuery();
                        }

                        string deleteApplication = @"
                            DELETE FROM ScholarshipApplications
                            WHERE ApplicationID = @ApplicationID;";

                        using (SqlCommand command =
                            new SqlCommand(deleteApplication, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ApplicationID", applicationID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // SAVE DOCUMENT PATHS
        private void SaveDocument(
            SqlConnection connection,
            SqlTransaction transaction,
            int applicationID,
            string documentType,
            string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            string query = @"
                INSERT INTO ApplicationDocuments
                (ApplicationID, DocumentType, FilePath)
                VALUES
                (@ApplicationID, @DocumentType, @FilePath);";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(
                    "@ApplicationID", applicationID);

                command.Parameters.AddWithValue(
                    "@DocumentType", documentType);

                command.Parameters.AddWithValue(
                    "@FilePath", filePath);

                command.ExecuteNonQuery();
            }
        }
    }
}
