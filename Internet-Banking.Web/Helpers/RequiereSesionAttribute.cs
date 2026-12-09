using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Internet_Banking.Web.Helpers
{
    /// <summary>
    /// Filtro que exige que el cliente haya ingresado. Si no hay sesión, redirige a la pantalla de ingreso.
    /// </summary>
    public class RequiereSesionAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Se ejecuta antes de la acción y verifica que exista un cliente en la sesión.
        /// </summary>
        /// <param name="context">El contexto de la acción que se va a ejecutar.</param>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetInt32(SesionKeys.ClienteId) is null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}
