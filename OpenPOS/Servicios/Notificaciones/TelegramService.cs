using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Notificaciones
{
    /// <summary>
    /// Servicio de notificaciones v�a Telegram Bot API.
    /// Permite enviar mensajes, alertas de ventas, confirmaciones de pedidos
    /// y notificaciones operativas a clientes y administradores por Telegram.
    /// </summary>
    public class TelegramService
    {
        private readonly string _botToken;
        private readonly HttpClient _httpClient;

        public TelegramService(string botToken)
        {
            _botToken = botToken ?? throw new ArgumentNullException(nameof(botToken));
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Envía un mensaje de texto a un chat de Telegram.
        /// </summary>
        public async Task<bool> SendMessageAsync(long chatId, string text, bool disableWebPagePreview = true)
        {
            try
            {
                var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
                var payload = new
                {
                    chat_id = chatId,
                    text = text,
                    parse_mode = "HTML",
                    disable_web_page_preview = disableWebPagePreview
                };

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info($"Telegram: mensaje enviado a chat {chatId}");
                    return true;
                }

                Logger.Warn($"Telegram: error enviando mensaje a chat {chatId}: {response.StatusCode}");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "TelegramService.SendMessageAsync");
                return false;
            }
        }

        /// <summary>
        /// Envía notificación de nueva venta por Telegram.
        /// </summary>
        public async Task<bool> NotifyNewSaleAsync(long chatId, string saleNumber, decimal total, string customerName, string timestamp)
        {
            var message = $"🛒 <b>Nueva Venta</b>\n" +
                          $"📄 Número: {saleNumber}\n" +
                          $"💰 Total: ${total:F2}\n" +
                          $"👤 Cliente: {customerName}\n" +
                          $"🕒 Fecha: {timestamp}";

            return await SendMessageAsync(chatId, message);
        }

        /// <summary>
        /// Envía alerta de stock bajo por Telegram.
        /// </summary>
        public async Task<bool> NotifyLowStockAsync(long chatId, string productName, int currentStock, int minStock)
        {
            var message = $"⚠️ <b>Stock Bajo</b>\n" +
                          $"📦 Producto: {productName}\n" +
                          $"📊 Stock actual: {currentStock}\n" +
                          $"📉 Stock mínimo: {minStock}\n" +
                          $"✅ Acción: Reabastecer producto";

            return await SendMessageAsync(chatId, message);
        }

        /// <summary>
        /// Envía confirmación de pedido a cliente por Telegram.
        /// </summary>
        public async Task<bool> NotifyOrderConfirmedAsync(long chatId, string orderNumber, string status, string deliveryDate)
        {
            var message = $"✅ <b>Pedido Confirmado</b>\n" +
                          $"📦 Pedido: {orderNumber}\n" +
                          $"📋 Estado: {status}\n" +
                          $"🚚 Entrega estimada: {deliveryDate}\n" +
                          $"💬 Gracias por su compra en OpenPOS";

            return await SendMessageAsync(chatId, message);
        }

        /// <summary>
        /// Obtiene información del bot de Telegram.
        /// </summary>
        public async Task<bool> ValidateTokenAsync()
        {
            try
            {
                var url = $"https://api.telegram.org/bot{_botToken}/getMe";
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
