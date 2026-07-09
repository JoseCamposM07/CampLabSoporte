using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Models;

namespace CampLabSoporte.Pages;

public class IndexModel : PageModel
{
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;

    public Usuario? UsuarioActual { get; set; }

    public IndexModel(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;    
    }

    public async Task OnGetAsync()
    {
        if(_signInManager.IsSignedIn(User))
        {
            UsuarioActual = await _userManager.GetUserAsync(User);
        }
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
