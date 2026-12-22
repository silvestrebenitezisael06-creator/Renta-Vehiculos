using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Infrastructure.Data;
using RentaVehiculos.Api.Modules.Clientes.DTOs;
using RentaVehiculos.Api.Modules.Clientes.Entities;

namespace RentaVehiculos.Api.Modules.Clientes.Services;

public interface IClienteService
{
    Task<List<ClienteResponse>> ListarAsync();
    Task<ClienteResponse> ObtenerAsync(int id);
    Task<ClienteResponse> CrearAsync(ClienteRequest request);
    Task<ClienteResponse> ActualizarAsync(int id, ClienteRequest request);
    Task EliminarAsync(int id);
}

public class ClienteService : IClienteService
{
    private readonly AppDbContext _db;
    public ClienteService(AppDbContext db) => _db = db;

    private static readonly Expression<Func<Cliente, ClienteResponse>> Proyeccion = x =>
        new ClienteResponse(x.Id, x.NombreCompleto, x.Cedula, x.Telefono, x.Email, x.LicenciaConducir);

    public Task<List<ClienteResponse>> ListarAsync() =>
        _db.Clientes.AsNoTracking().OrderBy(x => x.NombreCompleto).Select(Proyeccion).ToListAsync();

    public async Task<ClienteResponse> ObtenerAsync(int id) =>
        await _db.Clientes.AsNoTracking().Where(x => x.Id == id).Select(Proyeccion).FirstOrDefaultAsync()
        ?? throw new NoEncontradoException("El cliente no existe.");

    public async Task<ClienteResponse> CrearAsync(ClienteRequest request)
    {
        var cedula = request.Cedula.Trim();
        if (await _db.Clientes.AnyAsync(x => x.Cedula == cedula))
            throw new ConflictoException("Ya existe un cliente con esa cédula.");

        var cliente = new Cliente();
        Asignar(cliente, request);
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(cliente.Id);
    }

    public async Task<ClienteResponse> ActualizarAsync(int id, ClienteRequest request)
    {
        var cliente = await _db.Clientes.FindAsync(id)
            ?? throw new NoEncontradoException("El cliente no existe.");

        var cedula = request.Cedula.Trim();
        if (await _db.Clientes.AnyAsync(x => x.Id != id && x.Cedula == cedula))
            throw new ConflictoException("Ya existe otro cliente con esa cédula.");

        Asignar(cliente, request);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id)
            ?? throw new NoEncontradoException("El cliente no existe.");

        if (await _db.Reservas.AnyAsync(r => r.ClienteId == id))
            throw new ConflictoException("No se puede eliminar: el cliente tiene reservas registradas.");

        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();
    }

    private static void Asignar(Cliente cliente, ClienteRequest r)
    {
        cliente.NombreCompleto = r.NombreCompleto.Trim();
        cliente.Cedula = r.Cedula.Trim();
        cliente.Telefono = r.Telefono.Trim();
        cliente.Email = r.Email.Trim().ToLowerInvariant();
        cliente.LicenciaConducir = r.LicenciaConducir.Trim().ToUpperInvariant();
    }
}
