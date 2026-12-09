using Internet_Banking.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;


namespace Internet_Banking
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); /// Crea un constructor de aplicación web que se utiliza para configurar y construir la aplicación.

            /// Añade servicios al contenedor.
            builder.Services.AddDbContext<Data.AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("AppDbContext")));/// Configura el contexto de base de datos para usar SQL Server con la cadena de conexión especificada en la configuración de la aplicación.

            builder.Services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));/// Serializa los enums como texto (Ahorro, Deposito...) en lugar de números.

            builder.Services.AddScoped<TransferenciaService>();/// Registra el servicio de transferencias; se crea una instancia por cada petición HTTP.

            builder.Services.AddOpenApi();/// Configura la generación de documentación OpenAPI (Swagger) para la API.

            var app = builder.Build();


            if (app.Environment.IsDevelopment())/// Comprueba si la aplicación se está ejecutando en un entorno de desarrollo.
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();/// Redirige automáticamente las solicitudes HTTP a HTTPS para mejorar la seguridad.

            app.UseAuthorization();/// Habilita la autorización en la aplicación, lo que permite controlar el acceso a los recursos según las políticas de seguridad definidas.


            app.MapControllers();/// Mapea los controladores a las rutas correspondientes, permitiendo que las solicitudes HTTP se dirijan a los métodos de acción adecuados en los controladores.

            app.Run();/// Inicia la aplicación y comienza a escuchar las solicitudes entrantes.
        }
    }
}
