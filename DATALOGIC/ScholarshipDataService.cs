using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DATALOGIC
{
    public class StudentScholarshipRecord
    {
        public string StudentNumber { get; set; } = string.Empty;
        public int ScholarshipType { get; set; } // 1 = Academic Excellence Grant, 2 = Student Assistance Program
        public double Gwa { get; set; }
        public double MonthlyIncome { get; set; }
        public string Status { get; set; } = "Not Applied";
        public bool HasCor { get; set; }
        public bool HasGradesCopy { get; set; }
        public bool HasIndigencyCert { get; set; }
    }

    public class ScholarshipDataService
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scholarships.json");

        private static readonly Dictionary<(string StudentNumber, int ScholarshipType), StudentScholarshipRecord> _records =
            LoadFromFile();

        public StudentScholarshipRecord? GetRecord(string studentNumber, int scholarshipType)
        {
            string keyId = studentNumber.Trim().ToUpperInvariant();
            _records.TryGetValue((keyId, scholarshipType), out var record);
            return record;
        }

        public List<StudentScholarshipRecord> GetAllRecords()
        {
            return _records.Values
                .OrderBy(r => r.StudentNumber)
                .ThenBy(r => r.ScholarshipType)
                .ToList();
        }

        public void SaveOrUpdateRecord(StudentScholarshipRecord record)
        {
            string keyId = record.StudentNumber.Trim().ToUpperInvariant();
            record.StudentNumber = keyId;
            _records[(keyId, record.ScholarshipType)] = record;

            SaveToFile();
        }

        public string GetApplicationStatus(string studentNumber, int scholarshipType = 1)
        {
            var record = GetRecord(studentNumber, scholarshipType);
            return record?.Status ?? "No application submitted yet.";
        }

        private static Dictionary<(string, int), StudentScholarshipRecord> LoadFromFile()
        {
            var dict = new Dictionary<(string, int), StudentScholarshipRecord>();

            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    var list = JsonSerializer.Deserialize<List<StudentScholarshipRecord>>(json);
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            string keyId = item.StudentNumber.Trim().ToUpperInvariant();
                            dict[(keyId, item.ScholarshipType)] = item;
                        }
                        return dict;
                    }
                }
                catch
                {
                    // Kung corrupted ang JSON, magsisimula sa default record
                }
            }

            var defaultRecord = new StudentScholarshipRecord
            {
                StudentNumber = "2024-00001-BN-0",
                ScholarshipType = 1,
                Gwa = 1.45,
                MonthlyIncome = 25000,
                Status = "Eligible / For Evaluation",
                HasCor = true,
                HasGradesCopy = true,
                HasIndigencyCert = false
            };

            dict[(defaultRecord.StudentNumber, defaultRecord.ScholarshipType)] = defaultRecord;
            return dict;
        }

        private static void SaveToFile()
        {
            var list = _records.Values.ToList();
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);
            File.WriteAllText(FilePath, json);
        }
    }
}