namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Representa el saldo disponible de una cuenta.
    /// </summary>
    public class SaldoDto
    {
        public int CuentaId { get; set; }
        public required string NumeroCuenta { get; set; }
        public decimal Saldo { get; set; }
    }
}
