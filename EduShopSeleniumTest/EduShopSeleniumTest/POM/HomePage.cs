using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class HomePage : BasePage
    {
        private readonly By _searchInput = By.CssSelector(
            "input[placeholder='Search for textbooks, courses, supplies...']"
        );
        private readonly By _searchButton = By.XPath(
            "//div[contains(@class,'hero-search')]//button[contains(.,'Search')]"
        );
        private readonly By _categorySelect = By.XPath(
            "(//div[contains(@class,'filter-bar')]//select)[1]"
        );
        private readonly By _sortSelect = By.XPath(
            "(//div[contains(@class,'filter-bar')]//select)[2]"
        );
        private readonly By _productsFoundLabel = By.CssSelector("div.filter-bar div.text-end");
        private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
        private readonly By _successAlert = By.CssSelector("div.alert.alert-success");

        public HomePage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl(GlobalConstants.BaseUrl);
            WaitForProductsLoaded();
        }

        public void WaitForProductsLoaded()
        {
            WaitUntilInvisible(_loadingSpinner);
            WaitAndFindElement(_productsFoundLabel);
        }

        public void Search(string keyword)
        {
            ExtentReportHelper.LogInfo($"Searching products with keyword: '{keyword}'");
            TypeText(_searchInput, keyword);
            ClickElement(_searchButton);
            WaitUntilInvisible(_loadingSpinner);
            Wait.Until(d =>
            {
                var el = d.FindElement(_productsFoundLabel);
                return el.Displayed
                    && el.Text.Contains("products found", StringComparison.OrdinalIgnoreCase);
            });
        }

        public void SelectCategory(string categoryName)
        {
            ExtentReportHelper.LogInfo($"Selecting category: '{categoryName}'");
            SelectByValue(_categorySelect, categoryName);
            WaitUntilInvisible(_loadingSpinner);
            Wait.Until(d =>
            {
                var el = d.FindElement(_productsFoundLabel);
                return el.Displayed
                    && el.Text.Contains("products found", StringComparison.OrdinalIgnoreCase);
            });
        }

        public string GetProductsFoundText()
        {
            return WaitAndFindElement(_productsFoundLabel).Text.Trim();
        }

        public int GetProductsFoundCount()
        {
            string text = GetProductsFoundText();
            string digits = new string(text.TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, out int count) ? count : 0;
        }

        public string GetSuccessMessage()
        {
            return WaitAndFindElement(_successAlert).Text.Trim();
        }
    }
}
