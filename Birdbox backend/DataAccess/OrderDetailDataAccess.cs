using Birdbox.DataAccess.Interfaces;
using Birdbox.Models;
using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess
{
    public class OrderDetailDataAccess : IOrderDetailDataAccess
    {
        private readonly string _connectionString;

        public OrderDetailDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BirdboxConnection") ?? throw new InvalidOperationException("BirdboxConnection connection string is not configured.");
        }

        public async Task<int> CreateAsync(OrderDetail orderDetail)
        {
            const string query = @"INSERT INTO OrderDetails
                                (
                                    ProductId,
                                    ProductOptionSelectedId,
                                    RecipientId
                                )
                                OUTPUT INSERTED.Id VALUES
                                (
                                    @ProductId,
                                    @ProductOptionSelectedId,
                                    @RecipientId
                                )";

            await using var connection = new SqlConnection(_connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", orderDetail.ProductId);

            command.Parameters.AddWithValue("@ProductOptionSelectedId", orderDetail.ProductOptionSelectedId);

            command.Parameters.AddWithValue("@RecipientId", orderDetail.RecipientId);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
    }
}