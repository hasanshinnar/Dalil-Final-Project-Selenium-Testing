using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace EduShopSeleniumTests.POM
{
    public class LoginPage : BasePage
    {
        // SEL-R1 & SEL-R8: Private locators inside Page Object only
        private readonly By _emailInput = By.XPath("//input[@placeholder='you@example.com']");
        private readonly By _passwordInput = By.XPath("//input[@placeholder='••••••••']");
        private readonly By _submitButton = By.XPath("//button[@type='submit']");
        private readonly By _errorMessage = By.XPath("//*[contains(@class,'error') or contains(@class,'alert') or contains(@class,'text-red')]");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void OpenLoginPage()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/login");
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
            return WaitAndFindElement(_errorMessage).Text.Trim();
        }
    }
}