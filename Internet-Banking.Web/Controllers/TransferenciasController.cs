using Internet_Banking.Web.Helpers;
using Internet_Banking.Web.Models;
using Internet_Banking.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Banking.Web.Controllers
{
    /// <summary>
    /// Permite al cliente transferir dinero de una de sus cuentas a otra (requisito d).
    /// </summary>
    [RequiereSesion]
    public class TransferenciasController : Controller
    {
        private readonly BankingApiClient _api;

        /// <summary>
        /// Inicializa una nueva instancia de la clase TransferenciasController.
        /// </summary>
        /// <param name="api">El cliente que consume la WebAPI.</param>
        public TransferenciasController(BankingApiClient api)
        {
            _api = api;
        }

        /// <summary>
        /// Muestra el formulario de transferencia.
        /// </summary>
        /// <param name="cuentaId">Cuenta de origen preseleccionada, opcional.</param>
        /// <returns>La vista del formulario.</returns>
        [HttpGet]
        public async Task<IActionResult> Crear(int? cuentaId)
        {
            var modelo = new TransferenciaViewModel { CuentaOrigenId = cuentaId };
            await CargarCuentasAsync(modelo);
            return View(modelo);
        }

        /// <summary>
        /// Envía la transferencia a la API. Si se realiza, vuelve al detalle de la cuenta de origen.
        /// </summary>
        /// <param name="modelo">Los datos del formulario.</param>
        /// <returns>Una redirección al detalle de la cuenta, o el formulario con el error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(TransferenciaViewModel modelo)
        {
            await CargarCuentasAsync(modelo);
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var clienteId = HttpContext.Session.GetInt32(SesionKeys.ClienteId)!.Value;
            var (exito, error) = await _api.TransferirAsync(
                clienteId, modelo.CuentaOrigenId!.Value, modelo.NumeroCuentaDestino!, modelo.Monto!.Value);

            if (!exito)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(modelo);
            }

            TempData["Exito"] = $"Transferencia de RD$ {modelo.Monto.Value:N2} a la cuenta {modelo.NumeroCuentaDestino!.Trim()} realizada.";
            return RedirectToAction("Detalle", "Cuentas", new { id = modelo.CuentaOrigenId });
        }

        /// <summary>
        /// Carga en el modelo las cuentas del cliente que ingresó.
        /// </summary>
        /// <param name="modelo">El modelo del formulario.</param>
        private async Task CargarCuentasAsync(TransferenciaViewModel modelo)
        {
            var clienteId = HttpContext.Session.GetInt32(SesionKeys.ClienteId)!.Value;
            modelo.Cuentas = await _api.ObtenerCuentasAsync(clienteId);
        }
    }
}
