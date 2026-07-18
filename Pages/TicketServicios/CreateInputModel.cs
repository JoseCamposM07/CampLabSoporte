using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Pages.TicketServicios;

public class CreateTicketServicioModel
{
    public int TicketSolicitudId { get; set; }

    [Display(Name = "Fecha de término")]
    public DateTime? FechaTermino { get; set; }

    [Required(ErrorMessage = "El total es obligatorio")]
    [Range(0, 9999999.99, ErrorMessage = "El total debe ser un valor positivo")]
    [Display(Name = "Precio Total")]
    public decimal Total { get; set; }

    public List<DetalleItem> Detalles { get; set; } = new();
}

public class DetalleItem
{
    public int ServicioId { get; set; }
    public decimal Costo { get; set; }
    public string? Detalle { get; set; }
}
