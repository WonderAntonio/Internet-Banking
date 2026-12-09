using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Banking.Web.Controllers
{
    /// <summary>
    /// Punto de entrada de la aplicación y página de error.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Redirige a las cuentas del cliente. Si no ha ingresado, el filtro de sesión lo envía a la pantalla de ingreso.
        /// </summary>
        /// <returns>Una redirección a la lista de cuentas.</returns>
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Cuentas");
        }

        /// <summary>
        /// Muestra la página de error. Distingue el caso en que la API no responde.
        /// </summary>
        /// <returns>La vista de error.</returns>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var excepcion = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;
            ViewData["ApiNoDisponible"] = excepcion is HttpRequestException;
            return View();
        }
    }
}
