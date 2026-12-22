using Data;
using Interface;
using Microsoft.Data.Sqlite;
using Models;
namespace Repositorio;
public class MedicoRepository : IMedicoRepository
{
    private readonly string _cadenaConexion;
    public MedicoRepository(ConexionDb conexionDB)
    {
        _cadenaConexion = conexionDB.Cadena;
    }

    public List<Medico> GetAll()
    {
        var medicos = new List<Medico>();

        using var conexion = new SqliteConnection(_cadenaConexion);

        conexion.Open();

        var sql = "SELECT Id, Nombre, Apellido, DNI, Especialidad, FROM Medicos";
        using var comando = new SqliteCommand(sql, conexion);
        
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            medicos.Add(new Medico
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Apellido = lector.GetString(2),
                DNI = lector.GetString(3),
                Especialidad = lector.GetString(4),
                Turnos = new List<Turno>()
            });
        }

        conexion.Close();
        return medicos;
    }
    public Medico GetById(int id)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = @"SELECT 
                    m.Id, m.Nombre, m.Apellido, m.DNI, m.Especialidad,
                    t.Id AS TurnoId, t.IdPaciente, t.FechaHora, t.Estado, t.Motivo 
                    FROM Medicos m
                    LEFT JOIN Turnos t ON m.Id = t.IdMedico
                    WHERE m.Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        using var lector = comando.ExecuteReader();
        Medico medico = null;
        while(lector.Read())
        {
            if(medico == null)
            {
                medico = new Medico
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Apellido = lector.GetString(2),
                    DNI = lector.GetString(3),
                    Especialidad = lector.GetString(4),
                    Turnos = new List<Turno>()
                };
            }
            if (!lector.IsDBNull(5))
            {
                medico.Turnos.Add(new Turno
                {
                    Id = lector.GetInt32(5),
                    IdPaciente = lector.GetInt32(6),
                    IdMedico = medico.Id,
                    FechaHora = lector.GetDateTime(7),
                    Estado = lector.GetString(8),
                    Motivo = lector.IsDBNull(9) ? "" : lector.GetString(9)    
                });
            }
        }
        conexion.Close();
        return medico;
    }
    public int Create(Medico medico)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = @"INSERT INTO Medicos (Nombre, Apellido, DNI, Especialidad) 
                    VALUES (@nombre, @apellido, @dni, @especialidad);  
                    SELECT last_insert_rowid();";
        
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre",medico.Nombre);
        comando.Parameters.AddWithValue("@apellido",medico.Apellido);
        comando.Parameters.AddWithValue("@dni",medico.DNI);
        comando.Parameters.AddWithValue("@especialidad",medico.Especialidad);

        conexion.Close();
        return Convert.ToInt32(comando.ExecuteScalar());
    }
    public bool Update(Medico medico)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = @"UPDATE Medicos
                    SET Nombre = @nombre, Apellido = @apellido, DNI = @dni, Especialidad = @especialidad)  
                    WHERE ID = @id";
        
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre",medico.Nombre);
        comando.Parameters.AddWithValue("@apellido",medico.Apellido);
        comando.Parameters.AddWithValue("@dni",medico.DNI);
        comando.Parameters.AddWithValue("@especialidad",medico.Especialidad);
        comando.Parameters.AddWithValue("@id",medico.Id);
        
        conexion.Close();
        //si la actualizacion afecto a una fila, retorna true
        return comando.ExecuteNonQuery() > 0;
    }
    public bool Delete(int id)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = "DELETE FROM Medicos WHERE Id = @id";

        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        conexion.Close();
        return comando.ExecuteNonQuery() > 0;
    }
}