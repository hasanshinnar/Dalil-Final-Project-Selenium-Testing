using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class CheckoutTests : BaseTest
    {
        public static IEnumerable<object[]> GetSel09Data()
        {
            return ExcelHelper.ReadSheet(GlobalConstants.ExcelPath, "SEL-09");
        }

        [TestMethod]
        public void SEL08_PlaceOrderEndToEnd()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var shoppingAssistant = new ShoppingAssistant(Driver);
            var cartPage = new CartPage(Driver);
            var checkoutPage = new CheckoutPage(Driver);
            var ordersPage = new OrdersPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"OrderProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Checkout test product",
                    75.00m,
                    10,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            var (_, unitPrice) = shoppingAssistant.AddProductToCartFromHome(created.Name);
            cartPage.Open();
            cartPage.ProceedToCheckout();

            var checkoutInfo = new CheckoutData
            {
                ShippingAddress = GlobalConstants.DefaultShippingAddress,
                PaymentMethod = GlobalConstants.DefaultPaymentMethod,
            };

            checkoutPage.FillAndSubmitOrder(checkoutInfo);
            int orderId = checkoutPage.WaitForOrderConfirmationAndGetId();
            ExtentReportHelper.LogInfo($"Order #{orderId} placed successfully.");

            checkoutPage.ClickViewOrders();
            ordersPage.WaitForOrdersLoaded();

            Assert.IsTrue(ordersPage.HasOrder(orderId), $"Expected Order #{orderId} in My Orders.");
            Assert.AreEqual(
                unitPrice,
                ordersPage.GetOrderTotal(orderId),
                "Expected order total in My Orders to match product price."
            );
            Assert.AreEqual(
                "Pending",
                ordersPage.GetOrderStatus(orderId),
                "Expected initial order status to be 'Pending'."
            );
        }

        [TestMethod]
        [DynamicData(nameof(GetSel09Data))]
        public void SEL09_CheckoutValidationDataDriven(
            string shippingAddress,
            string paymentMethod,
            string expectedError
        )
        {
            var accountAssistant = new AccountAssistant(Driver);
            var shoppingAssistant = new ShoppingAssistant(Driver);
            var cartPage = new CartPage(Driver);
            var checkoutPage = new CheckoutPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"ValProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Validation test product",
                    20.00m,
                    10,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            try
            {
                shoppingAssistant.AddProductToCartFromHome(created.Name);
                cartPage.Open();
                cartPage.ProceedToCheckout();

                var checkoutInfo = new CheckoutData
                {
                    ShippingAddress = shippingAddress,
                    PaymentMethod = paymentMethod,
                };

                checkoutPage.FillAndSubmitOrder(checkoutInfo);
                string actualError = checkoutPage.GetValidationErrorMessage();
                ExtentReportHelper.LogInfo($"Checkout validation displayed: '{actualError}'");

                Assert.IsTrue(
                    actualError.Contains(expectedError, StringComparison.OrdinalIgnoreCase),
                    $"Expected validation message containing '{expectedError}', but got '{actualError}'."
                );
            }
            finally
            {
                ApiHelper.DeleteProductAsAdminAsync(created.Id).GetAwaiter().GetResult();
            }
        }
    }
}
