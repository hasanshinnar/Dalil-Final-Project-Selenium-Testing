using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class AdminDashboardPage : BasePage
    {
        private readonly By _dashboardHeading = By.XPath("//h3[contains(.,'Admin Dashboard')]");
        private readonly By _ordersTab = By.XPath(
            "//nav//button[contains(@class,'nav-link') and contains(.,'Orders')]"
        );
        private readonly By _productsTab = By.XPath(
            "//nav//button[contains(@class,'nav-link') and contains(.,'Products')]"
        );
        private readonly By _categoriesTab = By.XPath(
            "//nav//button[contains(@class,'nav-link') and contains(.,'Categories')]"
        );

        public AdminDashboardPage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/admin");
        }

        public bool IsDashboardDisplayed(int timeoutSeconds = 5)
        {
            return IsElementVisible(_dashboardHeading, timeoutSeconds);
        }

        public void GoToOrdersTab()
        {
            ExtentReportHelper.LogInfo("Navigating to Admin Orders tab.");
            WaitAndFindElement(_dashboardHeading);
            ClickElement(_ordersTab);
        }

        public void GoToProductsTab()
        {
            ExtentReportHelper.LogInfo("Navigating to Admin Products tab.");
            WaitAndFindElement(_dashboardHeading);
            ClickElement(_productsTab);
        }

        public void GoToCategoriesTab()
        {
            WaitAndFindElement(_dashboardHeading);
            ClickElement(_categoriesTab);
        }
    }
}
