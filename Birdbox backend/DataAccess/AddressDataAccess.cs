using Birdbox.DataAccess.Interfaces;
using Birdbox.Models;
using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess
{
    public class AddressDataAccess : IAddressDataAccess
    {
        private readonly string _connectionString;

        public AddressDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BirdboxConnection") ?? throw new InvalidOperationException("BirdboxConnection connection string is not configured.");
        }

        public async Task<int> CreateAsync(AddressDetail address)
        {
            const string query = @" INSERT INTO AddressDetails
                                (
                                    RecipientId,
                                    AddressLine1,
                                    AddressLine2,
                                    Country,
                                    ZipCode,
                                    City,
                                    State
                                )
                                OUTPUT INSERTED.Id VALUES
                                (
                                    @RecipientId,
                                    @AddressLine1,
                                    @AddressLine2,
                                    @Country,
                                    @ZipCode,
                                    @City,
                                    @State
                                )";

            await using var connection = new SqlConnection(_connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RecipientId", address.RecipientId);

            command.Parameters.AddWithValue("@AddressLine1", address.AddressLine1);

            command.Parameters.AddWithValue("@AddressLine2", (object?)address.AddressLine2 ?? DBNull.Value);

            command.Parameters.AddWithValue("@Country", address.Country);

            command.Parameters.AddWithValue("@ZipCode", address.ZipCode);

            command.Parameters.AddWithValue("@City", address.City);

            command.Parameters.AddWithValue("@State", address.State);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
    }
}