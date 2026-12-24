using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using OpenQA.Selenium;

namespace EduShopSeleniumTest.POM
{
    public class CheckoutPage : BasePage
    {
        private readonly By _shippingAddressTextarea = By.CssSelector(
            "textarea[formcontrolname='shippingAddress']"
        );
        private readonly By _paymentMethodSelect = By.CssSelector(
            "select[formcontrolname='paymentMethod']"
        );
        private readonly By _placeOrderButton = By.CssSelector("button[type='submit']");
        private readonly By _orderSummaryTotal = By.XPath(
            "//div[contains(@class,'card') and .//h5[contains(.,'Order Summary')]]//div[contains(@class,'fw-bold')]/span[2]"
        );
        private readonly By _validationError = By.XPath(
            "//div[contains(@class,'invalid-feedback') or contains(@class,'alert-danger')]"
        );
        private readonly By _successHeading = By.XPath(
            "//h3[contains(.,'Order Placed Successfully!')]"
        );
        private readonly By _orderConfirmationText = By.XPath("//p[contains(.,'Your order #')]");
        private readonly By _viewOrdersLink = By.XPath("//a[contains(.,'View Orders')]");

        public CheckoutPage(IWebDriver driver)
            : base(driver) { }

        public void Open()
        {
            Driver.Navigate().GoToUrl($"{GlobalConstants.BaseUrl}/checkout");
            WaitAndFindElement(_shippingAddressTextarea);
        }

        public decimal GetOrderSummaryTotal()
        {
            return ParsePrice(WaitAndFindElement(_orderSummaryTotal).Text);
        }

        // SEL-R4: Accept model object
        public void FillAndSubmitOrder(CheckoutData checkoutData)
        {
            ExtentReportHelper.LogInfo(
                $"Submitting checkout with payment '{checkoutData.PaymentMethod}'."
            );
            TypeText(_shippingAddressTextarea, checkoutData.ShippingAddress);
            if (!string.IsNullOrWhiteSpace(checkoutData.PaymentMethod))
            {
                SelectByValue(_paymentMethodSelect, checkoutData.PaymentMethod);
            }

            // Wait until cart has finished loading so Place Order button is enabled
            Wait.Until(d => d.FindElement(_placeOrderButton).Enabled);
            ClickElement(_placeOrderButton);
        }

        public int WaitForOrderConfirmationAndGetId()
        {
            WaitAndFindElement(_successHeading);
            string text = WaitAndFindElement(_orderConfirmationText).Text.Trim();
            string digits = new string(text.Where(char.IsDigit).ToArray());
            return int.Parse(digits);
        }

        public string GetValidationErrorMessage()
        {
            return WaitAndFindElement(_validationError).Text.Trim();
        }

        public void ClickViewOrders()
        {
            ClickElement(_viewOrdersLink);
            WaitForUrlContains("/orders");
        }
    }
}
