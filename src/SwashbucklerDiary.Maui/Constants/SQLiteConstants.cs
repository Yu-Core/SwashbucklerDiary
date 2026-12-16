using SwashbucklerDiary.Maui.Essentials;

namespace SwashbucklerDiary.Maui
{
    public class SQLiteConstants : Rcl.SQLiteConstants
    {
        public static readonly string DatabasePath = Path.Combine(AppFileSystem.Default.AppDataDirectory, MainDatabaseFilename);
        public static readonly string PrivacyDatabasePath = Path.Combine(AppFileSystem.Default.AppDataDirectory, PrivacyDatabaseFilename);
        public static readonly string LogDatabasePath = Path.Combine(AppFileSystem.Default.AppDataDirectory, LogDatabaseFilename);
        public static readonly string ConnectionString = GetConnectionString(DatabasePath);
        public static readonly string PrivacyConnectionString = GetConnectionString(PrivacyDatabasePath);
        public static readonly string LogConnectionString = GetConnectionString(LogDatabasePath);
    }
}
