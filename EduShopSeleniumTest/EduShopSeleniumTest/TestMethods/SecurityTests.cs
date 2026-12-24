using EduShopSeleniumTest.AssistantMethods;
using EduShopSeleniumTest.Helpers;
using EduShopSeleniumTest.POM;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EduShopSeleniumTest.TestMethods
{
    [TestClass]
    public class SecurityTests : BaseTest
    {
        [TestMethod]
        public void SEL13_CustomerCannotAccessAdmin()
        {
            var accountAssistant = new AccountAssistant(Driver);
            var adminDashboard = new AdminDashboardPage(Driver);

            accountAssistant.RegisterUniqueCustomer();
            adminDashboard.Open();

            Assert.IsTrue(
                adminDashboard.WaitForUrlNotContains("/admin"),
                "Expected non-admin customer to be redirected away from /admin."
            );
            Assert.IsFalse(
                adminDashboard.IsDashboardDisplayed(timeoutSeconds: 2),
                "Expected Admin Dashboard not to be visible to a customer."
            );
        }
    }
}
