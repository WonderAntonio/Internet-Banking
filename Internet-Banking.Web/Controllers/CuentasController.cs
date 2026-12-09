using Internet_Banking.Web.Helpers;
using Internet_Banking.Web.Models;
using Internet_Banking.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Banking.Web.Controllers
{
    /// <summary>
    /// Muestra las cuentas del cliente, sus saldos y sus transacciones (requisitos a, b y c).
    /// </summary>
    [RequiereSesion]
    public class CuentasController : Controller
    {
        private readonly BankingApiClient _api;

        /// <summary>
        /// Inicializa una nueva instancia de la clase CuentasController.
        /// </summary>
        /// <param name="api">El cliente que consume la WebAPI.</param>
        public CuentasController(BankingApiClient api)
        {
            _api = api;
        }

        /// <summary>
        /// Lista las cuentas que posee el cliente, cada una con su saldo.
        /// </summary>
        /// <returns>La vista con las cuentas del cliente.</returns>
        public async Task<IActionResult> Index()
        {
            var clienteId = HttpContext.Session.GetInt32(SesionKeys.ClienteId)!.Value;
            var cuentas = await _api.ObtenerCuentasAsync(clienteId);
            return View(cuentas);
        }

        /// <summary>
        /// Muestra el saldo y las transacciones de una cuenta. Solo permite ver cuentas del cliente que ingresó.
        /// </summary>
        /// <param name="id">El identificador de la cuenta.</param>
        /// <returns>La vista de detalle, o 404 si la cuenta no existe o no es del cliente.</returns>
        public async Task<IActionResult> Detalle(int id)
        {
            var clienteId = HttpContext.Session.GetInt32(SesionKeys.ClienteId)!.Value;

            var cuenta = await _api.ObtenerCuentaAsync(id);
            if (cuenta is null || cuenta.ClienteId != clienteId)
            {
                return NotFound();
            }

            var transacciones = await _api.ObtenerTransaccionesAsync(id);
            return View(new DetalleCuentaViewModel { Cuenta = cuenta, Transacciones = transacciones });
        }
    }
}
