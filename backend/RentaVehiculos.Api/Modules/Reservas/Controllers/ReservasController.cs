using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Reservas.DTOs;
using RentaVehiculos.Api.Modules.Reservas.Services;

namespace RentaVehiculos.Api.Modules.Reservas.Controllers;

[ApiController]
[Route("api/reservas")]
[Authorize]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _servicio;
    public ReservasController(IReservaService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<ReservaResponse>>> Listar() => Ok(await _servicio.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaResponse>> Obtener(int id) => Ok(await _servicio.ObtenerAsync(id));

    [HttpPost]
    public async Task<ActionResult<ReservaResponse>> Crear(ReservaRequest request)
    {
        var creada = await _servicio.CrearAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReservaResponse>> Actualizar(int id, ReservaRequest request) =>
        Ok(await _servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
