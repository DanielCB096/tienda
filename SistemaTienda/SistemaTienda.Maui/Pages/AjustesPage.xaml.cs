using System.Globalization;
using System.Reflection;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;
using SistemaTienda.Application.Services;
using SistemaTienda.Core;
using SistemaTienda.Infrastructure;
using SistemaTienda.Maui.Models;
using SistemaTienda.Maui.Services;

namespace SistemaTienda.Maui.Pages;

public partial class AjustesPage : ContentPage
{
    private readonly ConfiguracionService _config;
    private readonly RespaldoService _respaldos;
    private readonly PaqueteSoporteService _soporte;
    private readonly BitacoraService _bitacora;
    private readonly LicenciaService _licencia;
    private readonly SesionApp _sesion;
    private readonly NavegacionApp _navegacion;
    private readonly BloqueoSesion _bloqueo;
    private List<ArchivoRespaldo> _respaldosRecientes = new();

    public AjustesPage(ConfiguracionService config, RespaldoService respaldos,
        PaqueteSoporteService soporte, BitacoraService bitacora,
        LicenciaService licencia,
        SesionApp sesion, NavegacionApp navegacion, BloqueoSesion bloqueo)
    {
        InitializeComponent();
        VersionLabel.Text = $"POSale {VersionApp()} · 100 % local, sin conexión a internet.";
        _config = config;
        _respaldos = respaldos;
        _soporte = soporte;
        _bitacora = bitacora;
        _licencia = licencia;
        _sesion = sesion;
        _navegacion = navegacion;
        _bloqueo = bloqueo;
        UsuarioRolPicker.ItemsSource = new[] { "Dueño", "Encargado", "Empleado" };
        UsuarioRolPicker.SelectedIndex = 2;
        UsuarioRolPicker.SelectedIndexChanged += (_, _) => ActualizarVisibilidadVerCostos();
    }

    private void ActualizarVisibilidadVerCostos()
    {
        var esEncargado = UsuarioRolPicker.SelectedIndex == 1;
        UsuarioVerCostosPanel.IsVisible = esEncargado;
        if (!esEncargado)
            UsuarioVerCostosSwitch.IsToggled = false;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Cargar();
        _ = ActualizarCifradoAsync();
    }

