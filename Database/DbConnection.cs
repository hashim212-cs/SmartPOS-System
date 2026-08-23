using System.Data.SQLite;
using System.IO;

namespace SmartPOS_System.Database
{
    /// <summary>
    /// Provides SQLite connection creation for repository classes.
    /// </summary>
    public static class DbConnection
    {
        private const string DatabaseFileName = "SmartPOS.db";
        private const string ConnectionString = "Data Source=SmartPOS.db;Version=3;";

        /// <summary>
        /// Ensures that the local database file exists.
        /// </summary>
        public static void EnsureDatabaseFile()
        {
            if (!File.Exists(DatabaseFileName))
            {
                SQLiteConnection.CreateFile(DatabaseFileName);
            }
        }

        /// <summary>
        /// Returns a new SQLite connection instance.
        /// </summary>
        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }
    }
}
