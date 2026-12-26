using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Notificaciones
{
    /// <summary>
    /// Hub de Notificaciones Unificado.
    /// Orquesta todas las notificaciones: Telegram, WhatsApp, Email, Redes Sociales.
    /// Permite enviar notificaciones multi-canal a clientes y administradores.
    /// </summary>
    public class NotificationHub
    {
        private readonly TelegramService _telegram;
        private readonly WhatsAppService _whatsapp;
        private readonly EmailService _email;
        private readonly SocialMediaOrderService _socialMedia;

        public NotificationHub(
            TelegramService telegram = null,
            WhatsAppService whatsapp = null,
            EmailService email = null,
            SocialMediaOrderService socialMedia = null)
        {
            _telegram = telegram;
            _whatsapp = whatsapp;
            _email = email;
            _socialMedia = socialMedia;
        }

        #region Notificaciones de Venta

        /// <summary>
        /// Notifica una nueva venta por todos los canales configurados.
        /// </summary>
        public async Task<NotificationResult> NotifyNewSaleAsync(
            string customerPhone = null,
            long? customerTelegramChatId = null,
            string customerEmail = null,
            string saleNumber = null,
            decimal total = 0,
            string customerName = "Cliente",
            string timestamp = null)
        {
            var result = new NotificationResult { SaleNumber = saleNumber, Timestamp = timestamp ?? DateTime.Now.ToString("dd/MM/yyyy HH:mm") };
            timestamp = result.Timestamp;

            // WhatsApp
            if (!string.IsNullOrEmpty(customerPhone) && _whatsapp != null)
            {
                var sent = await _whatsapp.SendTextMessageAsync(customerPhone,
                    $"🛒 *Nueva Venta - OpenPOS*\n\n" +
                    $"📄 Número: {saleNumber}\n" +
                    $"💰 Total: ${total:F2}\n" +
                    $"👤 Cliente: {customerName}\n" +
                    $"🕒 Fecha: {timestamp}\n\n" +
                    $"Gracias por su compra.");
                result.WhatsAppSent = sent;
                if (sent) Logger.Info($"Notificación venta por WhatsApp: {customerPhone}");
            }

            // Telegram
            if (customerTelegramChatId.HasValue && _telegram != null)
            {
                var sent = await _telegram.NotifyNewSaleAsync(customerTelegramChatId.Value, saleNumber, total, customerName, timestamp);
                result.TelegramSent = sent;
                if (sent) Logger.Info($"Notificación venta por Telegram: chat {customerTelegramChatId.Value}");
            }

            // Email
            if (!string.IsNullOrEmpty(customerEmail) && _email != null)
            {
                var sent = await _email.SendEmailAsync(customerEmail,
                    $"Confirmación de Venta #{saleNumber} - OpenPOS",
                    $"<h2>Confirmación de Venta</h2><p>Estimado/a {customerName},</p><p>Su venta #{saleNumber} por un total de ${total:F2} ha sido registrada.</p><p>Fecha: {timestamp}</p>",
                    true);
                result.EmailSent = sent;
                if (sent) Logger.Info($"Notificación venta por Email: {customerEmail}");
            }

            result.Success = result.WhatsAppSent || result.TelegramSent || result.EmailSent;
            return result;
        }

        /// <summary>
        /// Notifica confirmación de pedido.
        /// </summary>
        public async Task<NotificationResult> NotifyOrderConfirmedAsync(
            string customerPhone = null,
            long? customerTelegramChatId = null,
            string customerEmail = null,
            string orderNumber = null,
            string customerName = null,
            decimal total = 0,
            string deliveryDate = null)
        {
            var result = new NotificationResult { OrderNumber = orderNumber };

            // WhatsApp
            if (!string.IsNullOrEmpty(customerPhone) && _whatsapp != null)
            {
                var sent = await _whatsapp.NotifyOrderConfirmedAsync(customerPhone, orderNumber, customerName, total, deliveryDate ?? "Por confirmar");
                result.WhatsAppSent = sent;
            }

            // Telegram
            if (customerTelegramChatId.HasValue && _telegram != null)
            {
                var sent = await _telegram.NotifyOrderConfirmedAsync(customerTelegramChatId.Value, orderNumber, "Confirmado", deliveryDate ?? "Por confirmar");
                result.TelegramSent = sent;
            }

            // Email
            if (!string.IsNullOrEmpty(customerEmail) && _email != null)
            {
                var sent = await _email.NotifyOrderConfirmedAsync(customerEmail, orderNumber, customerName, total, deliveryDate ?? "Por confirmar");
                result.EmailSent = sent;
            }

            result.Success = result.WhatsAppSent || result.TelegramSent || result.EmailSent;
            return result;
        }

        /// <summary>
        /// Notifica alerta de stock bajo.
        /// </summary>
        public async Task<NotificationResult> NotifyLowStockAsync(
            string adminEmail = null,
            long? adminTelegramChatId = null,
            string productName = null,
            int currentStock = 0,
            int minStock = 0)
        {
            var result = new NotificationResult();

            // Email al administrador
            if (!string.IsNullOrEmpty(adminEmail) && _email != null)
            {
                var sent = await _email.NotifyLowStockAsync(adminEmail, productName, currentStock, minStock);
                result.EmailSent = sent;
            }

            // Telegram al administrador
            if (adminTelegramChatId.HasValue && _telegram != null)
            {
                var sent = await _telegram.NotifyLowStockAsync(adminTelegramChatId.Value, productName, currentStock, minStock);
                result.TelegramSent = sent;
            }

            result.Success = result.EmailSent || result.TelegramSent;
            return result;
        }

        /// <summary>
        /// Envía factura electrónica por email y WhatsApp.
        /// </summary>
        public async Task<NotificationResult> SendInvoiceAsync(
            string customerPhone = null,
            string customerEmail = null,
            string invoiceNumber = null,
            string customerName = null,
            string pdfUrl = null)
        {
            var result = new NotificationResult { InvoiceNumber = invoiceNumber };

            // WhatsApp con enlace de factura
            if (!string.IsNullOrEmpty(customerPhone) && _whatsapp != null && !string.IsNullOrEmpty(pdfUrl))
            {
                var sent = await _whatsapp.SendInvoiceAsync(customerPhone, invoiceNumber, pdfUrl, customerName);
                result.WhatsAppSent = sent;
            }

            // Email con factura
            if (!string.IsNullOrEmpty(customerEmail) && _email != null)
            {
                var sent = await _email.SendInvoiceAsync(customerEmail, invoiceNumber, customerName, null, $"{invoiceNumber}.pdf");
                result.EmailSent = sent;
            }

            result.Success = result.WhatsAppSent || result.EmailSent;
            return result;
        }

        #endregion

        #region Configuración de Canales

        public bool IsTelegramConfigured => _telegram != null;
        public bool IsWhatsAppConfigured => _whatsapp != null;
        public bool IsEmailConfigured => _email != null;
        public bool IsSocialMediaConfigured => _socialMedia != null;

        #endregion
    }

    /// <summary>
    /// Resultado de una operación de notificación.
    /// </summary>
    public class NotificationResult
    {
        public string SaleNumber { get; set; }
        public string OrderNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string Timestamp { get; set; }
        public bool WhatsAppSent { get; set; }
        public bool TelegramSent { get; set; }
        public bool EmailSent { get; set; }
        public bool Success { get; set; }

        public override string ToString()
        {
            var channels = new List<string>();
            if (WhatsAppSent) channels.Add("WhatsApp");
            if (TelegramSent) channels.Add("Telegram");
            if (EmailSent) channels.Add("Email");
            return $"Notificación: {(Success ? "ÉXITO" : "FALLO")} [{string.Join(", ", channels)}]";
        }
    }
}
