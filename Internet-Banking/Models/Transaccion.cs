namespace Internet_Banking.Models
{ 
    /// <summary>
    /// Especifica el tipo de operación realizada en una transacción.
    /// </summary>
    public enum TipoTransaccion
    {
        Deposito,
        Retiro,
        Transferencia
    }
    /// <summary>
    /// Representa una transacción bancaria, incluyendo información sobre las cuentas involucradas, el tipo de transacción, el monto y la fecha de la operación.
    /// </summary>
    public class Transaccion
    {
        public int Id { get; set; }
        public int? CuentaOrigenId { get; set; }/// Referencia a la cuenta de origen (puede ser nula para depósitos)
        public Cuenta? CuentaOrigen { get; set; }/// Referencia de navegación a la cuenta de origen
        public int? CuentaDestinoId { get; set; }/// Referencia a la cuenta de destino (puede ser nula para retiros)
        public Cuenta? CuentaDestino { get; set; }/// Referencia de navegación a la cuenta de destino
        public TipoTransaccion TipoTransaccion { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
