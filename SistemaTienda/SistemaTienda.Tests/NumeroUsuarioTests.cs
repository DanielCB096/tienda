using System.Globalization;
using SistemaTienda.Core;
using Xunit;

namespace SistemaTienda.Tests;

/// <summary>
/// Regresión: la captura de importes no debe depender de la región de Windows.
/// Con cultura es-ES el punto es separador de miles y "200.00" se leía como 20,000.
/// </summary>
public class NumeroUsuarioTests
{
    [Theory]
    [InlineData("200", 200)]
    [InlineData("200.00", 200)]
    [InlineData("3.5", 3.5)]
    [InlineData("3,5", 3.5)]
    [InlineData("16.00", 16)]
    [InlineData("0.50", 0.5)]
    [InlineData(" 200.00 ", 200)]
    public void Lee_igual_en_cualquier_region(string texto, decimal esperado)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            foreach (var cultura in new[] { "es-MX", "es-ES", "en-US", "de-DE", "fr-FR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultura);
                Assert.Equal(esperado, NumeroUsuario.LeerDecimal(texto));
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("12,34.50")]
    public void Rechaza_texto_invalido(string texto)
    {
        Assert.Null(NumeroUsuario.LeerDecimal(texto));
    }
}
