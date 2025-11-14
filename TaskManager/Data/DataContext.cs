using Npgsql;

namespace TaskManager.Data;

public class DataContext
{
    string connectionString = "Host=localhost;Port=5432;Database=firstProject;Username=postgres;Password=1zz4tull0_;";
    
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}