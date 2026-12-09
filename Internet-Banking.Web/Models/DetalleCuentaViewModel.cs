namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Agrupa una cuenta con sus transacciones para la pantalla de detalle.
    /// </summary>
    public class DetalleCuentaViewModel
    {
        public required CuentaViewModel Cuenta { get; set; }
        public List<TransaccionViewModel> Transacciones { get; set; } = new();
    }
}
