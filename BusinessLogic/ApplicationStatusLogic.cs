using System.Text;
using DATALOGIC;

namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class ApplicationStatusLogic
    {
        private readonly ScholarshipDataService _dataService = new ScholarshipDataService();

        public string SubmitOrUpdateApplication(
            string studentNumber,
            int scholarshipType,
            double gwa,
            double monthlyIncome,
            bool hasCor,
            bool hasGradesCopy,
            bool hasIndigencyCert)
        {
            string normalizedId = studentNumber.Trim().ToUpperInvariant();
            string evaluatedStatus = EvaluateEligibility(scholarshipType, gwa, monthlyIncome);

            var record = new StudentScholarshipRecord
            {
                StudentNumber = normalizedId,
                ScholarshipType = scholarshipType,
                Gwa = gwa,
                MonthlyIncome = monthlyIncome,
                Status = evaluatedStatus,
                HasCor = hasCor,
                HasGradesCopy = hasGradesCopy,
                HasIndigencyCert = hasIndigencyCert
            };

            _dataService.SaveOrUpdateRecord(record);

            return $"Application saved for {normalizedId}.\n" +
                   $"Program: {GetProgramName(scholarshipType)}\n" +
                   $"Evaluated Status: {evaluatedStatus}";
        }

        public string CheckStatus(string studentNumber, int scholarshipType)
        {
            string normalizedId = studentNumber.Trim().ToUpperInvariant();
            string programName = GetProgramName(scholarshipType);
            var record = _dataService.GetRecord(normalizedId, scholarshipType);

            if (record == null)
            {
                return $"Student: {normalizedId}\n" +
                       $"Program: {programName}\n" +
                       "Status: No application submitted yet.";
            }

            return $"Student: {record.StudentNumber}\n" +
                   $"Program: {programName}\n" +
                   $"GWA: {record.Gwa:F2} | Monthly Income: ₱{record.MonthlyIncome:N2}\n" +
                   $"Status: {record.Status}\n\n" +
                   FormatChecklist(record);
        }

        public string GetChecklistView(string studentNumber, int scholarshipType)
        {
            string normalizedId = studentNumber.Trim().ToUpperInvariant();
            var record = _dataService.GetRecord(normalizedId, scholarshipType);

            if (record == null)
            {
                return "Wala pang application record para sa scholarship program na ito. Mag-submit muna sa Option [2].";
            }

            return FormatChecklist(record);
        }

        public string ToggleRequirement(string studentNumber, int scholarshipType, int itemNumber)
        {
            string normalizedId = studentNumber.Trim().ToUpperInvariant();
            var record = _dataService.GetRecord(normalizedId, scholarshipType);

            if (record == null)
            {
                return "Hindi ma-update ang checklist dahil wala pang application record.";
            }

            switch (itemNumber)
            {
                case 1:
                    record.HasCor = !record.HasCor;
                    break;
                case 2:
                    record.HasGradesCopy = !record.HasGradesCopy;
                    break;
                case 3:
                    record.HasIndigencyCert = !record.HasIndigencyCert;
                    break;
                default:
                    return "Invalid checklist item.";
            }

            _dataService.SaveOrUpdateRecord(record);
            return "Na-update ang checklist!\n\n" + FormatChecklist(record);
        }

        public string GetAllApplicationsReport()
        {
            var allRecords = _dataService.GetAllRecords();

            if (allRecords.Count == 0)
            {
                return "Wala pang naka-save na scholarship application.";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"=== ALL SCHOLARSHIP APPLICATIONS ({allRecords.Count} total) ===\n");

            foreach (var record in allRecords)
            {
                string programName = GetProgramName(record.ScholarshipType);
                string docsSummary =
                    $"COR:{(record.HasCor ? "✓" : "✗")} | " +
                    $"Grades:{(record.HasGradesCopy ? "✓" : "✗")} | " +
                    $"Indigency:{(record.HasIndigencyCert ? "✓" : "✗")}";

                sb.AppendLine($"Student No. : {record.StudentNumber}");
                sb.AppendLine($"Program     : {programName}");
                sb.AppendLine($"GWA / Income: {record.Gwa:F2} / ₱{record.MonthlyIncome:N2}");
                sb.AppendLine($"Documents   : {docsSummary}");
                sb.AppendLine($"Status      : {record.Status}");
                sb.AppendLine("------------------------------------------------------------");
            }

            return sb.ToString().TrimEnd();
        }

        public string UpdateApplicationStatusByAdmin(string studentNumber, int scholarshipType, string newStatus)
        {
            string normalizedId = studentNumber.Trim().ToUpperInvariant();
            var record = _dataService.GetRecord(normalizedId, scholarshipType);

            if (record == null)
            {
                return $"Walang nahanap na application para sa {normalizedId} sa program na iyan.";
            }

            record.Status = newStatus;
            _dataService.SaveOrUpdateRecord(record);

            return $"Updated! Ang status ni {normalizedId} ({GetProgramName(scholarshipType)}) ay: {newStatus}";
        }

        private string EvaluateEligibility(int scholarshipType, double gwa, double monthlyIncome)
        {
            if (scholarshipType == 1)
            {
                return gwa > 0 && gwa <= 1.75
                    ? "Eligible / For Evaluation"
                    : "Not Qualified (GWA must be 1.75 or higher)";
            }

            if (scholarshipType == 2)
            {
                return gwa > 0 && gwa <= 2.50 && monthlyIncome <= 20000
                    ? "Eligible / For Evaluation"
                    : "Not Qualified (Check GWA <= 2.50 and Monthly Income <= ₱20,000)";
            }

            return "Invalid Scholarship Program selected.";
        }

        private string FormatChecklist(StudentScholarshipRecord record)
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- REQUIREMENT CHECKLIST ---");
            sb.AppendLine($"[{(record.HasCor ? "✓" : " ")}] 1. Certificate of Registration (COR)");
            sb.AppendLine($"[{(record.HasGradesCopy ? "✓" : " ")}] 2. Certified Copy of Grades");
            sb.AppendLine($"[{(record.HasIndigencyCert ? "✓" : " ")}] 3. Certificate of Indigency / Income Proof");
            return sb.ToString().TrimEnd();
        }

        private string GetProgramName(int scholarshipType)
        {
            return scholarshipType switch
            {
                1 => "Academic Excellence Grant",
                2 => "Student Assistance Program",
                _ => "Unknown Program"
            };
        }
    }
}