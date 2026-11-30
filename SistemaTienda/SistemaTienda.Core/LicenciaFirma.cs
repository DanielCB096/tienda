using System.Text.Json;
using SistemaMaestro.Core.Licensing;

namespace SistemaTienda.Core;

/// <summary>
/// Adaptador de POSale sobre el núcleo compartido de licencias. Mantiene el
/// formato y la API actuales para no invalidar licencias ya emitidas: el payload
/// se sigue serializando con los nombres en español y la firma la hace el núcleo.
/// </summary>
public static class LicenciaFirma
{
    public const string Producto = "POSale";

    private static readonly JsonSerializerOptions OpcionesPayload = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public static string Crear(Licencia licencia, string clavePrivadaPem)
    {
        ArgumentNullException.ThrowIfNull(licencia);
        Validar(licencia);

        // Se firma el JSON legado (producto, cajas, soporteHasta) para que una
        // instalación anterior de POSale pueda seguir leyendo la licencia.
        var payload = JsonSerializer.Serialize(licencia, OpcionesPayload);
        return LicenseCodec.CreateFromJson(payload, clavePrivadaPem);
    }

    public static bool LeerYVerificar(string contenido, string clavePublicaPem,
        out Licencia licencia, out string error)
    {
        var resultado = LicenseCodec.Verify(contenido, clavePublicaPem, Producto);
        if (!resultado.IsValid || resultado.License is null)
        {
            licencia = null;
            error = resultado.Error;
            return false;
        }

        var datos = resultado.License;
        licencia = new Licencia
        {
            Version = datos.Version,
            Producto = datos.Product,
            Cliente = datos.Customer,
            LicenciaId = datos.LicenseId,
            Emitida = datos.Issued.ToDateTime(TimeOnly.MinValue),
            Tipo = datos.Type,
            Cajas = datos.Seats,
            SoporteHasta = datos.SupportUntil?.ToDateTime(TimeOnly.MinValue),
            Notas = datos.Notes
        };
        error = string.Empty;
        return true;
    }

    private static void Validar(Licencia licencia)
    {
        if (string.IsNullOrWhiteSpace(licencia.Cliente))
            throw new ArgumentException("La licencia requiere un cliente", nameof(licencia));

        if (string.IsNullOrWhiteSpace(licencia.LicenciaId))
            throw new ArgumentException("La licencia requiere un folio", nameof(licencia));

        if (licencia.Cajas <= 0)
            throw new ArgumentException("La licencia debe permitir al menos una caja", nameof(licencia));

        licencia.Producto = Producto;
        licencia.Cliente = licencia.Cliente.Trim();
        licencia.LicenciaId = licencia.LicenciaId.Trim();
        licencia.Tipo = string.IsNullOrWhiteSpace(licencia.Tipo) ? "Perpetua" : licencia.Tipo.Trim();
    }
}
