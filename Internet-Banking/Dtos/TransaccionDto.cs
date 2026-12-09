using Internet_Banking.Models;

namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Representa una transacción vista desde la perspectiva de una cuenta concreta.
    /// </summary>
    public class TransaccionDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public TipoTransaccion TipoTransaccion { get; set; }
        public decimal Monto { get; set; }
        public string? NumeroCuentaOrigen { get; set; }/// Nulo cuando la transacción es un depósito
        public string? NumeroCuentaDestino { get; set; }/// Nulo cuando la transacción es un retiro
        public required string Movimiento { get; set; }/// "Débito" si la cuenta consultada es el origen, "Crédito" si es el destino
    }
}
