using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Pasarelas
{
    /// <summary>
    /// Implementación de Mercado Pago Payment Gateway.
    /// Integra con la API de Mercado Pago para procesar pagos en Latinoamérica.
    /// </summary>
    public class MercadoPagoService : IPaymentGateway
    {
        private readonly string _accessToken;
        private readonly HttpClient _httpClient;

        public string Name => "MercadoPago";

        public bool IsConfigured
        {
            get
            {
                if (string.IsNullOrEmpty(_accessToken)) return false;
                try
                {
                    return !string.IsNullOrWhiteSpace(_accessToken) && _accessToken.Length > 20;
                }
                catch
                {
                    return false;
                }
            }
        }

        public MercadoPagoService(string accessToken)
        {
            _accessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
        }

        /// <summary>
        /// Procesa un pago con tarjeta mediante Mercado Pago
        /// </summary>
        public async Task<PaymentResult> ProcessPaymentAsync(string cardNumber, string expiry, string cvv, decimal amount, string currency, string customerEmail, string customerName)
        {
            try
            {
                var payload = new Dictionary<string, object>
                {
                    ["transaction_amount"] = amount,
                    ["token"] = GenerateCardToken(cardNumber, expiry, cvv),
                    ["description"] = $"Venta OpenPOS - {customerName}",
                    ["installments"] = 1,
                    ["payment_method_id"] = "visa",
                    ["payer"] = new Dictionary<string, object>
                    {
                        ["email"] = customerEmail,
                        ["first_name"] = customerName.Split(' ')[0],
                        ["last_name"] = customerName.Contains(" ") ? customerName.Split(' ')[1] : ""
                    }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://api.mercadopago.com/v1/payments", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic mpResponse = JsonConvert.DeserializeObject(responseJson);

                var result = new PaymentResult
                {
                    Amount = amount,
                    TransactionId = mpResponse?.id?.ToString(),
                    Approved = response.IsSuccessStatusCode && mpResponse?.status?.ToString() == "approved",
                    PaymentMethod = "Card",
                    ProviderResponse = responseJson
                };

                if (result.Approved)
                {
                    result.Success = true;
                    result.AuthorizationCode = mpResponse?.authorization_code?.ToString();
                    Logger.Info($"MercadoPago: pago aprobado - {result.TransactionId} - ${amount:F2}");
                }
                else
                {
                    result.ErrorCode = mpResponse?.status?.ToString();
                    result.ErrorMessage = mpResponse?.status_detail?.ToString() ?? "Error desconocido";
                    Logger.Warn($"MercadoPago: error en pago - {result.ErrorCode}: {result.ErrorMessage}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MercadoPagoService.ProcessPaymentAsync");
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "CONNECTION_ERROR"
                };
            }
        }

        /// <summary>
        /// Procesa un reembolso mediante Mercado Pago
        /// </summary>
        public async Task<PaymentResult> RefundAsync(string transactionId, decimal amount, string reason)
        {
            try
            {
                var payload = new { amount = amount };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"https://api.mercadopago.com/v1/payments/{transactionId}/refunds", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic mpResponse = JsonConvert.DeserializeObject(responseJson);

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
                    result.TransactionId = mpResponse?.id?.ToString();
                    Logger.Info($"MercadoPago: reembolso aprobado - {transactionId}");
                }
                else
                {
                    result.ErrorCode = mpResponse?.status?.ToString();
                    result.ErrorMessage = mpResponse?.message?.ToString() ?? "Error en reembolso";
                    Logger.Warn($"MercadoPago: error en reembolso - {result.ErrorCode}: {result.ErrorMessage}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MercadoPagoService.RefundAsync");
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
                var response = await _httpClient.GetAsync($"https://api.mercadopago.com/v1/payments/{transactionId}");
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic mpResponse = JsonConvert.DeserializeObject(responseJson);

                var result = new PaymentResult
                {
                    TransactionId = transactionId,
                    Approved = mpResponse?.status?.ToString() == "approved",
                    Success = response.IsSuccessStatusCode,
                    Amount = mpResponse?.transaction_amount != null ? (decimal)mpResponse.transaction_amount : 0,
                    PaymentMethod = mpResponse?.payment_method_id?.ToString(),
                    ProviderResponse = responseJson
                };

                if (response.IsSuccessStatusCode)
                {
                    result.Success = true;
                    result.AuthorizationCode = mpResponse?.authorization_code?.ToString();
                }
                else
                {
                    result.ErrorCode = mpResponse?.status?.ToString();
                    result.ErrorMessage = mpResponse?.message?.ToString() ?? "Error al consultar estado";
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MercadoPagoService.GetStatusAsync");
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ErrorCode = "CONNECTION_ERROR"
                };
            }
        }

        /// <summary>
        /// Genera un enlace de pago (Checkout Pro)
        /// </summary>
        public async Task<string> GeneratePaymentLinkAsync(decimal amount, string currency, string description, string returnUrl, string cancelUrl)
        {
            try
            {
                var payload = new Dictionary<string, object>
                {
                    ["items"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["title"] = description,
                            ["quantity"] = 1,
                            ["unit_price"] = amount
                        }
                    },
                    ["back_urls"] = new Dictionary<string, string>
                    {
                        ["success"] = returnUrl,
                        ["failure"] = cancelUrl,
                        ["pending"] = cancelUrl
                    },
                    ["auto_return"] = "approved"
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://api.mercadopago.com/checkout/preferences", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic mpResponse = JsonConvert.DeserializeObject(responseJson);

                if (response.IsSuccessStatusCode && mpResponse?.init_point != null)
                {
                    Logger.Info($"MercadoPago: enlace de pago generado - {mpResponse.init_point}");
                    return mpResponse.init_point;
                }
                else
                {
                    Logger.Warn($"MercadoPago: error al generar enlace - {responseJson}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MercadoPagoService.GeneratePaymentLinkAsync");
                return null;
            }
        }

        private string GenerateCardToken(string cardNumber, string expiry, string cvv)
        {
            // En producción, esto se haría mediante la API de Mercado Pago
            // Aquí se simula un token para desarrollo
            return $"card_token_{Guid.NewGuid():N}";
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
