using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class ProductosController : Controller
{
    private readonly ContextoSistema _context;

    public ProductosController(ContextoSistema context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Productos.OrderBy(p => p.Codigo).ToListAsync());
    }

    [Authorize(Roles = "Admin,Editor")]
    public IActionResult Crear() => View(new Producto());

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto producto)
    {
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
