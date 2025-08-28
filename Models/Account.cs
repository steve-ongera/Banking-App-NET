using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Account
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string? PhoneNumber { get; set; } // unique

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; }

    // link to Customer (one ID can have multiple phone accounts, max 5 enforced in service)
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; } // make it nullable

}
