using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Infrastructure.Data;
using RentaVehiculos.Api.Modules.Vehiculos.DTOs;
using RentaVehiculos.Api.Modules.Vehiculos.Entities;

namespace RentaVehiculos.Api.Modules.Vehiculos.Services;

public interface IVehiculoService
{
    Task<List<VehiculoResponse>> ListarAsync(string? estado);
    Task<VehiculoResponse> ObtenerAsync(int id);
    Task<VehiculoResponse> CrearAsync(VehiculoRequest request);
    Task<VehiculoResponse> ActualizarAsync(int id, VehiculoRequest request);
    Task EliminarAsync(int id);
}

public class VehiculoService : IVehiculoService
{
    private readonly AppDbContext _db;
    public VehiculoService(AppDbContext db) => _db = db;

    private static readonly Expression<Func<Vehiculo, VehiculoResponse>> Proyeccion = v =>
        new VehiculoResponse(v.Id, v.Marca, v.Modelo, v.Anio, v.Placa, v.Color,
            v.PrecioPorDia, v.Estado, v.CategoriaId, v.Categoria.Nombre);

    public Task<List<VehiculoResponse>> ListarAsync(string? estado)
    {
        var consulta = _db.Vehiculos.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(v => v.Estado == estado);

        return consulta.OrderBy(v => v.Marca).ThenBy(v => v.Modelo).Select(Proyeccion).ToListAsync();
    }

    public async Task<VehiculoResponse> ObtenerAsync(int id) =>
        await _db.Vehiculos.AsNoTracking().Where(v => v.Id == id).Select(Proyeccion).FirstOrDefaultAsync()
        ?? throw new NoEncontradoException("El vehículo no existe.");

    public async Task<VehiculoResponse> CrearAsync(VehiculoRequest request)
    {
        await ValidarCategoriaAsync(request.CategoriaId);
        var placa = request.Placa.Trim().ToUpperInvariant();
        if (await _db.Vehiculos.AnyAsync(v => v.Placa == placa))
            throw new ConflictoException("Ya existe un vehículo con esa placa.");

        var vehiculo = new Vehiculo();
        Asignar(vehiculo, request, placa);
        _db.Vehiculos.Add(vehiculo);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(vehiculo.Id);
    }

    public async Task<VehiculoResponse> ActualizarAsync(int id, VehiculoRequest request)
    {
        var vehiculo = await _db.Vehiculos.FindAsync(id)
            ?? throw new NoEncontradoException("El vehículo no existe.");

        await ValidarCategoriaAsync(request.CategoriaId);
        var placa = request.Placa.Trim().ToUpperInvariant();
        if (await _db.Vehiculos.AnyAsync(v => v.Id != id && v.Placa == placa))
            throw new ConflictoException("Ya existe otro vehículo con esa placa.");

        Asignar(vehiculo, request, placa);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var vehiculo = await _db.Vehiculos.FindAsync(id)
            ?? throw new NoEncontradoException("El vehículo no existe.");

        if (await _db.Reservas.AnyAsync(r => r.VehiculoId == id))
            throw new ConflictoException("No se puede eliminar: el vehículo tiene reservas registradas.");

        _db.Vehiculos.Remove(vehiculo);
        await _db.SaveChangesAsync();
    }

    private async Task ValidarCategoriaAsync(int categoriaId)
    {
        if (!await _db.Categorias.AnyAsync(c => c.Id == categoriaId))
            throw new ReglaNegocioException("La categoría seleccionada no existe.");
    }

    private static void Asignar(Vehiculo vehiculo, VehiculoRequest r, string placa)
    {
        vehiculo.Marca = r.Marca.Trim();
        vehiculo.Modelo = r.Modelo.Trim();
        vehiculo.Anio = r.Anio;
        vehiculo.Placa = placa;
        vehiculo.Color = r.Color.Trim();
        vehiculo.PrecioPorDia = r.PrecioPorDia;
        vehiculo.Estado = r.Estado;
        vehiculo.CategoriaId = r.CategoriaId;
    }
}
