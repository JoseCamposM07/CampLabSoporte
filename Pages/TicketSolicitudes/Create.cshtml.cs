using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CampLabSoporte.Data;
using CampLabSoporte.Models;
using Microsoft.AspNetCore.Identity;

namespace CampLabSoporte.Pages.TicketSolicitudes;

[Authorize(Roles = "Cliente")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<Usuario> _userManager;

    [BindProperty]
    public CreateTicketModel Input { get; set; } = new();

    public CreateModel(ApplicationDbContext dbContext, UserManager<Usuario> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        string userId = _userManager.GetUserId(User)!;

        var solicitud = new TicketSolicitud
        {
            Dispositivo = Input.Dispositivo,
            Descripcion = Input.Descripcion,
            UsuarioId = userId
        };

        _dbContext.TicketSolicitudes.Add(solicitud);
        await _dbContext.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
