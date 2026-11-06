using DATALOGIC;

namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class ApplicationStatusLogic
    {
      
        private readonly ScholarshipDataService _dataService = new ScholarshipDataService();

        public string CheckStatus(string studentNumber, int scholarshipType)
        {
            string databaseStatus = _dataService.GetApplicationStatus(studentNumber);

            switch (scholarshipType)
            {
                case 1:
                    return $"Scholarship: Academic Excellence Grant\nStatus: {databaseStatus}";
                case 2:
                    return $"Scholarship: Student Assistance Program\nStatus: {databaseStatus}";
                default:
                    return "Invalid Scholarship Program selected.";
            }
        }
    }
}