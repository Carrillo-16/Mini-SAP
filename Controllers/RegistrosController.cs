using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class RegistrosController : Controller
{
    private readonly ContextoSistema _context;
    private readonly UserManager<UsuarioAplicacion> _userManager;

    public RegistrosController(ContextoSistema context, UserManager<UsuarioAplicacion> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int moduloId)
    {
        var modulo = await _context.ModulosDinamicos
            .Include(m => m.Registros.OrderByDescending(r => r.FechaCreacion))
            .FirstOrDefaultAsync(m => m.Id == moduloId);
        return modulo is null ? NotFound() : View(modulo);
    }

    [Authorize(Roles = "Admin,Editor,Vendedor")]
    public async Task<IActionResult> Crear(int moduloId)
    {
        var modulo = await _context.ModulosDinamicos.FindAsync(moduloId);
        if (modulo is null)
        {
            return NotFound();
        }

        ViewBag.Modulo = modulo;
        return View(new RegistroFormularioVista
        {
            ModuloId = modulo.Id,
            Valores = modulo.EsquemaCampos.Keys.ToDictionary(k => k, _ => string.Empty)
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor,Vendedor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(RegistroFormularioVista model)
    {
        var modulo = await _context.ModulosDinamicos.FindAsync(model.ModuloId);
        if (modulo is null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        var registro = new RegistroDinamico
        {
            ModuloDinamicoId = modulo.Id,
            UsuarioCreacionId = user?.Id,
            Datos = modulo.EsquemaCampos.Keys.ToDictionary(
                campo => campo,
                campo => model.Valores.TryGetValue(campo, out var valor) ? valor ?? string.Empty : string.Empty)
        };

        _context.RegistrosDinamicos.Add(registro);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { moduloId = modulo.Id });
    }
}
