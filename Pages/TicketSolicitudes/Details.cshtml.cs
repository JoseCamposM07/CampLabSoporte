using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.EntityFrameworkCore;

namespace CampLabSoporte.Pages.TicketSolicitudes;

[Authorize(Roles = "Cliente,Técnico")]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public TicketSolicitud Ticket { get; set; } = default!;

    public DetailsModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _dbContext.TicketSolicitudes
            .Include(t => t.Usuario)
            .Include(t => t.TicketServicio)
                .ThenInclude(ts => ts.Tecnico)
            .Include(t => t.TicketServicio)
                .ThenInclude(ts => ts.Detalles)
                .ThenInclude(d => d.Servicio)
            .Include(t => t.Progresos.OrderBy(p => p.FechaActualización))
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null) return NotFound();

        Ticket = ticket;
        return Page();
    }

    public async Task<IActionResult> OnPostAddProgresoAsync(int id, string descripcion)
    {
        if (!User.IsInRole("Técnico")) return Forbid();

        var ticket = await _dbContext.TicketSolicitudes.FindAsync(id);
        if (ticket is null) return NotFound();

        if (string.IsNullOrWhiteSpace(descripcion))
        {
            TempData["Error"] = "La descripción de la nota es obligatoria";
            return RedirectToPage(new { id });
        }

        if (descripcion.Length > 500)
        {
            TempData["Error"] = "La descripción no puede exceder los 500 caracteres";
            return RedirectToPage(new { id });
        }

        var progreso = new Progreso
        {
            Descripcion = descripcion,
            TicketSolicitudId = id
        };

        _dbContext.Progresos.Add(progreso);
        await _dbContext.SaveChangesAsync();

        TempData["Exito"] = "Nota de progreso agregada correctamente";
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(int id, TicketsStatus nuevoStatus)
    {
        if (!User.IsInRole("Técnico")) return Forbid();

        var ticket = await _dbContext.TicketSolicitudes.FindAsync(id);
        if (ticket is null) return NotFound();

        ticket.Status = nuevoStatus;
        await _dbContext.SaveChangesAsync();

        TempData["Exito"] = "Status actualizado correctamente";
        return RedirectToPage(new { id });
    }
}
