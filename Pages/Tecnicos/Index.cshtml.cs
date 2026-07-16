using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Models;
using Microsoft.AspNetCore.Identity;

namespace CampLabSoporte.Pages.Tecnicos;

[Authorize(Roles = "Administrador")]
public class IndexModel : PageModel
{
    private readonly UserManager<Usuario> _userManager;

    public IList<Usuario> Tecnicos { get; set; } = default!;

    public IndexModel(UserManager<Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task OnGetAsync()
    {
        Tecnicos = await _userManager.GetUsersInRoleAsync("Técnico");
    }
}