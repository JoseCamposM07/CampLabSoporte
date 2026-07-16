using System.ComponentModel.DataAnnotations;

namespace CampLabSoporte.Pages.TicketSolicitudes;

public class CreateTicketModel
{
    [Required(ErrorMessage = "El dispositivo es obligatorio")]
    [MaxLength(100, ErrorMessage = "El dispositivo no puede exceder los 100 caracteres")]
    [Display(Name = "Dispositivo")]
    public string Dispositivo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del problema es obligatoria")]
    [MaxLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
    [Display(Name = "Descripción del problema")]
    public string Descripcion { get; set; } = string.Empty;
}
