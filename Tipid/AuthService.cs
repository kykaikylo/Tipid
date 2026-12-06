using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography;

namespace Tipid
{
    public sealed class AuthService
    {
        private readonly string _connectionString;

        public AuthService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public (bool Success, string Message) RegisterUser(string fullName, string email, string plainPassword)
        {
            string cleanName = (fullName ?? string.Empty).Trim();
            string cleanEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            string password = plainPassword ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanName))
                return (false, "Please enter your full name.");

            if (string.IsNullOrWhiteSpace(cleanEmail) || !cleanEmail.Contains("@"))
                return (false, "Please enter a valid email address.");

            if (password.Length < 8)
                return (false, "Password must be at least 8 characters long.");

            string passwordHash = HashPasswordPbkdf2(password);

            const string sql = @"
                INSERT INTO users (full_name, email, password_hash)
                VALUES (@full_name, @email, @password_hash);";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@full_name", cleanName);
                cmd.Parameters.AddWithValue("@email", cleanEmail);
                cmd.Parameters.AddWithValue("@password_hash", passwordHash);

                cmd.ExecuteNonQuery();
                return (true, "Account created successfully.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return (false, "An account with this email already exists.");
            }
            catch (SqlException ex)
            {
                return (false, $"Database error: {ex.Message}");
            }
        }

        private static string HashPasswordPbkdf2(string password)
        {
            const int saltSize = 16;
            const int keySize = 32;
            const int iterations = 100_000;

            byte[] salt = RandomNumberGenerator.GetBytes(saltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                keySize);

            return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }
    }
}