using EduShopSeleniumTests.Helpers;
using EduShopSeleniumTests.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Assert = NUnit.Framework.Assert;

namespace EduShopSeleniumTests.TestMethods
{
    [TestClass]
    public class AccountTests : BaseTest
    {
        public static IEnumerable<object[]> GetSel01Data()
        {
            return ExcelHelper.ReadSheet(GlobalConstants.ExcelPath, "SEL-01");
        }

        [TestMethod]
        [DynamicData(nameof(GetSel01Data), DynamicDataSourceType.Method)]
        public void SEL01_LoginDataDriven(string email, string password, string expectedResult, string expectedError)
        {
            var loginPage = new LoginPage(Driver);
            loginPage.OpenLoginPage();
            loginPage.Login(email, password);

            if (expectedResult.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                bool isLoggedIn = !Driver.Url.Contains("/login");
                Assert.IsTrue(isLoggedIn, "Expected user to be logged in and redirected away from /login.");
                ExtentReportHelper.LogInfo("Login succeeded as expected.");
            }
            else
            {
                string actualError = loginPage.GetErrorMessage();
                ExtentReportHelper.LogInfo($"Actual error displayed: {actualError}");
                Assert.IsTrue(
                    actualError.Contains(expectedError, StringComparison.OrdinalIgnoreCase),
                    $"Expected error containing '{expectedError}', but got '{actualError}'."
                );
            }
        }
    }
}