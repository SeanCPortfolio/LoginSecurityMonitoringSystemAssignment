using System.Text.Json;
using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class JsonLoginRepository
    {
        public List<LoginAttempt> Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Login data file not found.");
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<LoginAttempt>>(json)
                ?? new List<LoginAttempt>();
        }

        public void Save(string filePath, List<LoginAttempt> attempts)
        {
            string json = JsonSerializer.Serialize(attempts,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }
    }
}