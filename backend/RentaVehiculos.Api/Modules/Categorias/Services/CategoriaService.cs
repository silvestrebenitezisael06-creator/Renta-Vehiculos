using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Infrastructure.Data;
using RentaVehiculos.Api.Modules.Categorias.DTOs;
using RentaVehiculos.Api.Modules.Categorias.Entities;

namespace RentaVehiculos.Api.Modules.Categorias.Services;

public interface ICategoriaService
{
    Task<List<CategoriaResponse>> ListarAsync();
    Task<CategoriaResponse> ObtenerAsync(int id);
    Task<CategoriaResponse> CrearAsync(CategoriaRequest request);
    Task<CategoriaResponse> ActualizarAsync(int id, CategoriaRequest request);
    Task EliminarAsync(int id);
}

public class CategoriaService : ICategoriaService
{
    private readonly AppDbContext _db;
    public CategoriaService(AppDbContext db) => _db = db;

    public Task<List<CategoriaResponse>> ListarAsync() =>
        _db.Categorias.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => new CategoriaResponse(x.Id, x.Nombre, x.Descripcion, x.Vehiculos.Count))
            .ToListAsync();

    public async Task<CategoriaResponse> ObtenerAsync(int id) =>
        await _db.Categorias.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CategoriaResponse(x.Id, x.Nombre, x.Descripcion, x.Vehiculos.Count))
            .FirstOrDefaultAsync()
        ?? throw new NoEncontradoException("La categoría no existe.");

    public async Task<CategoriaResponse> CrearAsync(CategoriaRequest request)
    {
        var nombre = request.Nombre.Trim();
        if (await _db.Categorias.AnyAsync(x => x.Nombre.ToLower() == nombre.ToLower()))
            throw new ConflictoException("Ya existe una categoría con ese nombre.");

        var categoria = new Categoria { Nombre = nombre, Descripcion = request.Descripcion?.Trim() };
        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(categoria.Id);
    }

    public async Task<CategoriaResponse> ActualizarAsync(int id, CategoriaRequest request)
    {
        var categoria = await _db.Categorias.FindAsync(id)
            ?? throw new NoEncontradoException("La categoría no existe.");

        var nombre = request.Nombre.Trim();
        if (await _db.Categorias.AnyAsync(x => x.Id != id && x.Nombre.ToLower() == nombre.ToLower()))
            throw new ConflictoException("Ya existe otra categoría con ese nombre.");

        categoria.Nombre = nombre;
        categoria.Descripcion = request.Descripcion?.Trim();
        await _db.SaveChangesAsync();
        return await ObtenerAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var categoria = await _db.Categorias.FindAsync(id)
            ?? throw new NoEncontradoException("La categoría no existe.");

        if (await _db.Vehiculos.AnyAsync(x => x.CategoriaId == id))
            throw new ConflictoException("No se puede eliminar: la categoría tiene vehículos asociados.");

        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();
    }
}
