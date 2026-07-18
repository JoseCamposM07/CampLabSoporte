using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.EntityFrameworkCore;

namespace CampLabSoporte.Pages.TicketServicios;

[Authorize(Roles = "Técnico")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<Usuario> _userManager;

    public TicketSolicitud TicketSolicitud { get; set; } = default!;
    public IList<Servicio> Servicios { get; set; } = default!;

    [BindProperty]
    public CreateTicketServicioModel Input { get; set; } = new();

    public CreateModel(ApplicationDbContext dbContext, UserManager<Usuario> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticketSolicitud = await _dbContext.TicketSolicitudes
            .Include(ts => ts.TicketServicio)
            .FirstOrDefaultAsync(ts => ts.Id == id);

        if (ticketSolicitud is null) return NotFound();

        if (ticketSolicitud.TicketServicio is not null)
        {
            TempData["Error"] = "Esta solicitud ya tiene un servicio registrado";
            return RedirectToPage("/TicketSolicitudes/Details", new { id });
        }

        TicketSolicitud = ticketSolicitud;

        Servicios = await _dbContext.Servicios.OrderBy(s => s.Nombre).ToListAsync();

        if (!Servicios.Any())
        {
            TempData["Error"] = "No hay servicios en el catálogo. Cree al menos uno antes de finalizar.";
            return RedirectToPage("/TicketSolicitudes/Details", new { id });
        }

        Input.TicketSolicitudId = id;
        Input.Detalles.Add(new DetalleItem());

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var ticketSolicitud = await _dbContext.TicketSolicitudes
            .Include(ts => ts.TicketServicio)
            .FirstOrDefaultAsync(ts => ts.Id == Input.TicketSolicitudId);

        if (ticketSolicitud is null) return NotFound();

        if (ticketSolicitud.TicketServicio is not null)
        {
            TempData["Error"] = "Esta solicitud ya tiene un servicio registrado";
            return RedirectToPage("/TicketSolicitudes/Details", new { id = Input.TicketSolicitudId });
        }

        var userId = _userManager.GetUserId(User)!;

        var ticketServicio = new TicketServicio
        {
            TicketSolicitudId = Input.TicketSolicitudId,
            FechaTermino = Input.FechaTermino is not null ? 
                            DateTime.SpecifyKind(Input.FechaTermino.Value, DateTimeKind.Utc) : 
                            DateTime.UtcNow,
            Total = Input.Total,
            TecnicoId = userId
        };

        _dbContext.TicketServicios.Add(ticketServicio);

        foreach (var detalle in Input.Detalles.Where(d => d.ServicioId > 0))
        {
            ticketServicio.Detalles.Add(new TicketServicioDetalle
            {
                ServicioId = detalle.ServicioId,
                Costo = detalle.Costo,
                Detalle = detalle.Detalle
            });
        }

        if (ticketSolicitud.Status != TicketsStatus.Entregado)
        {
            ticketSolicitud.Status = TicketsStatus.Entregado;
            TempData["Info"] = "La solicitud se ha marcado como Entregado automáticamente";
        }

        await _dbContext.SaveChangesAsync();

        TempData["Exito"] = "Servicio registrado correctamente";
        return RedirectToPage("./Index");
    }
}