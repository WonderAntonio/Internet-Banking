using Internet_Banking.Data;
using Internet_Banking.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_Banking.Controllers
{
        /// <summary>
        /// Expone las consultas de clientes y de las cuentas que poseen.
        /// </summary>
        [ApiController]
        [Route("api/[controller]")]
        public class ClientesController : ControllerBase
        {
            private readonly AppDbContext _context;

            /// <summary>
            /// Inicializa una nueva instancia de la clase ClientesController.
            /// </summary>
            /// <param name="context">El contexto de base de datos de la aplicación.</param>
            public ClientesController(AppDbContext context)
            {
                _context = context;
            }

            /// <summary>
            /// Busca un cliente por su correo electrónico. Se usa para el ingreso del cliente a la aplicación.
            /// </summary>
            /// <param name="correo">El correo electrónico del cliente.</param>
            /// <returns>El cliente encontrado o 404 si no existe.</returns>
            [HttpGet("buscar")]
            public async Task<ActionResult<ClienteDto>> BuscarPorCorreo([FromQuery] string correo)
            {
                var correoBuscado = correo.Trim();
                var cliente = await _context.Clientes
                    .AsNoTracking()
                    .Where(c => c.Correo == correoBuscado)
                    .Select(c => new ClienteDto
                    {
                        Id = c.Id,
                        NombreCompleto = c.NombreCompleto,
                        Correo = c.Correo,
                        Telefono = c.Telefono
                    })
                    .FirstOrDefaultAsync();

                if (cliente is null)
                {
                    return NotFound();
                }
                return cliente;
            }

            /// <summary>
            /// Obtiene los datos de un cliente.
            /// </summary>
            /// <param name="id">El identificador del cliente.</param>
            /// <returns>El cliente encontrado o 404 si no existe.</returns>
            [HttpGet("{id:int}")]
            public async Task<ActionResult<ClienteDto>> GetCliente(int id)
            {
                var cliente = await _context.Clientes
                    .AsNoTracking()
                    .Where(c => c.Id == id)
                    .Select(c => new ClienteDto
                    {
                        Id = c.Id,
                        NombreCompleto = c.NombreCompleto,
                        Correo = c.Correo,
                        Telefono = c.Telefono
                    })
                    .FirstOrDefaultAsync();

                if (cliente is null)
                {
                    return NotFound();
                }
                return cliente;
            }

            /// <summary>
            /// Obtiene las cuentas que posee un cliente, con su saldo actual (requisitos a y b).
            /// </summary>
            /// <param name="id">El identificador del cliente.</param>
            /// <returns>La lista de cuentas del cliente o 404 si el cliente no existe.</returns>
            [HttpGet("{id:int}/cuentas")]
            public async Task<ActionResult<IEnumerable<CuentaDto>>> GetCuentas(int id)
            {
                var existe = await _context.Clientes.AnyAsync(c => c.Id == id);
                if (!existe)
                {
                    return NotFound();
                }

                var cuentas = await _context.Cuentas
                    .AsNoTracking()
                    .Where(c => c.ClienteId == id)
                    .OrderBy(c => c.NumeroCuenta)
                    .Select(c => new CuentaDto
                    {
                        Id = c.Id,
                        ClienteId = c.ClienteId,
                        NumeroCuenta = c.NumeroCuenta,
                        TipoCuenta = c.TipoCuenta,
                        Saldo = c.Saldo
                    })
                    .ToListAsync();

                return cuentas;
            }
        }

}
