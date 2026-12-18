using Microsoft.EntityFrameworkCore;
using appManuescrito.Models;

namespace appManuescrito
{
    public class AppDbContext : DbContext
    {
        public appDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Ser> Seres { get; set; }
        public DbSet<Habilidade> Habilidades { get; set;}
        
    }
}