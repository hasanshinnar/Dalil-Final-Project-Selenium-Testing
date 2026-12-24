using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class NavBar : BasePage
    {
        private readonly By _brandLink = By.CssSelector("nav a.navbar-brand");
        private readonly By _homeLink = By.XPath(
            "//nav//a[@href='/' and contains(@class,'nav-link')]"
        );
        private readonly By _loginLink = By.XPath("//nav//a[@href='/login']");
        private readonly By _registerLink = By.XPath("//nav//a[@href='/register']");
        private readonly By _wishlistLink = By.XPath("//nav//a[@href='/wishlist']");
        private readonly By _cartLink = By.XPath("//nav//a[@href='/cart']");
        private readonly By _cartBadge = By.XPath(
            "//nav//a[@href='/cart']//span[contains(@class,'badge')]"
        );
        private readonly By _ordersLink = By.XPath("//nav//a[@href='/orders']");
        private readonly By _adminLink = By.XPath("//nav//a[@href='/admin']");
        private readonly By _userDropdown = By.XPath(
            "//nav//a[contains(@class,'dropdown-toggle')]"
        );
        private readonly By _logoutItem = By.XPath(
            "//nav//a[contains(@class,'dropdown-item') and contains(.,'Logout')]"
        );

        public NavBar(IWebDriver driver)
            : base(driver) { }

        public bool IsLoggedIn()
        {
            return IsElementVisible(_userDropdown, timeoutSeconds: 5);
        }

        public string GetLoggedInUserName()
        {
            return WaitAndFindElement(_userDropdown).Text.Trim();
        }

        public int GetCartCount()
        {
            if (!IsElementVisible(_cartBadge, timeoutSeconds: 2))
            {
                return 0;
            }

            string text = WaitAndFindElement(_cartBadge).Text.Trim();
            return int.TryParse(text, out int count) ? count : 0;
        }

        public void WaitForCartCount(int expectedCount)
        {
            Wait.Until(_ => GetCartCount() == expectedCount);
        }

        public void GoToHome() => ClickElement(_homeLink);

        public void GoToLogin() => ClickElement(_loginLink);

        public void GoToRegister() => ClickElement(_registerLink);

        public void GoToWishlist() => ClickElement(_wishlistLink);

        public void GoToCart() => ClickElement(_cartLink);

        public void GoToOrders() => ClickElement(_ordersLink);

        public void GoToAdmin() => ClickElement(_adminLink);

        public void Logout()
        {
            ExtentReportHelper.LogInfo("Logging out via navbar user menu.");
            ClickElement(_userDropdown);
            ClickElement(_logoutItem);
            WaitForUrlContains("/login");
        }
    }
}
