using System;
using System.Data;
using System.Data.SQLite;
using SmartPOS_System.Models;

namespace SmartPOS_System.Database
{
    /// <summary>
    /// Handles CRUD, search, and authentication for users.
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Creates the users table and default accounts if absent.
        /// </summary>
        public void EnsureUsersTableAndSeed()
        {
            DbConnection.EnsureDatabaseFile();
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();

            const string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    IsDeleted INTEGER NOT NULL DEFAULT 0
                );";
            using (SQLiteCommand createCmd = new SQLiteCommand(createTableQuery, con))
            {
                createCmd.ExecuteNonQuery();
            }

            const string seedQuery = @"
                INSERT OR IGNORE INTO Users (Username, Password, Role, IsDeleted) VALUES
                ('StoreAdmin', 'Store123', 'Admin', 0),
                ('StoreUser', 'User123', 'User', 0);";
            using SQLiteCommand seedCmd = new SQLiteCommand(seedQuery, con);
            seedCmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Validates credentials and returns user when valid.
        /// </summary>
        public User? Authenticate(string username, string password)
        {
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();
            const string query = @"
                SELECT Id, Username, Password, Role, IsDeleted
                FROM Users
                WHERE Username = @username AND Password = @password AND IsDeleted = 0
                LIMIT 1;";
            using SQLiteCommand cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            using SQLiteDataReader reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                Username = reader["Username"].ToString() ?? string.Empty,
                Password = reader["Password"].ToString() ?? string.Empty,
                Role = reader["Role"].ToString() ?? "User",
                IsDeleted = Convert.ToInt32(reader["IsDeleted"])
            };
        }

        /// <summary>
        /// Returns active users as a table for binding to DataGridView.
        /// </summary>
        public DataTable GetUsers(string searchText = "")
        {
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();
            string query = @"
                SELECT Id, Username, Role
                FROM Users
                WHERE IsDeleted = 0";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query += " AND (Username LIKE @search OR Role LIKE @search)";
            }

            using SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, con);
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@search", $"%{searchText}%");
            }

            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        /// <summary>
        /// Inserts a new user row.
        /// </summary>
        public void AddUser(User user)
        {
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();
            const string query = "INSERT INTO Users (Username, Password, Role, IsDeleted) VALUES (@username, @password, @role, 0)";
            using SQLiteCommand cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@role", user.Role);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing user row.
        /// </summary>
        public int UpdateUser(User user)
        {
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();
            const string query = "UPDATE Users SET Username = @username, Password = @password, Role = @role WHERE Id = @id AND IsDeleted = 0";
            using SQLiteCommand cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@role", user.Role);
            cmd.Parameters.AddWithValue("@id", user.Id);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Soft deletes a user by setting IsDeleted to 1.
        /// </summary>
        public int SoftDeleteUser(int id)
        {
            using SQLiteConnection con = DbConnection.CreateConnection();
            con.Open();
            const string query = "UPDATE Users SET IsDeleted = 1 WHERE Id = @id AND IsDeleted = 0";
            using SQLiteCommand cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery();
        }
    }
}
