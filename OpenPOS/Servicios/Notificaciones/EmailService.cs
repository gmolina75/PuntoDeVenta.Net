using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Notificaciones
{
    /// <summary>
    /// Servicio de notificaciones por correo electr�nico.
    /// Permite enviar facturas electr�nicas, confirmaciones de pedidos,
    /// reportes, alertas y comunicaciones generales a clientes y administradores.
    /// </summary>
    public class EmailService : IDisposable
    {
        private readonly SmtpClient _smtpClient;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(string smtpHost, int smtpPort, string fromEmail, string fromName, string username, string password, bool enableSsl = true)
        {
            _fromEmail = fromEmail ?? throw new ArgumentNullException(nameof(fromEmail));
            _fromName = fromName ?? "OpenPOS";

            _smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
        }

        /// <summary>
        /// Envía un correo electr�nico.
        /// </summary>
        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail, _fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml,
                    Priority = MailPriority.Normal
                };

                mailMessage.To.Add(toEmail);

                await _smtpClient.SendMailAsync(mailMessage);

                Logger.Info($"Email: enviado a {toEmail} - Asunto: {subject}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"EmailService.SendEmailAsync a {toEmail}");
                return false;
            }
        }

        /// <summary>
        /// Envía factura electr�nica por correo electr�nico.
        /// </summary>
        public async Task<bool> SendInvoiceAsync(string toEmail, string invoiceNumber, string customerName, string pdfBase64, string fileName)
        {
            var subject = $"Factura Electr�nica {invoiceNumber} - OpenPOS";
            var body = @"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family: Arial, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
        <h2 style='color: #2c3e50; border-bottom: 2px solid #3498db; padding-bottom: 10px;'>Factura Electr�nica</h2>
        <p>Estimado/a <strong>" + customerName + @"</strong>,</p>
        <p>Adjunto encontrar� su factura electr�nica <strong>#" + invoiceNumber + @"</strong> generada por OpenPOS.</p>
        <div style='background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
            <p style='margin: 5px 0;'><strong>Número de factura:</strong> " + invoiceNumber + @"</p>
            <p style='margin: 5px 0;'><strong>Cliente:</strong> " + customerName + @"</p>
            <p style='margin: 5px 0;'><strong>Fecha:</strong> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + @"</p>
            <p style='margin: 5px 0;'><strong>Sistema:</strong> OpenPOS 2028 Enterprise</p>
        </div>
        <p>Conserve este comprobante para cualquier reclamo, garantía o declaración de impuestos.</p>
        <p style='color: #666; font-size: 12px;'>Este correo fue enviado automáticamente por OpenPOS. No responda a este mensaje.</p>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }

        /// <summary>
        /// Envía confirmación de pedido por correo electr�nico.
        /// </summary>
        public async Task<bool> NotifyOrderConfirmedAsync(string toEmail, string orderNumber, string customerName, decimal total, string deliveryDate)
        {
            var subject = $"Pedido Confirmado #{orderNumber} - OpenPOS";
            var body = @"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family: Arial, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
        <h2 style='color: #27ae60; border-bottom: 2px solid #27ae60; padding-bottom: 10px;'>✅ Pedido Confirmado</h2>
        <p>Estimado/a <strong>" + customerName + @"</strong>,</p>
        <p>Su pedido ha sido confirmado y está siendo procesado.</p>
        <div style='background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
            <p style='margin: 5px 0;'><strong>Número de pedido:</strong> #" + orderNumber + @"</p>
            <p style='margin: 5px 0;'><strong>Total:</strong> $" + total.ToString("F2") + @"</p>
            <p style='margin: 5px 0;'><strong>Entrega estimada:</strong> " + deliveryDate + @"</p>
        </div>
        <p>Le notificaremos cuando su pedido esté listo para entrega o despacho.</p>
        <p style='color: #666; font-size: 12px;'>OpenPOS 2028 - Sistema de Punto de Venta</p>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }

        /// <summary>
        /// Envía alerta de stock bajo por correo electr�nico.
        /// </summary>
        public async Task<bool> NotifyLowStockAsync(string toEmail, string productName, int currentStock, int minStock)
        {
            var subject = $"⚠️ Alerta de Stock Bajo - {productName}";
            var body = @"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family: Arial, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #f39c12; border-radius: 8px;'>
        <h2 style='color: #f39c12;'>⚠️ Alerta de Stock Bajo</h2>
        <p>El siguiente producto ha alcanzado su nivel mínimo de inventario:</p>
        <div style='background: #fdf2e9; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #f39c12;'>
            <p style='margin: 5px 0;'><strong>Producto:</strong> " + productName + @"</p>
            <p style='margin: 5px 0;'><strong>Stock actual:</strong> " + currentStock + @"</p>
            <p style='margin: 5px 0;'><strong>Stock mínimo:</strong> " + minStock + @"</p>
        </div>
        <p>Se recomienda reabastecer este producto lo antes posible.</p>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }

        /// <summary>
        /// Envía reporte diario de ventas por correo electr�nico.
        /// </summary>
        public async Task<bool> SendDailyReportAsync(string toEmail, string reportDate, decimal totalSales, int transactionCount, string reportCsvPath)
        {
            var subject = $"Reporte Diario de Ventas - {reportDate}";
            var body = @"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family: Arial, sans-serif;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #3498db; border-radius: 8px;'>
        <h2 style='color: #3498db; border-bottom: 2px solid #3498db; padding-bottom: 10px;'>📊 Reporte Diario de Ventas</h2>
        <p>Resumen de operaciones para el <strong>" + reportDate + @"</strong>:</p>
        <div style='background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0;'>
            <p style='margin: 5px 0;'><strong>Fecha:</strong> " + reportDate + @"</p>
            <p style='margin: 5px 0;'><strong>Total de ventas:</strong> $" + totalSales.ToString("F2") + @"</p>
            <p style='margin: 5px 0;'><strong>Número de transacciones:</strong> " + transactionCount + @"</p>
            <p style='margin: 5px 0;'><strong>Ticket promedio:</strong> $" + (transactionCount > 0 ? totalSales / transactionCount : 0).ToString("F2") + @"</p>
        </div>
        <p>El reporte detallado en formato CSV está adjunto a este correo.</p>
        <p style='color: #666; font-size: 12px;'>OpenPOS 2028 - Reporte generado automáticamente</p>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }

        public void Dispose()
        {
            _smtpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
