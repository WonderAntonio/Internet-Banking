namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Datos de una cuenta recibidos desde la API.
    /// </summary>
    public class CuentaViewModel
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NumeroCuenta { get; set; } = string.Empty;
        public string TipoCuenta { get; set; } = string.Empty;/// "Ahorro" o "Corriente"
        public decimal Saldo { get; set; }

        /// <summary>
        /// Nombre legible del tipo de cuenta para mostrar en pantalla.
        /// </summary>
        public string TipoTexto => TipoCuenta == "Ahorro" ? "Cuenta de ahorro" : "Cuenta corriente";
    }
}
