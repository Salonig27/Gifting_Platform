using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess.Seed
{
    /// <summary>
    /// Ensures Products.ImagePath can store base64 data URLs (NVARCHAR(MAX)).
    /// Runs automatically on startup so manual SQL scripts are not required.
    /// </summary>
    public class ImagePathSchemaUpdater
    {
        private readonly IConfiguration _configuration;

        public ImagePathSchemaUpdater(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task ApplyAsync()
        {
            var connectionString = _configuration.GetConnectionString("BirdboxConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return;
            }

            const string sql = """
                IF COL_LENGTH('Products', 'ImagePath') IS NOT NULL
                BEGIN
                    DECLARE @maxLen INT = (
                        SELECT max_length
                        FROM sys.columns
                        WHERE object_id = OBJECT_ID(N'Products')
                          AND name = N'ImagePath'
                    );
                    IF @maxLen <> -1
                        ALTER TABLE Products ALTER COLUMN ImagePath NVARCHAR(MAX) NULL;
                END

                IF COL_LENGTH('ProductOptions', 'ImagePath') IS NOT NULL
                BEGIN
                    DECLARE @optMaxLen INT = (
                        SELECT max_length
                        FROM sys.columns
                        WHERE object_id = OBJECT_ID(N'ProductOptions')
                          AND name = N'ImagePath'
                    );
                    IF @optMaxLen <> -1
                        ALTER TABLE ProductOptions ALTER COLUMN ImagePath NVARCHAR(MAX) NULL;
                END
                """;

            await using var connection = new SqlConnection(connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}
