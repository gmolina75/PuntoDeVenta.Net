using System;
using System.Collections.Generic;

namespace OpenPOS.Servicios.Fidelizacion
{
    /// <summary>
    /// Modelo de cliente en el programa de fidelización.
    /// </summary>
    public class LoyaltyCustomer
    {
        public string CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string DocumentNumber { get; set; } // DNI, RUC, etc.
        public int TotalPoints { get; set; }
        public int AvailablePoints { get; set; }
        public int LifetimePoints { get; set; } // Puntos totales acumulados en la vida
        public int TierLevel { get; set; } // 1=Bronce, 2=Plata, 3=Oro, 4=Platino
        public DateTime EnrollmentDate { get; set; }
        public DateTime LastActivityDate { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>
    /// Transacción de puntos (ganado o canjeado).
    /// </summary>
    public class LoyaltyTransaction
    {
        public string TransactionId { get; set; }
        public string CustomerId { get; set; }
        public int Points { get; set; } // Positivo = ganado, Negativo = canjeado
        public string Type { get; set; } // "Earn", "Redeem", "Adjustment", "Expired"
        public string Reference { get; set; } // Número de venta, orden, etc.
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal SaleAmount { get; set; } // Monto de venta asociado
    }

    /// <summary>
    /// Nivel de fidelidad con sus beneficios.
    /// </summary>
    public class LoyaltyTier
    {
        public int Level { get; set; }
        public string Name { get; set; }
        public int MinPoints { get; set; }
        public decimal DiscountPercent { get; set; }
        public string Color { get; set; }
        public string Benefits { get; set; }
    }

    /// <summary>
    /// Recompensa disponible para canjear.
    /// </summary>
    public class LoyaltyReward
    {
        public string RewardId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int PointsRequired { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Configuración del programa de fidelización.
    /// </summary>
    public class LoyaltyProgramConfig
    {
        public bool IsEnabled { get; set; } = true;
        public int PointsPerDollar { get; set; } = 1; // 1 punto por cada $1
        public int MinimumPurchaseForPoints { get; set; } = 5; // Mínimo $5 para ganar puntos
        public int PointsExpirationDays { get; set; } = 365; // Puntos expiran en 1 año
        public decimal PointsToDollarRatio { get; set; } = 0.01m; // 100 puntos = $1 descuento
        public int MaxDiscountPercent { get; set; } = 20; // Máximo 20% de descuento con puntos
        public List<LoyaltyTier> Tiers { get; set; } = new List<LoyaltyTier>
        {
            new LoyaltyTier { Level = 1, Name = "Bronce", MinPoints = 0, DiscountPercent = 0, Color = "#CD7F32", Benefits = "Acumula puntos en cada compra" },
            new LoyaltyTier { Level = 2, Name = "Plata", MinPoints = 500, DiscountPercent = 5, Color = "#C0C0C0", Benefits = "5% de descuento con puntos" },
            new LoyaltyTier { Level = 3, Name = "Oro", MinPoints = 1500, DiscountPercent = 10, Color = "#FFD700", Benefits = "10% de descuento + envío gratis" },
            new LoyaltyTier { Level = 4, Name = "Platino", MinPoints = 5000, DiscountPercent = 15, Color = "#E5E4E2", Benefits = "15% de descuento + acceso prioritario" }
        };
    }
}
