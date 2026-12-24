using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class AdminTests : BaseTest
    {
        [TestMethod]
        public void SEL11_AdminCreateProductCustomerFindsIt()
        {
            var adminAssistant = new AdminAssistant(Driver);
            var accountAssistant = new AccountAssistant(Driver);
            var homePage = new HomePage(Driver);
            var productListPage = new ProductListPage(Driver);

            var product = ProductData.CreateUnique(
                GlobalConstants.DefaultCategory,
                price: 149.99m,
                stock: 12
            );

            adminAssistant.LoginAsAdmin();
            adminAssistant.CreateProduct(product);

            accountAssistant.LogoutIfLoggedIn();
            accountAssistant.RegisterUniqueCustomer();

            homePage.Open();
            homePage.Search(product.Name);

            Assert.IsTrue(
                productListPage.HasProduct(product.Name),
                $"Expected customer search to find newly created product '{product.Name}'."
            );
            Assert.AreEqual(
                product.Price,
                productListPage.GetProductPrice(product.Name),
                "Expected displayed price to match price set by admin."
            );
        }

        [TestMethod]
        public void SEL12_AdminUpdateOrderStatusCustomerSeesIt()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var shoppingAssistant = new ShoppingAssistant(Driver);
            var adminAssistant = new AdminAssistant(Driver);
            var ordersPage = new OrdersPage(Driver);

            var customer = accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"StatusProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Order status test product",
                    60.00m,
                    10,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            var checkoutInfo = new CheckoutData
            {
                ShippingAddress = GlobalConstants.DefaultShippingAddress,
                PaymentMethod = GlobalConstants.DefaultPaymentMethod,
            };

            int orderId = shoppingAssistant.PlaceOrderForProduct(created.Name, checkoutInfo);
            ExtentReportHelper.LogInfo($"Customer '{customer.Email}' placed Order #{orderId}.");

            adminAssistant.LoginAsAdmin();
            adminAssistant.UpdateOrderStatus(orderId, "Shipped");

            accountAssistant.LogoutIfLoggedIn();
            accountAssistant.Login(customer.Email, customer.Password);

            ordersPage.Open();
            Assert.IsTrue(
                ordersPage.HasOrder(orderId),
                $"Expected Order #{orderId} on customer Orders page."
            );
            Assert.AreEqual(
                "Shipped",
                ordersPage.GetOrderStatus(orderId),
                $"Expected Order #{orderId} status to be updated to 'Shipped'."
            );
        }
    }
}
