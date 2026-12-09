using Internet_Banking.Dtos;
using Internet_Banking.Services;
using Microsoft.AspNetCore.Mvc;

namespace Internet_Banking.Controllers
{
    /// <summary>
    /// Permite realizar transferencias de una cuenta a otra.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransferenciasController : ControllerBase
    {
        private readonly TransferenciaService _transferenciaService;

        /// <summary>
        /// Inicializa una nueva instancia de la clase TransferenciasController.
        /// </summary>
        /// <param name="transferenciaService">El servicio con las reglas de negocio de las transferencias.</param>
        public TransferenciasController(TransferenciaService transferenciaService)
        {
            _transferenciaService = transferenciaService;
        }

        /// <summary>
        /// Realiza una transferencia entre dos cuentas (requisito d).
        /// Delega las reglas de negocio en el servicio y traduce su resultado a una respuesta HTTP.
        /// </summary>
        /// <param name="request">Los datos de la transferencia.</param>
        /// <returns>El detalle de la transferencia realizada, o un error con la causa del rechazo.</returns>
        [HttpPost]
        public async Task<ActionResult<TransferenciaResponse>> Transferir([FromBody] TransferenciaRequest request)
        {
            var resultado = await _transferenciaService.TransferirAsync(request);/// Llama al servicio para realizar la transferencia y obtiene el resultado (éxito o motivo de rechazo).
            if (resultado.Exito)
            {
                return Ok(resultado.Datos);
            }

            /// Convierte el motivo de rechazo del negocio en el código de estado HTTP y el mensaje que ve el cliente.
            return resultado.Error switch
            {
                ErrorTransferencia.CuentaOrigenNoExiste => Problem(detail: "La cuenta de origen no existe.", statusCode: StatusCodes.Status404NotFound),
                ErrorTransferencia.CuentaOrigenAjena => Problem(detail: "La cuenta de origen no pertenece al cliente.", statusCode: StatusCodes.Status403Forbidden),
                ErrorTransferencia.CuentaDestinoNoExiste => Problem(detail: "La cuenta de destino no existe.", statusCode: StatusCodes.Status400BadRequest),
                ErrorTransferencia.MismaCuenta => Problem(detail: "La cuenta de origen y la de destino no pueden ser la misma.", statusCode: StatusCodes.Status400BadRequest),
                ErrorTransferencia.SaldoInsuficiente => Problem(detail: "Saldo insuficiente para realizar la transferencia.", statusCode: StatusCodes.Status400BadRequest),
                _ => Problem(detail: "No se pudo realizar la transferencia.", statusCode: StatusCodes.Status400BadRequest)
            };
        }
    }
}
