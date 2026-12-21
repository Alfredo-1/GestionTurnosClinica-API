using Data;
using Interface;
using Microsoft.Data.Sqlite;
using Models;

public class PacienteRepository
{
    private readonly string _cadenaConexion;
    public PacienteRepository(ConexionDb conexionDB)
    {
        _cadenaConexion = conexionDB.Cadena;
    }

    public List<Paciente> GetAll()
    {
        return null;
    }
    public Paciente GetByDni(string dni)
    {
        return null;
    }
    public int Create(Paciente paciente)
    {
        return 0;
    }
    public bool Update(Paciente paciente)
    {
        return true;
    }
    public bool Delete(int id)
    {
        return true;
    }
}