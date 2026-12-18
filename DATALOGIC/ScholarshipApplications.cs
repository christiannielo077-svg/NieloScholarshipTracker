namespace ScholarshipTrackerDataLogic
{
    public class ScholarshipApplication
    {
        public int ApplicationID { get; set; }
        public string StudentNumber { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Course { get; set; } = "";
        public string YearLevel { get; set; } = "";
        public string Scholarship { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public string CorFilePath { get; set; } = "";
        public string IncomeFilePath { get; set; } = "";
        public string IndigencyFilePath { get; set; } = "";

        public DateTime DateSubmitted { get; set; }
    }
}