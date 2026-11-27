namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class ScholarshipRequirementLogic
    {
        public string GetRequirements(int scholarshipType)
        {
            return scholarshipType switch
            {
                1 => "- Enrolled for the current semester with full academic load\n" +
                     "- General Weighted Average (GWA) meeting program cutoff (1.75 or higher)\n" +
                     "- Certified Copy of Grades / Certificate of Registration (COR)\n" +
                     "- No pending disciplinary case",

                2 => "- Active enrollment as a bonafide student\n" +
                     "- Certificate of Registration (COR) for the current term\n" +
                     "- Proof of financial need / Certificate of Indigency (Monthly income <= ₱20,000)\n" +
                     "- Accomplished scholarship application form",

                _ => "Requirements unavailable for the selected program."
            };
        }
    }
}