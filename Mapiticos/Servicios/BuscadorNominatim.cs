using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mapiticos.Models.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace Mapiticos.Servicios
{
    // Busca lugares de Costa Rica en Nominatim (OpenStreetMap).
    // Reglas del servicio: https://operations.osmfoundation.org/policies/nominatim/
    //   - máximo 1 petición por segundo entre TODOS los usuarios (por eso es singleton)
    //   - identificar la app, guardar resultados y no autocompletar
    // El límite vale mientras la app corra en un solo servidor.
    public class BuscadorNominatim : IBuscadorLugares, IDisposable
    {
        public const string NombreCliente = "Nominatim";

        private const int MaximoResultados = 5;
        private static readonly TimeSpan Separacion = TimeSpan.FromMilliseconds(1100);
        private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan DuracionCache = TimeSpan.FromHours(24);
        private static readonly TimeSpan PausaPorRechazo = TimeSpan.FromMinutes(5);

        private readonly IHttpClientFactory _clientes;
        private readonly IConfiguration _configuracion;
        private readonly ILogger<BuscadorNominatim> _registro;
        private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 500 });
        private readonly SemaphoreSlim _turno = new(1, 1);

        // Estos dos solo se tocan con el turno tomado
        private DateTime _proximaPeticion = DateTime.MinValue;
        private DateTime _pausadoHasta = DateTime.MinValue;

        public BuscadorNominatim(IHttpClientFactory clientes, IConfiguration configuracion, ILogger<BuscadorNominatim> registro)
        {
            _clientes = clientes;
            _configuracion = configuracion;
            _registro = registro;
        }

        // Se lee cada vez: un cambio en appsettings.json aplica sin reiniciar
        private Uri? Direccion =>
            bool.TryParse(_configuracion["BuscadorLugares:Activo"], out var activo) && activo
            && Uri.TryCreate(_configuracion["BuscadorLugares:Url"], UriKind.Absolute, out var url)
            && (url.Scheme == Uri.UriSchemeHttps || url.IsLoopback)
                ? url
                : null;

        public bool Activo => Direccion != null;

        public async Task<List<LugarExternoViewModel>?> BuscarAsync(string texto, CancellationToken cancelacion)
        {
            var direccion = Direccion;
            if (direccion == null) return null;

            texto = Regex.Replace(texto.Trim(), @"\s+", " ").ToLowerInvariant();
            var clave = direccion + "|" + texto;
            if (_cache.TryGetValue(clave, out List<LugarExternoViewModel>? guardado)) return guardado;

            if (!await _turno.WaitAsync(EsperaMaxima, cancelacion)) return null;
            try
            {
                // Mientras se esperaba el turno, otra persona pudo haber buscado lo mismo
                if (_cache.TryGetValue(clave, out guardado)) return guardado;
                if (DateTime.UtcNow < _pausadoHasta) return null;

                var espera = _proximaPeticion - DateTime.UtcNow;
                if (espera > TimeSpan.Zero) await Task.Delay(espera, cancelacion);

                // Si se cancela a medio camino la petición ya pudo salir: no se libera antes el turno
                var resultados = await ConsultarAsync(direccion, texto);
                if (resultados != null)
                {
                    _cache.Set(clave, resultados, new MemoryCacheEntryOptions
                    {
                        Size = 1,
                        AbsoluteExpirationRelativeToNow = DuracionCache
                    });
                }
                return resultados;
            }
            finally
            {
                _turno.Release();
            }
        }

        private async Task<List<LugarExternoViewModel>?> ConsultarAsync(Uri direccion, string texto)
        {
            var url = direccion.GetLeftPart(UriPartial.Path) +
                $"?format=jsonv2&countrycodes=cr&accept-language=es&limit={MaximoResultados}&q={Uri.EscapeDataString(texto)}";

            try
            {
                using var cliente = _clientes.CreateClient(NombreCliente);
                using var respuesta = await cliente.GetAsync(url);

                // Nos están frenando: se deja de insistir un rato
                if (respuesta.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.Forbidden)
                {
                    _pausadoHasta = DateTime.UtcNow + PausaPorRechazo;
                    _registro.LogWarning("Nominatim rechazó la búsqueda ({Codigo}); pausa de {Minutos} minutos.",
                        (int)respuesta.StatusCode, PausaPorRechazo.TotalMinutes);
                    return null;
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    _registro.LogWarning("Nominatim respondió {Codigo}.", (int)respuesta.StatusCode);
                    return null;
                }

                using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
                return json.RootElement.EnumerateArray().Select(Convertir).OfType<LugarExternoViewModel>().ToList();
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException
                                          or JsonException or InvalidOperationException)
            {
                // No se registra el texto buscado
                _registro.LogWarning("No se pudo consultar Nominatim ({Tipo}).", ex.GetType().Name);
                return null;
            }
            finally
            {
                // Se cuenta desde que terminó, así la separación nunca es menor a la permitida
                _proximaPeticion = DateTime.UtcNow + Separacion;
            }
        }

        private static LugarExternoViewModel? Convertir(JsonElement e)
        {
            string Texto(string campo) =>
                e.TryGetProperty(campo, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";

            if (!decimal.TryParse(Texto("lat"), NumberStyles.Float, CultureInfo.InvariantCulture, out var latitud) ||
                !decimal.TryParse(Texto("lon"), NumberStyles.Float, CultureInfo.InvariantCulture, out var longitud))
                return null;

            // Los mismos límites que CrearPuntoViewModel
            if (latitud is < 5.0m or > 11.5m || longitud is < -87.5m or > -82.0m) return null;

            var completo = Texto("display_name");
            var nombre = Texto("name");
            if (nombre == "") nombre = completo.Split(',')[0].Trim();
            if (nombre == "") return null;

            var detalle = completo.StartsWith(nombre, StringComparison.Ordinal)
                ? completo[nombre.Length..].TrimStart(',', ' ')
                : completo;

            return new LugarExternoViewModel { Nombre = nombre, Detalle = detalle, Latitud = latitud, Longitud = longitud };
        }

        public void Dispose()
        {
            _cache.Dispose();
            _turno.Dispose();
        }
    }
}
