using Microsoft.EntityFrameworkCore;

namespace Models
{
    public class AplicacionContextoDb : DbContext
    {
        public DbSet<Persona> Personas { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;

        public AplicacionContextoDb(DbContextOptions<AplicacionContextoDb> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Persona>().ToTable("persona").HasIndex(p => p.persona_id).IsUnique();
            modelBuilder.Entity<Cliente>().ToTable("cliente").HasIndex(c => c.cliente_id).IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasOne<Persona>()
                .WithOne()
                .HasForeignKey("persona_id")
                .OnDelete(DeleteBehavior.Cascade);            
        }
    }
}