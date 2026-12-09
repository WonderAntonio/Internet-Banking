using Internet_Banking.Web.Services;
using System.Globalization;

namespace Internet_Banking.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); /// Crea un constructor de aplicación web que se utiliza para configurar y construir la aplicación.

            /// Usa un punto como separador decimal para que los montos del formulario se interpreten igual en cualquier equipo.
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

            /// Añade servicios al contenedor.
            builder.Services.AddControllersWithViews();

            /// La sesión guarda el cliente que ingresó (su Id y su nombre).
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            /// Registra el cliente HTTP que consume la WebAPI. La URL base se lee de appsettings.json (ApiSettings:BaseUrl).
            builder.Services.AddHttpClient<BankingApiClient>(client =>
            {
                var urlBase = builder.Configuration["ApiSettings:BaseUrl"]
                    ?? throw new InvalidOperationException("Falta la configuración ApiSettings:BaseUrl.");
                client.BaseAddress = new Uri(urlBase);
            });

            var app = builder.Build();

            app.UseExceptionHandler("/Home/Error");/// Muestra una página de error amigable, por ejemplo cuando la API no está en ejecución.

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
