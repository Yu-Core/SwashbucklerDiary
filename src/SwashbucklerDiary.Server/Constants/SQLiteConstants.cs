using Microsoft.Maui.Storage;

namespace SwashbucklerDiary.Server
{
    public class SQLiteConstants : Rcl.SQLiteConstants
    {
        public static readonly string DatabasePath = Path.Combine(FileSystem.AppDataDirectory, MainDatabaseFilename);
        public static readonly string PrivacyDatabasePath = Path.Combine(FileSystem.AppDataDirectory, PrivacyDatabaseFilename);
        public static readonly string LogDatabasePath = Path.Combine(FileSystem.AppDataDirectory, LogDatabaseFilename);
        public static readonly string ConnectionString = GetConnectionString(DatabasePath);
        public static readonly string PrivacyConnectionString = GetConnectionString(PrivacyDatabasePath);
        public static readonly string LogConnectionString = GetConnectionString(LogDatabasePath);
    }
}
