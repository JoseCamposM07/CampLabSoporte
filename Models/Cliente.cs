using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Apellido { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Correo { get; set; }

    [MaxLength(15)]
    public string? Telefono { get; set; }

    [MaxLength(200)]
    public string? Direccion { get; set; }

    // Relación con TicketSolicitud
    public List<TicketSolicitud> Solicitudes { get; set; } = new();
}