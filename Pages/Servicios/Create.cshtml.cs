using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;

namespace CampLabSoporte.Pages.Servicios;

[Authorize(Roles = "Administrador")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    [BindProperty]
    public Servicio Servicio { get; set; } = default!;

    public CreateModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();

        _dbContext.Servicios.Add(Servicio);
        await _dbContext.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}