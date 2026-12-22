using System.ComponentModel;
using Data;
using Interface;
using Microsoft.Data.Sqlite;
using Models;
namespace Repositorio;
public class PacienteRepository : IPacienteRepository
{
    private readonly string _cadenaConexion;
    public PacienteRepository(ConexionDb conexionDB)
    {
        _cadenaConexion = conexionDB.Cadena;
    }

    public List<Paciente> GetAll()
    {
        var pacientes = new List<Paciente>();

        using var conexion = new SqliteConnection(_cadenaConexion);

        conexion.Open();

        var sql = "SELECT Id, Nombre, Apellido, DNI, Telefono FROM Pacientes";
        using var comando = new SqliteCommand(sql, conexion);
        
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            pacientes.Add(new Paciente
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Apellido = lector.GetString(2),
                DNI = lector.GetString(3),
                Telefono = lector.GetString(4) 
            });
        }

        conexion.Close();
        return pacientes;
    }
    public Paciente GetByDni(string dni)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();
        var sql = "SELECT Id, Nombre, Apellido, DNI, Telefono FROM Pacientes WHERE DNI LIKE @dni LIMIT 10";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@dni", $"%{dni}%");

        using var lector = comando.ExecuteReader();
        if (lector.Read())
        {
            return new Paciente
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Apellido = lector.GetString(2),
                DNI = lector.GetString(3),
                Telefono = lector.GetString(4) 
            };
        }
        return null;
    }
    public int Create(Paciente paciente)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = @"INSERT INTO Pacientes (Nombre, Apellido, DNI, Telefono) 
                    VALUES (@nombre, @apellido, @dni, @telefono);  
                    SELECT last_insert_rowid();";//pide el id de la fila en la que se creo el paciente
        
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre",paciente.Nombre);
        comando.Parameters.AddWithValue("@apellido",paciente.Apellido);
        comando.Parameters.AddWithValue("@dni",paciente.DNI);
        comando.Parameters.AddWithValue("@telefono",paciente.Telefono);

        conexion.Close();
        //retorna el id de la fila que se agrego al crear un nuevo paciente
        return Convert.ToInt32(comando.ExecuteScalar());
    }
    public bool Update(Paciente paciente)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = @"UPDATE Pacientes
                    SET Nombre = @nombre, Apellido = @apellido, DNI = @dni, Telefono = @telefono)  
                    WHERE ID = @id";
        
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre",paciente.Nombre);
        comando.Parameters.AddWithValue("@apellido",paciente.Apellido);
        comando.Parameters.AddWithValue("@dni",paciente.DNI);
        comando.Parameters.AddWithValue("@telefono",paciente.Telefono);
        comando.Parameters.AddWithValue("@id",paciente.Id);
        
        conexion.Close();
        //si la actualizacion afecto a una fila, retorna true
        return comando.ExecuteNonQuery() > 0;
    }
    public bool Delete(int id)
    {
        using var conexion = new SqliteConnection(_cadenaConexion);
        conexion.Open();

        var sql = "DELETE FROM Pacientes WHERE ID = @id";

        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        conexion.Close();
        return comando.ExecuteNonQuery() > 0;
    }
}