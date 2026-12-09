namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Resultado de una transferencia realizada con éxito.
    /// </summary>
    public class TransferenciaResponse
    {
        public int TransaccionId { get; set; }
        public DateTime Fecha { get; set; }
        public required string NumeroCuentaOrigen { get; set; }
        public required string NumeroCuentaDestino { get; set; }
        public decimal Monto { get; set; }
        public decimal NuevoSaldoOrigen { get; set; }
    }
}
