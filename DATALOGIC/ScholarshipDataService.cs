using System.Collections.Generic;

namespace DATALOGIC
{
    public class ScholarshipDataService
    {
        // Dito nakalagay ang mga rehistradong student number at ang status nila (Mock Database)
        private static readonly Dictionary<string, string> _studentDatabase = new Dictionary<string, string>()
        {
            { "2024-00654-BN-1", "Approved (Congratulations!)" },
            { "2024-00123-BN-1", "Under Review (Pending evaluation)" }
        };

        // 1. Pang-check kung nag-e-exist ang student number (Para sa Authentication)
        public bool CheckStudentExists(string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                return false;
            }
            return _studentDatabase.ContainsKey(studentNumber.Trim());
        }

        // 2. Pangkuha ng application status (Para sa Status Tracking)
        public string GetApplicationStatus(string studentNumber)
        {
            if (_studentDatabase.ContainsKey(studentNumber.Trim()))
            {
                return _studentDatabase[studentNumber.Trim()];
            }
            return "No application record found.";
        }
    }
}