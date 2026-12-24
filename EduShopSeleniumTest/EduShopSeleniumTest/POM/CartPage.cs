using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class CartPage : BasePage
    {
        private readonly By _loadingSpinner = By.CssSelector("div.spinner-overlay");
        private readonly By _emptyCartHeading = By.XPath("//h4[contains(.,'Your cart is empty')]");
        private readonly By _cartRows = By.CssSelector("div.card-body > div.border-bottom");
        private readonly By _orderSummaryTotal = By.XPath(
            "//div[contains(@class,'card') and .//h5[contains(.,'Order Summary')]]//div[contains(@class,'fw-bold')]/span[2]"
        );
        private readonly By _proceedToCheckoutLink = By.XPath(
            "//a[contains(.,'Proceed to Checkout')]"
        );
        private readonly By _clearCartButton = By.XPath("//button[contains(.,'Clear Cart')]");

        public CartPage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/cart");
            WaitForCartLoaded();
        }

        public void WaitForCartLoaded()
        {
            WaitUntilInvisible(_loadingSpinner);
            Wait.Until(d =>
                d.FindElements(_cartRows).Any(e => e.Displayed)
                || d.FindElements(_emptyCartHeading).Any(e => e.Displayed)
            );
        }

        public bool IsCartEmpty()
        {
            return IsElementVisible(_emptyCartHeading, timeoutSeconds: 3);
        }

        public bool HasItem(string productName)
        {
            var title = By.XPath(
                $"//div[contains(@class,'card-body')]//h6[normalize-space()={XPathLiteral(productName)}]"
            );
            return IsElementVisible(title, timeoutSeconds: 4);
        }

        public decimal GetUnitPrice(string productName)
        {
            var unitLocator = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//small[contains(@class,'text-muted')]"
            );
            return ParsePrice(WaitAndFindElement(unitLocator).Text);
        }

        public int GetQuantity(string productName)
        {
            var qtyLocator = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//div[contains(@class,'gap-2')]/span"
            );
            string text = WaitAndFindElement(qtyLocator).Text.Trim();
            return int.Parse(text);
        }

        public decimal GetLineSubtotal(string productName)
        {
            var subtotalLocator = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//div[contains(@class,'text-end')]/div[contains(@class,'fw-bold')]"
            );
            return ParsePrice(WaitAndFindElement(subtotalLocator).Text);
        }

        public decimal GetOrderSummaryTotal()
        {
            return ParsePrice(WaitAndFindElement(_orderSummaryTotal).Text);
        }

        public bool IsDecreaseDisabled(string productName)
        {
            var decBtn = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//div[contains(@class,'gap-2')]/button[1]"
            );
            var el = WaitAndFindElement(decBtn);
            return !el.Enabled || el.GetAttribute("disabled") != null;
        }

        public bool IsIncreaseDisabled(string productName)
        {
            var incBtn = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//div[contains(@class,'gap-2')]/button[2]"
            );
            var el = WaitAndFindElement(incBtn);
            return !el.Enabled || el.GetAttribute("disabled") != null;
        }

        public void ClickIncreaseQuantity(string productName)
        {
            int currentQty = GetQuantity(productName);
            var incBtn = By.XPath(
                $"//div[contains(@class,'card-body')]/div[contains(@class,'border-bottom')][.//h6[normalize-space()={XPathLiteral(productName)}]]//div[contains(@class,'gap-2')]/button[2]"
            );
            ClickElement(incBtn);
            Wait.Until(_ =>
                GetQuantity(productName) != currentQty || IsIncreaseDisabled(productName)
            );
        }

        public void SetQuantityByButtons(string productName, int targetQty)
        {
            ExtentReportHelper.LogInfo(
                $"Adjusting cart quantity for '{productName}' to {targetQty}."
            );
            int current = GetQuantity(productName);
            while (current < targetQty && !IsIncreaseDisabled(productName))
            {
                ClickIncreaseQuantity(productName);
                int updated = GetQuantity(productName);
                if (updated == current)
                {
                    break;
                }
                current = updated;
            }
        }

        public void ProceedToCheckout()
        {
            ExtentReportHelper.LogInfo("Proceeding to Checkout from Cart.");
            ClickElement(_proceedToCheckoutLink);
            WaitForUrlContains("/checkout");
        }

        public void ClearCart()
        {
            if (!IsCartEmpty())
            {
                ClickElement(_clearCartButton);
                Wait.Until(_ => IsCartEmpty());
            }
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
