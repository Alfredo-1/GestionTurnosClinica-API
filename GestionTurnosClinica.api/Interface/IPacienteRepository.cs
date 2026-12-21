namespace Interface;
using Models;

public interface IPacienteRepository
{
    List<Paciente> GetAll();
    //Paciente GetById(int id);
    Paciente GetByDni(string dni);
    int Create(Paciente paciente);
    bool Update(Paciente paciente);
    bool Delete(int id);
}