using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Rules
{
    public abstract class SecurityRuleBase : ISecurityRule
    {
        public abstract List<SecurityAlert> Analyse(
            List<LoginAttempt> attempts);

        protected SecurityAlert CreateAlert(string type, string description)
        {
            return new SecurityAlert
            {
                AlertType = type,
                Description = description,
                Timestamp = DateTime.Now
            };
        }
    }
}