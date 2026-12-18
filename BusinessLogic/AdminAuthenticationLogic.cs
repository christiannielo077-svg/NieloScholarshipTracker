namespace ScholarshipTrackerSystem.BusinessLogic
{
    public class AdminAuthenticationLogic
    {
        public bool Login(string? username, string? password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            return username.Trim().Equals(
                "admin",
                System.StringComparison.OrdinalIgnoreCase)
                && password == "Admin@123";
        }
    }
}