using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.EntityFrameworkCore;

namespace CampLabSoporte.Pages.TicketSolicitudes;

[Authorize(Roles = "Cliente,Técnico")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<Usuario> _userManager;

    public IList<TicketSolicitud> Tickets { get; set; } = default!;

    public IndexModel(ApplicationDbContext dbContext, UserManager<Usuario> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task OnGetAsync()
    {
        IQueryable<TicketSolicitud> query = _dbContext.TicketSolicitudes
            .Include(t => t.Usuario)
            .OrderByDescending(t => t.FechaSolicitud);

        // Si es solo Cliente (no Técnico), filtrar solo sus solicitudes
        if (User.IsInRole("Cliente") && !User.IsInRole("Técnico"))
        {
            string userId = _userManager.GetUserId(User)!;
            query = query.Where(t => t.UsuarioId == userId);
        }

        Tickets = await query.ToListAsync();
    }
}