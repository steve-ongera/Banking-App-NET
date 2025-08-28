using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BankingApp.ViewModels;
using BankingApp.Services; // ✅ this is critical

namespace BankingApp.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountService _svc;

        public AccountsController(IAccountService svc) => _svc = svc;

        [HttpGet]
        public IActionResult Transfer() => View();

        [HttpPost]
        public async Task<IActionResult> Transfer(TransferViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _svc.TransferAsync(vm.FromPhone, vm.ToPhone, vm.Amount, vm.Notes);
                TempData["Success"] = "Transfer completed.";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Deposit() => View();

        [HttpPost]
        public async Task<IActionResult> Deposit(DepositViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _svc.DepositAsync(vm.PhoneNumber, vm.Amount, vm.Notes);
                TempData["Success"] = "Deposit completed.";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Withdraw() => View();

        [HttpPost]
        public async Task<IActionResult> Withdraw(WithdrawViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _svc.WithdrawAsync(vm.PhoneNumber, vm.Amount, vm.Notes);
                TempData["Success"] = "Withdrawal completed.";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Transactions(string phoneNumber, int page = 1)
        {
            var transactions = await _svc.GetTransactionsAsync(phoneNumber, page);
            return View(transactions);
        }

        public IActionResult Index() => View();
    }
}
