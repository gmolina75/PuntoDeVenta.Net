using System;
using System.Collections.Generic;
using System.Linq;
using OpenPOS.Logging;

namespace OpenPOS.Servicios.Fidelizacion
{
    /// <summary>
    /// Servicio de Fidelización / Lealtad de Clientes.
    /// Gestiona puntos, niveles, recompensas y canjes para clientes frecuentes.
    /// Compatible con todos los verticales: restaurantes, farmacias, minimarkets, etc.
    /// </summary>
    public class LoyaltyService
    {
        private readonly LoyaltyProgramConfig _config;

        // En memoria - en producción usar base de datos
        private readonly Dictionary<string, LoyaltyCustomer> _customers = new Dictionary<string, LoyaltyCustomer>();
        private readonly List<LoyaltyTransaction> _transactions = new List<LoyaltyTransaction>();
        private readonly List<LoyaltyReward> _rewards = new List<LoyaltyReward>();

        public LoyaltyService(LoyaltyProgramConfig config = null)
        {
            _config = config ?? new LoyaltyProgramConfig();

            // Inicializar recompensas por defecto
            InitializeDefaultRewards();
        }

        #region Gestión de Clientes

        /// <summary>
        /// Registra un nuevo cliente en el programa de fidelización.
        /// </summary>
        public LoyaltyCustomer RegisterCustomer(string customerId, string name, string phone = null,
            string email = null, string documentNumber = null)
        {
            if (_customers.ContainsKey(customerId))
            {
                throw new InvalidOperationException($"El cliente {customerId} ya está registrado en fidelización");
            }

            var customer = new LoyaltyCustomer
            {
                CustomerId = customerId,
                Name = name,
                Phone = phone,
                Email = email,
                DocumentNumber = documentNumber,
                TotalPoints = 0,
                AvailablePoints = 0,
                LifetimePoints = 0,
                TierLevel = 1,
                EnrollmentDate = DateTime.Now,
                LastActivityDate = DateTime.Now,
                IsActive = true
            };

            _customers[customerId] = customer;

            Logger.Info($"Fidelización: cliente registrado - {customerId} ({name})");
            return customer;
        }

        /// <summary>
        /// Obtiene un cliente por su ID.
        /// </summary>
        public LoyaltyCustomer GetCustomer(string customerId)
        {
            return _customers.TryGetValue(customerId, out var customer) ? customer : null;
        }

