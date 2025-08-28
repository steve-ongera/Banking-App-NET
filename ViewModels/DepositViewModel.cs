using System.ComponentModel.DataAnnotations;

namespace BankingApp.ViewModels
{
    public class DepositViewModel
    {
        [Required]
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public string? Notes { get; set; }
    }
}
