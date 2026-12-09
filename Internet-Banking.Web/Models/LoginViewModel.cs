using System.ComponentModel.DataAnnotations;

namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Datos del formulario de ingreso del cliente.
    /// </summary>
    public class LoginViewModel
    {
        [Display(Name = "Correo electrónico")]
        [Required(ErrorMessage = "Escribe tu correo electrónico.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        public string? Correo { get; set; }
    }
}
