using Internet_Banking.Web.Models;
using System.Net;
using System.Text.Json;

namespace Internet_Banking.Web.Services
{
    /// <summary>
    /// Cliente HTTP que encapsula las llamadas a la WebAPI de Internet Banking.
    /// </summary>
    public class BankingApiClient
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

        /// <summary>
        /// Inicializa una nueva instancia de la clase BankingApiClient.
        /// </summary>
        /// <param name="http">El cliente HTTP configurado con la URL base de la API.</param>
        public BankingApiClient(HttpClient http)
        {
            _http = http;
        }

        /// <summary>
        /// Busca un cliente por su correo electrónico.
        /// </summary>
        /// <param name="correo">El correo electrónico del cliente.</param>
        /// <returns>El cliente, o null si no existe.</returns>
        public async Task<ClienteViewModel?> BuscarClientePorCorreoAsync(string correo)
        {
            var respuesta = await _http.GetAsync($"api/clientes/buscar?correo={Uri.EscapeDataString(correo)}");
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            respuesta.EnsureSuccessStatusCode();
            return await respuesta.Content.ReadFromJsonAsync<ClienteViewModel>(_jsonOptions);
        }

        /// <summary>
        /// Obtiene las cuentas de un cliente con sus saldos.
        /// </summary>
        /// <param name="clienteId">El identificador del cliente.</param>
        /// <returns>La lista de cuentas del cliente.</returns>
        public async Task<List<CuentaViewModel>> ObtenerCuentasAsync(int clienteId)
        {
            var cuentas = await _http.GetFromJsonAsync<List<CuentaViewModel>>($"api/clientes/{clienteId}/cuentas", _jsonOptions);
            return cuentas ?? new List<CuentaViewModel>();
        }

        /// <summary>
        /// Obtiene los datos de una cuenta.
        /// </summary>
        /// <param name="cuentaId">El identificador de la cuenta.</param>
        /// <returns>La cuenta, o null si no existe.</returns>
        public async Task<CuentaViewModel?> ObtenerCuentaAsync(int cuentaId)
        {
            var respuesta = await _http.GetAsync($"api/cuentas/{cuentaId}");
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            respuesta.EnsureSuccessStatusCode();
            return await respuesta.Content.ReadFromJsonAsync<CuentaViewModel>(_jsonOptions);
        }

        /// <summary>
        /// Obtiene las transacciones de una cuenta, de la más reciente a la más antigua.
        /// </summary>
        /// <param name="cuentaId">El identificador de la cuenta.</param>
        /// <returns>La lista de transacciones de la cuenta.</returns>
        public async Task<List<TransaccionViewModel>> ObtenerTransaccionesAsync(int cuentaId)
        {
            var transacciones = await _http.GetFromJsonAsync<List<TransaccionViewModel>>($"api/cuentas/{cuentaId}/transacciones", _jsonOptions);
            return transacciones ?? new List<TransaccionViewModel>();
        }

        /// <summary>
        /// Solicita una transferencia a la API.
        /// </summary>
        /// <param name="clienteId">El cliente que realiza la transferencia.</param>
        /// <param name="cuentaOrigenId">La cuenta de la que sale el dinero.</param>
        /// <param name="numeroCuentaDestino">El número de la cuenta que recibe el dinero.</param>
        /// <param name="monto">El monto a transferir.</param>
        /// <returns>Una tupla con el resultado: si tuvo éxito y, si falló, el motivo.</returns>
        public async Task<(bool Exito, string? Error)> TransferirAsync(int clienteId, int cuentaOrigenId, string numeroCuentaDestino, decimal monto)
        {
            var solicitud = new { clienteId, cuentaOrigenId, numeroCuentaDestino, monto };
            var respuesta = await _http.PostAsJsonAsync("api/transferencias", solicitud, _jsonOptions);
            if (respuesta.IsSuccessStatusCode)
            {
                return (true, null);
            }
            return (false, await LeerErrorAsync(respuesta));
        }

        /// <summary>
        /// Extrae el mensaje de error de una respuesta ProblemDetails de la API.
        /// </summary>
        /// <param name="respuesta">La respuesta con error.</param>
        /// <returns>El mensaje a mostrar al cliente.</returns>
        private static async Task<string> LeerErrorAsync(HttpResponseMessage respuesta)
        {
            const string mensajePorDefecto = "No se pudo completar la transferencia. Inténtalo de nuevo.";
            try
            {
                using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
                var raiz = documento.RootElement;

                if (raiz.TryGetProperty("detail", out var detalle) && detalle.ValueKind == JsonValueKind.String)
                {
                    return detalle.GetString() ?? mensajePorDefecto;
                }

                /// Errores de validación del modelo: { "errors": { "Campo": ["mensaje"] } }
                if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                {
                    foreach (var campo in errores.EnumerateObject())
                    {
                        foreach (var mensaje in campo.Value.EnumerateArray())
                        {
                            return mensaje.GetString() ?? mensajePorDefecto;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                /// La respuesta no era JSON, se usa el mensaje por defecto.
            }
            return mensajePorDefecto;
        }
    }
}
