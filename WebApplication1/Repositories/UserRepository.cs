using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using WebApplication1.Models;

namespace WebApplication1.Repositories;

public interface IUserRepository
{
    Task<List<User>> GetUsers(int skip = 0, int limit = 10);
    Task<User?> GetUserById(int id);
    Task<int> GetUserCount();
    Task<bool> UsernameExists(string username, int? excludeId = null);
    Task<int> CreateUser(User user);
    Task UpdateUser(User user);
    Task DeleteUser(int id);
}

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("DefaultConnection");
    }

    public async Task<List<User>> GetUsers(int skip = 0, int limit = 10)
    {
        var users = new List<User>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("SELECT Id, Username, Email, Phone, Password, Key, CreatedAt, UpdatedAt FROM Users ORDER BY Id OFFSET @skip ROWS FETCH NEXT @limit ROWS ONLY", connection);
            command.Parameters.AddWithValue("@skip", skip);
            command.Parameters.AddWithValue("@limit", limit);
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    users.Add(new User
                    {
                        Id = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        EncryptedEmail = (byte[])reader.GetValue(2),
                        EncryptedPhone = (byte[])reader.GetValue(3),
                        EncryptedPassword = (byte[])reader.GetValue(4),
                        Key = reader.GetInt32(5),
                        CreatedAt = reader.GetDateTime(6),
                        UpdatedAt = reader.GetDateTime(7)
                    });
                }
            }
        }
        return users;
    }

    public async Task<int> GetUserCount()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("SELECT COUNT(*) FROM Users", connection);
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }

    public async Task<bool> UsernameExists(string username, int? excludeId = null)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var query = "SELECT COUNT(*) FROM Users WHERE Username = @username";
            if (excludeId.HasValue)
                query += " AND Id != @excludeId";
            var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            if (excludeId.HasValue)
                command.Parameters.AddWithValue("@excludeId", excludeId.Value);
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
    }

    public async Task<User?> GetUserById(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("SELECT Id, Username, Email, Phone, Password, Key, CreatedAt, UpdatedAt FROM Users WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        Id = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        EncryptedEmail = (byte[])reader.GetValue(2),
                        EncryptedPhone = (byte[])reader.GetValue(3),
                        EncryptedPassword = (byte[])reader.GetValue(4),
                        Key = reader.GetInt32(5),
                        CreatedAt = reader.GetDateTime(6),
                        UpdatedAt = reader.GetDateTime(7)
                    };
                }
            }
        }
        return null;
    }

    public async Task<int> CreateUser(User user)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("INSERT INTO Users (Username, Email, Phone, Password, Key, CreatedAt, UpdatedAt) OUTPUT INSERTED.Id VALUES (@username, @email, @phone, @password, @key, @createdAt, @updatedAt)", connection);
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@email", user.EncryptedEmail);
            command.Parameters.AddWithValue("@phone", user.EncryptedPhone);
            command.Parameters.AddWithValue("@password", user.EncryptedPassword);
            command.Parameters.AddWithValue("@key", user.Key);
            command.Parameters.AddWithValue("@createdAt", user.CreatedAt);
            command.Parameters.AddWithValue("@updatedAt", user.UpdatedAt);
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }

    public async Task UpdateUser(User user)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("UPDATE Users SET Username = @username, Email = @email, Phone = @phone, Password = @password, UpdatedAt = @updatedAt WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", user.Id);
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@email", user.EncryptedEmail);
            command.Parameters.AddWithValue("@phone", user.EncryptedPhone);
            command.Parameters.AddWithValue("@password", user.EncryptedPassword);
            command.Parameters.AddWithValue("@updatedAt", user.UpdatedAt);
            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task DeleteUser(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            var command = new SqlCommand("DELETE FROM Users WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            await command.ExecuteNonQueryAsync();
        }
    }
}