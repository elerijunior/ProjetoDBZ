using Microsoft.EntityFrameworkCore;
using ProjetoDBZ.Data;
using ProjetoDBZ.Models;

namespace ProjetoDBZ.Services;

public class PersonagemService : IPersonagemService
{
    private readonly AppDBContext _context;

    public PersonagemService(AppDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Personagem>> GetAllAsync()
    {
        return await _context.DBZ.ToListAsync();
    }

    public async Task<Personagem?> GetByIdAsync(int id)
    {
        return await _context.DBZ.FindAsync(id);
    }

    public async Task<Personagem> AddAsync(Personagem personagem)
    {
        _context.DBZ.Add(personagem);
        await _context.SaveChangesAsync();
        return personagem;
    }

    public async Task<bool> UpdateAsync(Personagem personagem)
    {
        var existente = await _context.DBZ.FindAsync(personagem.Id);
        if (existente == null)
        {
            return false;
        }

        existente.Nome = personagem.Nome;
        existente.Raca = personagem.Raca;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var personagem = await _context.DBZ.FindAsync(id);
        if (personagem == null)
        {
            return false;
        }

        _context.DBZ.Remove(personagem);
        await _context.SaveChangesAsync();
        return true;
    }
}