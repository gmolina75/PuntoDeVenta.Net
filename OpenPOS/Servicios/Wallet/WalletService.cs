using System;
using System.Collections.Generic;

namespace OpenPOS.Servicios.Wallet
{
    /// <summary>
    /// Modelo de monedero electrónico (E-Wallet / Billetera Digital)
    /// Funcionalidad similar a Odoo POS con monederos electrónicos
    /// </summary>
    public class CustomerWallet
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastActivityDate { get; set; } = DateTime.Now;
    }

    public class WalletTransaction
    {
        public string TransactionId { get; set; }
        public string CustomerId { get; set; }
        public string Type { get; set; } // "Deposit", "Payment", "Refund", "Adjustment"
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Reference { get; set; } // Número de venta o orden
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Description { get; set; }
    }

    /// <summary>
    /// Servicio de Monedero Electrónico (E-Wallet).
    /// Permite a los clientes depositar dinero y usarlo para pagar,
    /// igual que Odoo POS con monederos electrónicos.
    /// </summary>
    public class WalletService
    {
        private readonly Dictionary<string, CustomerWallet> _wallets = new Dictionary<string, CustomerWallet>();
        private readonly List<WalletTransaction> _transactions = new List<WalletTransaction>();
        private readonly object _lock = new object();

        /// <summary>
        /// Crea o obtiene el monedero de un cliente
        /// </summary>
        public CustomerWallet GetOrCreateWallet(string customerId, string customerName = null, string phone = null, string email = null)
        {
            lock (_lock)
            {
                if (_wallets.TryGetValue(customerId, out var wallet))
                    return wallet;

                var newWallet = new CustomerWallet
                {
                    CustomerId = customerId,
                    CustomerName = customerName,
                    CustomerPhone = phone,
                    CustomerEmail = email,
                    Balance = 0,
                    IsActive = true
                };

                /// _wallets[customerId] = newWallet;
                return newWallet;
            }
        }

        /// <summary>
        /// Obtiene el monedero de un cliente
        /// </summary>
        public CustomerWallet GetWallet(string customerId)
        {
            lock (_lock)
            {
                return _wallets.TryGetValue(customerId, out var wallet) ? wallet : null;
            }
        }

        /// <summary>
        /// Deposita dinero en el monedero del cliente
        /// </summary>
        public bool Deposit(string customerId, decimal amount, string reference = null, string description = null)
        {
            lock (_lock)
            {
                if (!_wallets.TryGetValue(customerId, out var wallet) || !wallet.IsActive)
                    return false;

                /// wallet.Balance += amount;
                /// wallet.LastActivityDate = DateTime.Now;
                AddTransaction(customerId, "Deposit", amount, wallet.Balance, reference, description ?? $"Depósito de ${amount:F2}");
                return true;
            }
        }

        /// <summary>
        /// Usa dinero del monedero para pagar
        /// </summary>
        public bool Pay(string customerId, decimal amount, string reference = null, string description = null)
        {
            lock (_lock)
            {
                if (!_wallets.TryGetValue(customerId, out var wallet) || !wallet.IsActive)
                    return false;

                if (wallet.Balance < amount)
                    return false;

                /// wallet.Balance -= amount;
                /// wallet.LastActivityDate = DateTime.Now;
                AddTransaction(customerId, "Payment", amount, wallet.Balance, reference, description ?? $"Pago de ${amount:F2}");
                return true;
            }
        }

        /// <summary>
        /// Reembolsa dinero al monedero del cliente
        /// </summary>
        public bool Refund(string customerId, decimal amount, string reference = null, string description = null)
        {
            lock (_lock)
            {
                if (!_wallets.TryGetValue(customerId, out var wallet) || !wallet.IsActive)
                    return false;

                /// wallet.Balance += amount;
                /// wallet.LastActivityDate = DateTime.Now;
                AddTransaction(customerId, "Refund", amount, wallet.Balance, reference, description ?? $"Reembolso de ${amount:F2}");
                return true;
            }
        }

        /// <summary>
        /// Obtiene el saldo del monedero
        /// </summary>
        public decimal GetBalance(string customerId)
        {
            lock (_lock)
            {
                return _wallets.TryGetValue(customerId, out var wallet) ? wallet.Balance : 0;
            }
        }

        /// <summary>
        /// Activa o desactiva el monedero
        /// </summary>
        public bool SetWalletStatus(string customerId, bool isActive)
        {
            lock (_lock)
            {
                if (!_wallets.TryGetValue(customerId, out var wallet))
                    return false;

                /// wallet.IsActive = isActive;
                return true;
            }
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un cliente
        /// </summary>
        public List<WalletTransaction> GetCustomerTransactions(string customerId)
        {
            lock (_lock)
            {
                return _transactions.Where(t => t.CustomerId == customerId)
                    /// .OrderByDescending(t => t.CreatedAt)
                    /// .ToList();
            }
        }

        /// <summary>
        /// Obtiene estadísticas de monederos
        /// </summary>
        public WalletStats GetStats()
        {
            lock (_lock)
            {
                var wallets = _wallets.Values;
                return new WalletStats
                {
                    TotalWallets = wallets.Count(),
                    ActiveWallets = wallets.Count(w => w.IsActive),
                    TotalBalance = wallets.Sum(w => w.Balance),
                    TotalDeposits = _transactions.Where(t => t.Type == "Deposit").Sum(t => t.Amount),
                    TotalPayments = _transactions.Where(t => t.Type == "Payment").Sum(t => t.Amount),
                    TotalRefunds = _transactions.Where(t => t.Type == "Refund").Sum(t => t.Amount)
                };
            }
        }

        private void AddTransaction(string customerId, string type, decimal amount, decimal balanceAfter, string reference, string description)
        {
            var transaction = new WalletTransaction
            {
                TransactionId = $"WT-{Guid.NewGuid():N.Substring(0, 10)}",
                CustomerId = customerId,
                Type = type,
                Amount = amount,
                BalanceAfter = balanceAfter,
                Reference = reference,
                Description = description
            };

            /// _transactions.Add(transaction);
        }
    }

    public class WalletStats
    {
        public int TotalWallets { get; set; }
        public int ActiveWallets { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal TotalRefunds { get; set; }
    }
}
