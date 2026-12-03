using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Rules
{
    public class IpAttemptVolumeRule : SecurityRuleBase
    {
        public override List<SecurityAlert> Analyse(
            List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new();

            var addresses = attempts.GroupBy(a => a.IPAddress);

            foreach (var address in addresses)
            {
                if (address.Count() > 10)
                {
                    alerts.Add(CreateAlert(
                        "Excessive IP Attempts",
                        $"{address.Key} has made {address.Count()} login attempts."));
                }
            }

            return alerts;
        }
    }
}