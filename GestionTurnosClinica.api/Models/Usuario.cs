namespace Models;

public class Usuario
{
    public int Id {get; set;}
    public string User {get; set;}
    public string Pass {get; set;}
    public string Rol {get; set;}// "Admin", "Medico", "Paciente"
    public int? IdMedico { get; set; }// Se llena si Rol == "Medico"
    public int? IdPaciente { get; set; }// Se llena si Rol == "Paciente"
}