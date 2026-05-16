using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly ContextoSistema _context;

    public ClientesController(ContextoSistema context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Clientes.OrderBy(c => c.Nombre).ToListAsync());
    }

    [Authorize(Roles = "Admin,Editor,Vendedor")]
    public IActionResult Crear() => View(new Cliente());

    [HttpPost]
    [Authorize(Roles = "Admin,Editor,Vendedor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Cliente cliente)
    {
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
