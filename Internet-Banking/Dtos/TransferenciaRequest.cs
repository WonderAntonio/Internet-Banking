using System.ComponentModel.DataAnnotations;

namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Datos necesarios para solicitar una transferencia entre dos cuentas.
    /// </summary>
    public class TransferenciaRequest
    {
        /// <summary>
        /// Cliente que solicita la transferencia. Se usa para validar que la cuenta de origen le pertenece.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "El cliente es obligatorio.")]
        public int ClienteId { get; set; }
        /// <summary>
        /// Identificador de la cuenta de la que se debita el dinero.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "La cuenta de origen es obligatoria.")]
        public int CuentaOrigenId { get; set; }
        /// <summary>
        /// Número de la cuenta que recibe el dinero.
        /// </summary>
        [Required(ErrorMessage = "La cuenta de destino es obligatoria.")]
        [StringLength(30, ErrorMessage = "El número de cuenta de destino no es válido.")]
        public required string NumeroCuentaDestino { get; set; }
        /// <summary>
        /// Monto a transferir. Debe ser mayor que cero.
        /// </summary>
        [Range(0.01, 1000000000, ErrorMessage = "El monto debe ser mayor que cero.")]
        public decimal Monto { get; set; }
    }
}
