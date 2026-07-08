using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class TicketSolicitud
{
    public int Id { get; set; }

    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Dispositivo { get; set; } = string.Empty;

    public TicketsStatus Status { get; set; } = TicketsStatus.Recibido;

    // Relación con Usuario (cliente)
    public string UsuarioId { get; set; } = string.Empty;
    
    public Usuario Usuario { get; set; } = null!;

    // Relación con TicketServicio
    public TicketServicio TicketServicio { get; set; } = null!;

    // Relación con Progreso
    public List<Progreso> Progresos { get; set; } = new();
}