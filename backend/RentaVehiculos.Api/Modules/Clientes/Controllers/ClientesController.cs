using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Clientes.DTOs;
using RentaVehiculos.Api.Modules.Clientes.Services;

namespace RentaVehiculos.Api.Modules.Clientes.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _servicio;
    public ClientesController(IClienteService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponse>>> Listar() => Ok(await _servicio.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponse>> Obtener(int id) => Ok(await _servicio.ObtenerAsync(id));

    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Crear(ClienteRequest request)
    {
        var creado = await _servicio.CrearAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClienteResponse>> Actualizar(int id, ClienteRequest request) =>
        Ok(await _servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
