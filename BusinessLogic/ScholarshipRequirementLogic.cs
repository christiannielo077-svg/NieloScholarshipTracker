namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class ScholarshipRequirementLogic
    {
        public string GetRequirements(int scholarshipType)
        {
            switch (scholarshipType)
            {
                case 1:
                    return "Program: Academic Excellence Grant\n" +
                           "• Minimum GPA: 1.50\n" +
                           "• Status: No failing grades across all subjects.";
                case 2:
                    return "Program: Student Assistance Program\n" +
                           "• Minimum GPA: 2.50\n" +
                           "• Required Document: Certificate of Indigency.";
                default:
                    return "Invalid Scholarship Program selected.";
            }
        }
    }
}