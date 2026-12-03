using System.Text.Json;
using System.Net;
using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class JsonLoginRepository
    {
        public List<LoginAttempt> Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Login data file not found.");
            }

            try
            {
                string json = File.ReadAllText(filePath);

                var attempts =
                    JsonSerializer.Deserialize<List<LoginAttempt>>(json);

                if (attempts == null || attempts.Count == 0)
                {
                    throw new InvalidDataException(
                        "The login data file is empty.");
                }

                foreach (LoginAttempt attempt in attempts)
                {
                    if (attempt == null ||
                        string.IsNullOrWhiteSpace(attempt.Username) ||
                        !IPAddress.TryParse(attempt.IPAddress, out _) ||
                        attempt.Timestamp == default)
                    {
                        throw new InvalidDataException(
                            "The file contains invalid login data.");
                    }
                }

                return attempts;
            }
            catch (JsonException)
            {
                throw new InvalidDataException(
                    "The JSON file contains invalid formatting.");
            }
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