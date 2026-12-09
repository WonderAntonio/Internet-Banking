using System.ComponentModel.DataAnnotations;

namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Datos del formulario de transferencia, junto con las cuentas del cliente para elegir el origen.
    /// </summary>
    public class TransferenciaViewModel
    {
        [Display(Name = "Cuenta de origen")]
        [Required(ErrorMessage = "Selecciona la cuenta de origen.")]
        public int? CuentaOrigenId { get; set; }

        [Display(Name = "Cuenta de destino")]
        [Required(ErrorMessage = "Escribe el número de la cuenta de destino.")]
        [StringLength(30, ErrorMessage = "El número de cuenta de destino no es válido.")]
        public string? NumeroCuentaDestino { get; set; }

        [Display(Name = "Monto")]
        [Required(ErrorMessage = "Indica el monto a transferir.")]
        [Range(0.01, 1000000000, ErrorMessage = "El monto debe ser mayor que cero.")]
        public decimal? Monto { get; set; }

        /// <summary>
        /// Cuentas del cliente. No viene del formulario, se carga en el servidor.
        /// </summary>
        public List<CuentaViewModel> Cuentas { get; set; } = new();
    }
}
