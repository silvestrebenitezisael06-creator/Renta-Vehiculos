using System.ComponentModel.DataAnnotations;

namespace RentaVehiculos.Api.Modules.Categorias.DTOs;

public class CategoriaRequest
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(60, ErrorMessage = "El nombre no puede superar los 60 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    public string? Descripcion { get; set; }
}

public record CategoriaResponse(int Id, string Nombre, string? Descripcion, int TotalVehiculos);
