using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduShopSeleniumTests.Helpers
{
    [TestClass]
    public class BaseTest
    {
        protected static IWebDriver Driver = null!;
        public Microsoft.VisualStudio.TestTools.UnitTesting.TestContext TestContext { get; set; } = null!;

        [AssemblyInitialize]
        public static void AssemblyInit(Microsoft.VisualStudio.TestTools.UnitTesting.TestContext context)
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            Driver = new ChromeDriver(options);

            ExtentReportHelper.InitReport(GlobalConstants.ReportPath);
        }

        [TestInitialize]
        public void TestInit()
        {
            ExtentReportHelper.CreateTest(TestContext.TestName);

            Driver.Navigate().GoToUrl(GlobalConstants.BaseUrl);
            Driver.Manage().Cookies.DeleteAllCookies();

            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
            Driver.Navigate().Refresh();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            if (TestContext.CurrentTestOutcome == UnitTestOutcome.Failed)
            {
                string error = TestContext.TestErrorMessage ?? "Test failed.";
                ExtentReportHelper.FailTest(Driver, TestContext.TestName, error);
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