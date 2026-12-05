using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Tipid
{
    public static class DataStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Tipid"
        );
        private static readonly string FilePath = Path.Combine(FolderPath, "tipid_data.json");

        public static TipidDatabase Db { get; private set; } = new();
        public static UserAccount? CurrentUser { get; set; }

        public static void Load()
        {
            Directory.CreateDirectory(FolderPath);

            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    var loaded = JsonSerializer.Deserialize<TipidDatabase>(json);
                    if (loaded != null)
                    {
                        Db = loaded;
                    }
                }
                catch
                {
                    Db = new TipidDatabase();
                }
            }

            if (Db.Users.Count == 0)
            {
                SeedDemoAccount();
                Save();
            }
        }

        public static void Save()
        {
            Directory.CreateDirectory(FolderPath);
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Db, options);
            File.WriteAllText(FilePath, json);
        }

        public static string HashPassword(string raw)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
        }

        public static UserAccount? Authenticate(string identifier, string password)
        {
            string cleanId = identifier.Trim();
            string hash = HashPassword(password);

            var user = Db.Users.FirstOrDefault(u =>
                (u.Email.Equals(cleanId, StringComparison.OrdinalIgnoreCase) ||
                 u.Name.Equals(cleanId, StringComparison.OrdinalIgnoreCase)) &&
                u.PasswordHash == hash);

            if (user != null)
            {
                CurrentUser = user;
            }
            return user;
        }

        public static bool RegisterUser(string name, string email, string birthdate, string password, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Please enter your full name.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                error = "Please enter a valid Gmail or email address.";
                return false;
            }
            if (password.Length < 8)
            {
                error = "Password must be at least 8 characters.";
                return false;
            }
            if (Db.Users.Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                error = "An account with this email already exists.";
                return false;
            }

            var newUser = new UserAccount
            {
                Name = name.Trim(),
                Email = email.Trim(),
                Birthdate = birthdate.Trim(),
                PasswordHash = HashPassword(password)
            };

            Db.Users.Add(newUser);
            Db.Budgets.Add(new MonthlyBudget
            {
                UserId = newUser.Id,
                MonthKey = DateTime.Today.ToString("yyyy-MM"),
                Amount = 25000m
            });
            Save();

            CurrentUser = newUser;
            return true;
        }

        public static List<TransactionRecord> GetUserTransactions(string userId)
        {
            return Db.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public static void AddTransaction(string userId, string title, string category, TransactionType type, decimal amount, DateTime date)
        {
            Db.Transactions.Add(new TransactionRecord
            {
                UserId = userId,
                Title = title.Trim(),
                Category = string.IsNullOrWhiteSpace(category) ? "Bills" : category.Trim(),
                Type = type,
                Amount = amount,
                Date = date
            });
            Save();
        }

        public static void DeleteTransaction(string id)
        {
            Db.Transactions.RemoveAll(t => t.Id == id);
            Save();
        }

        public static decimal GetMonthlyBudget(string userId, string monthKey)
        {
            var entry = Db.Budgets.FirstOrDefault(b => b.UserId == userId && b.MonthKey == monthKey);
            return entry?.Amount ?? 0m;
        }

        public static void SetMonthlyBudget(string userId, string monthKey, decimal amount)
        {
            var existing = Db.Budgets.FirstOrDefault(b => b.UserId == userId && b.MonthKey == monthKey);
            if (existing != null)
            {
                existing.Amount = amount;
            }
            else
            {
                Db.Budgets.Add(new MonthlyBudget
                {
                    UserId = userId,
                    MonthKey = monthKey,
                    Amount = amount
                });
            }
            Save();
        }

        private static void SeedDemoAccount()
        {
            var juan = new UserAccount
            {
                Id = "user_juan",
                Name = "Juan Dela Cruz",
                Email = "juan@tipid.ph",
                Birthdate = "06/12/1998",
                PasswordHash = HashPassword("tipid1234")
            };
            Db.Users.Add(juan);

            Db.Transactions.AddRange(new[]
            {
                new TransactionRecord { UserId = juan.Id, Title = "Starbucks Cafe Malinta Branch", Category = "Food", Type = TransactionType.Expense, Amount = 185.00m, Date = new DateTime(2025, 10, 12) },
                new TransactionRecord { UserId = juan.Id, Title = "Meralco Electricity & Fiber", Category = "Bills", Type = TransactionType.Expense, Amount = 3649.00m, Date = new DateTime(2025, 10, 10) },
                new TransactionRecord { UserId = juan.Id, Title = "Maynilad Water Services", Category = "Bills", Type = TransactionType.Expense, Amount = 550.00m, Date = new DateTime(2025, 10, 8) },
                new TransactionRecord { UserId = juan.Id, Title = "October Paycheck", Category = "Income", Type = TransactionType.Income, Amount = 45623.43m, Date = new DateTime(2025, 10, 5) },
                new TransactionRecord { UserId = juan.Id, Title = "Artwork Clothing SM Valenzuela", Category = "Shopping", Type = TransactionType.Expense, Amount = 1500.00m, Date = new DateTime(2025, 10, 3) },
                new TransactionRecord { UserId = juan.Id, Title = "Weekly Groceries & Market", Category = "Food", Type = TransactionType.Expense, Amount = 2990.00m, Date = new DateTime(2025, 10, 1) },
                new TransactionRecord { UserId = juan.Id, Title = "Shell Fuel & NLEX Toll", Category = "Transportation", Type = TransactionType.Expense, Amount = 1345.50m, Date = new DateTime(2025, 9, 29) },
                new TransactionRecord { UserId = juan.Id, Title = "Freelance Design Payout", Category = "Income", Type = TransactionType.Income, Amount = 14876.57m, Date = new DateTime(2025, 9, 25) }
            });

            Db.Budgets.Add(new MonthlyBudget
            {
                UserId = juan.Id,
                MonthKey = "2025-10",
                Amount = 50280.50m
            });
        }
    }
}