namespace Models;

public class Turno
{
    public int Id {get; set;}
    public int IdPaciente {get; set;}
    public int IdMedico {get; set;}
    public DateTime FechaHora {get; set;}
    public string Estado {get; set;} // Pendiente, Confirmado, Cancelado, Atendido
    public string Motivo {get; set;} //breve descripcion
}

public static class EstadoTurno
{
    public static readonly List<string> Lista = new List<string>
    {
        "Pendiente", "Confirmado", "Cancelado", "Atendido"
    };
}