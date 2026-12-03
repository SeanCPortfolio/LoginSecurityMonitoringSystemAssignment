using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class LoginSearchService
    {
        public List<LoginAttempt> SearchByUsername(
            List<LoginAttempt> attempts, string username)
        {
            List<LoginAttempt> results = new();

            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(attempt);
                }
            }

            return results;
        }

        public List<LoginAttempt> SearchByIP(
            List<LoginAttempt> attempts, string ipAddress)
        {
            List<LoginAttempt> results = new();

            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.IPAddress == ipAddress)
                {
                    results.Add(attempt);
                }
            }

            return results;
        }
    }
}