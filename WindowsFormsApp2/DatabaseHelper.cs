using System;
using System.Data.SQLite;
using System.IO;

namespace LombardApp
{
    public static class DatabaseHelper
    {
        private static readonly object _lockObject = new object();
        private static string _connectionString = "Data Source=lombard.db;Version=3;Busy Timeout=60000;Journal Mode=WAL;Synchronous=NORMAL;Pooling=False;";

        public static void InitializeDatabase()
        {
            lock (_lockObject)
            {
                if (!File.Exists("lombard.db"))
                {
                    SQLiteConnection.CreateFile("lombard.db");
                    CreateTables();
                    InsertDefaultData();
                }
            }
        }

        private static void CreateTables()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                // Включаем WAL режим
                using (var cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string createUsers = @"
                            CREATE TABLE IF NOT EXISTS Users (
                                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                                Username TEXT NOT NULL UNIQUE,
                                Password TEXT NOT NULL,
                                FullName TEXT NOT NULL,
                                Role TEXT NOT NULL,
                                IsActive INTEGER DEFAULT 1
                            );";

                        string createEmployees = @"
                            CREATE TABLE IF NOT EXISTS Employees (
                                EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
                                FirstName TEXT NOT NULL,
                                LastName TEXT NOT NULL,
                                Position TEXT NOT NULL,
                                Experience INTEGER DEFAULT 0,
                                Salary DECIMAL(10,2) DEFAULT 0,
                                Phone TEXT,
                                Email TEXT,
                                HireDate DATE DEFAULT CURRENT_DATE
                            );";

                        string createProducts = @"
                            CREATE TABLE IF NOT EXISTS Products (
                                ProductID INTEGER PRIMARY KEY AUTOINCREMENT,
                                ProductName TEXT NOT NULL,
                                Category TEXT,
                                Description TEXT,
                                Quantity INTEGER DEFAULT 0,
                                PurchasePrice DECIMAL(10,2) DEFAULT 0,
                                SellingPrice DECIMAL(10,2) DEFAULT 0
                            );";

                        string createPawns = @"
                            CREATE TABLE IF NOT EXISTS Pawns (
                                PawnID INTEGER PRIMARY KEY AUTOINCREMENT,
                                ProductID INTEGER,
                                CustomerName TEXT NOT NULL,
                                CustomerPhone TEXT,
                                PawnDate DATE NOT NULL,
                                ReturnDate DATE,
                                PawnAmount DECIMAL(10,2) NOT NULL,
                                InterestRate DECIMAL(5,2) DEFAULT 20,
                                IsReturned INTEGER DEFAULT 0,
                                FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
                            );";

                        string createSales = @"
                            CREATE TABLE IF NOT EXISTS Sales (
                                SaleID INTEGER PRIMARY KEY AUTOINCREMENT,
                                ProductID INTEGER,
                                SaleDate DATE NOT NULL,
                                Quantity INTEGER DEFAULT 1,
                                SalePrice DECIMAL(10,2),
                                CustomerName TEXT,
                                FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
                            );";

                        ExecuteNonQuery(connection, transaction, createUsers);
                        ExecuteNonQuery(connection, transaction, createEmployees);
                        ExecuteNonQuery(connection, transaction, createProducts);
                        ExecuteNonQuery(connection, transaction, createPawns);
                        ExecuteNonQuery(connection, transaction, createSales);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void ExecuteNonQuery(SQLiteConnection connection, SQLiteTransaction transaction, string query)
        {
            using (var command = new SQLiteCommand(query, connection, transaction))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void InsertDefaultData()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'";
                        using (var checkCmd = new SQLiteCommand(checkQuery, connection, transaction))
                        {
                            var count = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (count == 0)
                            {
                                string insertAdmin = @"
                                    INSERT INTO Users (Username, Password, FullName, Role, IsActive) 
                                    VALUES ('admin', 'admin123', 'Главный администратор', 'Admin', 1);";

                                using (var command = new SQLiteCommand(insertAdmin, connection, transaction))
                                {
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}