#nullable enable
using System.Globalization;

namespace SistemaTienda.Core;

/// <summary>
/// Lectura de importes y porcentajes capturados por el usuario. Se interpreta
/// siempre igual, sin depender de la región de Windows: el punto es el separador
/// decimal y la coma también se acepta. Así "200.00" nunca se convierte en 20,000
/// en una PC configurada con punto de miles.
/// </summary>
public static class NumeroUsuario
{
    /// <summary>Devuelve null si el texto no es un número válido.</summary>
    public static decimal? LeerDecimal(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        var limpio = texto
            .Replace("%", string.Empty)
            .Replace("$", string.Empty)
            .Replace(" ", string.Empty)
            .Replace(",", ".");

        if (!decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var valor))
            return null;

        return valor;
    }
}
