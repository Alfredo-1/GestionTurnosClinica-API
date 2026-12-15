namespace Models;

public class Medico
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public string Apellido {get; set;}
    public string DNI {get; set;}
    public string Especialidad {get; set;}
    public List<Turno> Turnos {get; set;}
}