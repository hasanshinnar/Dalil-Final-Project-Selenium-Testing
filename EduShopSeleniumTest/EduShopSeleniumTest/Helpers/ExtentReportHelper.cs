using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EduShopSeleniumTest.Helpers;

namespace EduShopSeleniumTest.Helpers
{
    public static class ExtentReportHelper
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _currentTest;

        public static void InitReport(string reportPath)
        {
            Directory.CreateDirectory(GlobalConstants.ScreenshotsFolder);
            var sparkReporter = new ExtentSparkReporter(reportPath);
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

        public static void FailTest(IWebDriver driver, string testName, string errorMessage)
        {
            string screenshotPath = TakeScreenshot(driver, testName);
            _currentTest?.Fail(errorMessage, MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }

        private static string TakeScreenshot(IWebDriver driver, string testName)
        {
            string fileName = $"{testName}_{DateTime.Now:yyyyMMddHHmmss}.png";
            string fullPath = Path.Combine(GlobalConstants.ScreenshotsFolder, fileName);
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(fullPath);
            return fullPath;
        }
    }
}