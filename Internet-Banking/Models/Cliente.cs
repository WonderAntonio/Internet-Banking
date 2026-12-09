namespace Internet_Banking.Models
{
    /// <summary>
    /// Representa a un cliente del sistema bancario.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public required string NombreCompleto { get; set; }
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
        public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();/// Relación uno a muchos con la entidad Cuenta
    }
}
