using System;
using System.Data.SQLite;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Data
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        // Login method: returns User if username+password match, otherwise null
        public User GetByUsernameAndPassword(string username, string password)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                const string sql =
                    "SELECT Id, Username, PasswordHash, FullName, Role " +
                    "FROM Users WHERE Username = @u AND PasswordHash = @p";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new User();
                            user.Id = Convert.ToInt32(reader["Id"]);
                            user.Username = Convert.ToString(reader["Username"]);
                            user.PasswordHash = Convert.ToString(reader["PasswordHash"]);
                            user.FullName = Convert.ToString(reader["FullName"]);
                            user.Role = Convert.ToString(reader["Role"]);
                            return user;
                        }
                    }
                }
            }

            // Not found
            return null;
        }

        // Create default admin user (admin / 1234) if Users table is empty
        public void EnsureDefaultAdminUser()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                const string checkSql = "SELECT COUNT(*) FROM Users";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        const string insertSql =
                            "INSERT INTO Users (Username, PasswordHash, FullName, Role) " +
                            "VALUES ('admin', '1234', 'Administrator', 'Admin');";

                        using (var insertCmd = new SQLiteCommand(insertSql, conn))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
