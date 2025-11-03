using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Chrome;
using System;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace DisasterFoundation.LoadTests
{
    [TestClass]
    public class DisasterFoundationLoadTest
    {
        private static List<IWebDriver> _drivers = new List<IWebDriver>();
        private static string _baseUrl = "https://localhost:7227/"; // Change to your app's URL

        [TestMethod]
        public void LoadTest_ConcurrentUsers_HomeAndFeaturePages()
        {
            var stopwatch = Stopwatch.StartNew();
            var tasks = new List<Task>();
            int concurrentUsers = 5; // Start with 5 users

            Console.WriteLine($"Starting load test with {concurrentUsers} concurrent users...");
            Console.WriteLine($"Testing application at: {_baseUrl}");

            // Create concurrent user tasks
            for (int i = 0; i < concurrentUsers; i++)
            {
                int userNumber = i + 1;
                tasks.Add(Task.Run(() => SimulateUserBehavior(userNumber)));
            }

            // Wait for all users to complete
            Task.WaitAll(tasks.ToArray());
            stopwatch.Stop();

            Console.WriteLine($"\nLOAD TEST SUMMARY");
            Console.WriteLine($"Completed in: {stopwatch.Elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Concurrent users: {concurrentUsers}");
            Console.WriteLine($"Pages tested: Home, Donations, Incidents, Volunteers");
        }

        [TestMethod]
        public void StressTest_HighConcurrentUsers()
        {
            var stopwatch = Stopwatch.StartNew();
            var tasks = new List<Task>();
            int concurrentUsers = 10; // Stress with 10 users

            Console.WriteLine($"Starting STRESS test with {concurrentUsers} concurrent users...");

            for (int i = 0; i < concurrentUsers; i++)
            {
                int userNumber = i + 1;
                tasks.Add(Task.Run(() => SimulateUserBehavior(userNumber)));
            }

            Task.WaitAll(tasks.ToArray());
            stopwatch.Stop();

            Console.WriteLine($"\nSTRESS TEST SUMMARY");
            Console.WriteLine($"Completed in: {stopwatch.Elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Concurrent users: {concurrentUsers}");
            Console.WriteLine($"Stress level: {CalculateStressLevel(stopwatch.Elapsed.TotalSeconds)}");
        }

        private void SimulateUserBehavior(int userNumber)
        {
            IWebDriver driver = null;
            try
            {
                // Create driver options
                driver = CreateDriver();
                lock (_drivers)
                {
                    _drivers.Add(driver);
                }

                var userStopwatch = Stopwatch.StartNew();
                Console.WriteLine($"User {userNumber}: Starting simulation...");

                // Test Sequence 1: Public Pages (No login required)
                TestPublicPages(driver, userNumber);

                // Test Sequence 2: Attempt authenticated pages (may fail - that's OK)
                TestAuthenticatedPages(driver, userNumber);

                userStopwatch.Stop();
                Console.WriteLine($"User {userNumber}: Completed in {userStopwatch.Elapsed.TotalSeconds:F2}s");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"User {userNumber}: Error - {ex.Message}");
            }
            finally
            {
                driver?.Quit();
                lock (_drivers)
                {
                    _drivers.Remove(driver);
                }
            }
        }

        private void TestPublicPages(IWebDriver driver, int userNumber)
        {
            try
            {
                // 1. Home Page
                driver.Navigate().GoToUrl(_baseUrl);
                WaitForPageLoad();
                AssertPageLoaded(driver, "Home", userNumber);
                Console.WriteLine($"   User {userNumber}: Home page OK");

                // 2. Login Page
                driver.Navigate().GoToUrl(_baseUrl + "/Account/Login");
                WaitForPageLoad();
                AssertPageLoaded(driver, "Login", userNumber);
                Console.WriteLine($"   User {userNumber}: Login page OK");

                // 3. Register Page
                driver.Navigate().GoToUrl(_baseUrl + "/Account/Register");
                WaitForPageLoad();
                AssertPageLoaded(driver, "Register", userNumber);
                Console.WriteLine($"   User {userNumber}: Register page OK");

                // Random think time between actions
                Thread.Sleep(new Random().Next(500, 2000));

            }
            catch (Exception ex)
            {
                Console.WriteLine($"   User {userNumber}: Public page error - {ex.Message}");
            }
        }

        private void TestAuthenticatedPages(IWebDriver driver, int userNumber)
        {
            try
            {
                // These might redirect to login (which is expected behavior)
                var pages = new[]
                {
                    "/Donation",
                    "/Donation/Create",
                    "/Incident",
                    "/Incident/Report",
                    "/Volunteer",
                    "/Volunteer/Register"
                };

                foreach (var page in pages)
                {
                    try
                    {
                        driver.Navigate().GoToUrl(_baseUrl + page);
                        WaitForPageLoad();

                        // Check if we're on login page (redirected due to no auth)
                        if (driver.Url.Contains("Login") || driver.Title.Contains("Login"))
                        {
                            Console.WriteLine($"   User {userNumber}: {page} -> Redirected to login (expected)");
                        }
                        else
                        {
                            Console.WriteLine($"   User {userNumber}: {page} loaded successfully");
                        }

                        Thread.Sleep(new Random().Next(300, 1000));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"   User {userNumber}: {page} error - {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   User {userNumber}: Auth pages error - {ex.Message}");
            }
        }

        private IWebDriver CreateDriver()
        {
            try
            {
                // Try Edge first
                var edgeOptions = new EdgeOptions();
                edgeOptions.AddArgument("--headless");
                edgeOptions.AddArgument("--disable-gpu");
                edgeOptions.AddArgument("--no-sandbox");
                edgeOptions.AddArgument("--disable-dev-shm-usage");
                return new EdgeDriver(edgeOptions);
            }
            catch
            {
                // Fallback to Chrome
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArgument("--headless");
                chromeOptions.AddArgument("--disable-gpu");
                chromeOptions.AddArgument("--no-sandbox");
                chromeOptions.AddArgument("--disable-dev-shm-usage");
                return new ChromeDriver(chromeOptions);
            }
        }

        private void WaitForPageLoad()
        {
            Thread.Sleep(1000); // Basic wait
        }

        private void AssertPageLoaded(IWebDriver driver, string pageName, int userNumber)
        {
            try
            {
                // Basic checks that page loaded
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(!string.IsNullOrEmpty(driver.Title),
                    $"User {userNumber}: {pageName} page title is empty");

                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(driver.PageSource.Length > 100,
                    $"User {userNumber}: {pageName} page content too short");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   User {userNumber}: {pageName} page assertion failed - {ex.Message}");
                throw;
            }
        }

        private string CalculateStressLevel(double totalSeconds)
        {
            if (totalSeconds < 10)
                return "Low - Excellent performance!";
            else if (totalSeconds < 20)
                return "Medium - Good performance";
            else if (totalSeconds < 30)
                return "High - Performance degrading";
            else
                return "Critical - Performance issues detected";
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Clean up any remaining drivers
            var driversToClean = _drivers.ToList();
            foreach (var driver in driversToClean)
            {
                try
                {
                    driver.Quit();
                    lock (_drivers)
                    {
                        _drivers.Remove(driver);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Cleanup error: {ex.Message}");
                }
            }
        }
    }
}