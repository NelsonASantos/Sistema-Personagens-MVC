using Microsoft.EntityFrameworkCore;
using SistemaPersonagensMVC.Models;

namespace SistemaPersonagensMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Personagem> Personagens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeamento TPH (Table per Hierarchy)
            modelBuilder.Entity<Personagem>()
                .HasDiscriminator<string>("TipoPersonagem")
                .HasValue<Guerreiro>("Guerreiro")
                .HasValue<Mago>("Mago");

            base.OnModelCreating(modelBuilder);
        }
    }
}
