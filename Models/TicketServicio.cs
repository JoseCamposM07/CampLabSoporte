using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class TicketServicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La fecha de término es obligatoria")]
    public DateTime? FechaTermino { get; set; }

    [Required(ErrorMessage = "El precio total es obligatorio")]
    public decimal Total { get; set; } = 0.00m;

    // Relación con TicketSolicitud
    public int TicketSolicitudId { get; set; }

    public TicketSolicitud TicketSolicitud { get; set; } = null!;

    // Relación con Usuario (técnico)
    public string TecnicoId { get; set; } = string.Empty;
    public Usuario Tecnico { get; set; } = null!;

    // Relación con TicketServicioDetalle
    public List<TicketServicioDetalle> Detalles { get; set; } = new();
}