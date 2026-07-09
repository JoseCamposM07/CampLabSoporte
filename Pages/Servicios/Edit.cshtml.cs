using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace CampLabSoporte.Pages.Servicios;

[Authorize(Roles = "Administrador")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    [BindProperty]
    public Servicio Servicio { get; set; } = default!;

    public EditModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    private bool ServicioExists(int id)
    {
        return _dbContext.Servicios.Any(s => s.Id == id);
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if(id is null) return NotFound();

        var servicio = await _dbContext.Servicios.FirstOrDefaultAsync(s => s.Id == id);

        if(servicio is null) return NotFound();

        Servicio = servicio;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();

        _dbContext.Attach(Servicio).State = EntityState.Modified;

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if(!ServicioExists(Servicio.Id)) 
                return NotFound();
            else 
                throw;
        }

        return RedirectToPage("./Index");
    }
}