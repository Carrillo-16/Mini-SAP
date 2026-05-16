using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize(Roles = "Admin")]
public class UsuariosController : Controller
{
    private readonly UserManager<UsuarioAplicacion> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuariosController(UserManager<UsuarioAplicacion> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = new List<UsuarioListadoVista>();
        var users = await _userManager.Users
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            usuarios.Add(new UsuarioListadoVista
            {
                Id = user.Id,
                NombreCompleto = user.NombreCompleto,
                Correo = user.Email ?? string.Empty,
                Roles = string.Join(", ", roles)
            });
        }

        return View(usuarios);
    }

    public IActionResult Crear()
    {
        ViewBag.Roles = _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToList();
        return View(new CrearUsuarioVista());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearUsuarioVista model)
    {
        ViewBag.Roles = _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToList();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new UsuarioAplicacion
        {
            UserName = model.Correo,
            Email = model.Correo,
            EmailConfirmed = true,
            NombreCompleto = model.NombreCompleto
        };

        var result = await _userManager.CreateAsync(user, model.Contrasena);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, model.Rol);
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }
}
