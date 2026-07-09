using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Models;

namespace CampLabSoporte.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<Usuario> _signInManager;

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    public LoginModel(SignInManager<Usuario> signInManager)
    {
        _signInManager = signInManager;
    }

    public void OnGet() {}

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if(!ModelState.IsValid) return Page();

        var resultado = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, true);

        if(resultado.Succeeded)
        {
            return LocalRedirect(returnUrl);
        }

        if(resultado.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Cuenta bloqueada");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "Credenciales incorrectas. Verifique!");
        return Page();
    }
}