namespace Internet_Banking.Services
{
    /// <summary>
    /// Especifica los motivos por los que una transferencia puede ser rechazada.
    /// </summary>
    public enum ErrorTransferencia
    {
        CuentaOrigenNoExiste,
        CuentaOrigenAjena,
        CuentaDestinoNoExiste,
        MismaCuenta,
        SaldoInsuficiente
    }

    /// <summary>
    /// Representa el resultado de intentar una transferencia: los datos si salió bien, o el motivo del rechazo.
    /// El servicio no conoce HTTP, por eso devuelve un error de negocio y no un código de estado.
    /// </summary>
    public class ResultadoTransferencia
    {
        public Dtos.TransferenciaResponse? Datos { get; private init; }/// Detalle de la transferencia realizada (solo si Exito es verdadero)
        public ErrorTransferencia? Error { get; private init; }/// Motivo del rechazo (solo si Exito es falso)

        /// <summary>
        /// Indica si la transferencia se realizó con éxito.
        /// </summary>
        public bool Exito => Error is null;

        /// <summary>
        /// Crea un resultado exitoso.
        /// </summary>
        /// <param name="datos">El detalle de la transferencia realizada.</param>
        /// <returns>Un resultado exitoso con los datos de la transferencia.</returns>
        public static ResultadoTransferencia Correcto(Dtos.TransferenciaResponse datos) => new() { Datos = datos };

        /// <summary>
        /// Crea un resultado fallido.
        /// </summary>
        /// <param name="error">El motivo del rechazo.</param>
        /// <returns>Un resultado fallido con el motivo del rechazo.</returns>
        public static ResultadoTransferencia Fallido(ErrorTransferencia error) => new() { Error = error };
    }
}
