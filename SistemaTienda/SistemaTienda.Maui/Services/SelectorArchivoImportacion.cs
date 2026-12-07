using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;

namespace SistemaTienda.Maui.Services;

/// <summary>
/// Selector de archivos para importar catálogo (.csv / .xlsx). En Windows usa el
/// explorador propio de la app porque los selectores de WinRT fallan con COMException
/// en la app sin empaquetar; en Android usa el selector del sistema.
/// </summary>
public static class SelectorArchivoImportacion
{
    private static readonly FilePickerFileType Tipos = new(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            [DevicePlatform.WinUI] = new[] { ".csv", ".xlsx" },
            [DevicePlatform.Android] = new[]
            {
                "text/csv",
                "text/comma-separated-values",
                "application/csv",
                "application/vnd.ms-excel",
                "text/plain",
                "application/octet-stream",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            }
        });

    public static async Task<string?> ElegirAsync(Page page)
    {
#if WINDOWS
        var selector = new Pages.SelectorRespaldoPage(
            "Importar catálogo",
            "Abre una carpeta o toca un archivo .csv o .xlsx.",
            new[] { ".csv", ".xlsx" },
            "Archivo");
        await page.Navigation.PushModalAsync(selector);
        return await selector.Resultado;
#else
        var archivo = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Selecciona un archivo CSV o Excel (.xlsx)",
            FileTypes = Tipos
        });
        return archivo?.FullPath;
#endif
    }
}
