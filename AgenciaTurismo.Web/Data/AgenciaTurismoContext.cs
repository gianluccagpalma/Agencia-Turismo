using AgenciaTurismo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<PaisDestino> Paises { get; set; }
    public DbSet<CidadeDestino> Cidades { get; set; }
    public DbSet<PacoteTuristico> Pacotes { get; set; }
    public DbSet<Reserva> Reservas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Um país possui várias cidades.
        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino).WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId);

        // Uma cidade pode fazer parte de vários pacotes.
        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos).WithMany(c => c.Pacotes);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente).WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico).WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId);

        // Cada pacote cadastrado representa uma saída em uma data.
        modelBuilder.Entity<Reserva>().HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId }).IsUnique();
        modelBuilder.Entity<Cliente>().Property(c => c.Email).UseCollation("NOCASE");
        modelBuilder.Entity<Cliente>().HasIndex(c => c.Email).IsUnique();
        modelBuilder.Entity<CidadeDestino>().HasQueryFilter(c => !c.IsDeleted);

        modelBuilder.Entity<PaisDestino>().HasData(
            new PaisDestino { Id = 1, Nome = "Brasil" },
            new PaisDestino { Id = 2, Nome = "Argentina" },
            new PaisDestino { Id = 3, Nome = "Uruguai" },
            new PaisDestino { Id = 4, Nome = "Chile" },
            new PaisDestino { Id = 5, Nome = "Paraguai" });

        modelBuilder.Entity<CidadeDestino>().HasData(
            new CidadeDestino { Id = 1, Nome = "Bonito", PaisDestinoId = 1 },
            new CidadeDestino { Id = 2, Nome = "Cuiabá", PaisDestinoId = 1 },
            new CidadeDestino { Id = 3, Nome = "Buenos Aires", PaisDestinoId = 2 });
    }
}