    private bool PuedeConfigurar() =>
        _sesion.Usuario != null &&
        AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.Configurar);

    private async Task<string?> ClaveRespaldoAsync()
    {
        var config = _config.ObtenerConfiguracion().Value;
        if (config?.RespaldoCifradoActivado != true)
            return null;

        return await AlmacenClaveRespaldo.LeerAsync();
    }

    private async Task ActualizarCifradoAsync()
    {
        var config = _config.ObtenerConfiguracion().Value;
        var activo = config?.RespaldoCifradoActivado == true;
        var clave = activo ? await AlmacenClaveRespaldo.LeerAsync() : null;

        if (activo && clave == null)
            EstadoCifradoLabel.Text =
                "Cifrado activado, pero la clave no está en este equipo. Restaura con la tarjeta o desactiva el cifrado.";
        else if (activo)
            EstadoCifradoLabel.Text =
                "Activado: los respaldos nuevos se cifran con la clave de este equipo.";
        else
            EstadoCifradoLabel.Text =
                "Desactivado: los respaldos se guardan sin contraseña.";

        var puede = PuedeConfigurar();
        ActivarCifradoButton.IsVisible = puede && !activo;
        VerTarjetaCifradoButton.IsVisible = puede && activo && clave != null;
        DesactivarCifradoButton.IsVisible = puede && activo;
    }

    private async void OnActivarCifradoClicked(object sender, EventArgs e)
    {
        if (!PuedeConfigurar())
            return;

        var confirmar = await DisplayAlertAsync("Activar respaldo cifrado",
            "Se generará una clave de recuperación. Si la pierdes, no podrás abrir los respaldos cifrados. " +
            "Guárdala fuera de este equipo. ¿Continuar?", "Activar", "Cancelar");
        if (!confirmar)
            return;

        var clave = CifradoRespaldo.GenerarClave();
        await AlmacenClaveRespaldo.GuardarAsync(clave);

        var config = _config.ObtenerConfiguracion().Value;
        if (config == null)
            return;

        config.RespaldoCifradoActivado = true;
        _sesion.Aplicar();
        var guardado = _config.ActualizarConfiguracion(config);
        if (guardado.IsError)
        {
            await DisplayAlertAsync("No se pudo activar", guardado.Message, "Continuar");
            return;
        }

        await MostrarTarjetaAsync(clave);
        await ActualizarCifradoAsync();
        Cargar();
    }

    private async Task MostrarTarjetaAsync(string clave)
    {
        var entrada = await DisplayPromptAsync("Tarjeta de recuperación",
            "Guarda esta clave fuera del equipo. La necesitarás para restaurar en otro equipo.",
            accept: "Ya la guardé", cancel: "Copiar clave",
            initialValue: clave, maxLength: 40);

        if (entrada == null)
        {
            await Clipboard.Default.SetTextAsync(clave);
            await DisplayAlertAsync("Clave copiada",
                "Pega la clave en un lugar seguro fuera de este equipo.", "Continuar");
        }
    }

    private async void OnVerTarjetaCifradoClicked(object sender, EventArgs e)
    {
        if (!PuedeConfigurar())
            return;

        var clave = await AlmacenClaveRespaldo.LeerAsync();
        if (clave == null)
        {
            await DisplayAlertAsync("Sin clave", "La clave no está en este equipo.", "Continuar");
            return;
        }

        await MostrarTarjetaAsync(clave);
    }

    private async void OnDesactivarCifradoClicked(object sender, EventArgs e)
    {
        if (!PuedeConfigurar())
            return;

        var confirmar = await DisplayAlertAsync("Desactivar cifrado",
            "Los respaldos nuevos se guardarán sin contraseña. Los cifrados existentes seguirán pidiendo su clave. " +
            "¿Continuar?", "Desactivar", "Cancelar");
        if (!confirmar)
            return;

        await AlmacenClaveRespaldo.BorrarAsync();

        var config = _config.ObtenerConfiguracion().Value;
        if (config == null)
            return;

        config.RespaldoCifradoActivado = false;
        _sesion.Aplicar();
        var guardado = _config.ActualizarConfiguracion(config);
        if (guardado.IsError)
        {
            await DisplayAlertAsync("No se pudo desactivar", guardado.Message, "Continuar");
            return;
        }

        await ActualizarCifradoAsync();
        Cargar();
    }

    private void Cargar()
    {
        var config = _config.ObtenerConfiguracion().Value;
        if (config != null)
        {
            TiendaLabel.Text = config.NombreTienda;
            DetalleTiendaLabel.Text =
                $"{config.Giro} · Fondo inicial {Formato.Moneda(config.FondoCajaInicial)}";
            ReglasLabel.Text =
                $"Impuesto {config.ImpuestoPredeterminado.ToString("F2", CultureInfo.InvariantCulture)} % · " +
                $"Comisión tarjeta {config.ComisionTarjeta.ToString("F2", CultureInfo.InvariantCulture)} % · " +
                $"Fiado {(config.FiadoActivado ? "activado" : "desactivado")} · " +
                (config.RespaldoIntervaloDias > 0
                    ? $"respaldo cada {config.RespaldoIntervaloDias} día(s)"
                    : "respaldos automáticos desactivados");
        }

        UsuarioLabel.Text = _sesion.Usuario == null
            ? string.Empty
            : $"Sesión: {_sesion.Usuario.Nombre} · Rol: {_sesion.Usuario.Rol}";

        ImportarLicenciaButton.IsVisible = PuedeConfigurar();
        CargarLicencia();

        EditarConfiguracionButton.IsVisible = _sesion.Usuario != null &&
            AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.Configurar);
        UsuariosButton.IsVisible = _sesion.Usuario != null &&
            AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.GestionarUsuarios);
        BitacoraButton.IsVisible = _sesion.Usuario != null &&
            AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.ConsultarBitacora);

        RutaBaseLabel.Text = _respaldos.RutaBaseDatos;
        RutaRespaldosLabel.Text = _respaldos.DirectorioRespaldos;

        var ultimo = _respaldos.ObtenerUltimoRespaldo();
        var lista = _respaldos.ListarRespaldos();
        var cantidad = lista.IsSuccess ? lista.Value.Count : 0;
        _respaldosRecientes = lista.IsSuccess
            ? lista.Value.Take(10).ToList()
            : new List<ArchivoRespaldo>();

        UltimoRespaldoLabel.Text = ultimo.IsSuccess && ultimo.Value.HasValue
            ? Formato.FechaHora(ultimo.Value.Value)
            : "Sin respaldos";
        RespaldoDetalleLabel.Text = cantidad == 1
            ? "1 copia local verificada."
            : $"{cantidad} copias locales verificadas.";

        RespaldosRecientesPicker.ItemsSource = _respaldosRecientes;
        RespaldosRecientesPicker.SelectedIndex = -1;

        var puedeConfigurar = _sesion.Usuario != null &&
            AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.Configurar);
        ExportarRespaldoButton.IsVisible = puedeConfigurar;
        RestaurarRespaldoButton.IsVisible = puedeConfigurar;
        RestaurarSeleccionadoButton.IsVisible = puedeConfigurar && _respaldosRecientes.Count > 0;
        RespaldosRecientesPicker.IsVisible = puedeConfigurar && _respaldosRecientes.Count > 0;
        // En Android/iOS la carpeta de respaldos es privada de la app: exponer la ruta
        // solo confunde. El paquete exportado es el camino para sacar el archivo.
        var mostrarRutaLocal = puedeConfigurar && OperatingSystem.IsWindows();
        CopiarRutaRespaldosButton.IsVisible = mostrarRutaLocal;
        AbrirCarpetaRespaldosButton.IsVisible = mostrarRutaLocal;
        SoporteButton.IsVisible = puedeConfigurar;
        SoporteIncluirBaseSwitch.IsVisible = puedeConfigurar;
    }

    private UsuarioSistema? _usuarioEditando;

    private void OnUsuariosClicked(object sender, EventArgs e)
    {
        if (_sesion.Usuario == null ||
            !AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.GestionarUsuarios))
        {
            _ = DisplayAlertAsync("Sin permiso",
                "Solo el dueño puede gestionar usuarios y PIN.", "Continuar");
            return;
        }

        UsuariosOverlay.IsVisible = true;
        CargarUsuarios();
    }

    private void CargarLicencia()
    {
        _sesion.Aplicar();
        var estado = _licencia.ObtenerEstado();
        LicenciaEstadoLabel.Text = estado.Titulo;
        LicenciaDetalleLabel.Text = estado.Detalle;
        LicenciaEstadoLabel.TextColor = estado.Nivel switch
        {
            NivelLicencia.Licencia => Color.FromArgb("#2E6B4F"),
            NivelLicencia.Invalida => Color.FromArgb("#B3261E"),
            _ => Color.FromArgb("#7A4F01")
        };
    }

    private async void OnImportarLicenciaClicked(object sender, EventArgs e)
    {
        if (!PuedeConfigurar())
            return;

        _sesion.Aplicar();
        var pagina = new LicenciaPage(_licencia, _sesion);
        await Navigation.PushModalAsync(pagina);
        await pagina.Resultado;
        _sesion.Aplicar();
        CargarLicencia();
    }

    private void CargarUsuarios()
    {
        var usuarios = _config.ObtenerUsuarios().Value ?? new List<UsuarioSistema>();
        ListaUsuarios.Children.Clear();

        if (usuarios.Count == 0)
        {
            ListaUsuarios.Children.Add(new Label
            {
                Text = "No hay usuarios registrados.",
                HorizontalTextAlignment = TextAlignment.Center
            });
            return;
        }

        foreach (var usuario in usuarios)
        {
            var fila = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 8
            };

            var datos = new VerticalStackLayout { Spacing = 1 };
            datos.Children.Add(new Label
            {
                Text = usuario.Nombre,
                FontAttributes = FontAttributes.Bold,
                FontSize = 15
            });
            datos.Children.Add(new Label
            {
                Text = usuario.Rol.ToString(),
                FontSize = 13
            });

            var editar = new Button { Text = "Editar" };
            editar.SetDynamicResource(Button.StyleProperty, "BotonSecundario");
            editar.Clicked += (_, _) => AbrirFormularioUsuario(usuario);

            var pin = new Button { Text = "Cambiar PIN" };
            pin.SetDynamicResource(Button.StyleProperty, "BotonSecundario");
            pin.Clicked += (_, _) => AbrirFormularioPin(usuario);

            Grid.SetColumn(editar, 1);
            Grid.SetColumn(pin, 2);
            fila.Children.Add(datos);
            fila.Children.Add(editar);
            fila.Children.Add(pin);

            var borde = new Border { Content = fila, Padding = 10 };
            borde.SetDynamicResource(VisualElement.StyleProperty, "Tarjeta");
            ListaUsuarios.Children.Add(borde);
        }
    }

    private void OnNuevoUsuarioClicked(object sender, EventArgs e) =>
        AbrirFormularioUsuario(null);

    private void AbrirFormularioUsuario(UsuarioSistema? usuario)
    {
        _usuarioEditando = usuario;
        UsuarioFormTitulo.Text = usuario == null ? "Nuevo usuario" : "Editar usuario";
        UsuarioNombreEntry.Text = usuario?.Nombre ?? string.Empty;
        UsuarioRolPicker.SelectedIndex = usuario == null ? 2 : (int)usuario.Rol;
        UsuarioVerCostosSwitch.IsToggled = usuario != null &&
            PermisoEspecial.Tiene(usuario.PermisosEspeciales, PermisoEspecial.VerCostos);
        ActualizarVisibilidadVerCostos();
        UsuarioPinEntry.Text = string.Empty;
        UsuarioPinEntry.Placeholder = usuario == null
            ? "PIN de 4 a 6 dígitos"
            : "Nuevo PIN (vacío = conservar)";
        UsuarioFormAyuda.IsVisible = usuario != null;
        UsuarioFormError.IsVisible = false;
        UsuarioFormOverlay.IsVisible = true;
    }

    private void AbrirFormularioPin(UsuarioSistema usuario)
    {
        _usuarioEditando = usuario;
        UsuarioFormTitulo.Text = "Cambiar PIN";
        UsuarioNombreEntry.Text = usuario.Nombre;
        UsuarioRolPicker.SelectedIndex = (int)usuario.Rol;
        UsuarioVerCostosSwitch.IsToggled =
            PermisoEspecial.Tiene(usuario.PermisosEspeciales, PermisoEspecial.VerCostos);
        ActualizarVisibilidadVerCostos();
        UsuarioPinEntry.Text = string.Empty;
        UsuarioPinEntry.Placeholder = "Nuevo PIN de 4 a 6 dígitos";
        UsuarioFormAyuda.IsVisible = false;
        UsuarioFormError.IsVisible = false;
        UsuarioFormOverlay.IsVisible = true;
        UsuarioPinEntry.Focus();
    }

    private async void OnGuardarUsuarioClicked(object sender, EventArgs e)
    {
        if (_sesion.Usuario == null ||
            !AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.GestionarUsuarios))
        {
            MostrarErrorUsuario("Solo el dueño puede gestionar usuarios y PIN.");
            return;
        }

        UsuarioFormError.IsVisible = false;
        var nombre = UsuarioNombreEntry.Text?.Trim() ?? string.Empty;
        var pin = UsuarioPinEntry.Text?.Trim() ?? string.Empty;
        var rol = UsuarioRolPicker.SelectedIndex switch
        {
            0 => RolUsuario.Dueño,
            1 => RolUsuario.Encargado,
            _ => RolUsuario.Empleado
        };

        if (nombre.Length == 0)
        {
            MostrarErrorUsuario("El nombre del usuario es obligatorio.");
            return;
        }

        GuardarUsuarioButton.IsEnabled = false;
        try
        {
            _sesion.Aplicar();

            if (_usuarioEditando == null)
            {
                if (!ConfiguracionService.PinValido(pin))
                {
                    MostrarErrorUsuario("El PIN debe tener entre 4 y 6 dígitos.");
                    return;
                }

                var alta = _config.AgregarUsuario(nombre, pin, rol);
                if (alta.IsError)
                {
                    MostrarErrorUsuario(alta.Message);
                    return;
                }

                if (UsuarioVerCostosPanel.IsVisible && UsuarioVerCostosSwitch.IsToggled)
                {
                    var permisoNuevo = _config.ActualizarPermisoEspecial(
                        alta.Value.UsuarioId, PermisoEspecial.VerCostos, activo: true);
                    if (permisoNuevo.IsError)
                    {
                        MostrarErrorUsuario(permisoNuevo.Message);
                        return;
                    }
                }

                CerrarFormularioUsuario();
                CargarUsuarios();
                await DisplayAlertAsync("Usuario agregado", alta.Value.Mensaje, "Continuar");
                return;
            }

            var edicion = _config.ActualizarUsuario(_usuarioEditando.Id, nombre, rol);
            if (edicion.IsError)
            {
                MostrarErrorUsuario(edicion.Message);
                return;
            }

            var permiso = _config.ActualizarPermisoEspecial(_usuarioEditando.Id,
                PermisoEspecial.VerCostos,
                UsuarioVerCostosPanel.IsVisible && UsuarioVerCostosSwitch.IsToggled);
            if (permiso.IsError)
            {
                MostrarErrorUsuario(permiso.Message);
                return;
            }

            if (pin.Length > 0)
            {
                var cambioPin = _config.CambiarPin(_usuarioEditando.Id, pin);
                if (cambioPin.IsError)
                {
                    MostrarErrorUsuario(cambioPin.Message);
                    return;
                }
            }

            var esUsuarioActual = _usuarioEditando.Id == _sesion.Usuario.Id;
            CerrarFormularioUsuario();
            CargarUsuarios();
            await DisplayAlertAsync("Usuario actualizado", edicion.Message, "Continuar");

            if (esUsuarioActual && (rol != _sesion.Usuario.Rol ||
                                    !string.Equals(nombre, _sesion.Usuario.Nombre,
                                        StringComparison.CurrentCulture)))
                await DisplayAlertAsync("Sesión",
                    "Cierra sesión y vuelve a entrar para aplicar los cambios en tu cuenta.",
                    "Continuar");
        }
        finally
        {
            GuardarUsuarioButton.IsEnabled = true;
        }
    }

    private void OnCancelarUsuarioClicked(object sender, EventArgs e) =>
        CerrarFormularioUsuario();

    private void CerrarFormularioUsuario()
    {
        UsuarioFormOverlay.IsVisible = false;
        UsuarioFormError.IsVisible = false;
        _usuarioEditando = null;
    }

    private void OnCerrarUsuariosClicked(object sender, EventArgs e) =>
        UsuariosOverlay.IsVisible = false;

    private void MostrarErrorUsuario(string mensaje)
    {
        UsuarioFormError.Text = mensaje;
        UsuarioFormError.IsVisible = true;
    }

    private void OnEditarConfiguracionClicked(object sender, EventArgs e)
    {
        if (_sesion.Usuario == null ||
            !AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.Configurar))
        {
            _ = DisplayAlertAsync("Sin permiso",
                "Solo el dueño puede cambiar la configuración.", "Continuar");
            return;
        }

        var config = _config.ObtenerConfiguracion().Value;
        if (config == null)
        {
            _ = DisplayAlertAsync("No se pudo abrir",
                "No se encontró la configuración de la tienda.", "Continuar");
            return;
        }

        ConfigNombreEntry.Text = config.NombreTienda;
        ConfigGiroEntry.Text = config.Giro;
        ConfigImpuestoEntry.Text =
            config.ImpuestoPredeterminado.ToString("0.##", CultureInfo.InvariantCulture);
        ConfigComisionEntry.Text =
            config.ComisionTarjeta.ToString("0.##", CultureInfo.InvariantCulture);
        ConfigFondoEntry.Text = Pesos(config.FondoCajaInicial);
        ConfigFiadoSwitch.IsToggled = config.FiadoActivado;
        ConfigLimiteEntry.Text = Pesos(config.LimiCreditoCliente);
        ConfigRespaldoEntry.Text =
            config.RespaldoIntervaloDias.ToString(CultureInfo.InvariantCulture);
        ConfigInactividadEntry.Text =
            config.MinutosInactividad.ToString(CultureInfo.InvariantCulture);
        ConfigErrorLabel.IsVisible = false;
        ConfigOverlay.IsVisible = true;
    }

    private void OnCancelarConfiguracionClicked(object sender, EventArgs e)
    {
        ConfigOverlay.IsVisible = false;
        ConfigErrorLabel.IsVisible = false;
    }

    private async void OnGuardarConfiguracionClicked(object sender, EventArgs e)
    {
        if (_sesion.Usuario == null ||
            !AutorizacionService.Puede(_sesion.Usuario, PermisoSistema.Configurar))
        {
            MostrarErrorConfig("Solo el dueño puede cambiar la configuración.");
            return;
        }

        ConfigErrorLabel.IsVisible = false;
        var nombre = ConfigNombreEntry.Text?.Trim() ?? string.Empty;
        var giro = ConfigGiroEntry.Text?.Trim() ?? string.Empty;
        var impuesto = LeerPorcentaje(ConfigImpuestoEntry.Text);
        var comision = LeerPorcentaje(ConfigComisionEntry.Text);
        var fondo = LeerCentavos(ConfigFondoEntry.Text);
        var fiado = ConfigFiadoSwitch.IsToggled;
        var limite = fiado ? LeerCentavos(ConfigLimiteEntry.Text) : 0L;
        var respaldo = LeerDias(ConfigRespaldoEntry.Text);
        var inactividad = LeerEntero(ConfigInactividadEntry.Text);

        if (nombre.Length == 0 || giro.Length == 0 ||
            !impuesto.HasValue || !comision.HasValue || !fondo.HasValue ||
            !limite.HasValue || !respaldo.HasValue || !inactividad.HasValue)
        {
            MostrarErrorConfig(
                "Revisa los datos: nombre y giro son obligatorios; los importes y días no pueden ser negativos.");
            return;
        }

        var config = new ConfiguracionTienda
        {
            NombreTienda = nombre,
            Giro = giro,
            ImpuestoPredeterminado = impuesto.Value,
            ComisionTarjeta = comision.Value,
            FondoCajaInicial = fondo.Value,
            FiadoActivado = fiado,
            LimiCreditoCliente = limite.Value,
            RespaldoIntervaloDias = respaldo.Value,
            MinutosInactividad = inactividad.Value
        };

        GuardarConfiguracionButton.IsEnabled = false;
        try
        {
            _sesion.Aplicar();
            var resultado = _config.ActualizarConfiguracion(config);
            if (resultado.IsError)
            {
                MostrarErrorConfig(resultado.Message);
                return;
            }

            ConfigOverlay.IsVisible = false;
            Cargar();
            await DisplayAlertAsync("Configuración actualizada", resultado.Message, "Continuar");
        }
        finally
        {
            GuardarConfiguracionButton.IsEnabled = true;
        }
    }

    private void MostrarErrorConfig(string mensaje)
    {
        ConfigErrorLabel.Text = mensaje;
        ConfigErrorLabel.IsVisible = true;
    }

    private static decimal? LeerPorcentaje(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        var limpio = texto.Replace("%", string.Empty).Replace(" ", string.Empty).Replace(",", ".");
        if (!decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out var valor))
            return null;

        return valor is >= 0 and <= 100 ? valor : null;
    }

    private static int? LeerDias(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        if (!int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture,
                out var valor) || valor is < 0 or > 365)
            return null;

        return valor;
    }

    private static int? LeerEntero(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        if (!int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture,
                out var valor) || valor is < 2 or > 15)
            return null;

        return valor;
    }

    private static long? LeerCentavos(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        var limpio = texto.Replace("$", string.Empty).Replace(" ", string.Empty).Replace(",", ".");
        if (!decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out var pesos))
            return null;

        if (pesos < 0 || pesos > 1_000_000)
            return null;

        return Dinero.DePesos(pesos);
    }

    private static string Pesos(long centavos) =>
        (centavos / 100m).ToString("0.00", CultureInfo.InvariantCulture);

    private async void OnCrearRespaldoClicked(object sender, EventArgs e)
    {        CrearRespaldoButton.IsEnabled = false;
        try
        {
            _sesion.Aplicar();
            var clave = await ClaveRespaldoAsync();
            if (_config.ObtenerConfiguracion().Value?.RespaldoCifradoActivado == true && clave == null)
            {
                await DisplayAlertAsync("Falta la clave",
                    "El cifrado está activado, pero la clave no está en este equipo. Restaura la tarjeta de recuperación.",
                    "Continuar");
                return;
            }

            var resultado = _respaldos.CrearRespaldo("manual", clave);
            await DisplayAlertAsync(
                resultado.IsError ? "No se pudo respaldar" : "Respaldo creado",
                resultado.IsError ? resultado.Message : $"{resultado.Message}\n\n{resultado.Value}",
                "Continuar");
            Cargar();
        }
        finally
        {
            CrearRespaldoButton.IsEnabled = true;
        }
    }

    private static readonly FilePickerFileType TiposRespaldo = new(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            [DevicePlatform.WinUI] = new[] { ".db", ".stb" },
            [DevicePlatform.Android] = new[]
            {
                "application/octet-stream",
                "application/x-sqlite3",
                "application/vnd.sqlite3",
                "*/*"
            },
            [DevicePlatform.iOS] = new[] { "public.database" },
            [DevicePlatform.MacCatalyst] = new[] { "public.database" }
        });

    private async void OnExportarRespaldoClicked(object sender, EventArgs e)
    {
        ExportarRespaldoButton.IsEnabled = false;
        try
        {
            _sesion.Aplicar();
            var creado = _respaldos.CrearRespaldoManual("exportacion");
            if (creado.IsError)
            {
                await DisplayAlertAsync("No se pudo exportar", creado.Message, "Continuar");
                return;
            }

            var destino = await ExportacionRespaldoApp.ExportarAsync(
                creado.Value, "Exportar respaldo", "application/x-sqlite3");

            if (OperatingSystem.IsWindows())
            {
                var abrir = await DisplayAlertAsync("Respaldo exportado",
                    $"Copia disponible en:\n{destino}", "Abrir carpeta", "Cerrar");
                if (abrir)
                {
                    var carpeta = Path.GetDirectoryName(destino);
                    if (!string.IsNullOrWhiteSpace(carpeta))
                        await AperturaCarpetaApp.AbrirAsync(carpeta);
                }
            }
            else
            {
                await DisplayAlertAsync("Respaldo exportado",
                    $"Copia disponible en:\n{destino}", "Continuar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo exportar", ex.Message, "Continuar");
        }
        finally
        {
            ExportarRespaldoButton.IsEnabled = true;
        }
    }

    private async void OnRestaurarRespaldoClicked(object sender, EventArgs e)
    {
        RestaurarRespaldoButton.IsEnabled = false;
        try
        {
            var ruta = await SelectorArchivoRespaldo.ElegirAsync(this);
            if (string.IsNullOrEmpty(ruta))
                return;

            await RestaurarDesdeRutaAsync(ruta, Path.GetFileName(ruta));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo restaurar", ex.Message, "Continuar");
        }
        finally
        {
            RestaurarRespaldoButton.IsEnabled = true;
        }
    }

    private async void OnRestaurarSeleccionadoClicked(object sender, EventArgs e)
    {
        RestaurarSeleccionadoButton.IsEnabled = false;
        try
        {
            if (RespaldosRecientesPicker.SelectedItem is not ArchivoRespaldo archivo)
            {
                await DisplayAlertAsync("Selecciona un respaldo",
                    "Elige un respaldo de la lista antes de continuar.", "Continuar");
                return;
            }

            await RestaurarDesdeRutaAsync(archivo.Ruta, archivo.Nombre);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo restaurar", ex.Message, "Continuar");
        }
        finally
        {
            RestaurarSeleccionadoButton.IsEnabled = true;
        }
    }

    private async Task RestaurarDesdeRutaAsync(string ruta, string nombre)
    {
        var confirmar = await DisplayAlertAsync(
            "Restaurar respaldo",
            $"Se reemplazará la base actual por:\n{nombre}\n\n" +
            "Se guardará un respaldo previo y la aplicación se cerrará. ¿Continuar?",
            "Restaurar", "Cancelar");

        if (!confirmar)
            return;

        var clave = await ClaveRespaldoAsync();
        if (ruta.EndsWith(CifradoRespaldo.Extension, StringComparison.OrdinalIgnoreCase))
        {
            var entrada = await DisplayPromptAsync("Respaldo cifrado",
                "Escribe la clave de respaldo de 24 caracteres.",
                accept: "Restaurar", cancel: "Cancelar",
                initialValue: clave ?? string.Empty, maxLength: 40);
            if (entrada == null)
                return;

            clave = entrada;
        }

        _sesion.Aplicar();
        var resultado = _respaldos.Restaurar(ruta, confirmado: true, claveRespaldo: clave);
        if (resultado.IsError)
        {
            await DisplayAlertAsync("No se pudo restaurar", resultado.Message, "Continuar");
            return;
        }

        await DisplayAlertAsync("Restauración completada", resultado.Message, "Cerrar");

#if WINDOWS
        var app = Microsoft.Maui.Controls.Application.Current;
        if (app?.Windows.Count > 0)
            app.CloseWindow(app.Windows[0]);
#elif ANDROID
        Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.FinishAffinity();
#endif
    }

    private async void OnCopiarRutaRespaldosClicked(object sender, EventArgs e)
    {
        try
        {
            await Clipboard.Default.SetTextAsync(_respaldos.DirectorioRespaldos);
            await DisplayAlertAsync("Ruta copiada", _respaldos.DirectorioRespaldos, "Continuar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo copiar la ruta", ex.Message, "Continuar");
        }
    }

    private async void OnAbrirCarpetaRespaldosClicked(object sender, EventArgs e)
    {
        try
        {
            Directory.CreateDirectory(_respaldos.DirectorioRespaldos);
            await AperturaCarpetaApp.AbrirAsync(_respaldos.DirectorioRespaldos);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo abrir la carpeta", ex.Message, "Continuar");
        }
    }

    private async void OnSoporteClicked(object sender, EventArgs e)
    {
        SoporteButton.IsEnabled = false;
        try
        {
            var incluirBase = SoporteIncluirBaseSwitch.IsToggled;
            if (incluirBase)
            {
                var confirmar = await DisplayAlertAsync(
                    "Incluir base de datos",
                    "El paquete incluirá ventas, clientes, fiados y movimientos. " +
                    "Compártelo solo con soporte y por un canal seguro. ¿Continuar?",
                    "Sí, incluir", "Cancelar");

                if (!confirmar)
                    return;
            }

            _sesion.Aplicar();
            var claveSoporte = await ClaveRespaldoAsync();
            var nombre = $"soporte-{DateTime.Now:yyyyMMdd-HHmmss}.zip";
            var rutaZip = Path.Combine(FileSystem.CacheDirectory, nombre);

            var creado = _soporte.Crear(rutaZip, incluirBase, claveRespaldo: claveSoporte);
            if (creado.IsError)
            {
                await DisplayAlertAsync("No se pudo crear el paquete", creado.Message, "Continuar");
                return;
            }

            var destino = await ExportacionRespaldoApp.ExportarAsync(
                creado.Value, "Exportar paquete de soporte", "application/zip");

            if (OperatingSystem.IsWindows())
            {
                var abrir = await DisplayAlertAsync("Paquete de soporte creado",
                    $"Archivo disponible en:\n{destino}", "Abrir carpeta", "Cerrar");
                if (abrir)
                {
                    var carpeta = Path.GetDirectoryName(destino);
                    if (!string.IsNullOrWhiteSpace(carpeta))
                        await AperturaCarpetaApp.AbrirAsync(carpeta);
                }
            }
            else
            {
                await DisplayAlertAsync("Paquete de soporte creado",
                    $"Archivo disponible en:\n{destino}", "Continuar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo crear el paquete", ex.Message, "Continuar");
        }
        finally
        {
            SoporteButton.IsEnabled = true;
        }
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        var confirmar = await DisplayAlertAsync("Cerrar sesión", "¿Quieres cerrar la sesión actual?", "Sí", "Cancelar");
        if (!confirmar)
            return;

        _sesion.Aplicar();
        var claveRespaldo = await ClaveRespaldoAsync();
        var respaldo = _respaldos.EjecutarAutomaticoSiCorresponde(claveRespaldo: claveRespaldo);
        if (respaldo.IsError)
            await DisplayAlertAsync("Respaldo pendiente", respaldo.Message, "Continuar");

        _sesion.Cerrar();
        _bloqueo.Detener();
        _navegacion.MostrarLogin();
    }

    private void OnBitacoraClicked(object sender, EventArgs e)
    {
        _sesion.Aplicar();
        BitacoraUsuarioEntry.Text = string.Empty;
        BitacoraAccionEntry.Text = string.Empty;
        BitacoraOverlay.IsVisible = true;
        CargarBitacora();
    }

    private void OnBitacoraFiltrarClicked(object sender, EventArgs e) => CargarBitacora();

    private void OnBitacoraRefrescando(object sender, EventArgs e)
    {
        CargarBitacora();
        BitacoraRefresco.IsRefreshing = false;
    }

    private void OnCerrarBitacoraClicked(object sender, EventArgs e) =>
        BitacoraOverlay.IsVisible = false;

    private void CargarBitacora()
    {
        _sesion.Aplicar();
        var resultado = _bitacora.Consultar(
            200, BitacoraUsuarioEntry.Text, BitacoraAccionEntry.Text);

        if (resultado.IsError)
        {
            _ = DisplayAlertAsync("No se pudo consultar", resultado.Message, "Continuar");
            return;
        }

        ListaBitacora.ItemsSource = resultado.Value.Select(r => new BitacoraFila
        {
            Fecha = Formato.FechaHora(r.Fecha),
            Usuario = r.Usuario,
            Accion = r.Accion,
            Entidad = string.IsNullOrWhiteSpace(r.EntidadId)
                ? r.Entidad
                : $"{r.Entidad} #{r.EntidadId}",
            Detalle = DetalleBitacora(r),
            Motivo = string.IsNullOrWhiteSpace(r.Motivo) ? string.Empty : $"Motivo: {r.Motivo}",
            TieneMotivo = !string.IsNullOrWhiteSpace(r.Motivo)
        }).ToList();
    }

    private static string DetalleBitacora(RegistroBitacora registro)
    {
        if (!string.IsNullOrWhiteSpace(registro.DatosAntes) &&
            !string.IsNullOrWhiteSpace(registro.DatosDespues))
            return $"Antes: {registro.DatosAntes} · Después: {registro.DatosDespues}";

        if (!string.IsNullOrWhiteSpace(registro.DatosDespues))
            return registro.DatosDespues;

        return registro.DatosAntes;
    }

    /// <summary>Versión tal como se publicó (sin el hash del commit que agrega el compilador).</summary>
    private static string VersionApp()
    {
        var version = typeof(AjustesPage).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? AppInfo.Current.VersionString;
        var mas = version.IndexOf('+');
        return mas > 0 ? version[..mas] : version;
    }
}
