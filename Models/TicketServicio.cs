using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class TicketServicio
{
    public int Id { get; set; }

    public DateTime? FechaTermino { get; set; }

    public decimal Total { get; set; } = 0.00m;

    // Relación con TicketSolicitud
    public int TicketSolicitudId { get; set; }

    public TicketSolicitud TicketSolicitud { get; set; } = null!;

    // Relación con Técnico
    public int TecnicoId { get; set; }
    public Tecnico Tecnico { get; set; } = null!;

    // Relación con TicketServicioDetalle
    public List<TicketServicioDetalle> Detalles { get; set; } = new();
}