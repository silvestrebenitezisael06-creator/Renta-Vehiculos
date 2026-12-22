using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Modules.Categorias.Entities;
using RentaVehiculos.Api.Modules.Clientes.Entities;
using RentaVehiculos.Api.Modules.Reservas.Entities;
using RentaVehiculos.Api.Modules.Usuarios.Entities;
using RentaVehiculos.Api.Modules.Vehiculos.Entities;

namespace RentaVehiculos.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.NombreCompleto).HasMaxLength(120).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.Property(u => u.Rol).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasIndex(c => c.Nombre).IsUnique();
            e.Property(c => c.Nombre).HasMaxLength(60).IsRequired();
            e.Property(c => c.Descripcion).HasMaxLength(250);
        });

        modelBuilder.Entity<Vehiculo>(e =>
        {
            e.HasIndex(v => v.Placa).IsUnique();
            e.Property(v => v.Marca).HasMaxLength(50).IsRequired();
            e.Property(v => v.Modelo).HasMaxLength(50).IsRequired();
            e.Property(v => v.Placa).HasMaxLength(15).IsRequired();
            e.Property(v => v.Color).HasMaxLength(30).IsRequired();
            e.Property(v => v.Estado).HasMaxLength(20).IsRequired();
            e.Property(v => v.PrecioPorDia).HasPrecision(10, 2);
            e.HasOne(v => v.Categoria).WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasIndex(c => c.Cedula).IsUnique();
            e.Property(c => c.NombreCompleto).HasMaxLength(120).IsRequired();
            e.Property(c => c.Cedula).HasMaxLength(13).IsRequired();
            e.Property(c => c.Telefono).HasMaxLength(20).IsRequired();
            e.Property(c => c.Email).HasMaxLength(150).IsRequired();
            e.Property(c => c.LicenciaConducir).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Reserva>(e =>
        {
            e.Property(r => r.Estado).HasMaxLength(20).IsRequired();
            e.Property(r => r.PrecioPorDia).HasPrecision(10, 2);
            e.Property(r => r.Total).HasPrecision(12, 2);
            e.HasOne(r => r.Cliente).WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Vehiculo).WithMany(v => v.Reservas)
                .HasForeignKey(r => r.VehiculoId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
