using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class WishlistTests : BaseTest
    {
        [TestMethod]
        public void SEL07_AddProductToWishlist()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var homePage = new HomePage(Driver);
            var productListPage = new ProductListPage(Driver);
            var wishlistPage = new WishlistPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"WishProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Wishlist test product",
                    35.00m,
                    10,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            try
            {
                homePage.Open();
                homePage.Search(created.Name);
                productListPage.AddToWishlist(created.Name);
                string toast = homePage.GetSuccessMessage();
                ExtentReportHelper.LogInfo($"Wishlist alert: '{toast}'");

                wishlistPage.Open();
                Assert.IsTrue(
                    wishlistPage.ContainsProduct(created.Name),
                    $"Expected '{created.Name}' to appear on the Wishlist page."
                );
            }
            finally
            {
                ApiHelper.DeleteProductAsAdminAsync(created.Id).GetAwaiter().GetResult();
            }
        }
    }
}
