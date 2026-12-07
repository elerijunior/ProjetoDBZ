using ProjetoDBZ.Models;

namespace ProjetoDBZ.Services;

public interface IPersonagemService
{
    Task<IEnumerable<Personagem>> GetAllAsync();
    Task<Personagem?> GetByIdAsync(int id);
    Task<Personagem> AddAsync(Personagem personagem);
    Task<bool> UpdateAsync(Personagem personagem);
    Task<bool> DeleteAsync(int id);
}