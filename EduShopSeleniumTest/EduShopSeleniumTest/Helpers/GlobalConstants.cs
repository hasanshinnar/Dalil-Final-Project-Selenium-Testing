namespace EduShopSeleniumTest.Helpers
{
    public static class GlobalConstants
    {
        public const string BaseUrl = "http://localhost:4200";
        public const string ApiBaseUrl = "http://localhost:5000/api";
        public const string DbConnectionString =
            "Host=localhost;Port=5433;Database=ecommerce_db;Username=postgres;Password=postgres123";
        public const int DefaultTimeoutSeconds = 10;

        public const string AdminEmail = "admin@test.com";
        public const string AdminPassword = "Admin123!";

        public const string Sel01CustomerEmail = "sel01.customer@edushop.test";
        public const string Sel01CustomerPassword = "Test@1234";
        public const string DefaultCustomerPassword = "Test@1234";

        public const string DefaultCategory = "Electronics";
        public const string Sel04Category = "Books";
        public const string DefaultShippingAddress = "123 University Ave, Amman 11942";
        public const string DefaultPaymentMethod = "Card";

        public static string ExcelPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "EduShopTestData.xlsx");

        public static string ReportsFolder =>
            Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "..",
                    "..",
                    "reports"
                )
            );

        public static string ReportPath => Path.Combine(ReportsFolder, "ExtentReport.html");
        public static string ScreenshotsFolder => Path.Combine(ReportsFolder, "Screenshots");
    }
}
