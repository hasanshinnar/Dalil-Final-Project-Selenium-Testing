using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class LoginPage : BasePage
    {
        // SEL-R1 & SEL-R8: Private locators inside Page Object only
        private readonly By _emailInput = By.CssSelector("input[formcontrolname='email']");
        private readonly By _passwordInput = By.CssSelector("input[formcontrolname='password']");
        private readonly By _submitButton = By.CssSelector("button[type='submit']");
        private readonly By _errorMessage = By.XPath(
            "//div[contains(@class,'alert-danger') or contains(@class,'invalid-feedback')]"
        );

        public LoginPage(IWebDriver driver)
            : base(driver) { }

        public void OpenLoginPage()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/login");
            WaitAndFindElement(_emailInput);
        }

        public void Login(string email, string password)
        {
            ExtentReportHelper.LogInfo($"Filling login form with email: '{email}'");
            TypeText(_emailInput, email);
            TypeText(_passwordInput, password);
            ClickElement(_submitButton);
        }

        public string GetErrorMessage()
        {
            WaitAndFindElement(_errorMessage);
            var messages = FindElementsSafe(_errorMessage)
                .Where(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text.Trim());
            return string.Join(" | ", messages);
        }
    }
}
