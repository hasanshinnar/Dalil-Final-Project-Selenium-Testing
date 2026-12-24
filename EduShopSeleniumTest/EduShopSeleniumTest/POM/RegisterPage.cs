using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class RegisterPage : BasePage
    {
        private readonly By _firstNameInput = By.CssSelector("input[formcontrolname='firstName']");
        private readonly By _lastNameInput = By.CssSelector("input[formcontrolname='lastName']");
        private readonly By _emailInput = By.CssSelector("input[formcontrolname='email']");
        private readonly By _passwordInput = By.CssSelector("input[formcontrolname='password']");
        private readonly By _confirmPasswordInput = By.CssSelector(
            "input[formcontrolname='confirmPassword']"
        );
        private readonly By _submitButton = By.CssSelector("button[type='submit']");
        private readonly By _errorMessage = By.XPath(
            "//div[contains(@class,'alert-danger') or contains(@class,'invalid-feedback')]"
        );

        public RegisterPage(IWebDriver driver)
            : base(driver) { }

        public void OpenRegisterPage()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/register");
            WaitAndFindElement(_firstNameInput);
        }

        // SEL-R4: Accept model object instead of 5 string parameters
        public void Register(UserRegistrationData user)
        {
            ExtentReportHelper.LogInfo($"Registering user: '{user.Email}'");
            TypeText(_firstNameInput, user.FirstName);
            TypeText(_lastNameInput, user.LastName);
            TypeText(_emailInput, user.Email);
            TypeText(_passwordInput, user.Password);
            TypeText(_confirmPasswordInput, user.ConfirmPassword);
            ClickElement(_submitButton);
        }

        public string GetErrorMessage()
        {
            return WaitAndFindElement(_errorMessage).Text.Trim();
        }
    }
}
