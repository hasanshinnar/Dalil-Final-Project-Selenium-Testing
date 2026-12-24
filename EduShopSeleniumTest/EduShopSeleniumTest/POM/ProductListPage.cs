using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class ProductListPage : BasePage
    {
        private readonly By _productCards = By.CssSelector("div.card.product-card");
        private readonly By _cardTitles = By.CssSelector("div.card.product-card h6.card-title");
        private readonly By _cardCategoryBadges = By.CssSelector(
            "div.card.product-card span.category-badge"
        );

        public ProductListPage(IWebDriver driver)
            : base(driver) { }

        public int GetProductCount()
        {
            return FindElementsSafe(_productCards).Count(e => e.Displayed);
        }

        public List<string> GetProductTitles()
        {
            return FindElementsSafe(_cardTitles)
                .Where(e => e.Displayed)
                .Select(e => e.Text.Trim())
                .ToList();
        }

        public List<string> GetProductCategoryBadges()
        {
            return FindElementsSafe(_cardCategoryBadges)
                .Where(e => e.Displayed)
                .Select(e => e.Text.Trim())
                .ToList();
        }

        public bool HasProduct(string productName)
        {
            return GetProductTitles()
                .Any(t => t.Equals(productName, StringComparison.OrdinalIgnoreCase));
        }

        public void OpenProductDetails(string productName)
        {
            ExtentReportHelper.LogInfo($"Opening details for product: '{productName}'");
            var viewLink = By.XPath(
                $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and normalize-space()={XPathLiteral(productName)}]]//a[contains(.,'View')]"
            );
            ClickElement(viewLink);
            WaitForUrlContains("/products/");
        }

        public void AddToCart(string productName)
        {
            ExtentReportHelper.LogInfo($"Clicking Add to Cart for product: '{productName}'");
            var addBtn = By.XPath(
                $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and normalize-space()={XPathLiteral(productName)}]]//button[contains(.,'Add')]"
            );
            ClickElement(addBtn);
        }

        public void AddToWishlist(string productName)
        {
            ExtentReportHelper.LogInfo($"Clicking Wishlist button for product: '{productName}'");
            var wishBtn = By.XPath(
                $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and normalize-space()={XPathLiteral(productName)}]]//button[contains(@class,'btn-outline-danger')]"
            );
            ClickElement(wishBtn);
        }

        public decimal GetProductPrice(string productName)
        {
            var priceLocator = By.XPath(
                $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and normalize-space()={XPathLiteral(productName)}]]//span[contains(@class,'price-discounted') or (contains(@class,'fw-bold') and contains(@class,'fs-5'))]"
            );
            string text = WaitAndFindElement(priceLocator).Text.Trim();
            return ParsePrice(text);
        }

        private static string XPathLiteral(string value)
        {
            if (!value.Contains('\''))
            {
                return $"'{value}'";
            }

            if (!value.Contains('"'))
            {
                return $"\"{value}\"";
            }

            var parts = value.Split('\'');
            return "concat(" + string.Join(", \"'\", ", parts.Select(p => $"'{p}'")) + ")";
        }
    }
}
