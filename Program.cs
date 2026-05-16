using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Data;
using MiniSAP_ERP_UMG.Models;
using MiniSAP_ERP_UMG.Services;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var cadenaConexion = builder.Configuration.GetConnectionString("ConexionPrincipal")
    ?? throw new InvalidOperationException("No se encontro la cadena de conexion ConexionPrincipal.");

var dataSourceBuilder = new NpgsqlDataSourceBuilder(cadenaConexion);
dataSourceBuilder.EnableDynamicJson();
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<ContextoSistema>(options => options.UseNpgsql(dataSource));

builder.Services
    .AddIdentity<UsuarioAplicacion, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 6;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ContextoSistema>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/Login";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
});

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "DataProtectionKeys")));

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ServicioFormulas>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Cuenta/Error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<ContextoSistema>();
        await context.Database.MigrateAsync();
        await SembradorDatos.CargarDatosIniciales(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine("No fue posible migrar o sembrar la base de datos PostgreSQL.");
        Console.WriteLine("Revise appsettings.json y confirme que PostgreSQL este activo en localhost:5432.");
        Console.WriteLine(ex.Message);
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Modulos}/{action=Index}/{id?}");

app.Run();
