using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class OrdersPage : BasePage
    {
        private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
        private readonly By _orderCards = By.CssSelector("div.card.order-card");
        private readonly By _noOrdersHeading = By.XPath("//h4[contains(.,'No orders yet')]");

        public OrdersPage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/orders");
            WaitForOrdersLoaded();
        }

        public void WaitForOrdersLoaded()
        {
            WaitUntilInvisible(_loadingSpinner);
            Wait.Until(d =>
                d.FindElements(_orderCards).Any(e => e.Displayed)
                || d.FindElements(_noOrdersHeading).Any(e => e.Displayed)
            );
        }

        public bool HasOrder(int orderId)
        {
            var card = By.XPath(
                $"//div[contains(@class,'order-card')][.//strong[normalize-space()='Order #{orderId}']]"
            );
            return IsElementVisible(card, timeoutSeconds: 5);
        }

        public string GetOrderStatus(int orderId)
        {
            var status = By.XPath(
                $"//div[contains(@class,'order-card')][.//strong[normalize-space()='Order #{orderId}']]//span[contains(@class,'badge')]"
            );
            return WaitAndFindElement(status).Text.Trim();
        }

        public decimal GetOrderTotal(int orderId)
        {
            var total = By.XPath(
                $"//div[contains(@class,'order-card')][.//strong[normalize-space()='Order #{orderId}']]//div[contains(@class,'col-md-4')]//div[contains(@class,'fw-bold')]"
            );
            return ParsePrice(WaitAndFindElement(total).Text);
        }
    }
}
