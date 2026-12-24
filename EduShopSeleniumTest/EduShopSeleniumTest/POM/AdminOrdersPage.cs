using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class AdminOrdersPage : BasePage
    {
        private readonly By _ordersHeading = By.XPath("//h5[normalize-space()='All Orders']");

        public AdminOrdersPage(IWebDriver driver)
            : base(driver) { }

        public void WaitForPageLoaded()
        {
            WaitAndFindElement(_ordersHeading);
        }

        public void UpdateOrderStatus(int orderId, string newStatus)
        {
            ExtentReportHelper.LogInfo(
                $"Updating Order #{orderId} status to '{newStatus}' in Admin Orders."
            );
            WaitForPageLoaded();

            var statusSelect = By.XPath(
                $"//table//tbody/tr[td[1][normalize-space()='{orderId}']]//select"
            );
            SelectByText(statusSelect, newStatus);

            Wait.Until(_ =>
                GetOrderStatus(orderId).Equals(newStatus, StringComparison.OrdinalIgnoreCase)
            );
        }

        public string GetOrderStatus(int orderId)
        {
            var statusBadge = By.XPath(
                $"//table//tbody/tr[td[1][normalize-space()='{orderId}']]//span[contains(@class,'badge')]"
            );
            return WaitAndFindElement(statusBadge).Text.Trim();
        }
    }
}
