using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace EduShopSeleniumTest.Helpers
{
    [TestClass]
    public class BaseTest
    {
        protected static IWebDriver Driver = null!;
        public TestContext TestContext { get; set; } = null!;
        protected string? FailureDetails { get; set; }

        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_enabled", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

            Driver = new ChromeDriver(options);
            ExtentReportHelper.InitReport(GlobalConstants.ReportPath);
        }

        [TestInitialize]
        public void TestInit()
        {
            FailureDetails = null;
            string testName = !string.IsNullOrWhiteSpace(TestContext.TestDisplayName)
                ? TestContext.TestDisplayName
                : TestContext.TestName ?? "UnknownTest";
            ExtentReportHelper.CreateTest(testName);

            ResetBrowserState();
        }

        protected void ResetBrowserState()
        {
            Driver.Navigate().GoToUrl(GlobalConstants.BaseUrl);
            Driver.Manage().Cookies.DeleteAllCookies();

            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
            Driver.Navigate().GoToUrl(GlobalConstants.BaseUrl);

            var wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(GlobalConstants.DefaultTimeoutSeconds)
            );
            wait.Until(d => d.FindElements(By.CssSelector("app-navbar")).Count > 0);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            string testName = !string.IsNullOrWhiteSpace(TestContext.TestDisplayName)
                ? TestContext.TestDisplayName
                : TestContext.TestName ?? "UnknownTest";

            if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed)
            {
                string error = !string.IsNullOrWhiteSpace(FailureDetails)
                    ? FailureDetails
                    : $"Test '{testName}' failed with outcome: {TestContext.CurrentTestOutcome}.";
                ExtentReportHelper.FailTest(Driver, testName, error);
            }
            else
            {
                ExtentReportHelper.LogPass($"Test '{testName}' passed.");
            }
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            Driver?.Quit();
            Driver?.Dispose();
            ExtentReportHelper.FlushReport();
        }
    }
}
