using Birdbox.DataAccess.Interfaces;
using Birdbox.Models;
using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess
{
    public class ProductDataAccess : IProductDataAccess
    {
        private readonly IConfiguration _configuration;

        public ProductDataAccess(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private static void AddNVarCharMaxParameter(SqlCommand command, string name, string? value)
        {
            var parameter = command.Parameters.Add(name, System.Data.SqlDbType.NVarChar, -1);
            parameter.Value = string.IsNullOrEmpty(value) ? DBNull.Value : value;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var connectionString = _configuration.GetConnectionString("BirdboxConnection");

            const string query = @"
                SELECT
                    Id,
                    Name,
                    Description,
                    CategoryId,
                    ProcessingTime,
                    Price,
                    Status,
                    CreatedDate,
                    CreatedBy,
                    ModifiedDate,
                    ModifiedBy,
                    ImagePath,
                    Deleted
                FROM Products
                WHERE Id = @Id
                  AND Deleted = 0;
            ";

            await using var connection = new SqlConnection(connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),

                Name = reader.GetString(reader.GetOrdinal("Name")),

                Description = reader.GetString(reader.GetOrdinal("Description")),

                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),

                ProcessingTime = reader.GetInt32(reader.GetOrdinal("ProcessingTime")),

                Price = reader.GetDecimal(reader.GetOrdinal("Price")),

                Status = reader.GetString(reader.GetOrdinal("Status")),

                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),

                CreatedBy = reader["CreatedBy"] == DBNull.Value
                    ? null : reader["CreatedBy"].ToString(),

                ModifiedDate = reader["ModifiedDate"] == DBNull.Value
                    ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),

                ModifiedBy = reader["ModifiedBy"] == DBNull.Value
                    ? null : reader["ModifiedBy"].ToString(),

                ImagePath = reader["ImagePath"] == DBNull.Value
                    ? null : reader["ImagePath"].ToString(),

                Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted"))

            };
        }

        public async Task<IEnumerable<Product>> GetAllAsync(string? search)
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_configuration.GetConnectionString("BirdboxConnection"));

            await connection.OpenAsync();

            var query = @"SELECT
                        Id,
                        Name,
                        Description,
                        CategoryId,
                        ProcessingTime,
                        Price,
                        Status,
                        CreatedDate,
                        CreatedBy,
                        ModifiedDate,
                        ModifiedBy,
                        ImagePath,
                        Deleted
                        FROM Products WHERE Deleted = 0";

            if (!string.IsNullOrWhiteSpace(search))
            {
                query += @"AND (Name LIKE @Search OR Description LIKE @Search)";
            }

            

            using var command = new SqlCommand(query, connection);

            if (!string.IsNullOrWhiteSpace(search))
            {
                command.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
            }

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var product = new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    ProcessingTime = reader.GetInt32(reader.GetOrdinal("ProcessingTime")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy"))
                        ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy"))
                        ? null : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                    ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath"))
                        ? null : reader.GetString(reader.GetOrdinal("ImagePath")),
                    Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted"))
                };
                products.Add(product);
            }
            return products;
        }

        public async Task<int> CreateAsync(Product product)
        {
            var connectionString = _configuration.GetConnectionString("BirdboxConnection");

            const string query = @" INSERT INTO Products
                                    (
                                        Name,
                                        Description,
                                        CategoryId,
                                        ProcessingTime,
                                        Price,
                                        Status,
                                        CreatedDate,
                                        CreatedBy,
                                        ImagePath,
                                        Deleted
                                    )
                                    OUTPUT INSERTED.Id VALUES
                                    (
                                        @Name,
                                        @Description,
                                        @CategoryId,
                                        @ProcessingTime,
                                        @Price,
                                        @Status,
                                        @CreatedDate,
                                        @CreatedBy,
                                        @ImagePath,
                                        @Deleted
                                    )";

            await using var connection = new SqlConnection(connectionString);
            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Description", (object?)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@ProcessingTime", (object?)product.ProcessingTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Status", product.Status);
            command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);
            command.Parameters.AddWithValue("@CreatedBy", (object?)product.CreatedBy ?? DBNull.Value);
            AddNVarCharMaxParameter(command, "@ImagePath", product.ImagePath);
            command.Parameters.AddWithValue("@Deleted", product.Deleted);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var connectionString = _configuration.GetConnectionString("BirdboxConnection");

            const string query = @" UPDATE Products SET
                                    Name = @Name,
                                    Description = @Description,
                                    CategoryId = @CategoryId,
                                    ProcessingTime = @ProcessingTime,
                                    Price = @Price,
                                    Status = @Status,
                                    ModifiedDate = @ModifiedDate,
                                    ModifiedBy = @ModifiedBy,
                                    ImagePath = @ImagePath
                                    WHERE Id = @Id AND Deleted = 0";

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", product.Id);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Description", (object?)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@ProcessingTime", (object?)product.ProcessingTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Status", product.Status);
            command.Parameters.AddWithValue("@ModifiedDate", product.ModifiedDate);
            command.Parameters.AddWithValue("@ModifiedBy", (object?)product.ModifiedBy ?? DBNull.Value);
            AddNVarCharMaxParameter(command, "@ImagePath", product.ImagePath);

            await connection.OpenAsync();

            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var connectionString = _configuration.GetConnectionString("BirdboxConnection");

            const string query = @" UPDATE Products
                                SET
                                Deleted = 1,
                                ModifiedDate = @ModifiedDate,
                                ModifiedBy = @ModifiedBy
                                WHERE Id = @Id AND Deleted = 0";

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@ModifiedDate", DateTime.UtcNow);
            command.Parameters.AddWithValue("@ModifiedBy", "System");

            await connection.OpenAsync();

            var rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<ProductOptionGroup>> GetOptionGroupsByProductIdAsync(int productId)
        {
            var _connectionString = _configuration.GetConnectionString("BirdboxConnection");

            var optionGroups = new List<ProductOptionGroup>();

            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            const string query = @" SELECT
                                    Id,
                                    ProductId,
                                    Name,
                                    CreatedDate,
                                    CreatedBy,
                                    ModifiedDate,
                                    ModifiedBy,
                                    Deleted
                                FROM ProductOptionGroups WHERE ProductId = @ProductId AND Deleted = 0 ORDER BY Id;";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", productId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                optionGroups.Add(new ProductOptionGroup
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                    Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted"))
                });
            }

            return optionGroups;
        }

        public async Task<int> CreateOptionGroupAsync(ProductOptionGroup optionGroup)
        {
            var _connectionString = _configuration.GetConnectionString("BirdboxConnection");

            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            const string query = @"INSERT INTO ProductOptionGroups
                                (
                                    ProductId,
                                    Name,
                                    CreatedDate,
                                    CreatedBy,
                                    Deleted
                                )
                                OUTPUT INSERTED.Id VALUES
                                (
                                    @ProductId,
                                    @Name,
                                    @CreatedDate,
                                    @CreatedBy,
                                    @Deleted
                                );";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", optionGroup.ProductId);
            command.Parameters.AddWithValue("@Name", optionGroup.Name);
            command.Parameters.AddWithValue("@CreatedDate", optionGroup.CreatedDate);
            command.Parameters.AddWithValue("@CreatedBy", (object?)optionGroup.CreatedBy ?? DBNull.Value);
            command.Parameters.AddWithValue("@Deleted", optionGroup.Deleted);

            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }

        public async Task<int> CreateOptionAsync(ProductOption option)
        {
            var _connectionString = _configuration.GetConnectionString("BirdboxConnection");

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            const string query = @" INSERT INTO ProductOptions
                                (
                                    ProductOptionGroupId,
                                    Value,
                                    CreatedDate,
                                    CreatedBy,
                                    ImagePath,
                                    Deleted
                                )
                                OUTPUT INSERTED.Id VALUES
                                (
                                    @ProductOptionGroupId,
                                    @Value,
                                    @CreatedDate,
                                    @CreatedBy,
                                    @ImagePath,
                                    @Deleted
                                );";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductOptionGroupId", option.ProductOptionGroupId);

            command.Parameters.AddWithValue("@Value", option.Value);

            command.Parameters.AddWithValue("@CreatedDate", option.CreatedDate);

            command.Parameters.AddWithValue("@CreatedBy", (object?)option.CreatedBy ?? DBNull.Value);

            AddNVarCharMaxParameter(command, "@ImagePath", option.ImagePath);

            command.Parameters.AddWithValue("@Deleted", option.Deleted);

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<IEnumerable<ProductOption>> GetOptionsByGroupIdAsync(int groupId)
        {
            var _connectionString = _configuration.GetConnectionString("BirdboxConnection");

            var options = new List<ProductOption>();

            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            const string query = @" SELECT
                                    Id,
                                    ProductOptionGroupId,
                                    Value,
                                    CreatedDate,
                                    CreatedBy,
                                    ModifiedDate,
                                    ModifiedBy,
                                    ImagePath,
                                    Deleted
                                    FROM ProductOptions WHERE ProductOptionGroupId = @ProductOptionGroupId 
                                    AND Deleted = 0 ORDER BY Id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductOptionGroupId", groupId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                options.Add(new ProductOption
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    ProductOptionGroupId = reader.GetInt32(reader.GetOrdinal("ProductOptionGroupId")),
                    Value = reader.GetString(reader.GetOrdinal("Value")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    CreatedBy = reader["CreatedBy"] as string,
                    ModifiedDate = reader["ModifiedDate"] == DBNull.Value ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    ModifiedBy = reader["ModifiedBy"] as string,
                    ImagePath = reader["ImagePath"] as string,
                    Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted"))
                });
            }

            return options;
        }

        public async Task<ProductOption?> GetOptionByIdAsync(int optionId)
        {
            var _connectionString = _configuration.GetConnectionString("BirdboxConnection");

            using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            const string query = @" SELECT
                                    Id,
                                    ProductOptionGroupId,
                                    Value,
                                    CreatedDate,
                                    CreatedBy,
                                    ModifiedDate,
                                    ModifiedBy,
                                    ImagePath,
                                    Deleted
                                FROM ProductOptions WHERE Id = @Id AND Deleted = 0";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", optionId);

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new ProductOption
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                ProductOptionGroupId = reader.GetInt32(reader.GetOrdinal("ProductOptionGroupId")),
                Value = reader.GetString(reader.GetOrdinal("Value")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                CreatedBy = reader["CreatedBy"] as string,
                ModifiedDate = reader["ModifiedDate"] == DBNull.Value ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                ModifiedBy = reader["ModifiedBy"] as string,
                ImagePath = reader["ImagePath"] as string,
                Deleted = reader.GetBoolean(reader.GetOrdinal("Deleted"))
            };
        }


    }
}