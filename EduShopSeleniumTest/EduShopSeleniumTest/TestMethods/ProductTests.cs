using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class ProductTests : BaseTest
    {
        public static IEnumerable<object[]> GetSel03Data()
        {
            return ExcelHelper.ReadSheet(GlobalConstants.ExcelPath, "SEL-03");
        }

        [TestMethod]
        [DynamicData(nameof(GetSel03Data))]
        public void SEL03_SearchByKeyword(string keyword, string expectResultsStr)
        {
            bool expectResults = bool.Parse(expectResultsStr);
            var homePage = new HomePage(Driver);
            var productListPage = new ProductListPage(Driver);

            homePage.Open();
            homePage.Search(keyword);

            string foundText = homePage.GetProductsFoundText();
            int cardCount = productListPage.GetProductCount();
            ExtentReportHelper.LogInfo(
                $"Search '{keyword}' -> '{foundText}' ({cardCount} cards shown)."
            );

            if (expectResults)
            {
                Assert.IsGreaterThan(
                    0,
                    cardCount,
                    $"Expected at least 1 product for keyword '{keyword}'."
                );
                var titles = productListPage.GetProductTitles();
                Assert.IsTrue(
                    titles.Any(t => t.Contains(keyword, StringComparison.OrdinalIgnoreCase)),
                    $"Expected at least one product title to contain '{keyword}', got: {string.Join(", ", titles)}."
                );
            }
            else
            {
                Assert.AreEqual(
                    0,
                    cardCount,
                    $"Expected 0 product cards for '{keyword}', but found {cardCount}."
                );
                Assert.IsTrue(
                    foundText.StartsWith("0 ", StringComparison.OrdinalIgnoreCase),
                    $"Expected '0 products found' message, but got '{foundText}'."
                );
            }
        }

        [TestMethod]
        public void SEL04_FilterByCategory()
        {
            string category = GlobalConstants.Sel04Category;
            var homePage = new HomePage(Driver);
            var productListPage = new ProductListPage(Driver);

            homePage.Open();
            homePage.SelectCategory(category);

            var uiTitles = productListPage.GetProductTitles();
            var uiBadges = productListPage.GetProductCategoryBadges();
            var dbTitles = DatabaseHelper.GetActiveProductNamesByCategory(category);

            ExtentReportHelper.LogInfo(
                $"UI returned {uiTitles.Count} products; DB has {dbTitles.Count} active products in '{category}'."
            );

            Assert.IsNotEmpty(uiTitles, $"Expected products in category '{category}'.");
            Assert.IsTrue(
                uiBadges.All(b => b.Equals(category, StringComparison.OrdinalIgnoreCase)),
                $"Found product(s) from unexpected category: {string.Join(", ", uiBadges)}."
            );

            CollectionAssert.AreEquivalent(
                dbTitles,
                uiTitles,
                $"UI products for '{category}' did not match database records."
            );
        }
    }
}
