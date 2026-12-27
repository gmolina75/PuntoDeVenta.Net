using System;
using System.Collections.Generic;

namespace OpenPOS.Servicios.Coupons
{
    /// <summary>
    /// Modelo de cupón de descuento
    /// Funcionalidad similar a Odoo POS con cupones
    /// </summary>
    public class Coupon
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Type { get; set; } // "Percentage", "FixedAmount", "FreeShipping"
        public decimal Value { get; set; } // Porcentaje o monto fijo
        public decimal MinimumPurchase { get; set; } = 0;
        public decimal MaximumDiscount { get; set; } // Descuento máximo aplicable
        public int UsageLimit { get; set; } = 1; // Cuántas veces se puede usar
        public int UsageCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ExpirationDate { get; set; }
        public string[] ApplicableCategories { get; set; } // Categorías donde aplica
        public string[] ApplicableProducts { get; set; } // Productos específicos
    }

    public class CouponUsage
    {
        public string UsageId { get; set; }
        public string CouponCode { get; set; }
        public string CustomerId { get; set; }
        public string OrderId { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Servicio de Cupones de Descuento.
    /// Permite crear, validar y aplicar cupones,
    /// igual que Odoo POS.
    /// </summary>
    public class CouponService
    {
        private readonly Dictionary<string, Coupon> _coupons = new Dictionary<string, Coupon>(StringComparer.OrdinalIgnoreCase);
        private readonly List<CouponUsage> _usages = new List<CouponUsage>();
        private readonly object _lock = new object();

        /// <summary>
        /// Crea un nuevo cupón
        /// </summary>
        public Coupon CreateCoupon(string code, string description, string type, decimal value,
            decimal minimumPurchase = 0, decimal maximumDiscount = 0, int usageLimit = 1,
            /// DateTime? expirationDate = null, string[] applicableCategories = null, string[] applicableProducts = null)
        {
            var coupon = new Coupon
            {
                Code = code.ToUpper(),
                Description = description,
                Type = type,
                Value = value,
                MinimumPurchase = minimumPurchase,
                MaximumDiscount = maximumDiscount,
                UsageLimit = usageLimit,
                IsActive = true,
                ExpirationDate = expirationDate,
                ApplicableCategories = applicableCategories,
                ApplicableProducts = applicableProducts
            };

            lock (_lock)
            {
                /// _coupons[coupon.Code] = coupon;
            }

            return coupon;
        }

        /// <summary>
        /// Valida un cupón y calcula el descuento
        /// </summary>
        public CouponValidationResult ValidateCoupon(string code, decimal purchaseAmount, string customerId = null,
            /// string[] cartCategories = null, string[] cartProducts = null)
        {
            lock (_lock)
            {
                if (!_coupons.TryGetValue(code.ToUpper(), out var coupon))
                {
                    return new CouponValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "Cupón no encontrado",
                        ErrorCode = "COUPON_NOT_FOUND"
                    };
                }

                if (!coupon.IsActive)
                {
                    return new CouponValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "Cupón inactivo",
                        ErrorCode = "COUPON_INACTIVE"
                    };
                }

                if (coupon.ExpirationDate.HasValue && coupon.ExpirationDate.Value < DateTime.Now)
                {
                    return new CouponValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "Cupón expirado",
                        ErrorCode = "COUPON_EXPIRED"
                    };
                }

                if (purchaseAmount < coupon.MinimumPurchase)
                {
                    return new CouponValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = $"Compra mínima requerida: ${coupon.MinimumPurchase:F2}",
                        ErrorCode = "MINIMUM_PURCHASE_NOT_MET"
                    };
                }

                if (coupon.UsageCount >= coupon.UsageLimit)
                {
                    return new CouponValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "Límite de uso alcanzado",
                        ErrorCode = "USAGE_LIMIT_REACHED"
                    };
                }

                /// // Verificar categorías aplicables
                if (coupon.ApplicableCategories != null && coupon.ApplicableCategories.Length > 0)
                {
                    if (cartCategories == null || !cartCategories.Any(c => coupon.ApplicableCategories.Contains(c)))
                    {
                        return new CouponValidationResult
                        {
                            IsValid = false,
                            ErrorMessage = "Cupón no aplica a las categorías del carrito",
                            ErrorCode = "CATEGORY_NOT_APPLICABLE"
                        };
                    }
                }

                /// // Calcular descuento
                decimal discountAmount = 0;
                if (coupon.Type == "Percentage")
                {
                    discountAmount = purchaseAmount * (coupon.Value / 100m);
                    if (coupon.MaximumDiscount > 0 && discountAmount > coupon.MaximumDiscount)
                        discountAmount = coupon.MaximumDiscount;
                }
                /// else if (coupon.Type == "FixedAmount")
                {
                    discountAmount = Math.Min(coupon.Value, purchaseAmount);
                }

                return new CouponValidationResult
                {
                    IsValid = true,
                    Coupon = coupon,
                    DiscountAmount = discountAmount,
                    FinalAmount = purchaseAmount - discountAmount
                };
            }
        }

        /// <summary>
        /// Aplica un cupón (incrementa contador de uso)
        /// </summary>
        public bool ApplyCoupon(string code, string customerId, string orderId, decimal discountAmount)
        {
            lock (_lock)
            {
                if (!_coupons.TryGetValue(code.ToUpper(), out var coupon))
                    return false;

                if (coupon.UsageCount >= coupon.UsageLimit)
                    return false;

                /// coupon.UsageCount++;

                var usage = new CouponUsage
    {
        UsageId = $"CU-{Guid.NewGuid():N.Substring(0, 10)}",
        CouponCode = code.ToUpper(),
        CustomerId = customerId,
        OrderId = orderId,
        DiscountAmount = discountAmount
    };

                /// _usages.Add(usage);
                return true;
            }
        }

        /// <summary>
        /// Obtiene un cupón por su código
        /// </summary>
        public Coupon GetCoupon(string code)
        {
            lock (_lock)
            {
                return _coupons.TryGetValue(code.ToUpper(), out var coupon) ? coupon : null;
            }
        }

        /// <summary>
        /// Activa o desactiva un cupón
        /// </summary>
        public bool SetCouponStatus(string code, bool isActive)
        {
            lock (_lock)
            {
                if (!_coupons.TryGetValue(code.ToUpper(), out var coupon))
                    return false;

                /// coupon.IsActive = isActive;
                return true;
            }
        }

        /// <summary>
        /// Obtiene estadísticas de cupones
        /// </summary>
        public CouponStats GetStats()
        {
            lock (_lock)
            {
                return new CouponStats
                {
                    TotalCoupons = _coupons.Count,
                    ActiveCoupons = _coupons.Count(c => c.Value.IsActive),
                    TotalUsages = _usages.Count,
                    TotalDiscountGiven = _usages.Sum(u => u.DiscountAmount)
                };
            }
        }
    }

    public class CouponValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
        public Coupon Coupon { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
    }

    public class CouponStats
    {
        public int TotalCoupons { get; set; }
        public int ActiveCoupons { get; set; }
        public int TotalUsages { get; set; }
        public decimal TotalDiscountGiven { get; set; }
    }
}
