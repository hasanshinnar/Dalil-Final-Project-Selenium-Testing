using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Data;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class ReviewTests : BaseTest
    {
        [TestMethod]
        public void SEL10_SubmitAndValidateReview()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var detailsPage = new ProductDetailsPage(Driver);

            accountAssistant.RegisterUniqueCustomer();

            int categoryId = DatabaseHelper.GetCategoryIdByName(GlobalConstants.DefaultCategory);
            string uniqueName =
                $"RevProd_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            var created = ApiHelper
                .CreateProductAsAdminAsync(
                    uniqueName,
                    "Review test product",
                    40.00m,
                    10,
                    categoryId
                )
                .GetAwaiter()
                .GetResult();

            try
            {
                detailsPage.Open(created.Id);

                string uniqueComment =
                    $"Great quality product tested at {DateTime.Now:yyyyMMddHHmmss}.";
                detailsPage.SubmitReview(new ReviewData { Rating = 5, Comment = uniqueComment });

                Assert.IsTrue(
                    detailsPage.IsSuccessAlertDisplayed(),
                    "Expected review confirmation alert."
                );
                detailsPage.WaitForReviewComment(uniqueComment);
                int countAfterValid = detailsPage.GetReviewCount();
                Assert.AreEqual(
                    1,
                    countAfterValid,
                    "Expected 1 review after submitting valid review."
                );

                // Wait for the valid-review toast to auto-dismiss before testing empty submission
                detailsPage.WaitForSuccessAlertToDisappear();

                // Negative: submit review with empty comment and verify it is rejected
                detailsPage.SubmitReview(new ReviewData { Rating = 4, Comment = string.Empty });

                Assert.IsFalse(
                    detailsPage.IsSuccessAlertDisplayed(timeoutSeconds: 2),
                    "Expected empty review submission to be rejected without confirmation."
                );
                Assert.AreEqual(
                    countAfterValid,
                    detailsPage.GetReviewCount(),
                    "Expected review count to remain unchanged after empty review submission."
                );
            }
            finally
            {
                ApiHelper.DeleteProductAsAdminAsync(created.Id).GetAwaiter().GetResult();
            }
        }
    }
}
