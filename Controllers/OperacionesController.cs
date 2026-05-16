using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;
using MiniSAP_ERP_UMG.Services;

namespace MiniSAP_ERP_UMG.Controllers;

[Authorize]
public class OperacionesController : Controller
{
    private readonly ContextoSistema _context;
    private readonly ServicioFormulas _formulas;

    public OperacionesController(ContextoSistema context, ServicioFormulas formulas)
    {
        _context = context;
        _formulas = formulas;
    }

    public async Task<IActionResult> Index()
    {
        var operaciones = await _context.OperacionesDinamicas
            .Include(o => o.Modulo)
            .OrderBy(o => o.NombreOperacion)
            .ToListAsync();
        return View(operaciones);
    }

    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> Crear(int? moduloId)
    {
        ViewBag.Modulos = await _context.ModulosDinamicos.OrderBy(m => m.NombreModulo).ToListAsync();
        return View(new OperacionFormularioVista { ModuloDinamicoId = moduloId ?? 0 });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(OperacionFormularioVista model)
    {
        ViewBag.Modulos = await _context.ModulosDinamicos.OrderBy(m => m.NombreModulo).ToListAsync();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var operacion = new OperacionDinamica
        {
            ModuloDinamicoId = model.ModuloDinamicoId,
            NombreOperacion = model.NombreOperacion,
            ColumnasVisibles = Separar(model.ColumnasSeparadas),
            Formulas = [new FormulaDinamica { NombreResultado = model.NombreResultado, Expresion = model.Expresion }]
        };

        _context.OperacionesDinamicas.Add(operacion);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Detalle), new { id = operacion.Id });
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var operacion = await _context.OperacionesDinamicas
            .Include(o => o.Modulo)
            .ThenInclude(m => m!.Registros)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (operacion is null || operacion.Modulo is null)
        {
            return NotFound();
        }

        var filas = new List<Dictionary<string, string>>();
        foreach (var registro in operacion.Modulo.Registros)
        {
            var fila = new Dictionary<string, string>();
            foreach (var columna in operacion.ColumnasVisibles)
            {
                fila[columna] = registro.Datos.TryGetValue(columna, out var valor) ? valor : string.Empty;
            }

            foreach (var formula in operacion.Formulas)
            {
                try
                {
                    fila[formula.NombreResultado] = _formulas.Evaluar(formula.Expresion, registro.Datos).ToString("0.##");
                }
                catch
                {
                    fila[formula.NombreResultado] = "Error";
                }
            }

            filas.Add(fila);
        }

        return View(new ResultadoOperacionVista { Operacion = operacion, Filas = filas });
    }

    private static List<string> Separar(string valor) =>
        valor.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
