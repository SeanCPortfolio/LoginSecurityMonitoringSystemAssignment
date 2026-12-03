using LoginSecurityMonitoring.Models;

namespace LoginSecurityMonitoring.Services
{
    public class LoginSortService
    {
        public List<LoginAttempt> SortByUsername(
            List<LoginAttempt> attempts)
        {
            return BubbleSort(attempts, (a, b) =>
                string.Compare(a.Username, b.Username,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<LoginAttempt> SortByDate(
            List<LoginAttempt> attempts)
        {
            return BubbleSort(attempts, (a, b) =>
                a.Timestamp.CompareTo(b.Timestamp));
        }

        public List<LoginAttempt> SortByFailedAttempts(
            List<LoginAttempt> attempts)
        {
            Dictionary<string, int> failedCounts = new();

            foreach (LoginAttempt attempt in attempts)
            {
                if (!failedCounts.ContainsKey(attempt.Username))
                {
                    failedCounts[attempt.Username] = 0;
                }

                if (!attempt.IsSuccessful)
                {
                    failedCounts[attempt.Username]++;
                }
            }

            return BubbleSort(attempts, (a, b) =>
                failedCounts[b.Username].CompareTo(
                    failedCounts[a.Username]));
        }

        private List<LoginAttempt> BubbleSort(
            List<LoginAttempt> attempts,
            Comparison<LoginAttempt> compare)
        {
            List<LoginAttempt> sorted = new(attempts);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (compare(sorted[j], sorted[j + 1]) > 0)
                    {
                        LoginAttempt temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }
    }
}