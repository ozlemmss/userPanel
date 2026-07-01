using Microsoft.Data.SqlClient;
using Dapper;

namespace Repositories
{
    public class UserRepository
    {
        private readonly string _connectionString = "Server=localhost;Database=UserPanelDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public async Task<dynamic> GetUserByUsernameAsync(string username)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync("SELECT * FROM USERS WHERE USERS_name = @Username", new { Username = username });
        }

        public async Task<int> CheckUsernameExistsAsync(string username)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM USERS WHERE USERS_name = @Username", new { Username = username });
        }

        public async Task AddUserAsync(string username, string passwordHash, string token)
        {
            using var connection = new SqlConnection(_connectionString);
            string insertSql = @"
                INSERT INTO USERS (USERS_name, USERS_company, USERS_email, USERS_passwordHash, USERS_isVerified, USERS_verificationToken)
                VALUES (@Username, 'Not specified', @Username, @PasswordHash, 0, @Token)";

            await connection.ExecuteAsync(insertSql, new { Username = username, PasswordHash = passwordHash, Token = token });
        }

        public async Task<bool> VerifyUserAsync(string hash)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "UPDATE USERS SET USERS_isVerified = 1 WHERE USERS_verificationToken = @Hash AND USERS_isVerified = 0";
            int affectedRows = await connection.ExecuteAsync(sql, new { Hash = hash });
            return affectedRows > 0;
        }
    }
}