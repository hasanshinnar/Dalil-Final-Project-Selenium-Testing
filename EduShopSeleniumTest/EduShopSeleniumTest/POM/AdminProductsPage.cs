using System.Globalization;
using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class AdminProductsPage : BasePage
    {
        private readonly By _productsHeading = By.XPath("//h5[normalize-space()='Products']");
        private readonly By _addProductButton = By.XPath("//button[contains(.,'Add Product')]");
        private readonly By _nameInput = By.CssSelector("input[formcontrolname='name']");
        private readonly By _priceInput = By.CssSelector("input[formcontrolname='price']");
        private readonly By _stockInput = By.CssSelector("input[formcontrolname='stock']");
        private readonly By _descriptionInput = By.CssSelector(
            "textarea[formcontrolname='description']"
        );
        private readonly By _categorySelect = By.CssSelector(
            "select[formcontrolname='categoryId']"
        );
        private readonly By _discountInput = By.CssSelector(
            "input[formcontrolname='discountPercentage']"
        );
        private readonly By _imageUrlInput = By.CssSelector("input[formcontrolname='imageUrl']");
        private readonly By _saveButton = By.XPath(
            "//form//button[@type='submit' and normalize-space()='Save']"
        );

        public AdminProductsPage(IWebDriver driver)
            : base(driver) { }

        public void WaitForPageLoaded()
        {
            WaitAndFindElement(_productsHeading);
        }

        // SEL-R4: Fill product form using ProductData model object
        public void CreateProduct(ProductData product)
        {
            ExtentReportHelper.LogInfo($"Creating product '{product.Name}' via Admin UI.");
            WaitForPageLoaded();
            ClickElement(_addProductButton);

            TypeText(_nameInput, product.Name);
            TypeText(_priceInput, product.Price.ToString("0.00", CultureInfo.InvariantCulture));
            TypeText(_stockInput, product.Stock.ToString(CultureInfo.InvariantCulture));
            TypeText(_descriptionInput, product.Description);
            SelectByText(_categorySelect, product.CategoryName);
            TypeText(
                _discountInput,
                product.DiscountPercentage.ToString("0.##", CultureInfo.InvariantCulture)
            );

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                TypeText(_imageUrlInput, product.ImageUrl);
            }

            ClickElement(_saveButton);
            WaitUntilInvisible(_nameInput);
            WaitForProductInTable(product.Name);
        }

        public bool HasProductInTable(string productName)
        {
            var rowLocator = By.XPath(
                $"//table//tbody/tr/td[2][normalize-space()={XPathLiteral(productName)}]"
            );
            return IsElementVisible(rowLocator, timeoutSeconds: 5);
        }

        public void WaitForProductInTable(string productName)
        {
            var rowLocator = By.XPath(
                $"//table//tbody/tr/td[2][normalize-space()={XPathLiteral(productName)}]"
            );
            WaitAndFindElement(rowLocator);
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
