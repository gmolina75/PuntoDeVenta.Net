using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.RedesSociales
{
    /// <summary>
    /// Servicio de integración con redes sociales para aceptar pedidos.
    /// Soporta: Facebook Messenger, Instagram Direct, TikTok, Twitter/X.
    /// Permite recibir pedidos desde redes sociales y convertirlos en órdenes de venta en OpenPOS.
    /// </summary>
    public class SocialMediaOrderService
    {
        private readonly HttpClient _httpClient;

        // Configuraciones por red social
        public Dictionary<string, SocialPlatformConfig> PlatformConfigs { get; } = new Dictionary<string, SocialPlatformConfig>();

        public SocialMediaOrderService()
        {
            _httpClient = new HttpClient();

            // Configuraciones por defecto
            PlatformConfigs["facebook"] = new SocialPlatformConfig
            {
                Name = "Facebook Messenger",
                ApiEndpoint = "https://graph.facebook.com/v18.0/me/messages",
                WebhookEndpoint = "/webhooks/facebook",
                IsEnabled = false
            };

            PlatformConfigs["instagram"] = new SocialPlatformConfig
            {
                Name = "Instagram Direct",
                ApiEndpoint = "https://graph.facebook.com/v18.0/me/messages",
                WebhookEndpoint = "/webhooks/instagram",
                IsEnabled = false
            };

            PlatformConfigs["tiktok"] = new SocialPlatformConfig
            {
                Name = "TikTok",
                ApiEndpoint = "https://open-api.tiktok.com/",
                WebhookEndpoint = "/webhooks/tiktok",
                IsEnabled = false
            };

            PlatformConfigs["twitter"] = new SocialPlatformConfig
            {
                Name = "Twitter/X DM",
                ApiEndpoint = "https://api.twitter.com/2/dm",
                WebhookEndpoint = "/webhooks/twitter",
                IsEnabled = false
            };
        }

        /// <summary>
        /// Procesa un pedido entrante desde Facebook Messenger.
        /// </summary>
        public async Task<SocialOrderResult> ProcessFacebookOrderAsync(string pageAccessToken, string senderId, string messageText)
        {
            try
            {
                Logger.Info($"Facebook: pedido recibido de {senderId}");

                var orderData = ParseOrderFromMessage(messageText, "facebook");

                var result = new SocialOrderResult
                {
                    Platform = "Facebook Messenger",
                    CustomerId = senderId,
                    CustomerName = await GetFacebookUserNameAsync(pageAccessToken, senderId),
                    OrderDetails = orderData,
                    ReceivedAt = DateTime.Now,
                    Status = "Pendiente"
                };

                // Enviar confirmación al cliente por Facebook
                await SendFacebookMessageAsync(pageAccessToken, senderId,
                    $"✅ Pedido recibido en OpenPOS\n\n" +
                    $"📦 Detalles: {orderData}\n" +
                    $"🕒 Recibido: {DateTime.Now:HH:mm}\n" +
                    $"💬 Le confirmaremos cuando esté listo para entrega.");

                Logger.Info($"Facebook: pedido procesado para {senderId}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "SocialMediaOrderService.ProcessFacebookOrderAsync");
                return new SocialOrderResult
                {
                    Platform = "Facebook Messenger",
                    CustomerId = senderId,
                    Status = "Error",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Procesa un pedido entrante desde Instagram Direct.
        /// </summary>
        public async Task<SocialOrderResult> ProcessInstagramOrderAsync(string instagramAccessToken, string senderId, string messageText)
        {
            try
            {
                Logger.Info($"Instagram: pedido recibido de {senderId}");

                var orderData = ParseOrderFromMessage(messageText, "instagram");

                var result = new SocialOrderResult
                {
                    Platform = "Instagram Direct",
                    CustomerId = senderId,
                    CustomerName = await GetInstagramUserNameAsync(instagramAccessToken, senderId),
                    OrderDetails = orderData,
                    ReceivedAt = DateTime.Now,
                    Status = "Pendiente"
                };

                await SendInstagramMessageAsync(instagramAccessToken, senderId,
                    $"✅ ¡Pedido recibido en OpenPOS!\n\n" +
                    $"🛍️ Detalles: {orderData}\n" +
                    $"🕒 Hora: {DateTime.Now:HH:mm}\n" +
                    $"📞 Le escribiremos para confirmar entrega.");

                Logger.Info($"Instagram: pedido procesado para {senderId}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "SocialMediaOrderService.ProcessInstagramOrderAsync");
                return new SocialOrderResult
                {
                    Platform = "Instagram Direct",
                    CustomerId = senderId,
                    Status = "Error",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Procesa un pedido entrante desde TikTok.
        /// </summary>
        public async Task<SocialOrderResult> ProcessTikTokOrderAsync(string tikTokAccessToken, string userId, string messageText)
        {
            try
            {
                Logger.Info($"TikTok: pedido recibido de {userId}");

                var orderData = ParseOrderFromMessage(messageText, "tiktok");

                var result = new SocialOrderResult
                {
                    Platform = "TikTok",
                    CustomerId = userId,
                    OrderDetails = orderData,
                    ReceivedAt = DateTime.Now,
                    Status = "Pendiente"
                };

                Logger.Info($"TikTok: pedido procesado para {userId}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "SocialMediaOrderService.ProcessTikTokOrderAsync");
                return new SocialOrderResult
                {
                    Platform = "TikTok",
                    CustomerId = userId,
                    Status = "Error",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Procesa un pedido entrante desde Twitter/X DM.
        /// </summary>
        public async Task<SocialOrderResult> ProcessTwitterOrderAsync(string twitterAccessToken, string senderId, string messageText)
        {
            try
            {
                Logger.Info($"Twitter: DM recibido de {senderId}");

                var orderData = ParseOrderFromMessage(messageText, "twitter");

                var result = new SocialOrderResult
                {
                    Platform = "Twitter/X DM",
                    CustomerId = senderId,
                    OrderDetails = orderData,
                    ReceivedAt = DateTime.Now,
                    Status = "Pendiente"
                };

                Logger.Info($"Twitter: DM procesado para {senderId}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "SocialMediaOrderService.ProcessTwitterOrderAsync");
                return new SocialOrderResult
                {
                    Platform = "Twitter/X DM",
                    CustomerId = senderId,
                    Status = "Error",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Activa una plataforma de red social.
        /// </summary>
        public void EnablePlatform(string platformName)
        {
            if (PlatformConfigs.ContainsKey(platformName.ToLower()))
            {
                PlatformConfigs[platformName.ToLower()].IsEnabled = true;
                Logger.Info($"Red social activada: {platformName}");
            }
        }

        /// <summary>
        /// Desactiva una plataforma de red social.
        /// </summary>
        public void DisablePlatform(string platformName)
        {
            if (PlatformConfigs.ContainsKey(platformName.ToLower()))
            {
                PlatformConfigs[platformName.ToLower()].IsEnabled = false;
                Logger.Info($"Red social desactivada: {platformName}");
            }
        }

        /// <summary>
        /// Obtiene el estado de todas las plataformas.
        /// </summary>
        public string GetPlatformStatus()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Estado de Redes Sociales ===");
            foreach (var kvp in PlatformConfigs)
            {
                sb.AppendLine($"{kvp.Value.Name}: {(kvp.Value.IsEnabled ? "✅ ACTIVA" : "❌ INACTIVA")}");
            }
            return sb.ToString();
        }

        #region Métodos privados

        private string ParseOrderFromMessage(string message, string platform)
        {
            // Lógica simple para extraer información del pedido del mensaje
            // En una implementación real se usaría NLP o análisis de intenciones
            var orderInfo = new StringBuilder();
            orderInfo.AppendLine($"Origen: {platform}");
            orderInfo.AppendLine($"Mensaje: {message}");
            orderInfo.AppendLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
            return orderInfo.ToString();
        }

        private async Task<string> GetFacebookUserNameAsync(string pageAccessToken, string senderId)
        {
            try
            {
                var url = $"https://graph.facebook.com/v18.0/{senderId}?fields=first_name,last_name&access_token={pageAccessToken}";
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
                    return $"{data.first_name} {data.last_name}";
                }
            }
            catch { }
            return "Cliente Facebook";
        }

        private async Task<string> GetInstagramUserNameAsync(string instagramAccessToken, string senderId)
        {
            try
            {
                var url = $"https://graph.facebook.com/v18.0/{senderId}?fields=username&access_token={instagramAccessToken}";
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
                    return data.username?.ToString() ?? "Cliente Instagram";
                }
            }
            catch { }
            return "Cliente Instagram";
        }

        private async Task<bool> SendFacebookMessageAsync(string pageAccessToken, string recipientId, string message)
        {
            try
            {
                var url = $"https://graph.facebook.com/v18.0/me/messages?access_token={pageAccessToken}";
                var payload = new
                {
                    recipient = new { id = recipientId },
                    message = new { text = message }
                };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        private async Task<bool> SendInstagramMessageAsync(string instagramAccessToken, string recipientId, string message)
        {
            try
            {
                var url = $"https://graph.facebook.com/v18.0/me/messages?access_token={instagramAccessToken}";
                var payload = new
                {
                    recipient = new { id = recipientId },
                    message = new { text = message }
                };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        #endregion

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    /// <summary>
    /// Configuración de una plataforma de red social.
    /// </summary>
    public class SocialPlatformConfig
    {
        public string Name { get; set; }
        public string ApiEndpoint { get; set; }
        public string WebhookEndpoint { get; set; }
        public bool IsEnabled { get; set; }
        public string AccessToken { get; set; }
        public string WebhookSecret { get; set; }
    }

    /// <summary>
    /// Resultado de un pedido desde redes sociales.
    /// </summary>
    public class SocialOrderResult
    {
        public string Platform { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string OrderDetails { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
    }
