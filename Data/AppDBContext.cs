using Microsoft.EntityFrameworkCore;
using ProjetoDBZ.Models;

namespace ProjetoDBZ.Data
{
    public class AppDBContext : DbContext  
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Personagem> DBZ { get; set; }
    }
}