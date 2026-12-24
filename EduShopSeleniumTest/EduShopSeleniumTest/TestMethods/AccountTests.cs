using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class AccountTests : BaseTest
    {
        public static IEnumerable<object[]> GetSel01Data()
        {
            return ExcelHelper.ReadSheet(GlobalConstants.ExcelPath, "SEL-01");
        }

        [TestMethod]
        [DynamicData(nameof(GetSel01Data))]
        public void SEL01_LoginDataDriven(
            string email,
            string password,
            string expectedResult,
            string expectedError
        )
        {
            ApiHelper
                .EnsureCustomerRegisteredAsync(
                    "Sel01",
                    "Customer",
                    GlobalConstants.Sel01CustomerEmail,
                    GlobalConstants.Sel01CustomerPassword
                )
                .GetAwaiter()
                .GetResult();

            var loginPage = new LoginPage(Driver);
            var navBar = new NavBar(Driver);

            loginPage.OpenLoginPage();
            loginPage.Login(email, password);

            if (expectedResult.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                bool redirected = loginPage.WaitForUrlNotContains("/login");
                Assert.IsTrue(
                    redirected && navBar.IsLoggedIn(),
                    "Expected user to be logged in and redirected away from /login."
                );
                ExtentReportHelper.LogInfo("Login succeeded and user is authenticated.");
            }
            else
            {
                string actualError = loginPage.GetErrorMessage();
                ExtentReportHelper.LogInfo($"Actual error displayed: '{actualError}'");
                Assert.IsTrue(
                    actualError.Contains(expectedError, StringComparison.OrdinalIgnoreCase),
                    $"Expected error containing '{expectedError}', but got '{actualError}'."
                );
            }
        }

        [TestMethod]
        public void SEL02_RegisterAndLogin()
        {
            var user = UserRegistrationData.CreateUnique(GlobalConstants.DefaultCustomerPassword);
            var registerPage = new RegisterPage(Driver);
            var loginPage = new LoginPage(Driver);
            var navBar = new NavBar(Driver);

            registerPage.OpenRegisterPage();
            registerPage.Register(user);
            Assert.IsTrue(
                registerPage.WaitForUrlNotContains("/register"),
                "Expected redirect away from /register after registration."
            );
            Assert.IsTrue(navBar.IsLoggedIn(), "Expected newly registered user to be logged in.");

            navBar.Logout();
            loginPage.OpenLoginPage();
            loginPage.Login(user.Email, user.Password);

            Assert.IsTrue(
                loginPage.WaitForUrlNotContains("/login"),
                "Expected redirect away from /login after logging in with newly registered user."
            );
            Assert.IsTrue(navBar.IsLoggedIn(), "Expected user menu to be visible after login.");
            ExtentReportHelper.LogInfo(
                $"Successfully registered and re-logged in as '{user.Email}'."
            );
        }
    }
}
