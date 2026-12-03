using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class TextActivityLogger
    {
        public void Log(string filePath, string message)
        {
            string entry = $"{DateTime.Now}: {message}";

            File.AppendAllText(filePath, entry + Environment.NewLine);
        }

        public void WriteReport(string filePath, List<SecurityAlert> alerts)
        {
            Log(filePath, "=== Security Report ===");

            foreach (SecurityAlert alert in alerts)
            {
                Log(filePath, $"{alert.AlertType}: {alert.Description}");
            }

            Log(filePath, $"Total alerts: {alerts.Count}");
            Log(filePath, "=== End of Report ===");
        }
    }
}