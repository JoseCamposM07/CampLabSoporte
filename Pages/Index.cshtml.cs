using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;

namespace CampLabSoporte.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<Usuario> _userManager;

    public IList<Servicio> Servicios { get; set; } = default!;
    public IList<Usuario> Tecnicos { get; set; } = default!;

    public IndexModel(ApplicationDbContext dbContext, UserManager<Usuario> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task OnGetAsync()
    {
        Servicios = await _dbContext.Servicios.OrderBy(s => s.Nombre).ToListAsync();

        Tecnicos = await _userManager.GetUsersInRoleAsync("Técnico");
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        return RedirectToPage();
    }
}
