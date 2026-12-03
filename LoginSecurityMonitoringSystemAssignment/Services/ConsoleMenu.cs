using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class ConsoleMenu
    {
        private readonly JsonLoginRepository repository = new();
        private readonly SecurityAnalyser analyser = new();
        private readonly TextActivityLogger logger = new();
        private readonly LoginSearchService search = new();
        private readonly LoginSortService sort = new();

        private List<LoginAttempt> attempts = new();
        private List<SecurityAlert> alerts = new();

        private readonly string dataPath = Path.Combine(
            AppContext.BaseDirectory, "Data", "login-attempts.json");

        private readonly string logPath = Path.Combine(
            AppContext.BaseDirectory, "Data", "security-log.txt");

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Login Security Monitoring System ===");
                Console.WriteLine("1. Load login data");
                Console.WriteLine("2. Display login attempts");
                Console.WriteLine("3. Analyse suspicious activity");
                Console.WriteLine("4. Search by username");
                Console.WriteLine("5. Search by IP address");
                Console.WriteLine("6. Sort login attempts");
                Console.WriteLine("7. View security report");
                Console.WriteLine("8. Exit");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            LoadData();
                            break;

                        case "2":
                            DisplayAttempts(attempts);
                            break;

                        case "3":
                            AnalyseActivity();
                            break;

                        case "4":
                            Console.Write("Enter username: ");
                            string username = Console.ReadLine()?.Trim() ?? "";

                            if (string.IsNullOrWhiteSpace(username))
                            {
                                Console.WriteLine("Username cannot be empty.");
                                break;
                            }

                            DisplayAttempts(
                                search.SearchByUsername(attempts, username));
                            break;

                        case "5":
                            Console.Write("Enter IP address: ");
                            string ip = Console.ReadLine()?.Trim() ?? "";

                            if (!System.Net.IPAddress.TryParse(ip, out _))
                            {
                                Console.WriteLine("Please enter a valid IP address.");
                                break;
                            }

                            DisplayAttempts(
                                search.SearchByIP(attempts, ip));
                            break;

                        case "6":
                            SortAttempts();
                            break;

                        case "7":
                            DisplayReport();
                            break;

                        case "8":
                            running = false;
                            Console.WriteLine("Exiting application...");
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void LoadData()
        {
            attempts = repository.Load(dataPath);
            alerts.Clear();

            Console.WriteLine($"{attempts.Count} login attempts loaded.");

            logger.Log(logPath, "Login data loaded.");
        }

        private void DisplayAttempts(List<LoginAttempt> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine("No login attempts found.");
                return;
            }

            Console.WriteLine("\n=== Login Attempts ===");

            foreach (LoginAttempt attempt in results)
            {
                string status = attempt.IsSuccessful
                    ? "Successful" : "Failed";

                Console.WriteLine(
                    $"{attempt.Username} | {attempt.Timestamp} | " +
                    $"{attempt.IPAddress} | {status}");
            }
        }

        private void AnalyseActivity()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("Please load login data first.");
                return;
            }

            alerts = analyser.Analyse(attempts);

            Console.WriteLine($"Analysis complete. {alerts.Count} alerts found.");

            DisplayReport();

            logger.WriteReport(logPath, alerts);
        }

        private void DisplayReport()
        {
            Console.WriteLine("\n=== Security Report ===");

            if (alerts.Count == 0)
            {
                Console.WriteLine("No security alerts available.");
                return;
            }

            foreach (SecurityAlert alert in alerts)
            {
                Console.WriteLine($"\nAlert: {alert.AlertType}");
                Console.WriteLine($"Details: {alert.Description}");
                Console.WriteLine($"Time: {alert.Timestamp}");
            }

            Console.WriteLine($"\nTotal alerts: {alerts.Count}");
        }

        private void SortAttempts()
        {
            Console.WriteLine("\n=== Sorting Options ===");
            Console.WriteLine("1. Sort by username");
            Console.WriteLine("2. Sort by date and time");
            Console.WriteLine("3. Sort by failed attempts");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    attempts = sort.SortByUsername(attempts);
                    break;

                case "2":
                    attempts = sort.SortByDate(attempts);
                    break;

                case "3":
                    attempts = sort.SortByFailedAttempts(attempts);
                    break;

                default:
                    Console.WriteLine("Invalid sorting option.");
                    return;
            }

            Console.WriteLine("Login attempts sorted.");
            DisplayAttempts(attempts);
        }
    }
}