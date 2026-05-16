using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class VentasController : Controller
{
    private readonly ContextoSistema _context;
    private readonly UserManager<UsuarioAplicacion> _userManager;

    public VentasController(ContextoSistema context, UserManager<UsuarioAplicacion> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Detalles)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();
        return View(ventas);
    }

    [Authorize(Roles = "Admin,Editor,Vendedor")]
    public async Task<IActionResult> Crear()
    {
        await CargarCombos();
        return View(new VentaFormularioVista
        {
            Detalles = [new DetalleVentaFormularioVista()]
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor,Vendedor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(VentaFormularioVista model)
    {
        await CargarCombos();
        var detallesValidos = model.Detalles.Where(d => d.ProductoId > 0 && d.Cantidad > 0).ToList();
        if (detallesValidos.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Agregue al menos un producto.");
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        var venta = new Venta
        {
            ClienteId = model.ClienteId,
            UsuarioId = user?.Id ?? string.Empty,
            NumeroVenta = $"V-{DateTime.UtcNow:yyyyMMddHHmmss}"
        };

        foreach (var detalleVista in detallesValidos)
        {
            var producto = await _context.Productos.FindAsync(detalleVista.ProductoId);
            if (producto is null)
            {
                continue;
            }

            var subtotal = detalleVista.Cantidad * producto.PrecioVenta;
            producto.Existencia -= detalleVista.Cantidad;
            venta.Detalles.Add(new DetalleVenta
            {
                ProductoId = producto.Id,
                Cantidad = detalleVista.Cantidad,
                PrecioUnitario = producto.PrecioVenta,
                Subtotal = subtotal
            });
            venta.Total += subtotal;
        }

        _context.Ventas.Add(venta);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombos()
    {
        ViewBag.Clientes = await _context.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync();
        ViewBag.Productos = await _context.Productos.Where(p => p.Activo).OrderBy(p => p.Nombre).ToListAsync();
    }
}
