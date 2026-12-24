namespace EduShopSeleniumTest.Data
{
    public class ProductData
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal DiscountPercentage { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public static ProductData CreateUnique(
            string categoryName,
            decimal price = 99.99m,
            int stock = 10
        )
        {
            string uniqueSuffix =
                $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            return new ProductData
            {
                Name = $"EduTest Product {uniqueSuffix}",
                Price = price,
                Stock = stock,
                Description = $"Automated Selenium test product {uniqueSuffix}",
                CategoryName = categoryName,
                DiscountPercentage = 0,
                ImageUrl = string.Empty,
            };
        }
    }
}
