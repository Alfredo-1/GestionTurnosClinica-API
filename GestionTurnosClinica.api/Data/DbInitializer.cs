using Microsoft.Data.Sqlite;

namespace Data;

public class DbInitializer
{
    public static void Initialize(string connectionString)
    {
        // Busca estructura.sql en la carpeta de ejecución (bin/Debug/...)
        var sqlPath = Path.Combine(AppContext.BaseDirectory, "Data", "estructura.sql");
        if (!File.Exists(sqlPath))
        {
            throw new FileNotFoundException($"No se encontro estructura.sql en: {sqlPath}");
        }

        var script = File.ReadAllText(sqlPath);

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = script;
        command.ExecuteNonQuery();
    }
}