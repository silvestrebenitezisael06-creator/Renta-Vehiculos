using Microsoft.EntityFrameworkCore;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Infrastructure.Data;
using RentaVehiculos.Api.Modules.Reservas.DTOs;
using RentaVehiculos.Api.Modules.Reservas.Entities;

namespace RentaVehiculos.Api.Modules.Reservas.Services;

public interface IReservaService
{
    Task<List<ReservaResponse>> ListarAsync();
    Task<ReservaResponse> ObtenerAsync(int id);
    Task<ReservaResponse> CrearAsync(ReservaRequest request);
    Task<ReservaResponse> ActualizarAsync(int id, ReservaRequest request);
    Task EliminarAsync(int id);
}

public class ReservaService : IReservaService
{
    private readonly AppDbContext _db;
    public ReservaService(AppDbContext db) => _db = db;

    private IQueryable<Reserva> Consulta() =>
        _db.Reservas.AsNoTracking().Include(r => r.Cliente).Include(r => r.Vehiculo);

    public async Task<List<ReservaResponse>> ListarAsync()
    {
        var reservas = await Consulta().OrderByDescending(r => r.Id).ToListAsync();
        return reservas.Select(Mapear).ToList();
    }

    public async Task<ReservaResponse> ObtenerAsync(int id)
    {
        var reserva = await Consulta().FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new NoEncontradoException("La reserva no existe.");
        return Mapear(reserva);
    }

    public async Task<ReservaResponse> CrearAsync(ReservaRequest request)
    {
        var inicio = request.FechaInicio!.Value.Date;
        var fin = request.FechaFin!.Value.Date;

        if (inicio < DateTime.Today)
            throw new ReglaNegocioException("La fecha de inicio no puede ser anterior a hoy.");

        await ValidarClienteAsync(request.ClienteId);
        var vehiculo = await _db.Vehiculos.FindAsync(request.VehiculoId)
            ?? throw new ReglaNegocioException("El vehículo seleccionado no existe.");

        if (vehiculo.Estado != EstadoVehiculo.Disponible)
            throw new ReglaNegocioException("El vehículo no está disponible para reservar.");

        await ValidarSolapamientoAsync(vehiculo.Id, inicio, fin, null);

        var dias = (fin - inicio).Days;
        var reserva = new Reserva
        {
            ClienteId = request.ClienteId,
            VehiculoId = vehiculo.Id,
            FechaInicio = inicio,
            FechaFin = fin,
            PrecioPorDia = vehiculo.PrecioPorDia,
            Total = vehiculo.PrecioPorDia * dias,
            Estado = EstadoReserva.Activa
        };

        _db.Reservas.Add(reserva);
        await _db.SaveChangesAsync();
        return await ObtenerAsync(reserva.Id);
    }

    public async Task<ReservaResponse> ActualizarAsync(int id, ReservaRequest request)
    {
        var reserva = await _db.Reservas.FindAsync(id)
            ?? throw new NoEncontradoException("La reserva no existe.");

        if (reserva.Estado != EstadoReserva.Activa)
            throw new ReglaNegocioException("Solo se pueden modificar reservas activas.");

        var inicio = request.FechaInicio!.Value.Date;
        var fin = request.FechaFin!.Value.Date;

        await ValidarClienteAsync(request.ClienteId);
        var vehiculo = await _db.Vehiculos.FindAsync(request.VehiculoId)
            ?? throw new ReglaNegocioException("El vehículo seleccionado no existe.");

        if (request.Estado == EstadoReserva.Activa)
        {
            if (vehiculo.Id != reserva.VehiculoId && vehiculo.Estado != EstadoVehiculo.Disponible)
                throw new ReglaNegocioException("El vehículo no está disponible para reservar.");

            await ValidarSolapamientoAsync(vehiculo.Id, inicio, fin, id);
        }

        // Si cambió el vehículo, se toma su precio actual; si no, se conserva el precio histórico.
        if (vehiculo.Id != reserva.VehiculoId)
            reserva.PrecioPorDia = vehiculo.PrecioPorDia;

        reserva.ClienteId = request.ClienteId;
        reserva.VehiculoId = vehiculo.Id;
        reserva.FechaInicio = inicio;
        reserva.FechaFin = fin;
        reserva.Total = reserva.PrecioPorDia * (fin - inicio).Days;
        reserva.Estado = request.Estado;

        await _db.SaveChangesAsync();
        return await ObtenerAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var reserva = await _db.Reservas.FindAsync(id)
            ?? throw new NoEncontradoException("La reserva no existe.");

        _db.Reservas.Remove(reserva);
        await _db.SaveChangesAsync();
    }

    private async Task ValidarClienteAsync(int clienteId)
    {
        if (!await _db.Clientes.AnyAsync(c => c.Id == clienteId))
            throw new ReglaNegocioException("El cliente seleccionado no existe.");
    }

    private async Task ValidarSolapamientoAsync(int vehiculoId, DateTime inicio, DateTime fin, int? excluirId)
    {
        var excluir = excluirId ?? 0;
        var solapa = await _db.Reservas.AnyAsync(r =>
            r.VehiculoId == vehiculoId &&
            r.Estado == EstadoReserva.Activa &&
            r.Id != excluir &&
            r.FechaInicio < fin &&
            r.FechaFin > inicio);

        if (solapa)
            throw new ConflictoException("El vehículo ya tiene una reserva activa en esas fechas.");
    }

    private static ReservaResponse Mapear(Reserva r) => new(
        r.Id,
        r.ClienteId, r.Cliente.NombreCompleto,
        r.VehiculoId, $"{r.Vehiculo.Marca} {r.Vehiculo.Modelo} ({r.Vehiculo.Placa})",
        r.FechaInicio, r.FechaFin, (r.FechaFin.Date - r.FechaInicio.Date).Days,
        r.PrecioPorDia, r.Total, r.Estado);
}
