using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Models;

namespace CampLabSoporte.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;

    [BindProperty]
    public RegisterInputModel Input { get; set; } = new();

    public RegisterModel(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public void OnGet() {}

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();

        var nuevoUsuario = new Usuario
        {
            UserName = Input.Email,
            Email = Input.Email,
            Nombre = Input.Nombre,
            Apellido = Input.Apellido,
            PhoneNumber = Input.Telefono,
            Direccion = Input.Direccion,
            EmailConfirmed = true,
        };

        var resultado = await _userManager.CreateAsync(nuevoUsuario, Input.Password);

        if(resultado.Succeeded)
        {
            await _userManager.AddToRoleAsync(nuevoUsuario, "Cliente");

            await _signInManager.SignInAsync(nuevoUsuario, isPersistent: false);

            return RedirectToPage("/Index");
        }

        foreach(var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}