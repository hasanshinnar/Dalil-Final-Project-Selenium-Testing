using Npgsql;

namespace EduShopSeleniumTest.Helpers
{
    public static class DatabaseHelper
    {
        public static List<string> GetActiveProductNamesByCategory(string categoryName)
        {
            var names = new List<string>();
            using var conn = new NpgsqlConnection(GlobalConstants.DbConnectionString);
            conn.Open();

            const string sql =
                @"
                SELECT p.""Name""
                FROM ""Products"" p
                INNER JOIN ""Categories"" c ON p.""CategoryId"" = c.""Id""
                WHERE c.""Name"" = @categoryName
                  AND p.""IsActive"" = true
                  AND c.""IsActive"" = true
                ORDER BY p.""Name"";";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("categoryName", categoryName);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                names.Add(reader.GetString(0));
            }

            return names;
        }

        public static int GetCategoryIdByName(string categoryName)
        {
            using var conn = new NpgsqlConnection(GlobalConstants.DbConnectionString);
            conn.Open();

            const string sql =
                @"
                SELECT ""Id""
                FROM ""Categories""
                WHERE ""Name"" = @categoryName AND ""IsActive"" = true
                LIMIT 1;";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("categoryName", categoryName);

            object? result = cmd.ExecuteScalar();
            return result is int id
                ? id
                : throw new InvalidOperationException(
                    $"Category '{categoryName}' not found in DB."
                );
        }
    }
}
