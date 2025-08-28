using System;
using System.ComponentModel.DataAnnotations.Schema;

public class Transaction
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public TransactionType Type { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    public int? FromAccountId { get; set; }
    public Account FromAccount { get; set; }
    public int? ToAccountId { get; set; }
    public Account ToAccount { get; set; }
    public string Notes { get; set; }
}
