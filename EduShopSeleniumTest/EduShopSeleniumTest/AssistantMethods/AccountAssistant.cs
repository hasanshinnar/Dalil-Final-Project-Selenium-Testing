using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.AssistantMethods
{
    public class AccountAssistant
    {
        private readonly IWebDriver _driver;

        public AccountAssistant(IWebDriver driver)
        {
            _driver = driver;
        }

        public UserRegistrationData RegisterUniqueCustomer()
        {
            var user = UserRegistrationData.CreateUnique(GlobalConstants.DefaultCustomerPassword);
            var registerPage = new RegisterPage(_driver);
            var navBar = new NavBar(_driver);

            registerPage.OpenRegisterPage();
            registerPage.Register(user);
            registerPage.WaitForUrlNotContains("/register");

            if (!navBar.IsLoggedIn())
            {
                throw new InvalidOperationException(
                    $"Expected customer '{user.Email}' to be logged in after registration."
                );
            }

            ExtentReportHelper.LogInfo($"Registered and logged in unique customer '{user.Email}'.");
            return user;
        }

        public void Login(string email, string password)
        {
            var loginPage = new LoginPage(_driver);
            var navBar = new NavBar(_driver);

            loginPage.OpenLoginPage();
            loginPage.Login(email, password);
            loginPage.WaitForUrlNotContains("/login");

            if (!navBar.IsLoggedIn())
            {
                throw new InvalidOperationException($"Login failed for '{email}'.");
            }
        }

        public void LogoutIfLoggedIn()
        {
            var navBar = new NavBar(_driver);
            if (navBar.IsLoggedIn())
            {
                navBar.Logout();
            }
        }
    }
}
