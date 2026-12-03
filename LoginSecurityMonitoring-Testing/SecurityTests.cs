using Xunit;
using LoginSecurityMonitoring.Models;
using LoginSecurityMonitoring.Rules;
using LoginSecurityMonitoring.Services;

namespace LoginSecurityMonitoring.Tests
{
    public class SecurityTests
    {
        [Fact]
        public void ThreeFailedLoginsCreatesAlert()
        {
            List<LoginAttempt> attempts = new()
            {
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = false }
            };

            RepeatedFailuresRule rule = new();

            Assert.Single(rule.Analyse(attempts));
        }

        [Fact]
        public void TwoFailedLoginsCreatesNoAlert()
        {
            List<LoginAttempt> attempts = new()
            {
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = false }
            };

            RepeatedFailuresRule rule = new();

            Assert.Empty(rule.Analyse(attempts));
        }

        [Fact]
        public void SuccessAfterThreeFailuresCreatesAlert()
        {
            List<LoginAttempt> attempts = new()
            {
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = false },
                new LoginAttempt { Username = "user1", IsSuccessful = true }
            };

            SuccessAfterFailuresRule rule = new();

            Assert.Single(rule.Analyse(attempts));
        }

        [Fact]
        public void ExcessiveIPAttemptsCreatesAlert()
        {
            List<LoginAttempt> attempts = new();

            for (int i = 0; i < 11; i++)
            {
                attempts.Add(new LoginAttempt
                {
                    IPAddress = "192.0.2.10"
                });
            }

            IpAttemptVolumeRule rule = new();

            Assert.Single(rule.Analyse(attempts));
        }

        [Fact]
        public void SearchByUsernameReturnsCorrectUser()
        {
            List<LoginAttempt> attempts = new()
            {
                new LoginAttempt { Username = "user1" },
                new LoginAttempt { Username = "user2" }
            };

            LoginSearchService search = new();

            var results = search.SearchByUsername(attempts, "user1");

            Assert.Single(results);
            Assert.Equal("user1", results[0].Username);
        }

        [Fact]
        public void SortByUsernameReturnsAlphabeticalOrder()
        {
            List<LoginAttempt> attempts = new()
            {
                new LoginAttempt { Username = "Charlie" },
                new LoginAttempt { Username = "Alice" },
                new LoginAttempt { Username = "Bob" }
            };

            LoginSortService sort = new();

            var results = sort.SortByUsername(attempts);

            Assert.Equal("Alice", results[0].Username);
            Assert.Equal("Bob", results[1].Username);
            Assert.Equal("Charlie", results[2].Username);
        }
    }
}