using EduShopSeleniumTests.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EduShopSeleniumTests.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace EduShopSeleniumTests.POM
{
    public class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(GlobalConstants.DefaultTimeoutSeconds));
        }

        // SEL-R5: Explicit wait everywhere instead of Thread.Sleep
        protected IWebElement WaitAndFindElement(By locator)
        {
            return Wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        protected void ClickElement(By locator)
        {
            var element = Wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            element.Click();
        }

        protected void TypeText(By locator, string text)
        {
            var element = WaitAndFindElement(locator);
            element.Clear();
            if (!string.IsNullOrEmpty(text))
            {
                element.SendKeys(text);
            }
        }
    }
}
