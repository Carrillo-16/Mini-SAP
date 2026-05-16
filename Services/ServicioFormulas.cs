using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MiniSAP_ERP_UMG.Services;

public class ServicioFormulas
{
    public decimal Evaluar(string expresion, Dictionary<string, string> datos)
    {
        var expresionEvaluable = expresion;

        foreach (var dato in datos)
        {
            var valor = NormalizarNumero(dato.Value);
            expresionEvaluable = Regex.Replace(
                expresionEvaluable,
                $@"\b{Regex.Escape(dato.Key)}\b",
                valor.ToString(CultureInfo.InvariantCulture),
                RegexOptions.IgnoreCase);
        }

        var resultado = new DataTable().Compute(expresionEvaluable, null);
        return Convert.ToDecimal(resultado, CultureInfo.InvariantCulture);
    }

    private static decimal NormalizarNumero(string valor)
    {
        if (decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out var invariant))
        {
            return invariant;
        }

        if (decimal.TryParse(valor, NumberStyles.Any, new CultureInfo("es-GT"), out var local))
        {
            return local;
        }

        return 0;
    }
}
