using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Pasarelas
{
    /// <summary>
    /// Hub de Pagos Unificado.
    /// Orquesta todas las pasarelas de pago disponibles (Stripe, MercadoPago, PayPal, etc.)
    /// Permite procesar pagos, reembolsos y generar enlaces de pago de forma centralizada.
    /// </summary>
    public class PaymentHub
    {
        private readonly Dictionary<string, IPaymentGateway> _gateways = new Dictionary<string, IPaymentGateway>(StringComparer.OrdinalIgnoreCase);

        public PaymentHub()
        {
        }

        /// <summary>
        /// Registra una pasarela de pago
        /// </summary>
        public void RegisterGateway(string name, IPaymentGateway gateway)
        {
            if (gateway == null) throw new ArgumentNullException(nameof(gateway));
            _gateways[name] = gateway;
            Logger.Info($"Pasarela de pago registrada: {name} ({gateway.Name})");
        }

        /// <summary>
        /// Obtiene una pasarela por nombre
        /// </summary>
        public IPaymentGateway GetGateway(string name)
        {
            return _gateways.TryGetValue(name, out var gateway) ? gateway : null;
        }

        /// <summary>
        /// Obtiene la lista de pasarelas registradas
        /// </summary>
        public List<string> GetRegisteredGateways()
        {
            return _gateways.Keys.ToList();
        }

        /// <summary>
        /// Procesa un pago con tarjeta usando la pasarela especificada
        /// </summary>
        public async Task<PaymentResult> ProcessCardPaymentAsync(string gatewayName, string cardNumber, string expiry, string cvv, decimal amount, string currency, string customerEmail, string customerName)
        {
            var gateway = GetGateway(gatewayName);
            if (gateway == null)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Pasarela '{gatewayName}' no encontrada",
                    ErrorCode = "GATEWAY_NOT_FOUND"
                };
            }

            if (!gateway.IsConfigured)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Pasarela '{gatewayName}' no está configurada",
                    ErrorCode = "GATEWAY_NOT_CONFIGURED"
                };
            }

            var result = await gateway.ProcessPaymentAsync(cardNumber, expiry, cvv, amount, currency, customerEmail, customerName);

            Logger.Info($"PaymentHub: pago procesado con {gatewayName} - {result}");
            return result;
        }

        /// <summary>
        /// Procesa un reembolso usando la pasarela especificada
        /// </summary>
        public async Task<PaymentResult> RefundPaymentAsync(string gatewayName, string transactionId, decimal amount, string reason)
        {
            var gateway = GetGateway(gatewayName);
            if (gateway == null)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Pasarela '{gatewayName}' no encontrada",
                    ErrorCode = "GATEWAY_NOT_FOUND"
                };
            }

            var result = await gateway.RefundAsync(transactionId, amount, reason);

            Logger.Info($"PaymentHub: reembolso procesado con {gatewayName} - {result}");
            return result;
        }

        /// <summary>
        /// Consulta el estado de una transacción
        /// </summary>
        public async Task<PaymentResult> GetTransactionStatusAsync(string gatewayName, string transactionId)
        {
            var gateway = GetGateway(gatewayName);
            if (gateway == null)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Pasarela '{gatewayName}' no encontrada",
                    ErrorCode = "GATEWAY_NOT_FOUND"
                };
            }

            var result = await gateway.GetStatusAsync(transactionId);

            Logger.Info($"PaymentHub: estado consultado con {gatewayName} - {result}");
            return result;
        }

        /// <summary>
        /// Genera un enlace de pago para el cliente
        /// </summary>
        public async Task<string> GeneratePaymentLinkAsync(string gatewayName, decimal amount, string currency, string description, string returnUrl, string cancelUrl)
        {
            var gateway = GetGateway(gatewayName);
            if (gateway == null || !gateway.IsConfigured)
            {
                Logger.Warn($"PaymentHub: no se puede generar enlace de pago - pasarela '{gatewayName}' no disponible");
                return null;
            }

            var link = await gateway.GeneratePaymentLinkAsync(amount, currency, description, returnUrl, cancelUrl);

            if (!string.IsNullOrEmpty(link))
            {
                Logger.Info($"PaymentHub: enlace de pago generado con {gatewayName}");
            }

            return link;
        }

        /// <summary>
        /// Obtiene todas las pasarelas disponibles y configuradas
        /// </summary>
        public List<GatewayInfo> GetAvailableGateways()
        {
            var result = new List<GatewayInfo>();
            foreach (var kvp in _gateways)
            {
                result.Add(new GatewayInfo
                {
                    Name = kvp.Key,
                    DisplayName = kvp.Value.Name,
                    IsConfigured = kvp.Value.IsConfigured,
                    IsAvailable = kvp.Value.IsConfigured
                });
            }
            return result;
        }
    }

    /// <summary>
    /// Información de una pasarela de pago
    /// </summary>
    public class GatewayInfo
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public bool IsConfigured { get; set; }
        public bool IsAvailable { get; set; }
    }
}
