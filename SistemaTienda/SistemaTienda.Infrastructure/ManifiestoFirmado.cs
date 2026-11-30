using SistemaMaestro.Core.Updates;

namespace SistemaTienda.Infrastructure;

/// <summary>
/// Adaptador de POSale sobre el manifiesto firmado del núcleo. Mantiene
/// <see cref="ManifiestoSistema"/> para el empaquetador local y agrega la
/// verificación de firma, URL, hash y decisión de actualización.
/// </summary>
public sealed class ManifiestoFirmado
{
    public ManifiestoSistema Sistema { get; init; } = new();
    public string PaqueteUrl { get; init; } = string.Empty;
    public string Sha256 { get; init; } = string.Empty;
    public string Canal { get; init; } = string.Empty;
    public string Notas { get; init; } = string.Empty;

    public UpdateDecision Evaluar(string versionInstalada, int esquemaInstalado) =>
        ManifestEvaluator.Evaluate(
            new VersionManifest
            {
                Product = "posale",
                AppVersion = Sistema.VersionApp,
                SchemaVersion = Sistema.VersionEsquema,
                ReleasedAt = DateOnly.FromDateTime(Sistema.Generado),
                PackageUrl = PaqueteUrl,
                Sha256 = Sha256,
                Channel = Canal,
                Notes = Notas
            },
            versionInstalada,
            esquemaInstalado);

    public static ManifiestoFirmado Leer(string contenido, string clavePublicaPem)
    {
        var verificacion = ManifestCodec.Verify(contenido, clavePublicaPem, "posale");
        if (!verificacion.IsValid || verificacion.Manifest is null)
        {
            throw new InvalidDataException(verificacion.Error);
        }

        return Desde(verificacion.Manifest);
    }

    public static ManifiestoFirmado LeerArchivo(string ruta, string clavePublicaPem)
    {
        if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
            throw new FileNotFoundException("No existe el manifiesto firmado.", ruta);

        return Leer(File.ReadAllText(ruta), clavePublicaPem);
    }

    private static ManifiestoFirmado Desde(VersionManifest manifiesto) => new()
    {
        Sistema = new ManifiestoSistema
        {
            Producto = "SistemaTienda",
            VersionApp = manifiesto.AppVersion,
            VersionEsquema = manifiesto.SchemaVersion,
            Generado = manifiesto.ReleasedAt.ToDateTime(TimeOnly.MinValue)
        },
        PaqueteUrl = manifiesto.PackageUrl,
        Sha256 = manifiesto.Sha256,
        Canal = manifiesto.Channel,
        Notas = manifiesto.Notes
    };
}
