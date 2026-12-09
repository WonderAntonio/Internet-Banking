namespace Internet_Banking.Dtos
{
    /// <summary>
    /// Datos públicos de un cliente que expone la API.
    /// </summary>
    public class ClienteDto
    {
        public int Id { get; set; }
        public required string NombreCompleto { get; set; }
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
    }
}
