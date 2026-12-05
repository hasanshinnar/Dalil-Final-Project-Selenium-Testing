using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace EduShopSeleniumTests.Helpers
{
    public static class GlobalConstants
    {
        public const string BaseUrl = "http://localhost:4200";
        public const int DefaultTimeoutSeconds = 10;

        public const string AdminEmail = "admin@edushop.com";
        public const string AdminPassword = "AdminPassword123!";

        public static string ExcelPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "EduShopTestData.xlsx");
        public static string ReportPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExtentReport.html");
        public static string ScreenshotsFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
    }
}