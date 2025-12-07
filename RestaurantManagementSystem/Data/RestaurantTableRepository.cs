using System;
using System.Collections.Generic;
using System.Data.SQLite;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Data
{
    public class RestaurantTableRepository
    {
        private readonly string _connectionString;

        public RestaurantTableRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        // ✅ helper to check duplicate table numbers
        public bool TableNumberExists(string tableNumber, int? ignoreId = null)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                string sql = "SELECT COUNT(*) FROM RestaurantTables WHERE TableNumber = @num";
                if (ignoreId.HasValue)
                    sql += " AND Id <> @id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", tableNumber);
                    if (ignoreId.HasValue)
                        cmd.Parameters.AddWithValue("@id", ignoreId.Value);

                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public List<RestaurantTable> GetAll()
        {
            var result = new List<RestaurantTable>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, TableNumber, Capacity, Status FROM RestaurantTables ORDER BY TableNumber;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var t = new RestaurantTable
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            TableNumber = reader["TableNumber"].ToString(),
                            Capacity = Convert.ToInt32(reader["Capacity"]),
                            Status = reader["Status"].ToString()
                        };
                        result.Add(t);
                    }
                }
            }

            return result;
        }

        public void Add(RestaurantTable table)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO RestaurantTables (TableNumber, Capacity, Status)
                               VALUES (@num, @cap, @status);";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", table.TableNumber);
                    cmd.Parameters.AddWithValue("@cap", table.Capacity);
                    cmd.Parameters.AddWithValue("@status", table.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(RestaurantTable table)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"UPDATE RestaurantTables
                               SET TableNumber = @num,
                                   Capacity = @cap,
                                   Status = @status
                               WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", table.TableNumber);
                    cmd.Parameters.AddWithValue("@cap", table.Capacity);
                    cmd.Parameters.AddWithValue("@status", table.Status);
                    cmd.Parameters.AddWithValue("@id", table.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM RestaurantTables WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
