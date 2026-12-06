using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.AssistantMethods
{
    public class ShoppingAssistant
    {
        private readonly IWebDriver _driver;

        public ShoppingAssistant(IWebDriver driver)
        {
            _driver = driver;
        }

        public (string ProductName, decimal UnitPrice) AddProductToCartFromHome(string productName)
        {
            var homePage = new HomePage(_driver);
            var productListPage = new ProductListPage(_driver);
            var navBar = new NavBar(_driver);

            homePage.Open();
            homePage.Search(productName);

            int initialCount = navBar.GetCartCount();
            decimal price = productListPage.GetProductPrice(productName);
            productListPage.AddToCart(productName);
            navBar.WaitForCartCount(initialCount + 1);

            ExtentReportHelper.LogInfo($"Added '{productName}' (${price:0.00}) to cart.");
            return (productName, price);
        }

        public int PlaceOrderForProduct(string productName, CheckoutData checkoutData)
        {
            AddProductToCartFromHome(productName);

            var cartPage = new CartPage(_driver);
            cartPage.Open();
            cartPage.ProceedToCheckout();

            var checkoutPage = new CheckoutPage(_driver);
            checkoutPage.FillAndSubmitOrder(checkoutData);
            return checkoutPage.WaitForOrderConfirmationAndGetId();
        }
    }
}
