using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.AspNetCore.Identity;

namespace CampLabSoporte.Pages.Tecnicos;

[Authorize(Roles = "Administrador")]
public class RegisterModel : PageModel
{
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;

    [BindProperty]
    public RegisterTecnicoModel Input { get; set; } = new();

    public RegisterModel(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public void OnGet(){}

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid) return Page();

        var nuevoTecnico = new Usuario
        {
            UserName = Input.Email,
            Email = Input.Email,
            Nombre = Input.Nombre,
            Apellido = Input.Apellido,
            PhoneNumber = Input.Telefono,
            Direccion = Input.Direccion,
            EmailConfirmed = true
        };

        var resultado = await _userManager.CreateAsync(nuevoTecnico, Input.Password);

        if(resultado.Succeeded)
        {
            await _userManager.AddToRoleAsync(nuevoTecnico, "Técnico");

            return RedirectToPage("./Index");
        }

        foreach(var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}