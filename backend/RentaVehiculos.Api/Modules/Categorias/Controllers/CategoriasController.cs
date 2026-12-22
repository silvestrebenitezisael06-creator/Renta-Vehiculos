using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentaVehiculos.Api.Common;
using RentaVehiculos.Api.Modules.Categorias.DTOs;
using RentaVehiculos.Api.Modules.Categorias.Services;

namespace RentaVehiculos.Api.Modules.Categorias.Controllers;

[ApiController]
[Route("api/categorias")]
[Authorize]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _servicio;
    public CategoriasController(ICategoriaService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<List<CategoriaResponse>>> Listar() => Ok(await _servicio.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponse>> Obtener(int id) => Ok(await _servicio.ObtenerAsync(id));

    [HttpPost]
    public async Task<ActionResult<CategoriaResponse>> Crear(CategoriaRequest request)
    {
        var creada = await _servicio.CrearAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaResponse>> Actualizar(int id, CategoriaRequest request) =>
        Ok(await _servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }
}
