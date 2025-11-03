using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;
using Assert = Xunit.Assert;

namespace DisasterReliefApp.UITests
{
    public class FunctionalUITests : IDisposable
    {
        private IWebDriver driver;
        private string baseUrl = "https://localhost:7227/";

        public FunctionalUITests()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Fact]
        public void HomePage_Navigation_ButtonsWorkCorrectly()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl);

            // Act & Assert - Test Report Emergency button
            driver.FindElement(By.PartialLinkText("Report Emergency")).Click();
            Assert.Contains("/Incident/Report", driver.Url);
            driver.Navigate().Back();

            // Test Make Donation button
            driver.FindElement(By.PartialLinkText("Make Donation")).Click();
            Assert.Contains("/Donation/Create", driver.Url);
            driver.Navigate().Back();

            // Test Become Volunteer button
            driver.FindElement(By.PartialLinkText("Become Volunteer")).Click();
            Assert.Contains("/Volunteer/Register", driver.Url);
        }

        [Fact]
        public void Registration_Form_ValidationWorks()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Account/Register");

            // Act - Submit empty form
            driver.FindElement(By.ClassName("btn-register")).Click();

            // Assert - Validation errors should appear
            var validationErrors = driver.FindElement(By.ClassName("validation-summary-errors"));
            Assert.True(validationErrors.Displayed);
        }

        [Fact]
        public void Navigation_Menu_LinksFunctional()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl);

            // Test main navigation links
            var links = new[] { "Incident", "Donation", "Volunteer" };

            foreach (var link in links)
            {
                driver.FindElement(By.LinkText(link)).Click();
                Assert.Contains(link, driver.Url);
                driver.Navigate().Back();
            }
        }

        [Fact]
        public void Form_Submission_CreatesNewRecord()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Donation/Create");

            // Act - Fill form with valid data
            driver.FindElement(By.Id("DonationType")).SendKeys("Food");
            driver.FindElement(By.Id("ItemDescription")).SendKeys("Test donation items");
            driver.FindElement(By.Id("Quantity")).SendKeys("10");
            driver.FindElement(By.Id("Unit")).SendKeys("kilograms");
            driver.FindElement(By.Id("TargetArea")).SendKeys("Test Area");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Assert - Should redirect to success page
            Assert.Contains("success", driver.Url.ToLower());
        }

        public void Dispose()
        {
            driver.Quit();
        }
    }
}