using System.ComponentModel.DataAnnotations;

namespace MiniSAP_ERP_UMG.Models;

public class LoginVista
{
    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = string.Empty;

    public bool Recordarme { get; set; }
}

public class CrearUsuarioVista
{
    [Required]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = "Admin123*";

    [Required]
    public string Rol { get; set; } = "Viewer";
}

public class UsuarioListadoVista
{
    public string Id { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Roles { get; set; } = string.Empty;
}

public class CampoModuloVista
{
    public string NombreCampo { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public string TipoCampo { get; set; } = "texto";
    public bool Requerido { get; set; }
}

public class ModuloFormularioVista
{
    public int Id { get; set; }

    [Required]
    public string NombreModulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;
    public List<CampoModuloVista> Campos { get; set; } = new();
}

public class RegistroFormularioVista
{
    public int ModuloId { get; set; }
    public Dictionary<string, string> Valores { get; set; } = new();
}

public class OperacionFormularioVista
{
    public int ModuloDinamicoId { get; set; }

    [Required]
    public string NombreOperacion { get; set; } = string.Empty;

    public string ColumnasSeparadas { get; set; } = string.Empty;
    public string NombreResultado { get; set; } = "Total";
    public string Expresion { get; set; } = string.Empty;
}

public class ResultadoOperacionVista
{
    public OperacionDinamica Operacion { get; set; } = new();
    public List<Dictionary<string, string>> Filas { get; set; } = new();
}

public class VentaFormularioVista
{
    public int? ClienteId { get; set; }
    public List<DetalleVentaFormularioVista> Detalles { get; set; } = new();
}

public class DetalleVentaFormularioVista
{
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; } = 1;
}
