using CitasWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasWeb.Data;

public class CitasDbContext(DbContextOptions<CitasDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Cita> Citas => Set<Cita>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>()
            .HasIndex(cliente => cliente.Telefono)
            .IsUnique();

        modelBuilder.Entity<Servicio>()
            .Property(servicio => servicio.Precio)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Cita>()
            .HasOne(cita => cita.Cliente)
            .WithMany()
            .HasForeignKey(cita => cita.ClienteId);

        modelBuilder.Entity<Cita>()
            .HasOne(cita => cita.Servicio)
            .WithMany()
            .HasForeignKey(cita => cita.ServicioId);
    }
}
