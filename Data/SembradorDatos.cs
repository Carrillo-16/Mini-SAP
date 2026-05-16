using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Data;

public static class SembradorDatos
{
    public static async Task CargarDatosIniciales(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<UsuarioAplicacion>>();
        var context = services.GetRequiredService<ContextoSistema>();

        string[] roles = ["Admin", "Editor", "Viewer", "Vendedor"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var admin = await userManager.FindByEmailAsync("admin@umg.com");
        if (admin is null)
        {
            admin = new UsuarioAplicacion
            {
                UserName = "admin@umg.com",
                Email = "admin@umg.com",
                EmailConfirmed = true,
                NombreCompleto = "Administrador Mini-SAP"
            };
            await userManager.CreateAsync(admin, "Admin123*");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await context.Clientes.AnyAsync())
        {
            context.Clientes.Add(new Cliente
            {
                Nit = "CF",
                Nombre = "Consumidor Final",
                Telefono = "0000-0000",
                Direccion = "Ciudad de Guatemala"
            });
        }

        if (!await context.Productos.AnyAsync())
        {
            context.Productos.AddRange(
                new Producto { Codigo = "P-001", Nombre = "Servicio de consultoria", Descripcion = "Servicio academico de muestra", PrecioVenta = 350, Existencia = 50 },
                new Producto { Codigo = "P-002", Nombre = "Licencia de software", Descripcion = "Producto digital de prueba", PrecioVenta = 125, Existencia = 100 },
                new Producto { Codigo = "P-003", Nombre = "Soporte tecnico", Descripcion = "Bolsa de horas", PrecioVenta = 200, Existencia = 30 }
            );
        }

        if (!await context.ModulosDinamicos.AnyAsync())
        {
            var moduloVentas = new ModuloDinamico
            {
                NombreModulo = "Ventas dinamicas",
                Descripcion = "Modulo inicial para registrar operaciones academicas de ventas",
                EsquemaCampos = new Dictionary<string, CampoDinamico>
                {
                    ["cliente"] = new() { NombreCampo = "cliente", Etiqueta = "Cliente", TipoCampo = "texto", Requerido = true },
                    ["producto"] = new() { NombreCampo = "producto", Etiqueta = "Producto", TipoCampo = "texto", Requerido = true },
                    ["cantidad"] = new() { NombreCampo = "cantidad", Etiqueta = "Cantidad", TipoCampo = "numero", Requerido = true },
                    ["precio"] = new() { NombreCampo = "precio", Etiqueta = "Precio", TipoCampo = "numero", Requerido = true }
                },
                Operaciones =
                [
                    new OperacionDinamica
                    {
                        NombreOperacion = "Calculo de total",
                        ColumnasVisibles = ["cliente", "producto", "cantidad", "precio"],
                        Formulas = [new FormulaDinamica { NombreResultado = "total", Expresion = "cantidad * precio" }]
                    }
                ]
            };

            moduloVentas.Registros.Add(new RegistroDinamico
            {
                UsuarioCreacionId = admin.Id,
                Datos = new Dictionary<string, string>
                {
                    ["cliente"] = "Consumidor Final",
                    ["producto"] = "Servicio de consultoria",
                    ["cantidad"] = "2",
                    ["precio"] = "350"
                }
            });

            context.ModulosDinamicos.Add(moduloVentas);
        }

        await context.SaveChangesAsync();
    }
}
