using Microsoft.Data.SqlClient;

namespace HabitTracker.DAL;

public static class AppConfig
{
    private static string ConnectionString =>
        "Server=localhost,1433;Database=HabitTrackerDB;User Id=YourUser;Password=YourStrongPassword!;TrustServerCertificate=True;";


    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
