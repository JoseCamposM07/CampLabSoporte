using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Models;

public class Usuario : IdentityUser
{
    [Required, MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Apellido { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Direccion { get; set; }

    // Relación con TicketSolicitud (cuando el usuario sea "cliente")
    public List<TicketSolicitud> Solicitudes { get; set; } = new();

    // Relación con TicketServicio (cuando el usuario sea "técnico")
    public List<TicketServicio> ServiciosRealizados { get; set; } = new();
}