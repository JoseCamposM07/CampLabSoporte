using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace CampLabSoporte.Pages.TicketServicios;

[Authorize(Roles = "Cliente,Técnico")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<Usuario> _userManager;

    public IList<TicketServicio> Tickets { get; set; } = default!;

    public IndexModel(ApplicationDbContext dbContext, UserManager<Usuario> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task OnGetAsync()
    {
        IQueryable<TicketServicio> query = _dbContext.TicketServicios
            .Include(tserv => tserv.TicketSolicitud)
                .ThenInclude(tsol => tsol.Usuario)
            .Include(tserv => tserv.Tecnico)
            .OrderByDescending(tserv => tserv.FechaTermino);

        if (User.IsInRole("Cliente") && !User.IsInRole("Técnico"))
        {
            string userId = _userManager.GetUserId(User)!;
            query = query.Where(tserv => tserv.TicketSolicitud.UsuarioId == userId);
        }

        Tickets = await query.ToListAsync();
    }
}