using Internet_Banking.Models;

namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Datos de una cuenta bancaria que expone la API, incluyendo su saldo actual.
    /// </summary>
    public class CuentaDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public required string NumeroCuenta { get; set; }
        public TipoCuenta TipoCuenta { get; set; }
        public decimal Saldo { get; set; }
    }
}
