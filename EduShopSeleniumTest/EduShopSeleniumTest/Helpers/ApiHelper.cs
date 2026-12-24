using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EduShopSeleniumTest.Helpers
{
    public static class ApiHelper
    {
        private static readonly HttpClient Http = new();

        public static async Task EnsureCustomerRegisteredAsync(
            string firstName,
            string lastName,
            string email,
            string password
        )
        {
            var loginPayload = new { email, password };
            var loginResp = await PostJsonAsync(
                $"{GlobalConstants.ApiBaseUrl}/Auth/login",
                loginPayload
            );
            if (loginResp.IsSuccessStatusCode)
            {
                return;
            }

            var registerPayload = new
            {
                firstName,
                lastName,
                email,
                password,
                confirmPassword = password,
            };
            await PostJsonAsync($"{GlobalConstants.ApiBaseUrl}/Auth/register", registerPayload);
        }

        public static async Task<string> LoginAndGetTokenAsync(string email, string password)
        {
            var resp = await PostJsonAsync(
                $"{GlobalConstants.ApiBaseUrl}/Auth/login",
                new { email, password }
            );
            resp.EnsureSuccessStatusCode();
            string json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("accessToken").GetString()
                ?? throw new InvalidOperationException("Access token missing in login response.");
        }

        public static async Task<(
            int Id,
            string Name,
            decimal Price,
            int Stock
        )> CreateProductAsAdminAsync(
            string name,
            string description,
            decimal price,
            int stock,
            int categoryId,
            decimal discountPercentage = 0
        )
        {
            string token = await LoginAndGetTokenAsync(
                GlobalConstants.AdminEmail,
                GlobalConstants.AdminPassword
            );
            using var req = new HttpRequestMessage(
                HttpMethod.Post,
                $"{GlobalConstants.ApiBaseUrl}/Product"
            );
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Content = new StringContent(
                JsonSerializer.Serialize(
                    new
                    {
                        name,
                        description,
                        price,
                        stock,
                        imageUrl = "",
                        categoryId,
                        discountPercentage,
                    }
                ),
                Encoding.UTF8,
                "application/json"
            );

            var resp = await Http.SendAsync(req);
            resp.EnsureSuccessStatusCode();
            string json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            int id = doc.RootElement.GetProperty("id").GetInt32();
            return (id, name, price, stock);
        }

        public static async Task DeleteProductAsAdminAsync(int productId)
        {
            string token = await LoginAndGetTokenAsync(
                GlobalConstants.AdminEmail,
                GlobalConstants.AdminPassword
            );
            using var req = new HttpRequestMessage(
                HttpMethod.Delete,
                $"{GlobalConstants.ApiBaseUrl}/Product/{productId}"
            );
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            await Http.SendAsync(req);
        }

        private static Task<HttpResponseMessage> PostJsonAsync(string url, object payload)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );
            return Http.PostAsync(url, content);
        }
    }
}
