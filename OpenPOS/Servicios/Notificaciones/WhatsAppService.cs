using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Notificaciones
{
    /// <summary>
    /// Servicio de notificaciones y pedidos v�a WhatsApp (WhatsApp Business API / WhatsApp Web).
    /// Permite enviar mensajes de texto, confirmaciones de pedidos, facturas electr�nicas
    /// y notificaciones de entrega a clientes por WhatsApp.
    /// </summary>
    public class WhatsAppService
    {
        private readonly string _apiUrl;
        private readonly string _apiToken;
        private readonly string _phoneNumberId;
        private readonly HttpClient _httpClient;

        public WhatsAppService(string apiUrl, string apiToken, string phoneNumberId)
        {
            _apiUrl = apiUrl ?? "https://graph.facebook.com/v18.0";
            _apiToken = apiToken ?? throw new ArgumentNullException(nameof(apiToken));
            _phoneNumberId = phoneNumberId ?? throw new ArgumentNullException(nameof(phoneNumberId));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiToken}");
        }

        /// <summary>
        /// Envía un mensaje de texto por WhatsApp.
        /// </summary>
        public async Task<bool> SendTextMessageAsync(string toPhone, string message)
        {
            try
            {
                var formattedPhone = FormatPhoneNumber(toPhone);

                var url = $"{_apiUrl}/{_phoneNumberId}/messages";
                var payload = new
                {
                    messaging_product = "whatsapp",
                    to = formattedPhone,
                    type = "text",
                    text = new { body = message }
                };

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info($"WhatsApp: mensaje enviado a {formattedPhone}");
                    return true;
                }

                Logger.Warn($"WhatsApp: error enviando mensaje a {formattedPhone}: {response.StatusCode}");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "WhatsAppService.SendTextMessageAsync");
                return false;
            }
        }

        /// <summary>
        /// Envía confirmación de pedido por WhatsApp.
        /// </summary>
        public async Task<bool> NotifyOrderConfirmedAsync(string toPhone, string orderNumber, string customerName, decimal total, string deliveryDate)
        {
            var message = $"✅ *Pedido Confirmado - OpenPOS*\n\n" +
                          $"👤 Cliente: {customerName}\n" +
                          $"📦 Pedido: {orderNumber}\n" +
                          $"💰 Total: ${total:F2}\n" +
                          $"🚚 Entrega estimada: {deliveryDate}\n\n" +
                          $"Gracias por su compra. Le notificaremos cuando su pedido esté listo para despacho o entrega.";

            return await SendTextMessageAsync(toPhone, message);
        }

        /// <summary>
        /// Envía factura electrónica por WhatsApp (enlace para descarga).
        /// </summary>
        public async Task<bool> SendInvoiceAsync(string toPhone, string invoiceNumber, string invoicePdfUrl, string customerName)
        {
            var message = $"🧾 *Factura Electr�nica - OpenPOS*\n\n" +
                          $"👤 Cliente: {customerName}\n" +
                          $"📄 Factura: {invoiceNumber}\n\n" +
                          $"📥 Puede descargar su factura aqu�:\n{invoicePdfUrl}\n\n" +
                          $"Conserve este comprobante para cualquier reclamo o garant�a.";

            return await SendTextMessageAsync(toPhone, message);
        }

        /// <summary>
        /// Envía notificación de pedido listo para recoger o entregar.
        /// </summary>
        public async Task<bool> NotifyOrderReadyAsync(string toPhone, string orderNumber, string customerName, string pickupAddress)
        {
            var message = $"📦 *Pedido Listo para Entrega - OpenPOS*\n\n" +
                          $"👤 Cliente: {customerName}\n" +
                          $"📦 Pedido: {orderNumber}\n" +
                          $"📍 Direcci�n de entrega: {pickupAddress}\n\n" +
                          $"Su pedido est� listo. Un repartidor se contactar� próximamente.";

            return await SendTextMessageAsync(toPhone, message);
        }

        /// <summary>
        /// Envía enlace para realizar pedido desde WhatsApp (catálogo).
        /// </summary>
        public async Task<bool> SendCatalogAsync(string toPhone, string catalogUrl, string customerName)
        {
            var message = $"🛍️ *Catálogo de Productos - OpenPOS*\n\n" +
                          $"👤 Hola {customerName},\n\n" +
                          $"Explore nuestros productos y realice su pedido directamente desde WhatsApp:\n" +
                          $"{catalogUrl}\n\n" +
                          $"¡Le esperamos en su próxima compra!";

            return await SendTextMessageAsync(toPhone, message);
        }

        /// <summary>
        /// Valida credenciales de WhatsApp Business API.
        /// </summary>
        public async Task<bool> ValidateCredentialsAsync()
        {
            try
            {
                var url = $"{_apiUrl}/{_phoneNumberId}";
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private string FormatPhoneNumber(string phone)
        {
            var cleaned = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (!cleaned.StartsWith("+"))
            {
                cleaned = "+" + cleaned;
            }

            return cleaned;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
