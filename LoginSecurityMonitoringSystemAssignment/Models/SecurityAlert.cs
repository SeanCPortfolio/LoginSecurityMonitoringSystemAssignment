namespace LoginSecurityMonitoring.Models
{
    public class SecurityAlert
    {
        public string AlertType { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Timestamp { get; set; }
    }
}