using Internet_Banking.Data;
using Internet_Banking.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_Banking.Controllers
{
    /// <summary>
    /// Expone las consultas de una cuenta: sus datos, su saldo y sus transacciones.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de la clase CuentasController.
        /// </summary>
        /// <param name="context">El contexto de base de datos de la aplicación.</param>
        public CuentasController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene los datos de una cuenta.
        /// </summary>
        /// <param name="id">El identificador de la cuenta.</param>
        /// <returns>La cuenta encontrada o 404 si no existe.</returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CuentaDto>> GetCuenta(int id)
        {
            var cuenta = await _context.Cuentas
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CuentaDto
                {
                    Id = c.Id,
                    ClienteId = c.ClienteId,
                    NumeroCuenta = c.NumeroCuenta,
                    TipoCuenta = c.TipoCuenta,
                    Saldo = c.Saldo
                })
                .FirstOrDefaultAsync();

            if (cuenta is null)
            {
                return NotFound();
            }
            return cuenta;
        }

        /// <summary>
        /// Obtiene el saldo de una cuenta (requisito b).
        /// </summary>
        /// <param name="id">El identificador de la cuenta.</param>
        /// <returns>El saldo de la cuenta o 404 si no existe.</returns>
        [HttpGet("{id:int}/saldo")]
        public async Task<ActionResult<SaldoDto>> GetSaldo(int id)
        {
            var saldo = await _context.Cuentas
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new SaldoDto
                {
                    CuentaId = c.Id,
                    NumeroCuenta = c.NumeroCuenta,
                    Saldo = c.Saldo
                })
                .FirstOrDefaultAsync();

            if (saldo is null)
            {
                return NotFound();
            }
            return saldo;
        }

        /// <summary>
        /// Obtiene las transacciones de una cuenta, de la más reciente a la más antigua (requisito c).
        /// Incluye las transacciones donde la cuenta es origen (débito) y donde es destino (crédito).
        /// </summary>
        /// <param name="id">El identificador de la cuenta.</param>
        /// <returns>La lista de transacciones o 404 si la cuenta no existe.</returns>
        [HttpGet("{id:int}/transacciones")]
        public async Task<ActionResult<IEnumerable<TransaccionDto>>> GetTransacciones(int id)
        {
            var existe = await _context.Cuentas.AnyAsync(c => c.Id == id);
            if (!existe)
            {
                return NotFound();
            }

            var transacciones = await _context.Transacciones
                .AsNoTracking()
                .Where(t => t.CuentaOrigenId == id || t.CuentaDestinoId == id)
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.Id)
                .Select(t => new TransaccionDto
                {
                    Id = t.Id,
                    Fecha = t.Fecha,
                    TipoTransaccion = t.TipoTransaccion,
                    Monto = t.Monto,
                    NumeroCuentaOrigen = t.CuentaOrigen != null ? t.CuentaOrigen.NumeroCuenta : null,
                    NumeroCuentaDestino = t.CuentaDestino != null ? t.CuentaDestino.NumeroCuenta : null,
                    Movimiento = t.CuentaOrigenId == id ? "Débito" : "Crédito"
                })
                .ToListAsync();

            return transacciones;
        }
    }
}
