using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CampLabSoporte.Data;
using CampLabSoporte.Models;

namespace CampLabSoporte.Pages.Servicios;

[Authorize(Roles = "Administrador")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IList<Servicio> Servicios { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Servicios = await _dbContext.Servicios.OrderBy(s => s.Nombre).ToListAsync();
    }
}