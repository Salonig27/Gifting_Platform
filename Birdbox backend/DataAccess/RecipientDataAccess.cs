using Birdbox.DataAccess.Interfaces;
using Birdbox.Models;
using Microsoft.Data.SqlClient;

namespace Birdbox.DataAccess
{
    public class RecipientDataAccess : IRecipientDataAccess
    {
        private readonly string _connectionString;

        public RecipientDataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BirdboxConnection") ?? throw new InvalidOperationException( "BirdboxConnection connection string is not configured.");
        }

        public async Task<int> CreateAsync(RecipientDetail recipient)
        {
            const string query = @"INSERT INTO RecipientDetails
                                (
                                    Email,
                                    Name,
                                    Company
                                )
                                OUTPUT INSERTED.Id VALUES
                                (
                                    @Email,
                                    @Name,
                                    @Company
                                )";

            await using var connection = new SqlConnection(_connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", recipient.Email);

            command.Parameters.AddWithValue("@Name", recipient.Name);

            command.Parameters.AddWithValue("@Company", recipient.Company);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            const string query = @"SELECT COUNT(1) FROM RecipientDetails WHERE Id = @Id";

            await using var connection = new SqlConnection(_connectionString);

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result) > 0;
        }
    }
}