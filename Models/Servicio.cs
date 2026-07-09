using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del servicio es obligatorio"), MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descripcion { get; set; }

    public decimal CostoInicial { get; set; }

    // Relación con TicketServicioDetalle
    public List<TicketServicioDetalle> ServicioDetalles { get; set; } = new();
}