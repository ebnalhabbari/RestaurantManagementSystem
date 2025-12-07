using System;
using System.Data.SQLite;
using System.IO;

namespace RestaurantManagementSystem.Data
{
    public static class Database
    {
        // restaurant.db will be in the same folder as the .exe (bin\Debug or bin\Release)
        private static readonly string DbFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "restaurant.db");

        private static readonly string ConnectionString =
            $"Data Source={DbFilePath};Version=3;";

        public static string GetConnectionString()
        {
            return ConnectionString;
        }

        public static void Initialize()
        {
            // 1) Create file if it does not exist
            if (!File.Exists(DbFilePath))
            {
                SQLiteConnection.CreateFile(DbFilePath);
            }

            // 2) Open connection and create tables
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                // Enable foreign keys
                using (var pragmaCmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                {
                    pragmaCmd.ExecuteNonQuery();
                }

                // ===== TABLES =====

                // 1) Users
                string sqlUsers = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        FullName TEXT,
                        Role TEXT NOT NULL
                    );";

                // 2) RestaurantTables
                string sqlTables = @"
                    CREATE TABLE IF NOT EXISTS RestaurantTables (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TableNumber TEXT NOT NULL UNIQUE,
                        Capacity INTEGER NOT NULL,
                        Status TEXT NOT NULL
                    );";

                // 3) MenuCategories
                string sqlCategories = @"
                    CREATE TABLE IF NOT EXISTS MenuCategories (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE
                    );";

                // 4) MenuItems
                string sqlMenuItems = @"
                    CREATE TABLE IF NOT EXISTS MenuItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        CategoryId INTEGER NOT NULL,
                        Price REAL NOT NULL,
                        IsAvailable INTEGER NOT NULL DEFAULT 1,
                        FOREIGN KEY (CategoryId) REFERENCES MenuCategories(Id)
                    );";

                // 5) Orders
                string sqlOrders = @"
                    CREATE TABLE IF NOT EXISTS Orders (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TableId INTEGER NOT NULL,
                        OrderTime TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        TotalAmount REAL NOT NULL DEFAULT 0,
                        FOREIGN KEY (TableId) REFERENCES RestaurantTables(Id)
                    );";

                // 6) OrderItems
                string sqlOrderItems = @"
                    CREATE TABLE IF NOT EXISTS OrderItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderId INTEGER NOT NULL,
                        MenuItemId INTEGER NOT NULL,
                        Quantity INTEGER NOT NULL,
                        UnitPrice REAL NOT NULL,
                        FOREIGN KEY (OrderId) REFERENCES Orders(Id),
                        FOREIGN KEY (MenuItemId) REFERENCES MenuItems(Id)
                    );";

                // Execute all
                ExecuteNonQuery(connection, sqlUsers);
                ExecuteNonQuery(connection, sqlTables);
                ExecuteNonQuery(connection, sqlCategories);
                ExecuteNonQuery(connection, sqlMenuItems);
                ExecuteNonQuery(connection, sqlOrders);
                ExecuteNonQuery(connection, sqlOrderItems);
            }
        }

        private static void ExecuteNonQuery(SQLiteConnection connection, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
