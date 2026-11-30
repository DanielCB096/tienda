using System.Security.Cryptography;
using System.Text.Json;
using SistemaMaestro.Core.Updates;
using SistemaTienda.Infrastructure;

namespace SistemaTienda.Tests;

public sealed class ManifiestoFirmadoTests
{
    private const string Sha = "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";

    private static (RSA Llave, string Privada, string Publica) CrearLlave()
    {
        var rsa = RSA.Create(3072);
        return (rsa, rsa.ExportRSAPrivateKeyPem(), rsa.ExportSubjectPublicKeyInfoPem());
    }

    private static VersionManifest Manifiesto(string product = "posale") => new()
    {
        Product = product,
        AppVersion = "1.2.3",
        SchemaVersion = 17,
        ReleasedAt = new DateOnly(2026, 11, 30),
        PackageUrl = "https://example.com/posale-1.2.3.zip",
        Sha256 = Sha,
        Channel = "stable",
        Notes = "Prueba de integración"
    };

    [Fact]
    public void ManifiestoFirmado_SeVerificaYAdapta()
    {
        var (llave, privada, publica) = CrearLlave();
        using var _ = llave;
        var contenido = ManifestCodec.Create(Manifiesto(), privada);

        var leido = ManifiestoFirmado.Leer(contenido, publica);

        Assert.Equal("SistemaTienda", leido.Sistema.Producto);
        Assert.Equal("1.2.3", leido.Sistema.VersionApp);
        Assert.Equal(17, leido.Sistema.VersionEsquema);
        Assert.Equal("https://example.com/posale-1.2.3.zip", leido.PaqueteUrl);
        Assert.Equal(Sha, leido.Sha256);
    }

    [Fact]
    public void ManifiestoFirmado_EvaluaActualizacionConRespaldo()
    {
        var (llave, privada, publica) = CrearLlave();
        using var _ = llave;
        var contenido = ManifestCodec.Create(Manifiesto(), privada);
        var leido = ManifiestoFirmado.Leer(contenido, publica);

        var decision = leido.Evaluar("1.0.0", 16);

        Assert.True(decision.UpdateAvailable);
        Assert.True(decision.RequiresBackup);
        Assert.True(decision.CanApply);
    }

    [Fact]
    public void ManifiestoFirmado_Alterado_SeRechaza()
    {
        var (llave, privada, publica) = CrearLlave();
        using var _ = llave;
        var contenido = ManifestCodec.Create(Manifiesto(), privada);
        using var documento = JsonDocument.Parse(contenido);
        var payload = Convert.FromBase64String(documento.RootElement.GetProperty("payload").GetString()!);
        payload[10] ^= 0xFF;
        var alterado = JsonSerializer.Serialize(new
        {
            payload = Convert.ToBase64String(payload),
            signature = documento.RootElement.GetProperty("signature").GetString(),
            firma = documento.RootElement.GetProperty("signature").GetString()
        });

        Assert.Throws<InvalidDataException>(() => ManifiestoFirmado.Leer(alterado, publica));
    }

    [Fact]
    public void ManifiestoFirmado_OtroProducto_SeRechaza()
    {
        var (llave, privada, publica) = CrearLlave();
        using var _ = llave;
        var contenido = ManifestCodec.Create(Manifiesto("taller"), privada);

        var ex = Assert.Throws<InvalidDataException>(() => ManifiestoFirmado.Leer(contenido, publica));
        Assert.Contains("posale", ex.Message);
    }
}
