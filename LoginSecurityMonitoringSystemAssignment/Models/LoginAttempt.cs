namespace LoginSecurityMonitoring.Models
{
    public class LoginAttempt
    {
        public string Username { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public string IPAddress { get; set; } = "";
        public bool IsSuccessful { get; set; }
    }
}