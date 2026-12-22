using System.ComponentModel.DataAnnotations;

namespace RentaVehiculos.Api.Modules.Vehiculos.DTOs;

public class VehiculoRequest
{
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50, ErrorMessage = "La marca no puede superar los 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El modelo no puede superar los 50 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Range(1990, 2100, ErrorMessage = "El año debe estar entre 1990 y 2100.")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(15, ErrorMessage = "La placa no puede superar los 15 caracteres.")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "El color es obligatorio.")]
    [StringLength(30, ErrorMessage = "El color no puede superar los 30 caracteres.")]
    public string Color { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "El precio por día debe ser mayor que cero.")]
    public decimal PrecioPorDia { get; set; }

    [RegularExpression("^(Disponible|Mantenimiento)$", ErrorMessage = "El estado debe ser Disponible o Mantenimiento.")]
    public string Estado { get; set; } = "Disponible";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    public int CategoriaId { get; set; }
}

public record VehiculoResponse(
    int Id, string Marca, string Modelo, int Anio, string Placa, string Color,
    decimal PrecioPorDia, string Estado, int CategoriaId, string Categoria);
