using System;
using System.Threading.Tasks;

namespace OpenPOS.Servicios.Pasarelas
{
    /// <summary>
    /// Interfaz base para pasarelas de pago.
    /// Define el contrato estándar para procesar pagos, reembolsos y consultas.
    /// </summary>
    public interface IPaymentGateway
    {
        /// <summary>
        /// Nombre de la pasarela (ej: "Stripe", "PayPal", "Redsys")
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Indica si la pasarela está configurada y lista para usarse
        /// </summary>
        bool IsConfigured { get; }

        /// <summary>
        /// Procesa un pago con tarjeta
        /// </summary>
        Task<PaymentResult> ProcessPaymentAsync(string cardNumber, string expiry, string cvv, decimal amount, string currency, string customerEmail, string customerName);

        /// <summary>
        /// Procesa un reembolso/void
        /// </summary>
        Task<PaymentResult> RefundAsync(string transactionId, decimal amount, string reason);

        /// <summary>
        /// Consulta el estado de una transacción
        /// </summary>
        Task<PaymentResult> GetStatusAsync(string transactionId);

        /// <summary>
        /// Genera un enlace de pago para el cliente
        /// </summary>
        Task<string> GeneratePaymentLinkAsync(decimal amount, string currency, string description, string returnUrl, string cancelUrl);
    }

    /// <summary>
    /// Resultado de una operación de pago
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public bool Approved { get; set; }
        public string TransactionId { get; set; }
        public string AuthorizationCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
        public string PaymentMethod { get; set; }
        public string ProviderResponse { get; set; }
        public decimal Amount { get; set; }
        public string AuthCode { get; set; }

        public override string ToString()
        {
            if (Success)
            {
                return $"✅ Pago Aprobado - ID: {TransactionId} - Código: {AuthorizationCode} - Monto: ${Amount:F2}";
            }
            else
            {
                return $"❌ Pago Rechazado - Error: {ErrorMessage} (Código: {ErrorCode})";
            }
        }
    }
}
