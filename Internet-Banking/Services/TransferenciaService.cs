using Internet_Banking.Data;
using Internet_Banking.Dtos;
using Internet_Banking.Models;
using Microsoft.EntityFrameworkCore;

namespace Internet_Banking.Services
{
    /// <summary>
    /// Contiene las reglas de negocio de las transferencias entre cuentas.
    /// </summary>
    public class TransferenciaService
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de la clase TransferenciaService.
        /// </summary>
        /// <param name="context">El contexto de base de datos de la aplicación.</param>
        public TransferenciaService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Realiza una transferencia entre dos cuentas (requisito d).
        /// Debita el origen, acredita el destino y registra una única transacción, todo dentro de una transacción de base de datos.
        /// </summary>
        /// <param name="request">Los datos de la transferencia.</param>
        /// <returns>El resultado de la transferencia: los datos si salió bien, o el motivo del rechazo.</returns>
        public async Task<ResultadoTransferencia> TransferirAsync(TransferenciaRequest request)
        {
            var monto = Math.Round(request.Monto, 2);/// Los montos se manejan con dos decimales, igual que la columna decimal(18,2)
            var numeroDestino = request.NumeroCuentaDestino.Trim();

            var origen = await _context.Cuentas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CuentaOrigenId);/// Obtiene la cuenta de origen sin seguimiento para evitar problemas de concurrencia y mejorar el rendimiento.
            if (origen is null)
            {
                return ResultadoTransferencia.Fallido(ErrorTransferencia.CuentaOrigenNoExiste);
            }
            if (origen.ClienteId != request.ClienteId)
            {
                return ResultadoTransferencia.Fallido(ErrorTransferencia.CuentaOrigenAjena);
            }

            var destino = await _context.Cuentas.AsNoTracking().FirstOrDefaultAsync(c => c.NumeroCuenta == numeroDestino);/// Obtiene la cuenta de destino sin seguimiento para evitar problemas de concurrencia y mejorar el rendimiento.
            if (destino is null)
            {
                return ResultadoTransferencia.Fallido(ErrorTransferencia.CuentaDestinoNoExiste);
            }
            if (destino.Id == origen.Id)
            {
                return ResultadoTransferencia.Fallido(ErrorTransferencia.MismaCuenta);
            }

            await using var transaccionDb = await _context.Database.BeginTransactionAsync();/// Si se sale del método sin confirmar, la transacción se revierte automáticamente al liberarse.

            /// El débito valida el saldo en la misma sentencia SQL, así dos transferencias simultáneas no pueden dejar la cuenta en negativo.
            var filasDebitadas = await _context.Cuentas
                .Where(c => c.Id == origen.Id && c.Saldo >= monto)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Saldo, c => c.Saldo - monto));/// Actualiza el saldo de la cuenta de origen solo si hay suficiente saldo, y devuelve el número de filas afectadas.
            if (filasDebitadas == 0)
            {
                return ResultadoTransferencia.Fallido(ErrorTransferencia.SaldoInsuficiente);
            }

            await _context.Cuentas
                .Where(c => c.Id == destino.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Saldo, c => c.Saldo + monto));/// Actualiza el saldo de la cuenta de destino, sumando el monto transferido.

            var transaccion = new Transaccion
            {
                CuentaOrigenId = origen.Id,
                CuentaDestinoId = destino.Id,
                TipoTransaccion = TipoTransaccion.Transferencia,
                Monto = monto,
                Fecha = DateTime.Now
            };
            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();
            await transaccionDb.CommitAsync();

            var nuevoSaldoOrigen = await _context.Cuentas
                .AsNoTracking()
                .Where(c => c.Id == origen.Id)
                .Select(c => c.Saldo)
                .FirstAsync();

            return ResultadoTransferencia.Correcto(new TransferenciaResponse
            {
                TransaccionId = transaccion.Id,
                Fecha = transaccion.Fecha,
                NumeroCuentaOrigen = origen.NumeroCuenta,
                NumeroCuentaDestino = destino.NumeroCuenta,
                Monto = monto,
                NuevoSaldoOrigen = nuevoSaldoOrigen
            });
        }
    }
}
