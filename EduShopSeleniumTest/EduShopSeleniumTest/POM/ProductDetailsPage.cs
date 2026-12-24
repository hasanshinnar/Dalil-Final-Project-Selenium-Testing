using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class ProductDetailsPage : BasePage
    {
        private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
        private readonly By _productTitle = By.CssSelector("h2");
        private readonly By _priceLabel = By.XPath(
            "//span[contains(@class,'price-discounted') or (contains(@class,'fw-bold') and contains(@class,'fs-3'))]"
        );
        private readonly By _availabilityLabel = By.XPath(
            "//strong[contains(.,'Availability:')]/following-sibling::span"
        );
        private readonly By _quantityInput = By.CssSelector("input[type='number']");
        private readonly By _addToCartButton = By.XPath("//button[contains(.,'Add to Cart')]");
        private readonly By _wishlistButton = By.XPath("//button[contains(.,'Wishlist')]");
        private readonly By _successAlert = By.CssSelector("div.alert.alert-success");
        private readonly By _ratingSelect = By.CssSelector("select[formcontrolname='rating']");
        private readonly By _commentTextarea = By.CssSelector(
            "textarea[formcontrolname='comment']"
        );
        private readonly By _submitReviewButton = By.XPath(
            "//button[@type='submit' and contains(.,'Submit Review')]"
        );
        private readonly By _reviewCards = By.CssSelector("div.card.mb-2.p-3");
        private readonly By _reviewComments = By.CssSelector("div.card.mb-2.p-3 p");

        public ProductDetailsPage(IWebDriver driver)
            : base(driver) { }

        public void Open(int productId)
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/products/{productId}");
            WaitUntilInvisible(_loadingSpinner);
            WaitAndFindElement(_productTitle);
        }

        public string GetProductName()
        {
            WaitUntilInvisible(_loadingSpinner);
            return WaitAndFindElement(_productTitle).Text.Trim();
        }

        public decimal GetPrice()
        {
            return ParsePrice(WaitAndFindElement(_priceLabel).Text);
        }

        public int GetStockCount()
        {
            string text = WaitAndFindElement(_availabilityLabel).Text.Trim();
            string digits = new string(text.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out int stock) ? stock : 0;
        }

        public void SetQuantity(int quantity)
        {
            TypeText(_quantityInput, quantity.ToString());
        }

        public void ClickAddToCart()
        {
            ExtentReportHelper.LogInfo("Clicking Add to Cart on Product Details page.");
            ClickElement(_addToCartButton);
        }

        public void ClickAddToWishlist()
        {
            ExtentReportHelper.LogInfo("Clicking Wishlist on Product Details page.");
            ClickElement(_wishlistButton);
        }

        // SEL-R4: Pass ReviewData model object
        public void SubmitReview(ReviewData review)
        {
            ExtentReportHelper.LogInfo($"Submitting review with rating {review.Rating}.");
            if (review.Rating > 0)
            {
                SelectByValue(_ratingSelect, review.Rating.ToString());
            }

            TypeText(_commentTextarea, review.Comment);
            ClickElement(_submitReviewButton);
        }

        public bool IsSuccessAlertDisplayed(int timeoutSeconds = 4)
        {
            return IsElementVisible(_successAlert, timeoutSeconds);
        }

        public string GetSuccessMessage()
        {
            return WaitAndFindElement(_successAlert).Text.Trim();
        }

        public void WaitForSuccessAlertToDisappear()
        {
            WaitUntilInvisible(_successAlert);
        }

        public int GetReviewCount()
        {
            return FindElementsSafe(_reviewCards).Count(e => e.Displayed);
        }

        public List<string> GetReviewComments()
        {
            return FindElementsSafe(_reviewComments)
                .Where(e => e.Displayed)
                .Select(e => e.Text.Trim())
                .ToList();
        }

        public void WaitForReviewComment(string comment)
        {
            Wait.Until(_ =>
                GetReviewComments().Any(c => c.Contains(comment, StringComparison.Ordinal))
            );
        }
    }
}
