using System;
using System.Collections.Generic;

namespace Tipid
{
    public enum TransactionType
    {
        Expense,
        Income
    }

    public class UserAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Birthdate { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }

    public class TransactionRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = "Food";
        public TransactionType Type { get; set; } = TransactionType.Expense;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
    }

    public class MonthlyBudget
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string UserId { get; set; } = string.Empty;
        public string MonthKey { get; set; } = string.Empty; // Format: yyyy-MM
        public decimal Amount { get; set; }
    }

    public class TipidDatabase
    {
        public List<UserAccount> Users { get; set; } = new();
        public List<TransactionRecord> Transactions { get; set; } = new();
        public List<MonthlyBudget> Budgets { get; set; } = new();
    }
}