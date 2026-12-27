using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.WebApi
{
    /// <summary>
    /// Modelos para pedidos recibidos desde la web (e-commerce, tienda online, etc.)
    /// </summary>
    public class WebOrderRequest
    {
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryTime { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public List<WebOrderItem> Items { get; set; } = new List<WebOrderItem>();
        public string Notes { get; set; }
        public string Source { get; set; } = "Web";
    }

    public class WebOrderItem
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Notes { get; set; }
    }

    public class WebOrderResponse
    {
        public bool Success { get; set; }
        public string OrderId { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
    }

    /// <summary>
    /// Servicio para recibir y procesar pedidos desde la web mediante API REST.
    /// Actúa como consumidor de pedidos desde tiendas online, e-commerce, etc.
    /// </summary>
    public class WebOrderService
    {
        private readonly HttpListener _listener;
        private readonly int _port;
        private bool _isRunning;

        // Cola de pedidos recibidos
        private readonly Queue<WebOrderRequest> _pedidosPendientes = new Queue<WebOrderRequest>();
        private readonly object _lock = new object();

        public WebOrderService(int port = 8080)
        {
            _port = port;
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://+:{_port}/api/orders/");
        }

        /// <summary>
        /// Inicia el servidor API para recibir pedidos web
        /// </summary>
        public void Start()
        {
            try
            {
                _listener.Start();
                _isRunning = true;
                Task.Run(() => EscucharPeticionesAsync());
                Logger.Info($"WebOrderService: API de pedidos web iniciada en puerto {_port}");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "WebOrderService.Start");
            }
        }

        /// <summary>
        /// Detiene el servidor API
        /// </summary>
        public void Stop()
        {
            _isRunning = false;
            _listener.Stop();
            Logger.Info("WebOrderService: API de pedidos web detenida");
        }

        private async Task EscucharPeticionesAsync()
        {
            while (_isRunning)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = ProcesarPeticionAsync(context);
                }
                catch (Exception ex)
                {
                    if (_isRunning)
                        Logger.Error(ex, "WebOrderService.EscucharPeticionesAsync");
                }
            }
        }

        private async Task ProcesarPeticionAsync(HttpListenerContext context)
        {
            try
            {
                var request = context.Request;
                var response = context.Response;

                // CORS headers
                response.AddHeader("Access-Control-Allow-Origin", "*");
                response.AddHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS");
                response.AddHeader("Access-Control-Allow-Headers", "Content-Type");

                if (request.HttpMethod == "OPTIONS")
                {
                    response.StatusCode = 200;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "POST" && request.Url.AbsolutePath.Contains("/api/orders"))
                {
                    using var reader = new System.IO.StreamReader(request.InputStream, request.ContentEncoding);
                    var body = await reader.ReadToEndAsync();

                    var orderRequest = JsonConvert.DeserializeObject<WebOrderRequest>(body);
                    if (orderRequest == null)
                    {
                        ResponderError(response, 400, "Cuerpo de solicitud inválido");
                        return;
                    }

                    // Procesar el pedido
                    lock (_lock)
                    {
                        _pedidosPendientes.Enqueue(orderRequest);
                    }

                    Logger.Info($"WebOrderService: pedido recibido desde web - {orderRequest.OrderNumber}");

                    var responseObj = new WebOrderResponse
                    {
                        Success = true,
                        OrderId = orderRequest.OrderNumber,
                        Message = "Pedido recibido correctamente",
                        Status = "Pendiente"
                    };

                    ResponderJson(response, 200, responseObj);
                }
                else if (request.HttpMethod == "GET" && request.Url.AbsolutePath.Contains("/api/orders/pending"))
                {
                    List<WebOrderRequest> pendientes;
                    lock (_lock)
                    {
                        pendientes = _pedidosPendientes.ToList();
                        _pedidosPendientes.Clear();
                    }

                    var responseObj = new
                    {
                        Success = true,
                        Count = pendientes.Count,
                        Orders = pendientes
                    };

                    ResponderJson(response, 200, responseObj);
                }
                else
                {
                    ResponderError(response, 404, "Endpoint no encontrado");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "WebOrderService.ProcesarPeticionAsync");
                try { ResponderError(context.Response, 500, ex.Message); } catch { }
            }
        }

        private void ResponderJson(HttpListenerResponse response, int statusCode, object data)
        {
            response.StatusCode = statusCode;
            response.ContentType = "application/json";
            var json = JsonConvert.SerializeObject(data);
            var buffer = Encoding.UTF8.GetBytes(json);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }

        private void ResponderError(HttpListenerResponse response, int statusCode, string message)
        {
            response.StatusCode = statusCode;
            response.ContentType = "application/json";
            var json = JsonConvert.SerializeObject(new { Success = false, Message = message });
            var buffer = Encoding.UTF8.GetBytes(json);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }

        /// <summary>
        /// Obtiene los pedidos pendientes recibidos desde la web
        /// </summary>
        public List<WebOrderRequest> ObtenerPedidosPendientes()
        {
            lock (_lock)
            {
                var lista = _pedidosPendientes.ToList();
                _pedidosPendientes.Clear();
                return lista;
            }
        }

        /// <summary>
        /// Verifica si el servidor está corriendo
        /// </summary>
        public bool IsRunning => _isRunning;
    }
}
