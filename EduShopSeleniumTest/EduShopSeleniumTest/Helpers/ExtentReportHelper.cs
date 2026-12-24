using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.Helpers
{
    public static class ExtentReportHelper
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;

        public static void InitReport(string reportPath)
        {
            Directory.CreateDirectory(GlobalConstants.ReportsFolder);
            Directory.CreateDirectory(GlobalConstants.ScreenshotsFolder);
            var sparkReporter = new ExtentSparkReporter(reportPath);
            sparkReporter.Config.DocumentTitle = "EduShop Selenium Automation Report";
            sparkReporter.Config.ReportName = "EduShop Part 2 - Selenium Test Suite";
            _extent = new ExtentReports();
            _extent.AttachReporter(sparkReporter);
        }

        public static void CreateTest(string testName)
        {
            _currentTest = _extent?.CreateTest(testName);
        }

        public static void LogInfo(string message)
        {
            _currentTest?.Info(message);
        }

        public static void LogPass(string message)
        {
            _currentTest?.Pass(message);
        }

        public static void LogWarning(string message)
        {
            _currentTest?.Warning(message);
        }

        public static void FailTest(IWebDriver driver, string testName, string errorMessage)
        {
            string fileName = TakeScreenshot(driver, testName);
            string relativePath = Path.Combine("Screenshots", fileName).Replace('\\', '/');
            _currentTest?.Fail(
                errorMessage,
                MediaEntityBuilder.CreateScreenCaptureFromPath(relativePath).Build()
            );
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }

        private static string TakeScreenshot(IWebDriver driver, string testName)
        {
            string sanitized = string.Concat(
                testName.Select(c =>
                    Path.GetInvalidFileNameChars().Contains(c) || c == ' ' ? '_' : c
                )
            );
            if (sanitized.Length > 60)
            {
                sanitized = sanitized[..60];
            }

            string fileName = $"{sanitized}_{DateTime.Now:yyyyMMddHHmmss}.png";
            string fullPath = Path.Combine(GlobalConstants.ScreenshotsFolder, fileName);
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(fullPath);
            return fileName;
        }
    }
}
