using Models;
namespace Interface;

public interface IMedicoRepository
{
    List<Medico> GetAll();
    Medico GetById(int id);
    //Medico GetByDni(string dni);
    int Create(Medico medico);
    bool Update(Medico Medico);
    bool Delete(int id);
}