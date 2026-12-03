using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Rules
{
    public class SuccessAfterFailuresRule : SecurityRuleBase
    {
        public override List<SecurityAlert> Analyse(
            List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new();

            var users = attempts.GroupBy(a => a.Username);

            foreach (var user in users)
            {
                int failedAttempts = 0;

                foreach (var attempt in user.OrderBy(a => a.Timestamp))
                {
                    if (!attempt.IsSuccessful)
                    {
                        failedAttempts++;
                    }
                    else
                    {
                        if (failedAttempts >= 3)
                        {
                            alerts.Add(CreateAlert(
                                "Suspicious Successful Login",
                                $"{user.Key} logged in after {failedAttempts} failed attempts."));
                        }

                        failedAttempts = 0;
                    }
                }
            }

            return alerts;
        }
    }
}