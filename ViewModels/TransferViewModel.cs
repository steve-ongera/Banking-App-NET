using System.ComponentModel.DataAnnotations;

namespace BankingApp.ViewModels
{
    public class TransferViewModel
    {
        [Required]
        [MaxLength(20)]
        public string FromPhone { get; set; }

        [Required]
        [MaxLength(20)]
        public string ToPhone { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public string? Notes { get; set; }
    }
}
