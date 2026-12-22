using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Vehiculos.DTOs;
using RentaVehiculos.Api.Modules.Vehiculos.Services;

namespace RentaVehiculos.Api.Modules.Vehiculos.Controllers;

[ApiController]
[Route("api/vehiculos")]
[Authorize]
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoService _servicio;
    public VehiculosController(IVehiculoService servicio) => _servicio = servicio;

    /// <param name="estado">Filtro opcional: Disponible | Mantenimiento</param>
    [HttpGet]
    public async Task<ActionResult<List<VehiculoResponse>>> Listar([FromQuery] string? estado) =>
        Ok(await _servicio.ListarAsync(estado));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VehiculoResponse>> Obtener(int id) => Ok(await _servicio.ObtenerAsync(id));

    [HttpPost]
    public async Task<ActionResult<VehiculoResponse>> Crear(VehiculoRequest request)
    {
        var creado = await _servicio.CrearAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VehiculoResponse>> Actualizar(int id, VehiculoRequest request) =>
        Ok(await _servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
