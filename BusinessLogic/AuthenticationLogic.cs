using System.Text.RegularExpressions;

namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class AuthenticationLogic
    {
        // Halimbawa ng PUP format: 2024-00001-BN-0 o 2024-00001-MN-0
        private static readonly Regex StudentNumberPattern =
            new Regex(@"^\d{4}-\d{5}-[A-Z]{2}-\d$", RegexOptions.Compiled);

        public bool IsStudentNumberCorrect(string? studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                return false;
            }

            string normalized = studentNumber.Trim().ToUpperInvariant();
            return StudentNumberPattern.IsMatch(normalized);
        }
    }
}