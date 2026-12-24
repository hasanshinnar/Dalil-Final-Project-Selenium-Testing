namespace EduShopSeleniumTest.Data
{
    public class UserRegistrationData
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;

        public static UserRegistrationData CreateUnique(string password)
        {
            string uniqueSuffix =
                $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
            return new UserRegistrationData
            {
                FirstName = "Test",
                LastName = "Customer",
                Email = $"test_{uniqueSuffix}@mail.com",
                Password = password,
                ConfirmPassword = password,
            };
        }
    }
}
