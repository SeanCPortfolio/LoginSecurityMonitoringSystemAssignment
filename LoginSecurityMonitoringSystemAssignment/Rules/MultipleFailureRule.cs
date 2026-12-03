using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Rules
{
    public class RepeatedFailuresRule : SecurityRuleBase
    {
        public override List<SecurityAlert> Analyse(
            List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new();

            var users = attempts
                .Where(a => !a.IsSuccessful)
                .GroupBy(a => a.Username);

            foreach (var user in users)
            {
                if (user.Count() >= 3)
                {
                    alerts.Add(CreateAlert(
                        "Repeated Failed Logins",
                        $"{user.Key} has {user.Count()} failed login attempts."));
                }
            }

            return alerts;
        }
    }
}