using System;
using System.Collections.Generic;
using System.Data.SQLite;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.Data
{
    public class MenuRepository
    {
        private readonly string _connectionString;

        public MenuRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        // ===== CATEGORIES =====

        public List<MenuCategory> GetAllCategories()
        {
            var list = new List<MenuCategory>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Name FROM MenuCategories ORDER BY Name;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuCategory
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        public void AddCategory(MenuCategory category)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO MenuCategories (Name) VALUES (@name);";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", category.Name);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCategory(MenuCategory category)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "UPDATE MenuCategories SET Name = @name WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", category.Name);
                    cmd.Parameters.AddWithValue("@id", category.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCategory(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                // You may want to check for existing menu items first
                string sql = "DELETE FROM MenuCategories WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ===== MENU ITEMS =====

        public List<MenuItem> GetAllItems()
        {
            var list = new List<MenuItem>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT m.Id,
                           m.Name,
                           m.CategoryId,
                           c.Name AS CategoryName,
                           m.Price,
                           m.IsAvailable
                    FROM MenuItems m
                    JOIN MenuCategories c ON m.CategoryId = c.Id
                    ORDER BY c.Name, m.Name;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuItem
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            IsAvailable = Convert.ToInt32(reader["IsAvailable"]) == 1
                        });
                    }
                }
            }

            return list;
        }

        public List<MenuItem> GetItemsByCategory(int categoryId)
        {
            var list = new List<MenuItem>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT m.Id,
                           m.Name,
                           m.CategoryId,
                           c.Name AS CategoryName,
                           m.Price,
                           m.IsAvailable
                    FROM MenuItems m
                    JOIN MenuCategories c ON m.CategoryId = c.Id
                    WHERE m.CategoryId = @catId
                    ORDER BY m.Name;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@catId", categoryId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new MenuItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                CategoryName = reader["CategoryName"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                IsAvailable = Convert.ToInt32(reader["IsAvailable"]) == 1
                            });
                        }
                    }
                }
            }

            return list;
        }

        public void AddItem(MenuItem item)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO MenuItems (Name, CategoryId, Price, IsAvailable)
                    VALUES (@name, @catId, @price, @isAvail);";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", item.Name);
                    cmd.Parameters.AddWithValue("@catId", item.CategoryId);
                    cmd.Parameters.AddWithValue("@price", item.Price);
                    cmd.Parameters.AddWithValue("@isAvail", item.IsAvailable ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateItem(MenuItem item)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
                    UPDATE MenuItems
                    SET Name = @name,
                        CategoryId = @catId,
                        Price = @price,
                        IsAvailable = @isAvail
                    WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", item.Name);
                    cmd.Parameters.AddWithValue("@catId", item.CategoryId);
                    cmd.Parameters.AddWithValue("@price", item.Price);
                    cmd.Parameters.AddWithValue("@isAvail", item.IsAvailable ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", item.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteItem(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM MenuItems WHERE Id = @id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
