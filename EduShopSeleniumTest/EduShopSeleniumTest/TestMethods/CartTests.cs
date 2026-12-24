using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class CartTests : BaseTest
    {
        public static IEnumerable<object[]> GetSel06Data()
        {
            return ExcelHelper.ReadSheet(GlobalConstants.ExcelPath, "SEL-06");
        }

        [TestMethod]
        public void SEL05_AddProductToCart()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var shoppingAssistant = new ShoppingAssistant(Driver);
            var navBar = new NavBar(Driver);
            var cartPage = new CartPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"CartItem_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(uniqueName, "Cart test product", 49.50m, 10, categoryId)
                .GetAwaiter()
                .GetResult();

            try
            {
                shoppingAssistant.AddProductToCartFromHome(created.Name);
                Assert.AreEqual(
                    1,
                    navBar.GetCartCount(),
                    "Expected navbar cart badge count to be 1."
                );

                cartPage.Open();
                Assert.IsTrue(
                    cartPage.HasItem(created.Name),
                    $"Expected '{created.Name}' in cart."
                );
                Assert.AreEqual(
                    created.Price,
                    cartPage.GetLineSubtotal(created.Name),
                    "Expected line subtotal to match unit price."
                );
                Assert.AreEqual(
                    created.Price,
                    cartPage.GetOrderSummaryTotal(),
                    "Expected order summary total to match line subtotal."
                );
            }
            finally
            {
                ApiHelper.DeleteProductAsAdminAsync(created.Id).GetAwaiter().GetResult();
            }
        }

        [TestMethod]
        [DynamicData(nameof(GetSel06Data))]
        public void SEL06_ChangeQuantityDataDriven(string quantityStr, string expectedBehavior)
        {
            int targetQuantity = int.Parse(quantityStr);
            const int productStock = 4;
            const decimal unitPrice = 50.00m;

            var accountAssistant = new AccountAssistant(Driver);
            var shoppingAssistant = new ShoppingAssistant(Driver);
            var cartPage = new CartPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"QtyProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Quantity test product",
                    unitPrice,
                    productStock,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            try
            {
                shoppingAssistant.AddProductToCartFromHome(created.Name);
                cartPage.Open();

                if (expectedBehavior.Equals("Valid", StringComparison.OrdinalIgnoreCase))
                {
                    cartPage.SetQuantityByButtons(created.Name, targetQuantity);
                    int actualQty = cartPage.GetQuantity(created.Name);
                    decimal actualSubtotal = cartPage.GetLineSubtotal(created.Name);
                    decimal expectedSubtotal = unitPrice * targetQuantity;

                    ExtentReportHelper.LogInfo(
                        $"Updated qty to {actualQty}; subtotal=${actualSubtotal:0.00}."
                    );
                    Assert.AreEqual(
                        targetQuantity,
                        actualQty,
                        $"Expected cart quantity {targetQuantity}."
                    );
                    Assert.AreEqual(
                        expectedSubtotal,
                        actualSubtotal,
                        $"Expected subtotal ${expectedSubtotal:0.00}."
                    );
                }
                else if (targetQuantity <= 0)
                {
                    bool decDisabled = cartPage.IsDecreaseDisabled(created.Name);
                    int actualQty = cartPage.GetQuantity(created.Name);
                    ExtentReportHelper.LogInfo(
                        $"For target qty {targetQuantity}: decrease button disabled={decDisabled}, qty={actualQty}."
                    );
                    Assert.IsTrue(
                        decDisabled,
                        $"Expected decrease button to be disabled so quantity cannot drop to {targetQuantity}."
                    );
                    Assert.AreEqual(1, actualQty, "Expected quantity to remain at 1.");
                }
                else
                {
                    cartPage.SetQuantityByButtons(created.Name, targetQuantity);
                    int actualQty = cartPage.GetQuantity(created.Name);
                    ExtentReportHelper.LogInfo(
                        $"Attempted above-stock qty {targetQuantity} (stock={productStock}); actual qty in cart={actualQty}."
                    );

                    if (actualQty > productStock)
                    {
                        FailureDetails =
                            $"Failed: see BUG-01 - Cart page allowed increasing quantity to {actualQty} above available stock ({productStock}).";
                    }

                    Assert.IsLessThanOrEqualTo(
                        productStock,
                        actualQty,
                        $"Failed: see BUG-01 - Expected cart to reject quantity {targetQuantity} above stock ({productStock}), but cart updated to {actualQty}."
                    );
                }
            }
            finally
            {
                ApiHelper.DeleteProductAsAdminAsync(created.Id).GetAwaiter().GetResult();
            }
        }
    }
}
