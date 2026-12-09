namespace Internet_Banking.Models
{
    /// <summary>
    /// Especifica los tipos de cuenta bancaria disponibles.
    /// </summary>
    public enum TipoCuenta
    {
        Ahorro,
        Corriente
    }
    /// <summary>
    /// Representa una cuenta bancaria y sus datos personales y financieros.
    /// </summary>
    public class Cuenta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public required string NumeroCuenta { get; set; }
        public decimal Saldo { get; set; }
        public TipoCuenta TipoCuenta { get; set; }
        public ICollection<Transaccion> TransaccionesEnviadas { get; set; } = new List<Transaccion>();/// Relación uno a muchos con la entidad Transaccion (transacciones enviadas)
        public ICollection<Transaccion> TransaccionesRecibidas { get; set; } = new List<Transaccion>();/// Relación uno a muchos con la entidad Transaccion (transacciones recibidas)
    }
}
