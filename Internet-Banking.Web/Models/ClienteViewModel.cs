namespace Internet_Banking.Web.Models
{
    /// <summary>
    /// Datos de un cliente recibidos desde la API.
    /// </summary>
    public class ClienteViewModel
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
    }
}
