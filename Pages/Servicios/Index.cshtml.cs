using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var servicio = await _dbContext.Servicios.FindAsync(id);

        if(servicio is not null)
        {
            string nombre = servicio.Nombre;
            _dbContext.Servicios.Remove(servicio);
            await _dbContext.SaveChangesAsync();

            TempData["Exito"] = $"El servicio {nombre} ha sido eliminado.";
        }

        return RedirectToPage("./Index");
    }
}