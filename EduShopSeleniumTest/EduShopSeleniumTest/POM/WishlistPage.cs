using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class WishlistPage : BasePage
    {
        private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
        private readonly By _emptyHeading = By.XPath("//h4[contains(.,'Your wishlist is empty')]");
        private readonly By _cardTitles = By.CssSelector("div.card.product-card h6.card-title");

        public WishlistPage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/wishlist");
            WaitUntilInvisible(_loadingSpinner);
            Wait.Until(d =>
                d.FindElements(_cardTitles).Any(e => e.Displayed)
                || d.FindElements(_emptyHeading).Any(e => e.Displayed)
            );
        }

        public List<string> GetWishlistProductNames()
        {
            return FindElementsSafe(_cardTitles)
                .Where(e => e.Displayed)
                .Select(e => e.Text.Trim())
                .ToList();
        }

        public bool ContainsProduct(string productName)
        {
            return GetWishlistProductNames()
                .Any(n => n.Equals(productName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
