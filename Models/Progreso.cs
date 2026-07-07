using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class Progreso
{
    public int Id { get; set; }

    public DateTime FechaActualización { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    // Relación con TicketSolicitud
    public int TicketSolicitudId { get; set; }

    public TicketSolicitud TicketSolicitud { get; set; } = null!;
}