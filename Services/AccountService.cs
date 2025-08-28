using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BankingApp.Data;
namespace BankingApp.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _db;
        private const int MaxAccountsPerId = 5;

        public AccountService(ApplicationDbContext db) => _db = db;

        public async Task<Account> CreateAccountAsync(string idNumber, string phoneNumber)
        {
            var customer = await _db.Customers
                .Include(c => c.Accounts)
                .FirstOrDefaultAsync(c => c.IdentificationNumber == idNumber);

            if (customer == null)
            {
                customer = new Customer { IdentificationNumber = idNumber, FullName = idNumber }; // minimal, ask user later to update name
                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();
            }

            if (customer.Accounts.Count >= MaxAccountsPerId)
                throw new InvalidOperationException($"Identification {idNumber} already has maximum of {MaxAccountsPerId} accounts.");

            if (await _db.Accounts.AnyAsync(a => a.PhoneNumber == phoneNumber))
                throw new InvalidOperationException("Phone number already registered.");

            var account = new Account { PhoneNumber = phoneNumber, Balance = 0m, CustomerId = customer.Id };
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();
            return account;
        }

        public async Task DepositAsync(string phoneNumber, decimal amount, string? notes = null)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            var acct = await _db.Accounts.SingleOrDefaultAsync(a => a.PhoneNumber == phoneNumber);
            if (acct == null) throw new InvalidOperationException("Account not found.");

            using var tx = await _db.Database.BeginTransactionAsync();
            acct.Balance += amount;
            _db.Transactions.Add(new Transaction { Type = TransactionType.Deposit, Amount = amount, ToAccountId = acct.Id, Notes = notes });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        public async Task WithdrawAsync(string phoneNumber, decimal amount, string? notes = null)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            var acct = await _db.Accounts.SingleOrDefaultAsync(a => a.PhoneNumber == phoneNumber);
            if (acct == null) throw new InvalidOperationException("Account not found.");

            using var tx = await _db.Database.BeginTransactionAsync();
            if (acct.Balance < amount) throw new InvalidOperationException("Insufficient funds.");
            acct.Balance -= amount;
            _db.Transactions.Add(new Transaction { Type = TransactionType.Withdrawal, Amount = amount, FromAccountId = acct.Id, Notes = notes });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        public async Task TransferAsync(string fromPhone, string toPhone, decimal amount, string? notes = null)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            if (fromPhone == toPhone) throw new ArgumentException("Cannot transfer to same account.");

            // load both accounts with FOR UPDATE style (Sqlite doesn't support FOR UPDATE; we rely on transaction + RowVersion)
            using var tx = await _db.Database.BeginTransactionAsync();
            var from = await _db.Accounts.SingleOrDefaultAsync(a => a.PhoneNumber == fromPhone);
            var to = await _db.Accounts.SingleOrDefaultAsync(a => a.PhoneNumber == toPhone);

            if (from == null) throw new InvalidOperationException("Sender account not found.");
            if (to == null) throw new InvalidOperationException("Recipient account not found.");
            if (from.Balance < amount) throw new InvalidOperationException("Insufficient funds.");

            from.Balance -= amount;
            to.Balance += amount;

            _db.Transactions.Add(new Transaction
            {
                Type = TransactionType.Transfer,
                Amount = amount,
                FromAccountId = from.Id,
                ToAccountId = to.Id,
                Notes = notes
            });

            try
            {
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Concurrency error. Please retry the operation.");
            }
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsAsync(string phoneNumber, int page = 1, int pageSize = 50)
        {
            var acct = await _db.Accounts.SingleOrDefaultAsync(a => a.PhoneNumber == phoneNumber);
            if (acct == null) return Enumerable.Empty<Transaction>();

            return await _db.Transactions
                .Where(t => t.FromAccountId == acct.Id || t.ToAccountId == acct.Id)
                .OrderByDescending(t => t.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }

}
