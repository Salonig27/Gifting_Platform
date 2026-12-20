using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess.Seed
{
    public class SeedDataSeeder
    {
        private readonly string _connectionString;

        public SeedDataSeeder(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BirdboxConnection") ?? throw new InvalidOperationException("BirdboxConnection connection string is not configured.");
        }

        public async Task SeedAsync()
        {
            const string query = @"IF NOT EXISTS
                                ( SELECT 1 FROM SeedData WHERE Name = @Name AND Type = @Type )
                                BEGIN
                                    INSERT INTO SeedData
                                    (
                                        Name,
                                        Type,
                                        CreatedDate,
                                        CreatedBy,
                                        ModifiedDate,
                                        ModifiedBy
                                    )
                                    VALUES
                                    (
                                        @Name,
                                        @Type,
                                        @CreatedDate,
                                        @CreatedBy,
                                        NULL,
                                        NULL
                                    )
                                END";

            var seedData = new[]
            {
                new
                {
                    Name = "Travel",
                    Type = "Category"
                },
                new
                {
                    Name = "E-gifts",
                    Type = "Category"
                },
                new
                {
                    Name = "Beauty",
                    Type = "Category"
                }
            };

            await using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            foreach (var item in seedData)
            {
                await using var command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Name", item.Name);

                command.Parameters.AddWithValue("@Type", item.Type);

                command.Parameters.AddWithValue("@CreatedDate", DateTime.UtcNow);

                command.Parameters.AddWithValue("@CreatedBy", "System");

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}