using DATALOGIC;

namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class AuthenticationLogic
    {
        // Tinatawag ang Data Service mula sa DATALOGIC project
        private readonly ScholarshipDataService _dataService = new ScholarshipDataService();

        public bool IsStudentNumberCorrect(string userInput)
        {
            return _dataService.CheckStudentExists(userInput);
        }
    }
}