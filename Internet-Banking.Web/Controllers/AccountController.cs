using Internet_Banking.Web.Helpers;
using Internet_Banking.Web.Models;
using Internet_Banking.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Banking.Web.Controllers
{
    /// <summary>
    /// Gestiona el ingreso y la salida del cliente. El cliente ya existe, la aplicación no lo crea.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly BankingApiClient _api;

        /// <summary>
        /// Inicializa una nueva instancia de la clase AccountController.
        /// </summary>
        /// <param name="api">El cliente que consume la WebAPI.</param>
        public AccountController(BankingApiClient api)
        {
            _api = api;
        }

        /// <summary>
        /// Muestra el formulario de ingreso.
        /// </summary>
        /// <returns>La vista de ingreso, o una redirección a las cuentas si ya hay sesión.</returns>
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32(SesionKeys.ClienteId) is not null)
            {
                return RedirectToAction("Index", "Cuentas");
            }
            return View(new LoginViewModel());
        }

        /// <summary>
        /// Busca al cliente por su correo e inicia la sesión.
        /// </summary>
        /// <param name="modelo">Los datos del formulario de ingreso.</param>
        /// <returns>Una redirección a las cuentas, o la vista de ingreso con el error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var cliente = await _api.BuscarClientePorCorreoAsync(modelo.Correo!);
            if (cliente is null)
            {
                ModelState.AddModelError(string.Empty, "No encontramos un cliente con ese correo electrónico.");
                return View(modelo);
            }

            HttpContext.Session.SetInt32(SesionKeys.ClienteId, cliente.Id);
            HttpContext.Session.SetString(SesionKeys.ClienteNombre, cliente.NombreCompleto);
            return RedirectToAction("Index", "Cuentas");
        }

        /// <summary>
        /// Cierra la sesión del cliente.
        /// </summary>
        /// <returns>Una redirección a la pantalla de ingreso.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
