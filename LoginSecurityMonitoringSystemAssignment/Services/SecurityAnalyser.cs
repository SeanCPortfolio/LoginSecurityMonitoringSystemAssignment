using LoginSecurityMonitoring.Models;
using LoginSecurityMonitoring.Rules;

namespace LoginSecurityMonitoring.Services
{
    public class SecurityAnalyser
    {
        private readonly List<ISecurityRule> rules = new()
        {
            new RepeatedFailuresRule(),
            new SuccessAfterFailuresRule(),
            new IpAttemptVolumeRule()
        };

        public List<SecurityAlert> Analyse(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new();

            foreach (ISecurityRule rule in rules)
            {
                alerts.AddRange(rule.Analyse(attempts));
            }

            return alerts;
        }
    }
}