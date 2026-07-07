using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class TicketServicioDetalle
{
    public int Id { get; set; }

    public decimal Costo { get; set; }

    [MaxLength(250)]
    public string? Detalle { get; set; }

    // Relación con TicketServicio
    public int TicketServicioId { get; set; }

    public TicketServicio TicketServicio { get; set; } = null!;

    // Relación con Servicio
    public int ServicioId { get; set; }

    public Servicio Servicio { get; set; } = null!;
}