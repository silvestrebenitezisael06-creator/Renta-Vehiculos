using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Categorias.Entities;
using RentaVehiculos.Api.Modules.Clientes.Entities;
using RentaVehiculos.Api.Modules.Reservas.Entities;
using RentaVehiculos.Api.Modules.Usuarios.Entities;
using RentaVehiculos.Api.Modules.Vehiculos.Entities;

namespace RentaVehiculos.Api.Infrastructure.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (!db.Usuarios.Any())
        {
            db.Usuarios.AddRange(
                new Usuario
                {
                    NombreCompleto = "Administrador",
                    Email = "admin@rentacar.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"),
                    Rol = Roles.Admin
                },
                new Usuario
                {
                    NombreCompleto = "Empleado Demo",
                    Email = "empleado@rentacar.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Empleado123*"),
                    Rol = Roles.Empleado
                });
            db.SaveChanges();
        }

        if (!db.Categorias.Any())
        {
            var economico = new Categoria { Nombre = "Económico", Descripcion = "Vehículos compactos y de bajo consumo" };
            var suv = new Categoria { Nombre = "SUV", Descripcion = "Camionetas amplias para familia o terreno difícil" };
            var lujo = new Categoria { Nombre = "Lujo", Descripcion = "Vehículos premium para ocasiones especiales" };
            db.Categorias.AddRange(economico, suv, lujo);
            db.SaveChanges();

            db.Vehiculos.AddRange(
                new Vehiculo { Marca = "Toyota", Modelo = "Corolla", Anio = 2022, Placa = "A123456", Color = "Blanco", PrecioPorDia = 2500m, CategoriaId = economico.Id },
                new Vehiculo { Marca = "Hyundai", Modelo = "Accent", Anio = 2021, Placa = "A234567", Color = "Gris", PrecioPorDia = 2200m, CategoriaId = economico.Id },
                new Vehiculo { Marca = "Toyota", Modelo = "RAV4", Anio = 2023, Placa = "G345678", Color = "Negro", PrecioPorDia = 4500m, CategoriaId = suv.Id },
                new Vehiculo { Marca = "Kia", Modelo = "Sportage", Anio = 2022, Placa = "G456789", Color = "Rojo", PrecioPorDia = 4200m, CategoriaId = suv.Id },
                new Vehiculo { Marca = "Mercedes-Benz", Modelo = "C200", Anio = 2023, Placa = "A567890", Color = "Plata", PrecioPorDia = 8500m, Estado = EstadoVehiculo.Mantenimiento, CategoriaId = lujo.Id });
            db.SaveChanges();
        }

        if (!db.Clientes.Any())
        {
            db.Clientes.AddRange(
                new Cliente { NombreCompleto = "Juan Pérez", Cedula = "001-1234567-8", Telefono = "809-555-0101", Email = "juan.perez@email.com", LicenciaConducir = "LIC-100234" },
                new Cliente { NombreCompleto = "María Gómez", Cedula = "402-7654321-0", Telefono = "829-555-0102", Email = "maria.gomez@email.com", LicenciaConducir = "LIC-100235" },
                new Cliente { NombreCompleto = "Carlos Ramírez", Cedula = "031-1112223-4", Telefono = "849-555-0103", Email = "carlos.ramirez@email.com", LicenciaConducir = "LIC-100236" });
            db.SaveChanges();
        }

        if (!db.Reservas.Any())
        {
            db.Reservas.AddRange(
                new Reserva { ClienteId = 1, VehiculoId = 1, FechaInicio = new DateTime(2027, 1, 10), FechaFin = new DateTime(2027, 1, 13), PrecioPorDia = 2500m, Total = 7500m, Estado = EstadoReserva.Activa },
                new Reserva { ClienteId = 2, VehiculoId = 3, FechaInicio = new DateTime(2027, 1, 15), FechaFin = new DateTime(2027, 1, 20), PrecioPorDia = 4500m, Total = 22500m, Estado = EstadoReserva.Activa });
            db.SaveChanges();
        }
    }
}
