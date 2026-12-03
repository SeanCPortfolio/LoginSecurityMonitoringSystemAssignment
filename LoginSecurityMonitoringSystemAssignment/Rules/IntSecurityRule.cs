using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Rules
{
    public interface ISecurityRule
    {
        List<SecurityAlert> Analyse(List<LoginAttempt> attempts);
    }
}