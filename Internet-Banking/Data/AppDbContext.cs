using Microsoft.EntityFrameworkCore;

namespace Internet_Banking.Data
{
    /// <summary>
    /// Representa el contexto de base de datos para la aplicación.
    /// </summary>
    /// Hereda de DbContext, que es la clase principal para interactuar con la base de datos utilizando Entity Framework Core.
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase AppDbContext.
        /// </summary>
        /// <param name="options">Las opciones para configurar el contexto de la base de datos.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        /// <summary>
        /// Obtiene o establece el conjunto de entidades de tipo Cliente en la base de datos.
        /// </summary>
        public DbSet<Models.Cliente> Clientes { get; set; }
        /// <summary>
        /// Obtiene o establece el conjunto de entidades de tipo Cuenta en la base de datos.
        /// </summary>
        public DbSet<Models.Cuenta> Cuentas { get; set; }
        /// <summary>
        /// Obtiene o establece el conjunto de entidades de tipo Transaccion en la base de datos.
        /// </summary>
        public DbSet<Models.Transaccion> Transacciones { get; set; }
        /// <summary>
        /// Configura la estructura de la base de datos.
        /// </summary>
        /// <param name="modelBuilder">Usado para configurar los tipos de entidad y sus propiedades.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /// Llama al método base para asegurar que cualquier configuración adicional se aplique correctamente.
            base.OnModelCreating(modelBuilder);
            /// <summary>
            /// Configuración de la entidad Cliente
            /// </summary>
            /// <param name="entity">El builder para configurar la entidad Cliente.</param>
            /// <param name="modelBuilder">El builder para configurar los tipos de entidad y sus propiedades.</param>
            modelBuilder.Entity<Models.Cliente>(ent =>
            {
                ent.HasKey(e => e.Id);
                ent.Property(e => e.Id).ValueGeneratedOnAdd();
                ent.Property(e => e.NombreCompleto).IsRequired();
            });
            /// <summary>
            /// Configuración de la entidad Cuenta
            /// </summary>
            /// <param name="entity">El builder para configurar la entidad Cuenta.</param>
            /// <param name="modelBuilder">El builder para configurar los tipos de entidad y sus propiedades.</param>
            modelBuilder.Entity<Models.Cuenta>(ent =>
            {
                ent.HasKey(e => e.Id);
                ent.Property(e => e.Id).ValueGeneratedOnAdd();
                ent.HasOne(e => e.Cliente)/// Relación uno a muchos con la entidad Cliente
                   .WithMany(c => c.Cuentas)
                   .HasForeignKey(e => e.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);/// Configura la relación entre Cuenta y Cliente, estableciendo la clave foránea y el comportamiento de eliminación. Restric para que no se pueda eliminar un cliente si tiene cuentas asociadas.
                ent.Property(e => e.NumeroCuenta).IsRequired();
                ent.HasIndex(e => e.NumeroCuenta).IsUnique();/// Configura un índice único en la propiedad NumeroCuenta para garantizar que no haya duplicados.
                ent.Property(e => e.Saldo).HasColumnType("decimal(18,2)");
            });
            /// <summary>
            /// Configuración de la entidad Transaccion
            /// </summary>
            /// <param name="entity">El builder para configurar la entidad Transaccion.</param>
            /// <param name="modelBuilder">El builder para configurar los tipos de entidad y sus propiedades.</param>
            modelBuilder.Entity<Models.Transaccion>(ent =>
            {
                ent.HasKey(e => e.Id);
                ent.Property(e => e.Id).ValueGeneratedOnAdd();
                ent.HasOne(e => e.CuentaOrigen)/// Relación uno a muchos con la entidad Cuenta
                   .WithMany(c => c.TransaccionesEnviadas)
                   .HasForeignKey(e => e.CuentaOrigenId).OnDelete(DeleteBehavior.Restrict);/// Configura la relación entre Transaccion y Cuenta, estableciendo la clave foránea y el comportamiento de eliminación. Restric para que no se pueda eliminar una cuenta si tiene transacciones asociadas.
                ent.HasOne(e => e.CuentaDestino)/// Relación uno a muchos con la entidad Cuenta
                   .WithMany(c => c.TransaccionesRecibidas)
                   .HasForeignKey(e => e.CuentaDestinoId).OnDelete(DeleteBehavior.Restrict);/// Configura la relación entre Transaccion y Cuenta, estableciendo la clave foránea y el comportamiento de eliminación. Restric para que no se pueda eliminar una cuenta si tiene transacciones asociadas.
                ent.Property(e => e.Monto).HasColumnType("decimal(18,2)");
                ent.Property(e => e.Fecha).HasDefaultValueSql("GETDATE()");
            });
        }
    }
}
