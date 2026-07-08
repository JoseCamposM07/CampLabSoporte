using Microsoft.AspNetCore.Identity;
using CampLabSoporte.Models;

namespace CampLabSoporte.Data;

public static class DbInitializer
{
    public static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();

        string[] Roles = {"Administrador", "Técnico", "Cliente"};

        foreach(string rol in Roles)
        {
            bool rolExiste = await roleManager.RoleExistsAsync(rol);
            if(!rolExiste)
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        string correo = "admin@camplab.com";
        var usuario = await userManager.FindByEmailAsync(correo);

        if(usuario is null)
        {
            usuario = new Usuario
            {
                UserName = correo,
                Email = correo,
                Nombre = "José",
                Apellido = "Campos",
                Direccion = "Aguascalientes, Ags.",
                PhoneNumber = "4491234567",
                EmailConfirmed = true,
            };

            var status = await userManager.CreateAsync(usuario, "JcAdmin_07");
            if(status.Succeeded)
            {
                await userManager.AddToRoleAsync(usuario, "Técnico");
                await userManager.AddToRoleAsync(usuario, "Administrador");
            }
        }
    }
}