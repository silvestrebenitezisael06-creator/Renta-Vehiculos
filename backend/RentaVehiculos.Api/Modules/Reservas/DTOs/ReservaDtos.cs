using System.ComponentModel.DataAnnotations;

namespace RentaVehiculos.Api.Modules.Reservas.DTOs;

public class ReservaRequest : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo.")]
    public int VehiculoId { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateTime? FechaInicio { get; set; }

    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    public DateTime? FechaFin { get; set; }

    [RegularExpression("^(Activa|Finalizada|Cancelada)$", ErrorMessage = "El estado no es válido.")]
    public string Estado { get; set; } = "Activa";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaInicio.HasValue && FechaFin.HasValue && FechaFin.Value.Date <= FechaInicio.Value.Date)
            yield return new ValidationResult(
                "La fecha de fin debe ser posterior a la fecha de inicio.", new[] { nameof(FechaFin) });
    }
}

public record ReservaResponse(
    int Id, int ClienteId, string Cliente, int VehiculoId, string Vehiculo,
    DateTime FechaInicio, DateTime FechaFin, int Dias,
    decimal PrecioPorDia, decimal Total, string Estado);
