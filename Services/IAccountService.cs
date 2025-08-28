using System.Collections.Generic;
using System.Threading.Tasks;
using BankingApp.Models; // make sure this matches where Account & Transaction live

namespace BankingApp.Services
{
    public interface IAccountService
    {
        Task<Account> CreateAccountAsync(string idNumber, string phoneNumber);
        Task DepositAsync(string phoneNumber, decimal amount, string? notes = null);
        Task WithdrawAsync(string phoneNumber, decimal amount, string? notes = null);
        Task TransferAsync(string fromPhone, string toPhone, decimal amount, string? notes = null);

        Task<IEnumerable<Transaction>> GetTransactionsAsync(string phoneNumber, int page = 1, int pageSize = 50);
    }
}
