namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Datos de una transacción recibidos desde la API, vistos desde la cuenta consultada.
    /// </summary>
    public class TransaccionViewModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoTransaccion { get; set; } = string.Empty;/// "Deposito", "Retiro" o "Transferencia"
        public decimal Monto { get; set; }
        public string? NumeroCuentaOrigen { get; set; }
        public string? NumeroCuentaDestino { get; set; }
        public string Movimiento { get; set; } = string.Empty;/// "Débito" o "Crédito"

        /// <summary>
        /// Indica si la transacción resta dinero a la cuenta consultada.
        /// </summary>
        public bool EsDebito => Movimiento == "Débito";

        /// <summary>
        /// Cuenta en el otro extremo de la transacción: el destino en un débito, el origen en un crédito.
        /// </summary>
        public string Contraparte => (EsDebito ? NumeroCuentaDestino : NumeroCuentaOrigen) ?? "—";
    }
}
