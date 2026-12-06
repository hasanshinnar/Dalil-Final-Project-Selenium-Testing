using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.AssistantMethods
{
    public class AdminAssistant
    {
        private readonly IWebDriver _driver;

        public AdminAssistant(IWebDriver driver)
        {
            _driver = driver;
        }

        public void LoginAsAdmin()
        {
            var accountAssistant = new AccountAssistant(_driver);
            accountAssistant.LogoutIfLoggedIn();
            accountAssistant.Login(GlobalConstants.AdminEmail, GlobalConstants.AdminPassword);

            var adminDashboard = new AdminDashboardPage(_driver);
            if (!adminDashboard.WaitForUrlContains("/admin"))
            {
                adminDashboard.Open();
            }
        }

        public void CreateProduct(ProductData product)
        {
            var dashboard = new AdminDashboardPage(_driver);
            dashboard.GoToProductsTab();

            var productsPage = new AdminProductsPage(_driver);
            productsPage.CreateProduct(product);
        }

        public void UpdateOrderStatus(int orderId, string newStatus)
        {
            var dashboard = new AdminDashboardPage(_driver);
            dashboard.GoToOrdersTab();

            var ordersPage = new AdminOrdersPage(_driver);
            ordersPage.UpdateOrderStatus(orderId, newStatus);
        }
    }
}