        /// <summary>
        /// Busca cliente por número de documento (DNI, RUC, etc.).
        /// </summary>
        public LoyaltyCustomer FindByDocument(string documentNumber)
        {
            return _customers.Values.FirstOrDefault(c =>
                !string.IsNullOrEmpty(c.DocumentNumber) &&
                c.DocumentNumber.Equals(documentNumber, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Busca cliente por teléfono.
        /// </summary>
        public LoyaltyCustomer FindByPhone(string phone)
        {
            return _customers.Values.FirstOrDefault(c =>
                !string.IsNullOrEmpty(c.Phone) &&
                c.Phone.Equals(phone, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Actualiza información del cliente.
        /// </summary>
        public bool UpdateCustomer(string customerId, string name = null, string phone = null,
            string email = null, bool? isActive = null)
        {
            if (!_customers.TryGetValue(customerId, out var customer))
                return false;

            if (!string.IsNullOrEmpty(name)) customer.Name = name;
            if (!string.IsNullOrEmpty(phone)) customer.Phone = phone;
            if (!string.IsNullOrEmpty(email)) customer.Email = email;
            if (isActive.HasValue) customer.IsActive = isActive.Value;

            Logger.Info($"Fidelización: cliente actualizado - {customerId}");
            return true;
        }

        #endregion

        #region Acumulación de Puntos

        /// <summary>
        /// Acumula puntos por una compra realizada.
        /// </summary>
        public LoyaltyTransaction EarnPoints(string customerId, decimal saleAmount, string reference = null, string description = null)
        {
            if (!_config.IsEnabled)
                return null;

            if (!_customers.TryGetValue(customerId, out var customer))
                throw new InvalidOperationException($"Cliente {customerId} no encontrado en programa de fidelización");

            if (saleAmount < _config.MinimumPurchaseForPoints)
            {
                Logger.Warn($"Fidelización: compra ${saleAmount} menor al mínimo ${_config.MinimumPurchaseForPoints}, no se otorgan puntos");
                return null;
            }

            // Calcular puntos ganados
            int pointsEarned = (int)(saleAmount * _config.PointsPerDollar);

            // Bonificación por nivel
            var tier = _config.Tiers.FirstOrDefault(t => t.Level == customer.TierLevel);
            if (tier != null && tier.DiscountPercent > 0)
            {
                // Bonificación del 10% extra por nivel Oro/Platino
                if (customer.TierLevel >= 3)
                    pointsEarned = (int)(pointsEarned * 1.1m);
            }

            // Actualizar cliente
            customer.TotalPoints += pointsEarned;
            customer.AvailablePoints += pointsEarned;
            customer.LifetimePoints += pointsEarned;
            customer.LastActivityDate = DateTime.Now;

            // Actualizar nivel según puntos acumulados
            UpdateCustomerTier(customer);

            // Crear transacción
            var transaction = new LoyaltyTransaction
            {
                TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12),
                CustomerId = customerId,
                Points = pointsEarned,
                Type = "Earn",
                Reference = reference,
                Description = description ?? $"Puntos ganados por compra de ${saleAmount:F2}",
                CreatedAt = DateTime.Now,
                SaleAmount = saleAmount
            };

            _transactions.Add(transaction);

            Logger.Info($"Fidelización: {pointsEarned} puntos otorgados a {customerId} (compra ${saleAmount:F2})");
            return transaction;
        }

        /// <summary>
        /// Canjea puntos por descuento o recompensa.
        /// </summary>
        public LoyaltyTransaction RedeemPoints(string customerId, int pointsToRedeem, string reference = null, string description = null)
        {
            if (!_config.IsEnabled)
                return null;

            if (!_customers.TryGetValue(customerId, out var customer))
                throw new InvalidOperationException($"Cliente {customerId} no encontrado");

            if (pointsToRedeem <= 0)
                throw new ArgumentException("Los puntos a canjear deben ser mayores a cero");

            if (customer.AvailablePoints < pointsToRedeem)
                throw new InvalidOperationException($"Puntos insuficientes. Disponibles: {customer.AvailablePoints}, Solicitados: {pointsToRedeem}");

            // Calcular valor del descuento
            decimal discountValue = pointsToRedeem * _config.PointsToDollarRatio;

            // Actualizar cliente
            customer.AvailablePoints -= pointsToRedeem;
            customer.LastActivityDate = DateTime.Now;

            // Crear transacción de canje
            var transaction = new LoyaltyTransaction
            {
                TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12),
                CustomerId = customerId,
                Points = -pointsToRedeem,
                Type = "Redeem",
                Reference = reference,
                Description = description ?? $"Puntos canjeados por ${discountValue:F2} de descuento",
                CreatedAt = DateTime.Now,
                SaleAmount = discountValue
            };

            _transactions.Add(transaction);

            Logger.Info($"Fidelización: {pointsToRedeem} puntos canjeados por {customerId} (descuento ${discountValue:F2})");
            return transaction;
        }

        /// <summary>
        /// Calcula descuento disponible por puntos para un cliente.
        /// </summary>
        public decimal CalculateAvailableDiscount(string customerId, decimal saleAmount)
        {
            if (!_customers.TryGetValue(customerId, out var customer))
                return 0;

            var tier = _config.Tiers.FirstOrDefault(t => t.Level == customer.TierLevel);
            int maxDiscountPercent = tier != null ? (int)tier.DiscountPercent : 0;

            // Máximo descuento permitido por nivel
            decimal maxDiscountAmount = saleAmount * (maxDiscountPercent / 100m);

            // Valor máximo de puntos disponibles
            decimal maxPointsValue = customer.AvailablePoints * _config.PointsToDollarRatio;

            // El menor de ambos límites
            return Math.Min(maxDiscountAmount, maxPointsValue);
        }

        private void UpdateCustomerTier(LoyaltyCustomer customer)
        {
            var newTier = _config.Tiers
                .Where(t => t.MinPoints <= customer.LifetimePoints)
                .OrderByDescending(t => t.Level)
                .FirstOrDefault();

            if (newTier != null && newTier.Level > customer.TierLevel)
            {
                int oldTier = customer.TierLevel;
                customer.TierLevel = newTier.Level;
                Logger.Info($"Fidelización: {customer.CustomerId} ascendió de nivel {oldTier} a {newTier.Level} ({newTier.Name})");
            }
        }

        #endregion

        #region Recompensas

        /// <summary>
        /// Obtiene todas las recompensas disponibles.
        /// </summary>
        public List<LoyaltyReward> GetAvailableRewards()
        {
            return _rewards.Where(r => r.IsActive && r.StockQuantity > 0).ToList();
        }

        /// <summary>
        /// Canjea puntos por una recompensa específica.
        /// </summary>
        public bool RedeemReward(string customerId, string rewardId)
        {
            if (!_customers.TryGetValue(customerId, out var customer))
                throw new InvalidOperationException($"Cliente {customerId} no encontrado");

            var reward = _rewards.FirstOrDefault(r => r.RewardId == rewardId && r.IsActive);
            if (reward == null)
                throw new InvalidOperationException($"Recompensa {rewardId} no disponible");

            if (customer.AvailablePoints < reward.PointsRequired)
                throw new InvalidOperationException($"Puntos insuficientes. Se requieren {reward.PointsRequired}, disponibles: {customer.AvailablePoints}");

            if (reward.StockQuantity <= 0)
                throw new InvalidOperationException("La recompensa no tiene stock disponible");

            // Canjear
            customer.AvailablePoints -= reward.PointsRequired;
            reward.StockQuantity--;
            customer.LastActivityDate = DateTime.Now;

            var transaction = new LoyaltyTransaction
            {
                TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12),
                CustomerId = customerId,
                Points = -reward.PointsRequired,
                Type = "Redeem",
                Reference = rewardId,
                Description = $"Recompensa canjeada: {reward.Name}",
                CreatedAt = DateTime.Now
            };

            _transactions.Add(transaction);

            Logger.Info($"Fidelización: recompensa '{reward.Name}' canjeada por {customerId}");
            return true;
        }

        /// <summary>
        /// Agrega una nueva recompensa al catálogo.
        /// </summary>
        public void AddReward(LoyaltyReward reward)
        {
            reward.CreatedAt = DateTime.Now;
            if (string.IsNullOrEmpty(reward.RewardId))
                reward.RewardId = Guid.NewGuid().ToString("N").Substring(0, 8);
            _rewards.Add(reward);
        }

        private void InitializeDefaultRewards()
        {
            _rewards.Add(new LoyaltyReward
            {
                RewardId = "REW001",
                Name = "Descuento 10%",
                Description = "10% de descuento en tu próxima compra",
                PointsRequired = 100,
                StockQuantity = 1000,
                IsActive = true
            });

            _rewards.Add(new LoyaltyReward
            {
                RewardId = "REW002",
                Name = "Producto Gratis",
                Description = "Un producto gratis (máximo $10)",
                PointsRequired = 250,
                StockQuantity = 500,
                IsActive = true
            });

            _rewards.Add(new LoyaltyReward
            {
                RewardId = "REW003",
                Name = "Envío Gratis",
                Description = "Envío gratuito en tu próximo pedido",
                PointsRequired = 150,
                StockQuantity = 1000,
                IsActive = true
            });
        }

        #endregion

        #region Reportes y estadísticas

        /// <summary>
        /// Obtiene estadísticas del programa de fidelización.
        /// </summary>
        public LoyaltyStats GetStats()
        {
            var customers = _customers.Values;
            return new LoyaltyStats
            {
                TotalCustomers = customers.Count(),
                ActiveCustomers = customers.Count(c => c.IsActive),
                TotalPointsIssued = _transactions.Where(t => t.Type == "Earn").Sum(t => t.Points),
                TotalPointsRedeemed = Math.Abs(_transactions.Where(t => t.Type == "Redeem").Sum(t => t.Points)),
                TotalCustomersByTier = _config.Tiers.ToDictionary(
                    t => t.Name,
                    t => customers.Count(c => c.TierLevel == t.Level)
                ),
                TotalTransactions = _transactions.Count,
                LastActivity = _transactions.Any() ? _transactions.Max(t => t.CreatedAt) : DateTime.MinValue
            };
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un cliente.
        /// </summary>
        public List<LoyaltyTransaction> GetCustomerTransactions(string customerId)
        {
            return _transactions.Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Expira puntos antiguos según configuración.
        /// </summary>
        public int ExpireOldPoints()
        {
            var expirationDate = DateTime.Now.AddDays(-_config.PointsExpirationDays);
            var expired = 0;

            foreach (var customer in _customers.Values.Where(c => c.IsActive))
            {
                var oldEarned = _transactions
                    .Where(t => t.CustomerId == customer.CustomerId && t.Type == "Earn" && t.CreatedAt < expirationDate)
                    .Sum(t => t.Points);

                if (oldEarned > 0)
                {
                    customer.AvailablePoints = Math.Max(0, customer.AvailablePoints - oldEarned);
                    expired += oldEarned;

                    _transactions.Add(new LoyaltyTransaction
                    {
                        TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12),
                        CustomerId = customer.CustomerId,
                        Points = -oldEarned,
                        Type = "Expired",
                        Reference = null,
                        Description = "Puntos expirados por inactividad",
                        CreatedAt = DateTime.Now
                    });
                }
            }

            Logger.Info($"Fidelización: {expired} puntos expirados por inactividad");
            return expired;
        }

        #endregion
    }

    /// <summary>
    /// Estadísticas del programa de fidelización.
    /// </summary>
    public class LoyaltyStats
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int TotalPointsIssued { get; set; }
        public int TotalPointsRedeemed { get; set; }
        public Dictionary<string, int> TotalCustomersByTier { get; set; }
        public int TotalTransactions { get; set; }
        public DateTime LastActivity { get; set; }
    }
