using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Pasarelas
{
    /// <summary>
    /// Implementación de Stripe Payment Gateway.
    /// Integra con la API de Stripe para procesar pagos con tarjetas, reembolsos y más.
    /// </summary>
    public class StripeService : IPaymentGateway
    {
        private readonly string _secretKey;
        private readonly HttpClient _httpClient;

        public string Name => "Stripe";

        public bool IsConfigured
        {
            get
            {
                if (string.IsNullOrEmpty(_secretKey)) return false;
                try
                {
                    // Validación básica - en producción verificarías las llaves en configuración
                    return !string.IsNullOrWhiteSpace(_secretKey) && _secretKey.Length > 20;
                }
                catch
                {
                    return false;
                }
            }
        }

        public StripeService(string secretKey)
        {
            _secretKey = secretKey ?? throw new ArgumentNullException(nameof(secretKey));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_secretKey}");
            _httpClient.DefaultRequestHeaders.Add("Stripe-Version", "2024-09-30");
        }

        /// <summary>
        /// Procesa un pago con tarjeta mediante Stripe
        /// </summary>
        public async Task<PaymentResult> ProcessPaymentAsync(string cardNumber, string expiry, string cvv, decimal amount, string currency, string customerEmail, string customerName)
        {
            try
            {
                // Formatear datos para Stripe
                var payload = new Dictionary<string, object>
                {
                    ["amount"] = (int)(amount * 100), // Stripe usa centavos
                    ["currency"] = currency.ToLower() == "mxn" ? "mxn" : "usd",
                    ["source"] = new Dictionary<string, object>
                    {
                        ["number"] = cardNumber,
                        ["exp_month"] = expiry.Split('/')[0],
                        ["exp_year"] = expiry.Split('/')[1],
                        ["cvc"] = cvv
                    },
                    ["receipt_email"] = customerEmail,
                                                ["description"] = $"Venta OpenPOS - {customerName}"
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://api.stripe.com/v1/charges", content);

                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic stripeResponse = JsonConvert.DeserializeObject(responseJson);

                var result = new PaymentResult
                {
                    Amount = amount,
                    TransactionId = stripeResponse?.id?.ToString(),
                    Approved = response.IsSuccessStatusCode,
                    PaymentMethod = "Card",
                    ProviderResponse = responseJson
                };

                if (response.IsSuccessStatusCode)
                {
                    result.Success = true;
                    result.AuthorizationCode = stripeResponse?.paid ? "000" : null;
                    Logger.Info($"Stripe: pago aprobado - {result.TransactionId} - ${amount:F2}");
                }
                else
                {
                    result.ErrorCode = stripeResponse?.code?.ToString();
                    result.ErrorMessage = stripeResponse?.message?.ToString() ?? "Error desconocido";
                    Logger.Warn($"Stripe: error en pago - {result.ErrorCode}: {result.ErrorMessage}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "StripeService.ProcessPaymentAsync");
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "CONNECTION_ERROR"
                };
            }
        }

        /// <summary>
        /// Procesa un reembolso mediante Stripe
        /// </summary>
        public async Task<PaymentResult> RefundAsync(string transactionId, decimal amount, string reason)
        {
            try
            {
                var payload = new { amount = (int)(amount * 100), reason = reason };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"https://api.stripe.com/v1/charges/{transactionId}/refund", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic stripeResponse = JsonConvert.DeserializeObject(responseJson);

                var result = new PaymentResult
                {
                    TransactionId = transactionId,
                    Amount = amount,
                    Approved = response.IsSuccessStatusCode,
                    Success = response.IsSuccessStatusCode,
                    ProviderResponse = responseJson
                };

                if (response.IsSuccessStatusCode)
                {
                    result.TransactionId = stripeResponse?.id?.ToString();
                    Logger.Info($"Stripe: reembolso aprobado - {transactionId}");
                }
                else
                {
                    result.ErrorCode = stripeResponse?.code?.ToString();
                    result.ErrorMessage = stripeResponse?.message?.ToString() ?? "Error en reembolso";
                    Logger.Warn($"Stripe: error en reembolso - {result.ErrorCode}: {result.ErrorMessage}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "StripeService.RefundAsync");
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "CONNECTION_ERROR"
                };
            }
        }

        /// <summary>
        /// Consulta el estado de una transacción
        /// </summary>
        public async Task<PaymentResult> GetStatusAsync(string transactionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://api.stripe.com/v1/charges/{transactionId}");
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic stripeResponse = JsonConvert.DeserializeObject(responseJson);

                var result = new PaymentResult
                {
                    TransactionId = transactionId,
                    Approved = stripeResponse?.paid ?? false,
                    Success = response.IsSuccessStatusCode,
                    Amount = stripeResponse?.amount ? stripeResponse.amount / 100m : 0,
                    PaymentMethod = stripeResponse?.source ? stripeResponse.source?.id?.ToString() : null,
                    ProviderResponse = responseJson
                };

                if (response.IsSuccessStatusCode)
                {
                    result.Success = true;
                    result.AuthorizationCode = stripeResponse?.balance_transactions ? "000" : null;
                }
                else
                {
                    result.ErrorCode = stripeResponse?.code?.ToString();
                    result.ErrorMessage = stripeResponse?.message?.ToString() ?? "Error al consultar estado";
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "StripeService.GetStatusAsync");
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "CONNECTION_ERROR"
                };
            }
        }

        /// <summary>
        /// Genera un enlace de pago para el cliente
        /// </summary>
        public async Task<string> GeneratePaymentLinkAsync(decimal amount, string currency, string description, string returnUrl, string cancelUrl)
        {
            try
            {
                var payload = new Dictionary<string, object>
                {
                    ["url"] = returnUrl,
                    ["payment_amount"] = (int)(amount * 100),
                    ["currency"] = currency.ToLower() == "mxn" ? "mxn" : "usd",
                    ["expires_at"] = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd")
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://api.stripe.com/v1/payment_links", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic stripeResponse = JsonConvert.DeserializeObject(responseJson);

                if (response.IsSuccessStatusCode && stripeResponse?.url != null)
                {
                    Logger.Info($"Stripe: enlace de pago generado - {stripeResponse.url}");
                    return stripeResponse.url;
                }
                else
                {
                    Logger.Warn($"Stripe: error al generar enlace - {responseJson}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "StripeService.GeneratePaymentLinkAsync");
                return null;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
