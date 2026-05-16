using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class ModulosController : Controller
{
    private readonly ContextoSistema _context;

    public ModulosController(ContextoSistema context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var modulos = await _context.ModulosDinamicos
            .Include(m => m.Registros)
            .Include(m => m.Operaciones)
            .OrderBy(m => m.NombreModulo)
            .ToListAsync();
        return View(modulos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var modulo = await _context.ModulosDinamicos
            .Include(m => m.Registros)
            .Include(m => m.Operaciones)
            .FirstOrDefaultAsync(m => m.Id == id);
        return modulo is null ? NotFound() : View(modulo);
    }

    [Authorize(Roles = "Admin,Editor")]
    public IActionResult Crear()
    {
        return View(new ModuloFormularioVista
        {
            Campos =
            [
                new CampoModuloVista { NombreCampo = "nombre", Etiqueta = "Nombre", TipoCampo = "texto", Requerido = true },
                new CampoModuloVista { NombreCampo = "monto", Etiqueta = "Monto", TipoCampo = "numero" }
            ]
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ModuloFormularioVista model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var campos = model.Campos
            .Where(c => !string.IsNullOrWhiteSpace(c.NombreCampo))
            .ToDictionary(c => c.NombreCampo.Trim(), c => new CampoDinamico
            {
                NombreCampo = c.NombreCampo.Trim(),
                Etiqueta = string.IsNullOrWhiteSpace(c.Etiqueta) ? c.NombreCampo.Trim() : c.Etiqueta.Trim(),
                TipoCampo = string.IsNullOrWhiteSpace(c.TipoCampo) ? "texto" : c.TipoCampo.Trim(),
                Requerido = c.Requerido
            });

        var modulo = new ModuloDinamico
        {
            NombreModulo = model.NombreModulo,
            Descripcion = model.Descripcion,
            EsquemaCampos = campos
        };

        _context.ModulosDinamicos.Add(modulo);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Detalle), new { id = modulo.Id });
    }
}
