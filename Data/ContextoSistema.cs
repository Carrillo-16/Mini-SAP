using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniSAP_ERP_UMG.Models;

namespace MiniSAP_ERP_UMG.Data;

public class ContextoSistema : IdentityDbContext<UsuarioAplicacion>
{
    public ContextoSistema(DbContextOptions<ContextoSistema> options) : base(options)
    {
    }

    public DbSet<ModuloDinamico> ModulosDinamicos => Set<ModuloDinamico>();
    public DbSet<RegistroDinamico> RegistrosDinamicos => Set<RegistroDinamico>();
    public DbSet<OperacionDinamica> OperacionesDinamicas => Set<OperacionDinamica>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ModuloDinamico>().Property(m => m.EsquemaCampos).HasColumnType("jsonb");
        builder.Entity<RegistroDinamico>().Property(r => r.Datos).HasColumnType("jsonb");
        builder.Entity<OperacionDinamica>().Property(o => o.ColumnasVisibles).HasColumnType("jsonb");
        builder.Entity<OperacionDinamica>().Property(o => o.Formulas).HasColumnType("jsonb");

        builder.Entity<Producto>().Property(p => p.PrecioVenta).HasPrecision(18, 2);
        builder.Entity<Producto>().Property(p => p.Existencia).HasPrecision(18, 2);
        builder.Entity<Venta>().Property(v => v.Total).HasPrecision(18, 2);
        builder.Entity<DetalleVenta>().Property(d => d.Cantidad).HasPrecision(18, 2);
        builder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
        builder.Entity<DetalleVenta>().Property(d => d.Subtotal).HasPrecision(18, 2);

        builder.Entity<Producto>().HasIndex(p => p.Codigo).IsUnique();
        builder.Entity<Venta>().HasIndex(v => v.NumeroVenta).IsUnique();
    }
}
